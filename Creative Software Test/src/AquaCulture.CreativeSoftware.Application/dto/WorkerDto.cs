using AquaCulture.CreativeSoftware.Domain.Enums;

namespace AquaCulture.CreativeSoftware.App.dto
{
    public class WorkerDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string PictureUrl { get; set; } // Optional, so it can be null or empty
        public int Age { get; set; }
        public string Email { get; set; }
        public WorkerPosition Position { get; set; }
        public DateTime? CertifiedUntil { get; set; } // Nullable, as not all positions may require certification
        public int FishFarmId { get; set; }
    }
}
