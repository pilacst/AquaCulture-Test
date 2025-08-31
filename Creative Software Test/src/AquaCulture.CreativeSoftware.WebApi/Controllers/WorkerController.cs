using AquaCulture.CreativeSoftware.App.dto;
using AquaCulture.CreativeSoftware.App.Featurs.CreateWorker;
using AquaCulture.CreativeSoftware.App.Featurs.GetWorker;
using AquaCulture.CreativeSoftware.App.Featurs.GetWorkerList;
using AquaCulture.CreativeSoftware.App.Utils;
using AquaCulture.CreativeSoftware.WebApi.Response;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace AquaCulture.CreativeSoftware.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WorkerController(ISender sender) : ControllerBase
    {
        [HttpGet("getbyid/{id}")]
        public async Task<IActionResult> GetbyId(int id)
        {
            var request = new GetWorkerQuery
            {
                Id = id
            };

            var result = await sender.Send(request);
            var isSuccess = result?.WorkerDetails is not null;
            var response = new ApiResponse<WorkerDto>
            {
                Data = result?.WorkerDetails,
                Message = isSuccess ? AppConstants.RetrieveRecordSuccessful : AppConstants.RetrieveRecordSuccessFailed,
                StatusCode = isSuccess ? (int)HttpStatusCode.OK : (int)HttpStatusCode.InternalServerError,
                Success = isSuccess
            };
            return Ok(response);
        }

        [HttpGet("getList")]
        public async Task<IActionResult> GetList()
        {
            var request = new GetWorkerListQuery();

            var result = await sender.Send(request);
            var isSuccess = result?.WorkerList is not null;
            var response = new ApiResponse<List<WorkerDto>>
            {
                Data = result?.WorkerList,
                Message = isSuccess ? AppConstants.RetrieveRecordSuccessful : AppConstants.RetrieveRecordSuccessFailed,
                StatusCode = isSuccess ? (int)HttpStatusCode.OK : (int)HttpStatusCode.InternalServerError,
                Success = isSuccess
            };
            return Ok(response);
        }

        [HttpPost("createWorker")]
        public async Task<IActionResult> CreateWorker([FromBody] CreateWorkerCommand worker)
        {
            var result = await sender.Send(worker);
            var isSuccesss = result.Status > 0;
            var response = new ApiResponse<CreateWorkerCommand>
            {
                Data = worker,
                Message = isSuccesss ? AppConstants.EntityCreated : AppConstants.EntityCreationFailed,
                StatusCode = isSuccesss ? (int)HttpStatusCode.Created : (int)HttpStatusCode.InternalServerError,
                Success = isSuccesss
            };

            return Ok(response);
        }
    }
}
