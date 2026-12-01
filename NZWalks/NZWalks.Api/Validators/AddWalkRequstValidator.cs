using FluentValidation;

namespace NZWalks.Api.Validators
{
    public class AddWalkRequstValidator: AbstractValidator<Models.DTO.AddWalkRequst>
    {
        public AddWalkRequstValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Length).GreaterThan(0);
        }
    }
}
