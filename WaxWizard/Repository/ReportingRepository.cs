using Microsoft.EntityFrameworkCore;
using WaxWizard.Data;
using WaxWizard.Interfaces;
using WaxWizard.Models;
using WaxWizard.ViewModels;

namespace WaxWizard.Repository
{
    public class ReportingRepository : IReportingRepository
    {
        private readonly ApplicationDbContext _context;

        public ReportingRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<ReportingViewModel.EventQuery> GetEventQueries()
            {

            int _days = 7;

            DateOnly _startdateonly = DateOnly.FromDateTime(DateTime.UtcNow);
            DateOnly _enddateonly = _startdateonly.AddDays(_days);
   
            List<ReportingViewModel.EventQuery> _returnModel = new List<ReportingViewModel.EventQuery>();

            ReportingViewModel.EventQuery _localModel = new ReportingViewModel.EventQuery();

            var DbResults = _context.EventQueryLog
            .Where(e => e.EventDate >= _startdateonly && e.EventDate <= _enddateonly)
            .GroupBy(e => new { e.EventName, e.SubName, e.SkiAreaName, e.EventDate })
            .Select(g => new
                {
                     RecordCount = g.Count(),
                     EventName = g.Key.EventName,
                     SubName = g.Key.SubName,
                     SkiAreaName = g.Key.SkiAreaName,
                     EventDate = g.Key.EventDate,
                     LastLookup = g.Max(e => e.CreatedDate)

            })
                .OrderByDescending(x => x.RecordCount)
                .ToList();

            foreach (var item in DbResults)
            {
                _localModel = new ReportingViewModel.EventQuery();

                // Ski Area Data
                _localModel.EventName = item.EventName;
                _localModel.EventDate = item.EventDate.ToString();
                _localModel.RecordCount = item.RecordCount;
                _localModel.SkiAreaName = item.SkiAreaName;
                _localModel.EventSubName = item.SubName;   
                _localModel.LastLookup = item.LastLookup.ToLocalTime();
                
                // Add data to list
                _returnModel.Add(_localModel);
            }

            return (_returnModel);

        }


    }
}
