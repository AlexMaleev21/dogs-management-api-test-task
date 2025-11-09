using CodebridgeTestTask.Contract.Requests;
using CodebridgeTestTask.Contract.Responses;
using CodebridgeTestTask.Service;
using CodebridgeTestTask.Service.Commands;
using CodebridgeTestTask.Service.Queries;
using Microsoft.AspNetCore.Mvc;

namespace CodebridgeTestTask.Controllers
{
    [ApiController]
    public class DogController : ControllerBase
    {
        [HttpGet]
        [Route("ping")]
        public IActionResult Ping()
        {
            return Ok("Dogshouseservice.Version1.0.1");
        }


        [HttpGet]
        [Route("dogs")]
        public async Task<IActionResult> GetDogsWithParametersAsync([FromServices] IRequestHandler<GetDogsQuery, IList<DogResponse>> getDogsQuery, [FromQuery] GetDogsQuery request)
        {
            return Ok(await getDogsQuery.Handle(request));
        }

        [HttpPost]
        [Route("dog")]
        public async Task<IActionResult> InsertDogAsync([FromServices] IRequestHandler<InsertDogCommand, DogResponse> insertDogCommand, [FromBody] InsertDogRequest request)
        {
            try
            {
                var dog = await insertDogCommand.Handle(new InsertDogCommand
                {
                    Name = request.Name,
                    Color = request.Color,
                    TailLength = request.TailLength,
                    Weight = request.Weight
                });

                return Ok(dog);
            }

            catch(InvalidOperationException ex) when (ex.Message.Contains("already exists"))
            {
                return Conflict(new { Error = ex.Message });
            }
        }
    }
}
