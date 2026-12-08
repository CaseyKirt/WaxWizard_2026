
using Wax_Wizard.Model;

namespace Wax_Wizard
{
    public class WaxProperties
    {
        public Wizard_Wax_Data wizard_URL_Links = new Wizard_Wax_Data();

        /// <summary>Marks a recommendation slot as empty, for products the store no longer sells.</summary>
        private static void Hide(WaxRecRecord rec)
        {
            rec.ContainsData = false;
            rec.Name = null;
            rec.Description = null;
            rec.ProductImage = null;
            rec.URL = null;
        }

        public void Set_BasePrep_Properties(WaxRecRecord rec)
        {

            rec.Name = wizard_URL_Links.BasePrep_Name;
            rec.Description = wizard_URL_Links.BasePrep_Description;
            rec.ProductImage = wizard_URL_Links.BasePrep_Img;
            rec.URL = wizard_URL_Links.BasePrep_URL;
   
        }

        public void Set_HS0_Properties(WaxRecRecord rec)
        {
            rec.Name = wizard_URL_Links.HS0_Name;
            rec.Description = wizard_URL_Links.HS0_Description;
            rec.ProductImage = wizard_URL_Links.HS0_Img;
            rec.URL = wizard_URL_Links.HS0_URL;
            }

        public void Set_HS10_Properties(WaxRecRecord rec)
        {
            rec.Name = wizard_URL_Links.HS10_Name;
            rec.Description = wizard_URL_Links.HS10_Description;
            rec.ProductImage = wizard_URL_Links.HS10_Img;
            rec.URL = wizard_URL_Links.HS10_URL;
        }

        public void Set_HS20_Properties(WaxRecRecord rec)
        {
            rec.Name = wizard_URL_Links.HS20_Name;
            rec.Description = wizard_URL_Links.HS20_Description;
            rec.ProductImage = wizard_URL_Links.HS20_Img;
            rec.URL = wizard_URL_Links.HS20_URL;
            
        }

        public void Set_HS30_Properties(  WaxRecRecord rec)
        {
            rec.Name = wizard_URL_Links.HS30_Name;
            rec.Description = wizard_URL_Links.HS30_Description;
            rec.ProductImage = wizard_URL_Links.HS30_Img;
            rec.URL = wizard_URL_Links.HS30_URL;
        }

        public void Set_HS40_Properties(  WaxRecRecord rec)
        {
            rec.Name = wizard_URL_Links.HS40_Name;
            rec.Description = wizard_URL_Links.HS40_Description;
            rec.ProductImage = wizard_URL_Links.HS40_Img;
            rec.URL = wizard_URL_Links.HS40_URL;
        }

        public void Set_HSX_Properties(  WaxRecRecord rec)
        {
            // No longer sold: leave the slot empty so the page does not show it.
            Hide(rec);

        }

        public void Set_HSX10_Properties(  WaxRecRecord rec)
        {
            // No longer sold: leave the slot empty so the page does not show it.
            Hide(rec);
        }

        public void Set_HSX20_Properties(WaxRecRecord rec)
        {
            // No longer sold: leave the slot empty so the page does not show it.
            Hide(rec);
        }

        public void Set_HSX30_Properties(  WaxRecRecord rec)
        {
            // No longer sold: leave the slot empty so the page does not show it.
            Hide(rec);
        }

        public void Set_HSX40_Properties(  WaxRecRecord rec)
        {
            // No longer sold: leave the slot empty so the page does not show it.
            Hide(rec);
 }

        public void Set_Thunderbolt0_Properties(  WaxRecRecord rec)
        {
            rec.Name = wizard_URL_Links.Thunderbolt0_Name;
            rec.Description = wizard_URL_Links.Thunderbolt0_Description;
            rec.ProductImage = wizard_URL_Links.Thunderbolt0_Img;
            rec.URL = wizard_URL_Links.Thunderbolt0_URL;

        }

        public void Set_Thunderbolt10_Properties(  WaxRecRecord rec)
        {
            rec.Name = wizard_URL_Links.Thunderbolt10_Name;
            rec.Description = wizard_URL_Links.Thunderbolt10_Description;
            rec.ProductImage = wizard_URL_Links.Thunderbolt10_Img;
            rec.URL = wizard_URL_Links.Thunderbolt10_URL;

        }

        public void Set_Thunderbolt20_Properties(  WaxRecRecord rec)
        {
            rec.Name = wizard_URL_Links.Thunderbolt20_Name;
            rec.Description = wizard_URL_Links.Thunderbolt20_Description;
            rec.ProductImage = wizard_URL_Links.Thunderbolt20_Img;
            rec.URL = wizard_URL_Links.Thunderbolt20_URL;
        }

