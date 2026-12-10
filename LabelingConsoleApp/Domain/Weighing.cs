namespace LabelingConsole.Domain
{
    public class Weighing
    {
        public int Id { get; set; }
        public decimal Weight { get; set; }
        public int LabelFormatId { get; set; }
        public int NumberOfLabels { get; set; }
        public DateTime WeighedAt { get; set; } = DateTime.Now;
        public DateTime ExpirationDate { get; set; }
        public string PartialNumber { get; set; } = string.Empty;


        public Weighing(decimal weight, int labelFormatId, int numberOfLabels, DateTime expirationDate, string partialNumber)
        {
            Weight = weight;
            LabelFormatId = labelFormatId;
            NumberOfLabels = numberOfLabels;
            ExpirationDate = expirationDate;
            PartialNumber = partialNumber;
        }

    }
}
