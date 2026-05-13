using Petfolio.Communication.Responses;

namespace Petfolio.Application.UseCases.Pet.GetById;

public class GetPetByIdUseCase
{
    public ResponsePetJson Execute(int id)
    {
        return new ResponsePetJson
        {
            Id = id,
            Name = "Bidu",
            Birthday = DateTime.Now.AddYears(-2),
            Type = Communication.Enums.PetType.Dog
        };
    }
}