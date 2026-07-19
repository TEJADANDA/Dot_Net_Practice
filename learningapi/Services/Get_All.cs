using learningapi.Data;
using learningapi.Models_DTO_;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace learningapi.Services
{
    public class Get_All
    {
        private readonly AppDbContext Context;

        public Get_All(AppDbContext Context)
        {
            this.Context = Context;
        }

        public async Task<List<Getall>> All_Things()
        {
            return await Context.Phones
                .Select(x => new Getall
                {
                    Model_name = x.Model_name,
                    Sales_price = x.Sales_price,
                    Purchase_price = x.Purchase_price,
                    Colour = x.Colour
                }).ToListAsync();
        }
    }
}
