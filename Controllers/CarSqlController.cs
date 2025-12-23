using car_rental_api.DAL;
using car_rental_api.Model;
using Microsoft.AspNetCore.Mvc;

namespace car_rental_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarSqlController : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<Car>> GetCars()
        {
            var cars = new List<Car>();

            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT * FROM car";

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                cars.Add(new Car
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Description = reader.GetString(2),
                    Luggage = reader.GetInt32(3),
                    Doors = reader.GetInt32(4),
                    Passengers = reader.GetInt32(5),
                    PricePerDay = reader.GetInt32(6),
                    ImageUrl = reader.GetString(7)
                });
            }

            if (cars.Count == 0)
                return NotFound("No cars found");

            return Ok(cars);
        }
    }
}
