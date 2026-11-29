namespace NZWalks.Api.Models.DTO
{
    public class Walk
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public double Length { get; set; }

        public Guid RegionId { get; set; }
        public Guid WaikDifficultyId { get; set; }

        //Navigation Property

        public Region Region { get; set; }

        public WaikDifficulty WaikDifficulty { get; set; }

    }
}
