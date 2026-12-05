namespace Free.Schema;
/// <summary>
/// Defines the blur type.
/// </summary>
public enum BlurType : byte
{
    /// <summary>
    /// Gaussian blur.
    /// </summary>
    Gaussian = 0,
    /// <summary>
    /// Motion blur.
    /// </summary>
    Motion = 1,
    /// <summary>
    /// Zoom blur.
    /// </summary>
    Zoom = 2,
    /// <summary>
    /// Background blur.
    /// </summary>
    Background = 3,
    /// <summary>
    /// Glass effect with refraction, lighting, dispersion, and background frost.
    /// </summary>
    Glass = 4,
    /// <summary>
    /// Layer blur with a radius that varies along an axis.
    /// </summary>
    [LunacySpecific]
    Progressive = 5
}
