using AquaCulture.CreativeSoftware.App.dto;
using AquaCulture.CreativeSoftware.App.Interfaces;
using MapsterMapper;
using MediatR;

namespace AquaCulture.CreativeSoftware.App.Featurs.GetWorkerList
{
    public class GetWorkerListHandler(
        IWorkerRepository _workerRepository,
        IMapper _mapper
        ) : IRequestHandler<GetWorkerListQuery, GetWorkerListResponse>
    {

        public async Task<GetWorkerListResponse> Handle(GetWorkerListQuery request, CancellationToken cancellationToken)
        {
            var workerResult = await _workerRepository.GetListAsync();
            var workerDtoResult = _mapper.Map<List<WorkerDto>>(workerResult);
            return new GetWorkerListResponse
            {
                WorkerList = workerDtoResult,
            };
        }
    }
}