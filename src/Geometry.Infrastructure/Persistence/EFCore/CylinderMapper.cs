using Geometry.Domain.Cylinder;


namespace Geometry.Infrastructure.Persistence.EFCore;

/// <summary>
/// Mapper for converting between Cylinder domain entities and database objects (DBOs).
/// </summary>
public static class CylinderMapper
{
    /// <summary>
    /// Converts a CylinderDBO to a Cylinder domain entity.
    /// </summary>
    /// <param name="cylinderDBO">The database object to convert.</param>
    /// <returns>A Cylinder domain entity.</returns>
    /// <exception cref="ArgumentNullException">Thrown when cylinderDBO is null.</exception>
    public static Cylinder ToDomain(CylinderDBO cylinderDBO)
    {
        if (cylinderDBO == null)
        {
            throw new ArgumentNullException(nameof(cylinderDBO));
        }

        return new Cylinder(
            cylinderDBO.Id,
            cylinderDBO.Radius,
            cylinderDBO.Height
        );
    }

    /// <summary>
    /// Converts a Cylinder domain entity to a CylinderDBO.
    /// </summary>
    /// <param name="cylinder">The domain entity to convert.</param>
    /// <returns>A CylinderDBO database object.</returns>
    /// <exception cref="ArgumentNullException">Thrown when cylinder is null.</exception>
    public static CylinderDBO ToDBO(Cylinder cylinder)
    {
        if (cylinder == null)
        {
            throw new ArgumentNullException(nameof(cylinder));
        }

        return new CylinderDBO
        {
            Id = cylinder.Id,
            Radius = cylinder.Radius,
            Height = cylinder.Height
        };
    }
}