using learningapi.Models;
using learningapi.Models_DTO_;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace learningapi.Services
{
    public class Put
    {

            const int Cost = 1000;
            private static List<Master> response = new List<Master>
            {
                new Master{ID=2,Model_name="iphone",Purchase_price=Cost,Sales_price=Cost+2000},
                new Master{ID=1,Model_name="samsung",Purchase_price=Cost,Sales_price=Cost+1000}

            };
            public List<Update_List> Update(int id, New Replace_Data)
            {
            int Purchase_price = Replace_Data.Purchase_price;
            int Sales_price = Purchase_price + 800;
            foreach (var item in response)
            {
                if (item.ID == id)
                {
                    item.Model_name = Replace_Data.Model_name;
                    item.Purchase_price = Purchase_price;
                    item.ID = id;
                   
                }
            }


         
            List<Update_List> response1=new List<Update_List>();
            foreach (var item in response)
            {  
                Update_List response2=new Update_List();
                response2.Model_name=item.Model_name;
                response2.Sales_price=item.Sales_price;
                response2.ID =item.ID;
                response1.Add(response2);
            }
            return response1;   
            


            
        }
    }
}
