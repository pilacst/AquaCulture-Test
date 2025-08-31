using AquaCulture.CreativeSoftware.App.Interfaces;
using AquaCulture.CreativeSoftware.Domain.Entities;
using MapsterMapper;
using MediatR;

namespace AquaCulture.CreativeSoftware.App.Featurs.CreateWorker
{
    public class CreateWorkerHandler(
        IWorkerRepository _workerRepository,
        IMapper _mapper
        ) : IRequestHandler<CreateWorkerCommand, CreateWorkerResponse>
    {

        public async Task<CreateWorkerResponse> Handle(CreateWorkerCommand request, CancellationToken cancellationToken)
        {
            var fishFarm = _mapper.Map<Worker>(request);
            var result = await _workerRepository.AddAsync(fishFarm);

            return new CreateWorkerResponse
            {
                Status = result
            };
        }
    }
}
