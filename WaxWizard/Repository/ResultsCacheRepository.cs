using Microsoft.EntityFrameworkCore;
using WaxWizard.Data;
using WaxWizard.Interfaces;
using WaxWizard.Models;
using WaxWizard.ViewModels;
using WaxWizard_Service.Request;

namespace WaxWizard.Repository
{
    /// <summary>
    /// Methods to store and retrieve pre-processed results for a recommendation
    /// </summary>

    public class ResultsCacheRepository : IResultsCache
    {
        private readonly ApplicationDbContext _context;

        // Saved results JSON is cleared after this long; the location and date columns are kept
        private static readonly TimeSpan ResultsJsonRetention = TimeSpan.FromDays(7);
 
        public ResultsCacheRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<bool> CacheJsonData(WaxServiceRequest _request,  string jsonData)
        {
            ResultsCache _data = new ResultsCache();

            // Key the row by the same hour QueryCache looks up. For ad-hoc searches MapDateTimes
            // has already set the start to the chosen time, or noon without one.
            _data.SearchDate = CacheKeyHour(_request._location.Event?.EventDateTime ?? DateTime.Now);

            _data.InsertDate = DateTime.Now;
            
            _data.City = _request._location.City?.ToUpper();
            _data.State = _request._location.State?.ToUpper();
            _data.ZipCode = _request._location.Zip;
            _data.EventID = _request._location.Event?.EventId ?? 0;
            _data.ResultsJson = jsonData;

            await _context.ResultsCache.AddAsync(_data);
            await _context.SaveChangesAsync();

            await ClearOldResultsJson();

            return true;
        }

        /// <summary>
        /// Cache rows are keyed to the start hour: the forecast comes in hourly blocks, so
        /// 9:00 and 9:15 share one saved result. The page still shows the exact time asked for.
        /// </summary>
        private static DateTime CacheKeyHour(DateTime start) =>
            new DateTime(start.Year, start.Month, start.Day, start.Hour, 0, 0, start.Kind);

        /// <summary>
        /// Clears ResultsJson on cache rows older than the retention period, keeping the
        /// location and date columns. Lookups only use rows under an hour old, so this
        /// never changes a search result.
        /// </summary>
        private async Task ClearOldResultsJson()
        {
            DateTime cutoff = DateTime.Now - ResultsJsonRetention;   // InsertDate is saved in local time

            await _context.ResultsCache
                .Where(c => c.InsertDate < cutoff && c.ResultsJson != null)
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.ResultsJson, (string?)null));
        }

        public async Task<string> QueryCache(WaxServiceRequest _request)
        {
            

            if (_request._location.City != null && _request._location.State != null)
            {

                DateTime _querytime = DateTime.Now.AddHours(-1);
                string _querycity = _request._location.City.ToUpper();
                string _querystate = _request._location.State.ToUpper();
                DateTime _queryeventdate = CacheKeyHour(_request._location.Event?.EventDateTime ?? DateTime.Now);

                var GeoData = await _context.ResultsCache
                // Runs as SQL, so a null City/State just fails to match; ! only quiets the compiler
                .Where(E => E.City!.ToUpper() == _querycity
                            && E.SearchDate == _queryeventdate
                            && E.State!.ToUpper() == _querystate
                            && E.InsertDate >= _querytime   // cached results last one hour
                         )
                .OrderByDescending(E => E.InsertDate)   // newest result wins
                .FirstOrDefaultAsync();

                if (GeoData?.ResultsJson != null)
                {
                    return GeoData.ResultsJson;
                }

                return "NOTFOUND";
            }
            else if (_request._location.Zip != null)
            {

            }
            else if (_request._location.Event?.EventId > 0)
            {

            }

            // Zip and event-id lookups are not cached yet: report a miss so the caller recalculates
            return "NOTFOUND";
        }

        public async Task<IList<ResultsCacheViewModel>> CacheStatus() 
        {
             var GeoData = await _context.ResultsCache
            .Where(E => E.InsertDate >= DateTime.Now.AddDays(-1))
            .OrderByDescending(E => E.InsertDate)
            .Select(e => new ResultsCacheViewModel
             {
                 SearchDate = e.SearchDate,
                 State = e.State,
                 InsertDate = e.InsertDate,
                 City = e.City,
                 EventID = e.EventID,
                 ZipCode = e.ZipCode
             })
        .ToListAsync();

            return GeoData;
                  
        }
    }
}
