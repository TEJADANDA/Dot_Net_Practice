using learningapi.Models_DTO_;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;

namespace learningapi.Services
{
    public class Car_service
    {
        public CarResponse Getbyid(int id)
        {
            return new CarResponse
            {
                Id = id,
                Brand = "honda",
                Colour = "red",
            };
        }
        public delete delbyid(int id)
        {
            return new delete
            {
                Id = id,
                Message = $" {id} deleted succesfulluy"

            };
            
        }
        public List<All> GetAllCars(int id,string colour,string name)
        {
            return new List<All>
            {
                new All
                {

                Id = id,
                Colour = colour,
                Name = name,

                }



            };
        }
    }
}   