        public void Set_Thunderbolt30_Properties(  WaxRecRecord rec)
        {
            rec.Name = wizard_URL_Links.Thunderbolt30_Name;
            rec.Description = wizard_URL_Links.Thunderbolt30_Description;
            rec.ProductImage = wizard_URL_Links.Thunderbolt30_Img;
            rec.URL = wizard_URL_Links.Thunderbolt30_URL;
        }

        public void Set_Thunderbolt40_Properties(  WaxRecRecord rec)
        {
            rec.Name = wizard_URL_Links.Thunderbolt40_Name;
            rec.Description = wizard_URL_Links.Thunderbolt40_Description;
            rec.ProductImage = wizard_URL_Links.Thunderbolt40_Img;
            rec.URL = wizard_URL_Links.Thunderbolt40_URL;

        }

        public void Set_ThunderboltPlus10_Properties(  WaxRecRecord rec)
        {
            rec.Name = wizard_URL_Links.ThunderboltPlus10_Name;
            rec.Description = wizard_URL_Links.ThunderboltPlus10_Description;
            rec.ProductImage = wizard_URL_Links.ThunderboltPlus10_Img;
            rec.URL = wizard_URL_Links.ThunderboltPlus10_URL;
        }

        public void Set_ThunderboltPlus20_Properties(  WaxRecRecord rec)
        {
            rec.Name = wizard_URL_Links.ThunderboltPlus20_Name;
            rec.Description = wizard_URL_Links.ThunderboltPlus20_Description;
            rec.ProductImage = wizard_URL_Links.ThunderboltPlus20_Img;
            rec.URL = wizard_URL_Links.ThunderboltPlus20_URL;
        }

        public void Set_ThunderboltPlus30_Properties(  WaxRecRecord rec)
        {
            rec.Name = wizard_URL_Links.ThunderboltPlus30_Name;
            rec.Description = wizard_URL_Links.ThunderboltPlus30_Description;
            rec.ProductImage = wizard_URL_Links.ThunderboltPlus30_Img;
            rec.URL = wizard_URL_Links.ThunderboltPlus30_URL;
        }

        public void Set_ThunderboltPlus40_Properties(  WaxRecRecord rec)
        {
            rec.Name = wizard_URL_Links.ThunderboltPlus40_Name;
            rec.Description = wizard_URL_Links.ThunderboltPlus40_Description;
            rec.ProductImage = wizard_URL_Links.ThunderboltPlus40_Img;
            rec.URL = wizard_URL_Links.ThunderboltPlus40_URL;
        }

        public void Set_RacePro_Artic_Properties(  WaxRecRecord rec)
        {
            // No longer sold: leave the slot empty so the page does not show it.
            Hide(rec);

        }

        public void Set_RacePro_Cold_Properties(  WaxRecRecord rec)
        {
            // No longer sold: leave the slot empty so the page does not show it.
            Hide(rec);

        }

        public void Set_RacePro_Warm_Properties(  WaxRecRecord rec)
        {
            // No longer sold: leave the slot empty so the page does not show it.
            Hide(rec);

        }
        public void Set_Universal_Properties(WaxRecRecord rec)
        {
            rec.Name = wizard_URL_Links.AlpineUni_Name;
            rec.Description = wizard_URL_Links.AlpineUni_Description;
            rec.ProductImage = wizard_URL_Links.AlpineUni_Img;
            rec.URL = wizard_URL_Links.AlpineUni_URL;
        }

        public void Set_Alpine_Cold_Properties(WaxRecRecord rec)
        {
            // Recreational alpine and snowboard skiers get the Universal shop bar.
            Set_Universal_Properties(rec);

        }
        public void Set_Alpine_Warm_Properties(WaxRecRecord rec)
        {
            // Recreational alpine and snowboard skiers get the Universal shop bar.
            Set_Universal_Properties(rec);

        }

        public void Set_Graphite_Warm_Properties(WaxRecRecord rec)
        {
            // No longer sold: leave the slot empty so the page does not show it.
            Hide(rec);

        }

        public void Set_Graphite_Cold_Properties(WaxRecRecord rec)
        {
            // No longer sold: leave the slot empty so the page does not show it.
            Hide(rec);
        }
        public void Set_Moly_Warm_Properties(WaxRecRecord rec)
        {
            // No longer sold: leave the slot empty so the page does not show it.
            Hide(rec);

        }

        public void Moly_Cold(WaxRecRecord rec)
        {
            // No longer sold: leave the slot empty so the page does not show it.
            Hide(rec);

        }


