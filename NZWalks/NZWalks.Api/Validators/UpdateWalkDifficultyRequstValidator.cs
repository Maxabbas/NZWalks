using FluentValidation;

namespace NZWalks.Api.Validators
{
    public class UpdateWalkDifficultyRequstValidator : AbstractValidator<Models.DTO.UpdateWalkDifficultyRequst>
    {
        public UpdateWalkDifficultyRequstValidator()
        {
            RuleFor(x => x.Code).NotEmpty();
        }
    }
}
