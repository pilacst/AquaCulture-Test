using AquaCulture.CreativeSoftware.App.dto;
using AquaCulture.CreativeSoftware.App.Featurs.CreateFishFarm;
using AquaCulture.CreativeSoftware.App.Featurs.GetFishFarm;
using AquaCulture.CreativeSoftware.App.Featurs.GetFishFarmList;
using AquaCulture.CreativeSoftware.App.Utils;
using AquaCulture.CreativeSoftware.WebApi.Response;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace AquaCulture.CreativeSoftware.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FishFarmController(ISender sender) : ControllerBase
    {

        [HttpGet("getbyid/{id}")]
        public async Task<IActionResult> GetbyId(int id)
        {
            var request = new GetFishFarmQuery
            {
                Id = id
            };

            var result = await sender.Send(request);
            var isSuccess = result?.FishFarmDetails is not null;
            var response = new ApiResponse<FishFarmDto>
            {
                Data = result?.FishFarmDetails,
                Message = isSuccess ? AppConstants.RetrieveRecordSuccessful : AppConstants.RetrieveRecordSuccessFailed,
                StatusCode = isSuccess ? (int)HttpStatusCode.OK : (int)HttpStatusCode.InternalServerError,
                Success = isSuccess
            };
            return Ok(response);
        }

        [HttpGet("getlist")]
        public async Task<IActionResult> GetList()
        {
            var request = new GetFishFarmListQuery();
            var result = await sender.Send(request);
            var isSuccess = result?.FishFarmDetails is not null;
            var response = new ApiResponse<List<FishFarmDto>>
            {
                Data = result?.FishFarmDetails,
                Message = isSuccess ? AppConstants.RetrieveRecordSuccessful : AppConstants.RetrieveRecordSuccessFailed,
                StatusCode = isSuccess ? (int)HttpStatusCode.OK : (int)HttpStatusCode.InternalServerError,
                Success = isSuccess
            };
            return Ok(response);
        }

        [HttpPost("createFishFarm")]
        public async Task<IActionResult> CreateFishFarm([FromBody] CreateFishFarmCommand fishFarm)
        {
            var result = await sender.Send(fishFarm);
            var isSuccesss = result.Status > 0;
            var response = new ApiResponse<CreateFishFarmCommand>
            {
                Data = fishFarm,
                Message = isSuccesss ? AppConstants.EntityCreated : AppConstants.EntityCreationFailed,
                StatusCode = isSuccesss ? (int)HttpStatusCode.Created : (int)HttpStatusCode.InternalServerError,
                Success = isSuccesss
            };

            return Ok(response);
        }
    }
}
