namespace Geometry.Presentation.CylinderApi.DTOs;

/// <summary>
/// Request DTO for creating a new cylinder.
/// </summary>
public class CreateCylinderRequest
{
    /// <summary>
    /// The radius of the cylinder. Must be greater than 0.
    /// </summary>
    public double Radius { get; set; }

    /// <summary>
    /// The height of the cylinder. Must be greater than 0.
    /// </summary>
    public double Height { get; set; }
}

/// <summary>
/// Request DTO for updating an existing cylinder.
/// </summary>
public class UpdateCylinderRequest
{
    /// <summary>
    /// The new radius of the cylinder. Must be greater than 0.
    /// </summary>
    public double Radius { get; set; }

    /// <summary>
    /// The new height of the cylinder. Must be greater than 0.
    /// </summary>
    public double Height { get; set; }
}

/// <summary>
/// Response DTO containing cylinder information.
/// </summary>
public class CylinderResponse
{
    /// <summary>
    /// The unique identifier of the cylinder.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The radius of the cylinder.
    /// </summary>
    public double Radius { get; set; }

    /// <summary>
    /// The height of the cylinder.
    /// </summary>
    public double Height { get; set; }
}