using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wax_Wizard.Model;
using Wax_Wizard;
 
namespace Wax_Wizard_Class.Wax_Logic.Wax
{
    public enum WaxSeriesBase { Zero, Ten, Twenty, Thirty, Forty };


    public class WaxDataBase
    {
        public int HS0Min { get; } = -30;
        public int HS0Max { get; } = 4;
        public int HS10Min { get; } = 4;
        public int HS10Max { get; } = 14;
        public int HS20Min { get; } = 14;
        public int HS20Max { get; } = 26;
        public int HS30Min { get; } = 26;
        public int HS30Max { get; } = 36;
        public int HS40Min { get; } = 36;
        public int HS40Max { get; } = 140;
        public int UNIMin { get; } = 10;
        public int UniMax { get; } = 140;

        // _Card is what temp it states on the box
        public int HS0Min_Card { get; } = -30;
        public int HS0Max_Card { get; } = 8;
        public int HS10Min_Card { get; } = -10;
        public int HS10Max_Card { get; } = 15;
        public int HS20Min_Card { get; } = 12;
        public int HS20Max_Card { get; } = 28;
        public int HS30Min_Card { get; } = 24;
        public int HS30Max_Card { get; } = 34;
        public int HS40Min_Card { get; } = 30;
        public int HS40Max_Card { get; } = 40;
        public int UNIMin_Card { get; } = 10;
        public int UniMax_Card { get; } = 40;

        public int TempAtStart { get; set; } = 0;
        public int StayAtTemp { get; set; } = 0;

        public int[] Series0confidenceLevels { get; } = { 100, 90, 75, 60 };
        public int[] Series10confidenceLevels { get; } = { 25, 35, 65, 75, 85, 90, 90, 75, 70, 65, 60 };

        public int[] Series20confidenceLevels { get; } = { 35, 50, 65, 75, 80, 85, 90, 90, 90, 90, 80, 75, 65};
        public int[] Series30confidenceLevels { get; } = { 65, 75, 80, 85, 90, 90, 90, 85, 80, 75, 65 };
        public int[] Series40confidenceLevels { get; } = { 75, 80, 85, 100 };

        public WaxRecType _waxrectype;
    }


}
