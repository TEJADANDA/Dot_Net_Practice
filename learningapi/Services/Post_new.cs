using learningapi.Data;
using learningapi.Models;
using learningapi.Models_DTO_;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq.Expressions;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

namespace learningapi.Services
{
    public class Post_new
    {
        private readonly AppDbContext Context;
        private readonly ILogger<Post_new> logger;

        public Post_new(AppDbContext Context, ILogger<Post_new> logger)
        {

            this.Context = Context;
            this.logger = logger;
        }
        public List<Update_List> Add_New(New_Request New_Data)
        {


            var New_Phone = new Master
            {
                Model_name = New_Data.Model_name,
                Sales_price = New_Data.Sales_price,
                Colour = New_Data.Colour,
                Purchase_price = New_Data.Purchase_price
            };

            Context.Phones.Add(New_Phone);
            Context.SaveChanges();
            return new List<Update_List>
            {
                new Update_List
                {
                    ID = New_Phone.ID,
                    Model_name = New_Phone.Model_name,
                    Sales_price = New_Phone.Sales_price,
                    Colour = New_Phone.Colour,
                }
            };
        }
        public async Task<List<Update_List>> Phonebypc(String name, int price)
        {
            return await Context.Phones
                .Where(x => x.Model_name == name && x.Sales_price < price)
                .Select(x => new Update_List
                {
                    ID = x.ID,
                    Model_name = x.Model_name,
                    Sales_price = x.Sales_price,
                    Colour = x.Colour,
                    Purchase_price = x.Purchase_price
                }).ToListAsync();

        }
        public async Task<List<manager>> Loss_ones()
        {
            return await Context.Phones
                .Where(x => x.Sales_price < x.Purchase_price)
                .Select(x => new manager
                {

                    Model_name = x.Model_name,
                    Sales_price = x.Sales_price,
                    Purchase_price = x.Purchase_price
                }).ToListAsync();

        }
        public async Task<List<Offer>> Get_Samsung(String name)
        {

            return await Context.Phones
                .Where(x => x.Model_name == name)
                .Select(x => new Offer
                {
                    Current_price = x.Sales_price,
                    Sale_price = (x.Sales_price) - ((x.Sales_price) * (0.2)),



                }).ToListAsync();
        }
        public async Task<int> Add_New_Price(int Price)
        {
            var Phones = await Context.Phones
                .Where(x => x.Sales_price > Price)
                .ToListAsync();

            foreach (var x in Phones)
            {
                x.Sales_price = (int)(x.Sales_price + (x.Sales_price) * (0.2));
            }
            return await Context.SaveChangesAsync();

        }
        public async Task<List<Total>> Updated_Price(int price, string name, string colour)
        {
            var Updated_phones = await Context.Phones
                .Where(x => x.Model_name == name)
                .ToListAsync();
            int Total_val = 0;
            foreach (var item in Updated_phones)
            {
                item.Sales_price = item.Sales_price + (item.Sales_price + 50);

            }
            await Context.SaveChangesAsync();
            int Grand_Total = Updated_phones.Sum(x => x.Sales_price);



            return new List<Total>
            {
                new Total
                {
                    Model_name = name,
                    Total_value=Grand_Total


                }

            }.ToList();

        }
        public async Task<List<Phone_Ad>> New_Phones(New_Request Request)
        {
            if (Request.Model_name == "iphone")
            {
                Request.Sales_price = Request.Sales_price + 100;

            }
            else if (Request.Model_name == "samsung")
            {
                Request.Sales_price = Request.Sales_price + 50;
            }
            else
            {
                Request.Sales_price = Request.Sales_price;
            }
            var Master = new Master
            {
                Model_name = Request.Model_name,
                Sales_price = Request.Sales_price,
                Colour = Request.Colour,
                Purchase_price = Request.Purchase_price,

            };
            Context.Phones.Add(Master);
            await Context.SaveChangesAsync();

            return new List<Phone_Ad>
            {
                new Phone_Ad
                {
                    Model_name=Request.Model_name,
                    Sales_price=Request.Sales_price
                }
            }.ToList();







        }
        public async Task<List<Phone_Ad>> Tradein(Trade trade)
        {
            if (trade.Model_name == trade.Old_Phone)
            {
                trade.Sales_price = (trade.Sales_price - 100) - (trade.Condition * 10);
            }
            else
            {
                trade.Sales_price = trade.Sales_price - (trade.Condition * 10);
            }

            var Master = new Master
            {
                Model_name = trade.Model_name,
                Sales_price = trade.Sales_price,
                Colour = trade.Colour,
                Purchase_price = trade.Purchase_price,

            };
            Context.Phones.Add(Master);
            await Context.SaveChangesAsync();

            return new List<Phone_Ad>
            {
                new Phone_Ad
                {
                    Model_name = Master.Model_name,
                    Sales_price = Master.Sales_price

                }
            }.ToList();
        }
        public async Task<List<Phone_Ad>> Change_Price(int Id, int Price)
        {
            var New = await Context.Phones.FirstOrDefaultAsync(x => x.ID == Id);
            if (New == null)
            {
                throw new Exception("{Id} not found");
            }
            else if (Price > 0)
            {
                New.Sales_price = New.Sales_price + Price;
            }
            else
            {
                New.Sales_price = New.Sales_price + Price - 10;
            }

            await Context.SaveChangesAsync();

            return new List<Phone_Ad>
            {
                new Phone_Ad
                {
                    Model_name = New.Model_name,
                    Sales_price = New.Sales_price,
                }
            }.ToList();


        }
        public async Task<List<delete>> Delete_Id(Delete_Id del)

