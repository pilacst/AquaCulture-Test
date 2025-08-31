using MediatR;

namespace AquaCulture.CreativeSoftware.App.Featurs.GetFishFarm
{
    public class GetFishFarmQuery: IRequest<GetFishFarmResponse>
    {
        public int Id { get; set; }
    }
}
