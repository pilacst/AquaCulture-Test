using AquaCulture.CreativeSoftware.App.Interfaces;
using AquaCulture.CreativeSoftware.Domain.Entities;
using MapsterMapper;
using MediatR;

namespace AquaCulture.CreativeSoftware.App.Featurs.CreateFishFarm
{
    public class CreateFishFarmHandler(
        IFishFarmRepository _fishFarmRepository,
        IMapper _mapper
        ) : IRequestHandler<CreateFishFarmCommand, CreateFishFarmResponse>
    {

        public async Task<CreateFishFarmResponse> Handle(CreateFishFarmCommand request, CancellationToken cancellationToken)
        {
            var fishFarm = _mapper.Map<FishFarm>(request);
            var result = await _fishFarmRepository.AddAsync(fishFarm);

            return new CreateFishFarmResponse
            {
                Status = result
            };
        }
    }
}
