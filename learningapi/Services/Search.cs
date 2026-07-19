using learningapi.Models_DTO_;
using learningapi.Data;

namespace learningapi.Services
{
    public class Search
    {
        private readonly AppDbContext context;

        public Search(AppDbContext context)
        {
            this.context = context;
        }
        public List<Update_List> Search_Price(int Price)
        {
            return context.Phones
                 .Where(x => x.Sales_price>Price)
                 .Select(x=>new Update_List
                 {
                     ID = x.ID,
                     Model_name = x.Model_name,
                     Sales_price = x.Sales_price,
                 }).ToList();
        }
    }
}
