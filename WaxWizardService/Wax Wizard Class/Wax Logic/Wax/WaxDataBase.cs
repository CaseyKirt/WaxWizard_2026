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
        // One set of temperatures everywhere. Each wax covers its name ±10°F (the _Card values below, what the
        // customer sees). Where neighbouring waxes overlap, the Wizard picks the one whose name is nearest the
        // temperature, so the selection bands below split the overlaps half-way and always sit inside the stated range.
        public int HS0Min { get; } = -30;
        public int HS0Max { get; } = 5;
        public int HS10Min { get; } = 5;
        public int HS10Max { get; } = 15;
        public int HS20Min { get; } = 15;
        public int HS20Max { get; } = 25;
        public int HS30Min { get; } = 25;
        public int HS30Max { get; } = 35;
        public int HS40Min { get; } = 35;
        public int HS40Max { get; } = 140;
        public int UNIMin { get; } = 10;
        public int UniMax { get; } = 140;

        // _Card is the range the customer sees: the number in the name, ±10°F.
        public int HS0Min_Card { get; } = -25;   // HS 0 is the coldest wax: it reaches down to −25°F
        public int HS0Max_Card { get; } = 10;
        public int HS10Min_Card { get; } = 0;
        public int HS10Max_Card { get; } = 20;
        public int HS20Min_Card { get; } = 10;
        public int HS20Max_Card { get; } = 30;
        public int HS30Min_Card { get; } = 20;
        public int HS30Max_Card { get; } = 40;
        public int HS40Min_Card { get; } = 30;
        public int HS40Max_Card { get; } = 50;
        public int UNIMin_Card { get; } = 10;
        public int UniMax_Card { get; } = 40;

        public int TempAtStart { get; set; } = 0;
        public int StayAtTemp { get; set; } = 0;

        public int[] Series0confidenceLevels { get; } = { 100, 90, 75, 60 };
        // One value per degree across each selection band (min to max inclusive), highest at the number in the name.
        public int[] Series10confidenceLevels { get; } = { 80, 85, 85, 90, 90, 90, 90, 90, 85, 85, 80 };

        public int[] Series20confidenceLevels { get; } = { 80, 85, 85, 90, 90, 90, 90, 90, 85, 85, 80 };
        public int[] Series30confidenceLevels { get; } = { 80, 85, 85, 90, 90, 90, 90, 90, 85, 85, 80 };
        public int[] Series40confidenceLevels { get; } = { 75, 80, 85, 100 };

        public WaxRecType _waxrectype;
    }


}
