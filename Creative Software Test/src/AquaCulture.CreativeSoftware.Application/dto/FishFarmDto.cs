namespace AquaCulture.CreativeSoftware.App.dto
{
    public class FishFarmDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double GpsLatitude { get; set; } // Precision with 4 decimals
        public double GpsLongitude { get; set; } // Precision with 4 decimals
        public int NumberOfCages { get; set; }
        public bool HasBarge { get; set; }
        public string PictureUrl { get; set; } // URL to the picture
        public List<WorkerDto> Workers { get; set; }
    }
}
