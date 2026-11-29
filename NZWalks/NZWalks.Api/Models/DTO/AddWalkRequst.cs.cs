namespace NZWalks.Api.Models.DTO
{
    public class AddWalkRequst
    {
        public string Name { get; set; }
        public double Length { get; set; }

        public Guid RegionId { get; set; }
        public Guid WaikDifficultyId { get; set; }
    }
}
