using learningapi.Models_DTO_;

namespace learningapi.Services
{
    public class CarInventory
    {
        public List<Inventory> Get_Inventory()
        {
            return new List<Inventory>
            {
                new Inventory
                    {

                    Model_name="honda",
                    Colour="red",
                    Year=1999,



                    }
            };
        }
        public List<ads> Get_AD()
        {
            int purchase_price = 10000;
            return new List<ads>
            {
                new ads
                {
                    Model_name="toyata",
                    Color="red",
                    Sales_price=purchase_price+2000,
                }
            };
         }
    }
}
