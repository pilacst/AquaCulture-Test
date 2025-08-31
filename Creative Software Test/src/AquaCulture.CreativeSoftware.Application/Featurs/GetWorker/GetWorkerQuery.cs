using MediatR;

namespace AquaCulture.CreativeSoftware.App.Featurs.GetWorker
{
    public class GetWorkerQuery : IRequest<GetWorkerResponse>
    {
        public int Id { get; set; }
    }
}
