using learningapi.Models_DTO_;

namespace learningapi.Services
{
    public class Car_Colour
    {
        public Car_response1 Getbycar(int? year,string colour)
        {
            return new Car_response1
            {
               Year = year??2024,
               Colour = colour,
               Name = "honda",
            };


        }
    }
}
