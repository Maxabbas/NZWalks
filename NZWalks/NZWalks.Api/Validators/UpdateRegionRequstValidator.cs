using FluentValidation;

namespace NZWalks.Api.Validators
{
    public class UpdateRegionRequstValidator : AbstractValidator<Models.DTO.UpdateRegionRequst>
    {
        public UpdateRegionRequstValidator()
        {
            RuleFor(x => x.Code).NotEmpty();
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Area).GreaterThan(0);
            RuleFor(x => x.Population).GreaterThanOrEqualTo(0);
        }
    }
}
