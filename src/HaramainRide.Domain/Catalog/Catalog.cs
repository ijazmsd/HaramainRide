using HaramainRide.Domain.Common;

namespace HaramainRide.Domain.Catalog;

public sealed class City : SoftDeleteEntity
{
    public string Name { get; set; } = "";
    public string Country { get; set; } = "Saudi Arabia";
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }
}

public sealed class TransferRoute : SoftDeleteEntity
{
    public string Name { get; set; } = "";
    public string Slug { get; set; } = "";
    public string FromCity { get; set; } = "";
    public string ToCity { get; set; } = "";
    public string Summary { get; set; } = "";
    public bool IsActive { get; set; } = true;
}

public sealed class PricingRule : Entity
{
    public Guid RouteId { get; set; }
    public TransferRoute? Route { get; set; }
    public string VehicleCategory { get; set; } = "";
    public decimal? PartnerCost { get; set; }
    public decimal? SellingPrice { get; set; }
    public decimal WaitingFee { get; set; }
    public decimal AirportFee { get; set; }
    public decimal ReturnDiscountPercent { get; set; }
    public decimal ExtraStopFee { get; set; }
    public string SeasonalNote { get; set; } = "";
    public bool Published { get; set; }
}
