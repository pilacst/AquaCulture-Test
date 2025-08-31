using AquaCulture.CreativeSoftware.App.dto;
using AquaCulture.CreativeSoftware.App.Interfaces;
using MapsterMapper;
using MediatR;

namespace AquaCulture.CreativeSoftware.App.Featurs.GetFishFarm
{
    public class GetFishFarmHandler(
        IFishFarmRepository _fishFarmRepository,
        IMapper _mapper
        ) : IRequestHandler<GetFishFarmQuery, GetFishFarmResponse>
    {

        public async Task<GetFishFarmResponse> Handle(GetFishFarmQuery request, CancellationToken cancellationToken)
        {
            var fishFarmResult = await _fishFarmRepository.GetByIdAsync(request.Id);
            var fishFarmDtoResult = _mapper.Map<FishFarmDto>(fishFarmResult);
            return new GetFishFarmResponse
            {
                FishFarmDetails = fishFarmDtoResult
            };
        }
    }
}
