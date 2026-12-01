using FluentValidation;

namespace NZWalks.Api.Validators
{
    public class UpdateWalkRequstValidator : AbstractValidator<Models.DTO.UpdateWalkRequst>
    {
        public UpdateWalkRequstValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Length).GreaterThan(0);
        }
    }
}
