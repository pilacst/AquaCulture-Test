using AquaCulture.CreativeSoftware.Domain.Contracts;

namespace AquaCulture.CreativeSoftware.Domain.Entities
{
    public class FishFarm : IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double GpsLatitude { get; set; } // Precision with 4 decimals
        public double GpsLongitude { get; set; } // Precision with 4 decimals
        public int NumberOfCages { get; set; }
        public bool HasBarge { get; set; }
        public string PictureUrl { get; set; } // URL to the picture
        public ICollection<Worker> Workers { get; set; } = new List<Worker>();
        public string CreatedBy { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public DateTime UpdatedDateTime { get; set; }
        public string UpdatedBy { get; set; }
    }
}