        public void Fastranaut_LunarChill(WaxRecRecord rec)
        {
            // No longer sold: leave the slot empty so the page does not show it.
            Hide(rec);

        }

        public void Fastranaut_SolarFlare(WaxRecRecord rec)
        {
            // No longer sold: leave the slot empty so the page does not show it.
            Hide(rec);

        }

        public void Fasternaut_UniversalOrbit(WaxRecRecord rec)
        {
            // No longer sold: leave the slot empty so the page does not show it.
            Hide(rec);

        }



    }

    public class Wizard_Wax_Data
    {
        public string BasePrep_Img { get { return "https://cdn.shopify.com/s/files/1/0818/4325/7632/files/BasePrepLabel500.png?v=1785518863"; } }
        public string BasePrep_URL { get { return "https://www.skifastwax.com/products/base-prep-shop-bar"; } }
        public string BasePrep_Name { get { return "Base Prep (Shop Bar)"; } }
        public string BasePrep_Description { get { return "A wax specifically designed to prep skis before waxing. Helps to improve wax durability and ski speed. "; } }

        public string HS0_Img { get { return "https://cdn.shopify.com/s/files/1/0818/4325/7632/files/HS0FrontLabel500_cab45966-f5a1-4660-8ba5-2920ce5188a5.png?v=1786542311"; } }
        public string HS0_URL { get { return "https://www.skifastwax.com/products/hs-0-shop-bar"; } }
        public string HS0_Name { get { return "HS 0 (Shop Bar)"; } }
        public string HS0_Description { get { return "Extremely cold snow needs a cold weather ski wax that can stand up to the speed-reducing, abrasive friction created as you ski over it."; } }

        public string HS10_Img { get { return "https://cdn.shopify.com/s/files/1/0818/4325/7632/files/HS10ShopBarLabel500_97524b38-a490-4e78-8b38-1363fcc3f034.png?v=1785518146"; } }
        public string HS10_URL { get { return "https://www.skifastwax.com/products/hs-10-shop-bar"; } }
        public string HS10_Name { get { return "HS 10 (Shop Bar)"; } }
        public string HS10_Description { get { return "HS- 10 Teal - Excellent wax for cold abrasive snow, overcast conditions and new cold windblown snow."; } }

        public string HS20_Img { get { return "https://cdn.shopify.com/s/files/1/0818/4325/7632/files/HS20ShopBarLabel500.png?v=1785518542"; } }
        public string HS20_URL { get { return "https://www.skifastwax.com/products/hs-20-shop-bar"; } }
        public string HS20_Name { get { return "HS 20 (Shop Bar)"; } }
        public string HS20_Description { get { return "Fast Waxes most popular wax due to its all-around versatility, speed, and durability it is a ski wax used all over the world. Ideal on skis, on snowboards and on Nordic skis."; } }

        public string HS30_Img { get { return "https://cdn.shopify.com/s/files/1/0818/4325/7632/files/FrontLabel500.png?v=1785519224"; } }
        public string HS30_URL { get { return "https://www.skifastwax.com/products/hs-30-shop-bar"; } }
        public string HS30_Name { get { return "HS 30 (Shop Bar)"; } }
        public string HS30_Description { get { return "In addition, HS 30 really shines just at the freezing point. HS 30 is at its best used when the temperature is between 20 and 40 degrees."; } }

        public string HS40_Img { get { return "https://cdn.shopify.com/s/files/1/0818/4325/7632/files/HS40FrontLabel500.png?v=1785519643"; } }
        public string HS40_URL { get { return "https://www.skifastwax.com/products/hs-40-shop-bar"; } }
        public string HS40_Name { get { return "HS 40 (Shop Bar)"; } }
        public string HS40_Description { get { return " Excellent in fresh fallen new snow just below or about freezing."; } }

        public string HSXImg { get { return "https://www.skifastwax.com/cdn/shop/products/Fast-Wax-HSPX-Crop.png"; } }
        public string HSXURL { get { return "https://www.skifastwax.com/products/hsx-all-temp-paste-wax"; } }
        public string HSX_Name { get { return "High Speed eXtream / HSX"; } }
        public string HSX_Description { get { return "Our all-new, environmentally friendly (Green) speed additive makes this paste wax a game-changer. It's not just easy to use and the best value – it's faster than fast! "; } }



