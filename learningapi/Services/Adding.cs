using learningapi.Models;
using learningapi.Models_DTO_;
using Microsoft.Extensions.Hosting;
using System.Reflection.Metadata.Ecma335;

namespace learningapi.Services
{
    public class Adding

    {
        private const int Cost = 10000;
        private List<Master> all = new List<Master>
        {
             new Master{ID=1,Model_name="samsung",Purchase_price=Cost,Sales_price=Cost+1000},
             new Master{ID=2,Model_name="iphone",Purchase_price=Cost,Sales_price=Cost+2000}
        };
        private int Next_ID = 3  ;
        public List<Update_List> Add_new(Request Update_Data)
        {
            Master New_Phone = new Master();
            New_Phone.ID = Next_ID;
            New_Phone.Model_name = Update_Data.Model_name;
            New_Phone.Sales_price = Cost + 900;
            all.Add(New_Phone);
            Next_ID++;
        
            List<Update_List> resposne1 = new List<Update_List>();
            foreach(var item in all)

            {
                Update_List add=new Update_List();

                add.Model_name=item.Model_name;
                add.ID= item.ID;
                add.Sales_price= item.Sales_price; 
          
                resposne1.Add(add);

            }
            return resposne1;
        }
        
      

        


    }
}
