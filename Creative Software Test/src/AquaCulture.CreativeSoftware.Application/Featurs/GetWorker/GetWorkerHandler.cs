using AquaCulture.CreativeSoftware.App.dto;
using AquaCulture.CreativeSoftware.App.Interfaces;
using MapsterMapper;
using MediatR;

namespace AquaCulture.CreativeSoftware.App.Featurs.GetWorker
{
    public class GetWorkerHandler(
        IWorkerRepository _workerRepository,
        IMapper _mapper
        ) : IRequestHandler<GetWorkerQuery, GetWorkerResponse>
    {

        public async Task<GetWorkerResponse> Handle(GetWorkerQuery request, CancellationToken cancellationToken)
        {
            var workerResult = await _workerRepository.GetByIdAsync(request.Id);
            var workerDtoResult = _mapper.Map<WorkerDto>(workerResult);
            return new GetWorkerResponse
            {
                WorkerDetails = workerDtoResult,
            };
        }
    }
}