        {


            logger.LogInformation("process for deleting {del.Id} started");

            try
            {

                var rem = await Context.Phones.FirstOrDefaultAsync(x => x.ID == del.Id);


                if (rem == null)
                {
                    throw new Exception("{del.Id} is not there in database");
                }
                Context.Phones.Remove(rem);
                await Context.SaveChangesAsync();


                return new List<delete>
                {
                    new delete
                    {
                         Id=del.Id,
                        Message="{del.Id} is deleted",

                    }
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "something else is happened");
                throw;
            }
        }

        public async Task<List<Result>> Add(New_Request Request)
        {
            logger.LogInformation("adding phones started");
            try
            {
                if (Request.Sales_price < Request.Purchase_price)
                {
                    return new List<Result>
                    {
                        new Result
                        {
                            Message = "invalid"
                        }
                    };
                }
                var Stoarge = await Context.Phones
                    .Where(x => x.Model_name == Request.Model_name && x.Sales_price == Request.Sales_price)
                    .ToListAsync();

                if (Stoarge.Count > 0)
                {
                    throw new Exception("{Request.Model_name} is alreday there,cant add twice");
                }

                var Manage = new Master
                {
                    Colour = Request.Colour,
                    Sales_price = Request.Sales_price,
                    Purchase_price = Request.Purchase_price,
                    Model_name = Request.Model_name.ToUpper(),

                };



                Context.Phones.Add(Manage);

                await Context.SaveChangesAsync();

                logger.LogInformation("succesfully added {Request.Model_name}");

                return new List<Result>
                {
                    new Result
                    {
                        Message = $"successfully {Request.Model_name} is upadted",
                    }
                };





            }
            catch (Exception ex)
            {
                logger.LogError(ex, "something happneede");
                throw;
            }









        }

        public async Task<List<SyncResult>> SyncInventory(List<New_Request> Request)
        {

            logger.LogInformation("Adding to inventory started");
            try
            {
                var Total = Request.Sum(x => x.Sales_price);

                if (Total > 10000)
                {
                    throw new Exception("Total Inventory greater than 10000");

                }

                // int Added = 0;
                //int Failed = 0;
                var Storage1 = new List<Master>();
                var SeenItems = new HashSet<string>();
                foreach (var item in Request)
                {
                    
                    var MyKey = $"{item.Model_name.ToUpper()}-{item.Sales_price}";
                  
                    if (SeenItems.Contains(MyKey))
                    {
                        //Failed = Failed + 1;
                        continue;
                    }
                    else
                    {
                        SeenItems.Add(MyKey);
                        //Added = Added + 1;
                        Storage1.Add(new Master
                        {
                            Model_name = item.Model_name,
                            Sales_price = item.Sales_price,
                            Purchase_price = item.Purchase_price,
                            Colour = item.Colour,
                        });
                    }
                }
                var storage2 = Storage1.Where(x => (x.Sales_price - x.Purchase_price) > 100)
                    .Select(x => new Master
                    {
                        Model_name = x.Model_name,
                        Sales_price = x.Sales_price,
                        Purchase_price = x.Purchase_price,
                        Colour = x.Colour,
                    }).ToList();

                //int Failed1 = Storage1.Count - storage2.Count;

                //Failed = Failed1;
                var storage4 = new List<Master>();
                foreach (var item in storage2)
                {
                    bool AlredyExist = await Context.Phones.AnyAsync(x => x.Model_name == item.Model_name && x.Sales_price == item.Sales_price);
                    if (!AlredyExist)
                    {
                        storage4.Add(item);
                    }
                }
                Context.Phones.AddRange(storage4);
                await Context.SaveChangesAsync();

                int Added1 =storage4.Count;
                int Failed1 = Request.Count - Added1;

                int Total_count1 = Context.Phones
                    .Sum(x => x.Sales_price);
                logger.LogInformation("adding to invenntory completeed");
                return new List<SyncResult>
                {
                    new SyncResult
                    {

                        Added=Added1,
                        Failed=Failed1,
                        Total_Count=Total_count1,
                    }
                }.ToList();

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "something happnede");
                throw;
            }











            }



    }
    }


