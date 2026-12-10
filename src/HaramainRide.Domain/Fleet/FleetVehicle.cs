using HaramainRide.Domain.Common;

namespace HaramainRide.Domain.Fleet;

public sealed class FleetVehicle : SoftDeleteEntity
{
    public string Slug { get; set; } = "";
    public string Name { get; set; } = "";
    public string Brand { get; set; } = "";
    public string Model { get; set; } = "";
    public string Category { get; set; } = "";
    public int PassengerMin { get; set; }
    public int PassengerMax { get; set; }
    public int? LuggageCapacity { get; set; }
    public string Description { get; set; } = "";
    public string SuitableFor { get; set; } = "";
    public string ExteriorImage { get; set; } = "";
    public string InteriorImagesJson { get; set; } = "[]";
    public string FeaturesJson { get; set; } = "[]";
    public string CreditsJson { get; set; } = "[]";
    public decimal? StartingPrice { get; set; }
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }
}
