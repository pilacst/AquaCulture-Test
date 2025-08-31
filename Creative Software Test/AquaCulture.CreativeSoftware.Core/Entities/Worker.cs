using AquaCulture.CreativeSoftware.Domain.Contracts;
using AquaCulture.CreativeSoftware.Domain.Enums;

namespace AquaCulture.CreativeSoftware.Domain.Entities
{
    public class Worker : IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string PictureUrl { get; set; } // Optional, so it can be null or empty
        public int Age { get; set; }
        public string Email { get; set; }
        public WorkerPosition Position { get; set; }
        public DateTime? CertifiedUntil { get; set; } // Nullable, as not all positions may require certification
        public int FishFarmId { get; set; }
        public FishFarm FishFarm { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public DateTime UpdatedDateTime { get; set; }
        public string UpdatedBy { get; set; }
    }
}
