using Microsoft.AspNetCore.Mvc;
using Petfolio.Application.UseCases.Pet.Register;
using Petfolio.Communication.Requests;
using Petfolio.Communication.Responses;
using Petfolio.Application.UseCases.Pet.Update;
using Petfolio.Application.UseCases.Pet.GetAll;
using Petfolio.Application.UseCases.Pet.GetById;
using Petfolio.Application.UseCases.Pet.Delete;


namespace Petfolio.API.Controllers;

[Route("api/[controller]")]
[ApiController]

public class PetController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ResponseRegisteredPetJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status400BadRequest)]
    public IActionResult Register([FromBody] RequestRegisterPetJson request)
    {
       //business logic
       
        var response = new RegisterPetUseCase().Execute(request);

        return Created(string.Empty, response);
    }

    [HttpPut]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult Update([FromRoute] int id, [FromBody] RequestRegisterPetJson request)
    {
        //business logic

        var useCase = new UpdatePetUseCase();
        useCase.Execute(id, request);

        return Ok();
    }

    [HttpGet]
    [ProducesResponseType(typeof(ResponseAllPetJson), StatusCodes.Status200OK)]
    public IActionResult GetAll()
    {
        var useCase = new GetAllPetUseCase();
        
        var response = useCase.Execute();

        if (response.Pets.Any())
        {
            return Ok(response);
        }

        
        return NoContent();


    }

[HttpGet]
[Route("{id}")]
[ProducesResponseType(typeof(ResponsePetJson), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status404NotFound)]
public IActionResult Get(int id)
    {
        var useCase = new GetPetByIdUseCase();

        var response = useCase.Execute(id);

        return Ok(response);
    }

[HttpDelete]
[Route("{id}")] 
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status404NotFound)]
 
public IActionResult Delete(int id)
    {
        //business logic

        var useCase = new DeletePetByIdUseCase();
        useCase.Execute(id);

        return NoContent();
    }

}


