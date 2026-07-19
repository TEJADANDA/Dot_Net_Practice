using System.Linq;
using learningapi.Data;
using learningapi.Models_DTO_;

namespace learningapi.Services
{
    public class Order
    {
        private readonly AppDbContext Context;
        public Order(AppDbContext Context)
        {
            this.Context = Context;
        }
        public List<Update_List> OrderBy(string name)
        {
            return Context.Phones
                .Where(x => x.Model_name.StartsWith(name))
                .OrderBy(x => x.Sales_price)
                .Select(x => new Update_List
                {
                    ID = x.ID,
                    Model_name = x.Model_name,
                    Sales_price = x.Sales_price,

                }).ToList();

        }


    }
}
