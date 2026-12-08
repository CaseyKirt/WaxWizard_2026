
using WaxRequest.Weather;
using WaxWizard_Service.Helpers;

    public class SetModelBase
    {
        public DateOnly _datadate = new DateOnly();
        public TimeOnly _datatime = new TimeOnly();
        public DateOnly _eventDate = new DateOnly();
        public TimeOnly _eventStart = new TimeOnly();
        public DateOnly _periodlastdate = new DateOnly();

        public DateOnly? _vvvperioddate = new DateOnly();
        public TimeOnly? _vvvperiodstarttime = new TimeOnly(00, 00, 00);
        public TimeOnly? _vvvperiodendtime = new TimeOnly(23, 00, 00);
        public DateOnly? _vvvperiodlastdate = new DateOnly();
        public DateOnly? _wwwperioddate = new DateOnly();
        public TimeOnly? _wwwperiodstarttime = new TimeOnly(00, 00, 00);
        public TimeOnly? _wwwperiodendtime = new TimeOnly(23, 00, 00);
        public DateOnly? _wwwperiodlastdate = new DateOnly();
        public DateOnly? _xxxperioddate = new DateOnly();
        public TimeOnly? _xxxperiodstarttime = new TimeOnly(00, 00, 00);
        public TimeOnly? _xxxperiodendtime = new TimeOnly(23, 00, 00);
        public DateOnly? _xxxperiodlastdate = new DateOnly();
        public DateOnly? _yyyperioddate = new DateOnly();
        public TimeOnly? _yyyperiodstarttime = new TimeOnly(00, 00, 00);
        public TimeOnly? _yyyperiodendtime = new TimeOnly(23, 00, 00);
        public DateOnly? _yyyperiodlastdate = new DateOnly();
        public DateOnly? _zzzperioddate = new DateOnly();
        public TimeOnly? _zzzperiodstarttime = new TimeOnly(00, 00, 00);
        public TimeOnly? _zzzperiodendtime = new TimeOnly(23, 00, 00);
        public DateOnly? _zzzperiodlastdate = new DateOnly();

        public PeriodLimit? _vvv; // After event start + 4 hours
        public PeriodLimit? _www; // Up to event start 
        public PeriodLimit? _xxx; // 1 days out
        public PeriodLimit? _yyy; // 2 days out
        public PeriodLimit? _zzz; // 3 days out

        public Conversion_Utilities? Util;

        public PrecipitationPeriod _pertype;

        public bool forecastday1null = true;
        public bool forecastday2null = true;
        public bool forecastday3null = true;

    public SetModelBase()
    {
 

    }
}

  
