using Geometry.Domain.Cylinder;
using Geometry.Presentation.CylinderApi.DTOs;

namespace Geometry.Presentation.CylinderApi.Mappers;

/// <summary>
/// Mapper for converting between Cylinder domain entities and DTOs.
/// </summary>
public static class CylinderDtoMapper
{
    /// <summary>
    /// Converts a CreateCylinderRequest DTO to a Cylinder domain entity.
    /// </summary>
    /// <param name="request">The create request DTO.</param>
    /// <returns>A new Cylinder domain entity.</returns>
    public static Cylinder ToDomain(CreateCylinderRequest request)
    {
        if (request == null)
            throw new ArgumentNullException(nameof(request));

        return new Cylinder(Guid.NewGuid(), request.Radius, request.Height);
    }

    /// <summary>
    /// Converts a Cylinder domain entity to a CylinderResponse DTO.
    /// </summary>
    /// <param name="cylinder">The cylinder domain entity.</param>
    /// <returns>A CylinderResponse DTO.</returns>
    public static CylinderResponse ToDto(Cylinder cylinder)
    {
        if (cylinder == null)
            throw new ArgumentNullException(nameof(cylinder));

        return new CylinderResponse
        {
            Id = cylinder.Id,
            Radius = cylinder.Radius,
            Height = cylinder.Height
        };
    }
}