        public string HSX10Img { get { return "https://www.skifastwax.com/cdn/shop/products/HSX-10-Crop.png"; } }
        public string HSX10URL { get { return "https://www.skifastwax.com/products/hsx-10-paste-wax-green"; } }
        public string HSX10_Name { get { return "High Speed eXtream / HSX 10"; } }
        public string HSX10_Description { get { return "Whenever you need a boost in non-fluoro race wax performance, simply spend 2 minutes applying HSX 10 paste over your existing wax. Whether you're racing or hitting the park, just wipe it on and go! "; } }


        public string HSX20Img { get { return "https://www.skifastwax.com/cdn/shop/products/HSX20-Cropped.png"; } }
        public string HSX20URL { get { return "https://www.skifastwax.com/products/hsx-20-paste-wax-blue"; } }
        public string HSX20_Name { get { return "High Speed eXtream / HSX 20"; } }
        public string HSX20_Description { get { return "HSX 20 is your triple threat wax that can go with you on the trail or the mountain. HSX is simple to apply, wipe it on, let it dry, and you're done in minutes."; } }


        public string HSX30Img { get { return "https://www.skifastwax.com/cdn/shop/products/HSX-30-Crop.png"; } }
        public string HSX30URL { get { return "https://www.skifastwax.com/products/hsx-30-paste-wax-red"; } }
        public string HSX30_Name { get { return "High Speed eXtream / HSX 30"; } }
        public string HSX30_Description { get { return "HSX 30 is your triple threat wax that can go with you on the trail or the mountain. HSX is simple to apply, wipe it on, let it dry, and you're done in minutes. "; } }


        public string HSX40Img { get { return "PRODUCT NO LONGER IN PRODUCTION"; } }
        public string HSX40URL { get { return "PRODUCT NO LONGER IN PRODUCTION"; } }
        public string HSX40_Name { get { return "PRODUCT NO LONGER IN PRODUCTION"; } }
        public string HSX40_Description { get { return "PRODUCT NO LONGER IN PRODUCTION"; } }



        public string Thunderbolt0_Img { get { return "https://cdn.shopify.com/s/files/1/0818/4325/7632/files/TB0Label500.png?v=1786542476"; } }
        public string Thunderbolt0_URL { get { return "https://www.skifastwax.com/products/thunderbolt-0"; } }
        public string Thunderbolt0_Name { get { return "Thunderbolt 0"; } }
        public string Thunderbolt0_Description { get { return "Moves you forward with a speed additive that has Fluorocarbon like performance. All without the drama of Fluorocarbons."; } }



        public string Thunderbolt10_Img { get { return "https://cdn.shopify.com/s/files/1/0818/4325/7632/files/TB10FrontLabel500.png?v=1786542609"; } }
        public string Thunderbolt10_URL { get { return "https://www.skifastwax.com/products/thunderbolt-10"; } }
        public string Thunderbolt10_Name { get { return "Thunderbolt 10"; } }
        public string Thunderbolt10_Description { get { return "A race wax that is excellent wax for cold abrasive snow."; } }

        public string Thunderbolt20_Img { get { return "https://cdn.shopify.com/s/files/1/0818/4325/7632/files/TB20FrontLabel500.png?v=1786542690"; } }
        public string Thunderbolt20_URL { get { return "https://www.skifastwax.com/products/thunderbolt-20"; } }
        public string Thunderbolt20_Name { get { return "Thunderbolt 20"; } }
        public string Thunderbolt20_Description { get { return "A race wax that excels in humid new snow"; } }


        public string Thunderbolt30_Img { get { return "https://cdn.shopify.com/s/files/1/0818/4325/7632/files/TB30FrontLabel500.png?v=1786542737"; } }
        public string Thunderbolt30_URL { get { return "https://www.skifastwax.com/products/thunderbolt-30"; } }
        public string Thunderbolt30_Name { get { return "Thunderbolt 30"; } }
        public string Thunderbolt30_Description { get { return "A race wax that is great wax on new wet snow or refrozen transformed snow."; } }

        public string Thunderbolt40_Img { get { return "https://cdn.shopify.com/s/files/1/0818/4325/7632/files/TB40FrontLabel500.png?v=1786546467"; } }
        public string Thunderbolt40_URL { get { return "https://www.skifastwax.com/products/thunderbolt-40"; } }
        public string Thunderbolt40_Name { get { return "Thunderbolt 40"; } }
        public string Thunderbolt40_Description { get { return "A race wax that was built for humid days and new wet snow."; } }

