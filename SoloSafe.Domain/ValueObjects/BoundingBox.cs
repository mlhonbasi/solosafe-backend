namespace SoloSafe.Domain.ValueObjects
{
    public record BoundingBox(
        double MinLat,
        double MaxLat,
        double MinLng,
        double MaxLng
        );
}
