using FluentValidation;

namespace NZWalks.Api.Validators
{
    public class AddWalkDifficultyRequstValidator : AbstractValidator<Models.DTO.AddWalkDifficultyRequst>
    {
        public AddWalkDifficultyRequstValidator()
        {
            RuleFor(x => x.Code).NotEmpty();
        }
    }
}