        public string ThunderboltPlus10_Img { get { return "https://cdn.shopify.com/s/files/1/0818/4325/7632/files/TBP10FrontLabel500.png?v=1786542904"; } }
        public string ThunderboltPlus10_URL { get { return "https://www.skifastwax.com/products/thunderbolt-plus-10"; } }
        public string ThunderboltPlus10_Name { get { return "Thunderbolt Plus 10"; } }
        public string ThunderboltPlus10_Description { get { return "Fast Wax skiers an advantage in speed and durability over other products. All Thunderbolt Plus products have two non-fluorocarbon based speed additives and excel when when skiing in cold conditions with high humidity."; } }

        public string ThunderboltPlus20_Img { get { return "https://cdn.shopify.com/s/files/1/0818/4325/7632/files/TBP20FrontLabel500.png?v=1786542998"; } }
        public string ThunderboltPlus20_URL { get { return "https://www.skifastwax.com/products/thunderbolt-plus-20"; } }
        public string ThunderboltPlus20_Name { get { return "Thunderbolt Plus 20"; } }
        public string ThunderboltPlus20_Description { get { return "The only race wax to feature two speed additives."; } }

        public string ThunderboltPlus30_Img { get { return "https://cdn.shopify.com/s/files/1/0818/4325/7632/files/TBP30FrontLabel500.png?v=1786543043"; } }
        public string ThunderboltPlus30_URL { get { return "https://www.skifastwax.com/products/thunderbolt-plus-30"; } }
        public string ThunderboltPlus30_Name { get { return "Thunderbolt Plus 30"; } }
        public string ThunderboltPlus30_Description { get { return "Thunderbolt Plus 30 products have two non-fluorocarbon-based speed additives that excel when skiing in warmer conditions with high humidity."; } }

        public string ThunderboltPlus40_Img { get { return "https://cdn.shopify.com/s/files/1/0818/4325/7632/files/TBP40FrontLabel500.png?v=1786543084"; } }
        public string ThunderboltPlus40_URL { get { return "https://www.skifastwax.com/products/thunderbolt-plus-40"; } }
        public string ThunderboltPlus40_Name { get { return "Thunderbolt Plus 40"; } }
        public string ThunderboltPlus40_Description { get { return "The best time to use Thunderbolt Plus 40 is when the temperature is at or above 40 degrees and the humidity is over 50%. Wet friction starts to rob you of your speed. Fight back and stay fast by using a ski wax that is engineered from the ground up for durability and speed."; } }




        public string RaceProArtic_Img { get { return "PRODUCT NO LONGER IN PRODUCTION"; } }
        public string RaceProArtic_URL { get { return "PRODUCT NO LONGER IN PRODUCTION"; } }
        public string RaceProArtic_Name { get { return "PRODUCT NO LONGER IN PRODUCTION"; } }
        public string RaceProArtic_Description { get { return "PRODUCT NO LONGER IN PRODUCTION"; } }


        public string RaceProCold_Img { get { return "PRODUCT NO LONGER IN PRODUCTION"; } }
        public string RaceProCold_URL { get { return "PRODUCT NO LONGER IN PRODUCTION"; } }
        public string RaceProCold_Name { get { return "PRODUCT NO LONGER IN PRODUCTION"; } }
        public string RaceProCold_Description { get { return "PRODUCT NO LONGER IN PRODUCTION"; } }

        public string RaceProWarm_Img { get { return "PRODUCT NO LONGER IN PRODUCTION"; } }
        public string RaceProWarm_URL { get { return "PRODUCT NO LONGER IN PRODUCTION"; } }
        public string RaceProWarm_Name { get { return "PRODUCT NO LONGER IN PRODUCTION"; } }
        public string RaceProWarm_Description { get { return "PRODUCT NO LONGER IN PRODUCTION"; } }


        public string AlpineWarm_Img { get { return ""; } }
        public string AlpineWarm_URL { get { return ""; } }
        public string AlpineWarm_Name { get { return "Alpine Warm"; } }
        public string AlpineWarm_Description { get { return "Alpine Warm"; } }

        public string AlpineCold_Img { get { return ""; } }
        public string AlpineCold_URL { get { return ""; } }
        public string AlpineCold_Name { get { return "Alpine Cold"; } }
        public string AlpineCold_Description { get { return "Alpine Cold"; } }


        public string AlpineUni_Img { get { return "https://cdn.shopify.com/s/files/1/0818/4325/7632/files/UniversalFrontLabel500.png?v=1785519968"; } }
        public string AlpineUni_URL { get { return "https://www.skifastwax.com/products/universal-shop-bar"; } }
        public string AlpineUni_Name { get { return "Universal (Shop Bar)"; } }
        public string AlpineUni_Description { get { return "All-temperature, fluoro-free paraffin wax for casual skiers and snowboarders. Easy to apply, lasts all season. 500g shop bar."; } }




    }

}
