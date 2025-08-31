using MediatR;

namespace AquaCulture.CreativeSoftware.App.Featurs.CreateFishFarm
{
    public class CreateFishFarmCommand: IRequest<CreateFishFarmResponse>
    {
        public string Name { get; set; }
        public double GpsLatitude { get; set; } 
        public double GpsLongitude { get; set; }
        public int NumberOfCages { get; set; }
        public bool HasBarge { get; set; }
        public string PictureUrl { get; set; }
    }
}
