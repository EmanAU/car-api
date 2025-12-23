namespace car_rental_api.Model
{
    public class Car
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public int Luggage { get; set; }

        public int Doors { get; set; }

        public int Passengers { get; set; }

        public double PricePerDay { get; set; }

        public string ImageUrl { get; set; }


    }
}
