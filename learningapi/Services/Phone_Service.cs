using learningapi.Models;
using learningapi.Models_DTO_;

namespace learningapi.Services
{
    public class Phone_Service

    {
        private const int Cost = 1000;
        private List<Master> all = new List<Master>

   

        {
            new Master{ID=2,Model_name="iphone",Purchase_price=Cost,Sales_price=Cost+2000},
            new Master{ID=1,Model_name="samsung",Purchase_price=Cost,Sales_price=Cost+1000}

        };

        public List<Phone_Ad> Get_PhoneAd()
        {
            List<Phone_Ad> respone = new List<Phone_Ad>();

            foreach (var item in all)
            {
                Phone_Ad i = new Phone_Ad();
                i.Model_name = item.Model_name;
                i.Sales_price = item.Sales_price;
                respone.Add(i);
            }

            return respone;
        }

        // Method for deleting by id
        public List<Phone_Ad> DeleteById(int id)
        {
            // Remove matching items by iterating backwards to avoid modifying the list while iterating
            for (int i = all.Count - 1; i >= 0; i--)
            {
                if (all[i].ID == id)
                {
                    all.RemoveAt(i);
                }
            }

            // Prepare the response list
            List<Phone_Ad> response = new List<Phone_Ad>();
            foreach (var item in all)
            {
                Phone_Ad ad = new Phone_Ad
                {
                    Model_name = item.Model_name,
                    Sales_price = item.Sales_price
                };
                response.Add(ad);
            }
            return response;


        }
      
    }
}
