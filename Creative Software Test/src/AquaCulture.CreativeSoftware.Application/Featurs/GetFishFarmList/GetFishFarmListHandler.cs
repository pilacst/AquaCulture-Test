using AquaCulture.CreativeSoftware.App.dto;
using AquaCulture.CreativeSoftware.App.Interfaces;
using MapsterMapper;
using MediatR;

namespace AquaCulture.CreativeSoftware.App.Featurs.GetFishFarmList
{
    public class GetFishFarmListHandler(
        IFishFarmRepository _fishFarmRepository,
        IMapper _mapper
        ) : IRequestHandler<GetFishFarmListQuery, GetFishFarmListResponse>
    {

        public async Task<GetFishFarmListResponse> Handle(GetFishFarmListQuery request, CancellationToken cancellationToken)
        {
            var fishFarmResult = await _fishFarmRepository.GetListAsync();
            var fishFarmDtoResult = _mapper.Map<List<FishFarmDto>>(fishFarmResult);
            return new GetFishFarmListResponse
            {
                FishFarmDetails = fishFarmDtoResult
            };
        }
    }
}
