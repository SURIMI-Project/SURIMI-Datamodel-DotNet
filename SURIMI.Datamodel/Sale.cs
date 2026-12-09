namespace SURIMI.Datamodel
{
    public class Sale
    {
        public required Species Species { get; set; }
        public required FleetSegment FleetSegment { get; set; }
        public double Quantity { get; set; }
        public required string CategoryCode { get; set; }
        public double Value { get; set; }
    }
}
