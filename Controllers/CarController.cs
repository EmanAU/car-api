using car_rental_api.Model;
using Microsoft.AspNetCore.Mvc;

namespace car_rental_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarController : ControllerBase
    {
        private static readonly List<Car> Cars = new()
        {
            new Car
            {
                Id = 1,
                Name = "Mitsubishi Pajero",
                PricePerDay = 389.99,
                Luggage = 8,
                Doors = 4,
                Passengers = 5,
                ImageUrl = "assets/car1.jpg"
            },
            new Car
            {
                Id = 2,
                Name = "Nissan Moco",
                PricePerDay = 320.56,
                Luggage = 6,
                Doors = 4,
                Passengers = 4,
                ImageUrl = "assets/car2.jpg"
            },
            new Car
            {
                Id = 3,
                Name = "Honda Fit",
                PricePerDay = 350.60,
                Luggage = 6,
                Doors = 4,
                Passengers = 5,
                ImageUrl = "assets/car3.jpeg"
            },
            new Car
            {
                Id = 4,
                Name = "Toyota Corolla",
                PricePerDay = 400.00,
                Luggage = 7,
                Doors = 4,
                Passengers = 5,
                ImageUrl = "assets/car4.jpg"
            },
            new Car
            {
                Id = 5,
                Name = "Hyundai Elantra",
                PricePerDay = 370.10,
                Luggage = 6,
                Doors = 4,
                Passengers = 5,
                ImageUrl = "assets/car5.jpg"
            },
            new Car
            {
                Id = 6,
                Name = "Suzuki Swift",
                PricePerDay = 280.87,
                Luggage = 4,
                Doors = 4,
                Passengers = 4,
                ImageUrl = "assets/car6.jpg"
            },
            new Car
            {
                Id = 7,
                Name = "Kia Sportage",
                PricePerDay = 419.99,
                Luggage = 8,
                Doors = 4,
                Passengers = 5,
                ImageUrl = "assets/car7.jpg"
            },
            new Car
            {
                Id = 8,
                Name = "Mazda CX-5",
                PricePerDay = 450.98,
                Luggage = 9,
                Doors = 4,
                Passengers = 5,
                ImageUrl = "assets/car8.jpg"
            },
            new Car
            {
                Id = 9,
                Name = "Ford Mustang",
                PricePerDay = 600.65,
                Luggage = 5,
                Doors = 2,
                Passengers = 4,
                ImageUrl = "assets/car9.jpg"
            }
        };// Car List


        [HttpGet]

        public IActionResult GetCars()
        {
            return Ok(Cars);
        }

    }
}
