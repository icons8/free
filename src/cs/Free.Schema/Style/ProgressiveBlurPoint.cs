namespace Free.Schema;

/// <summary>
/// A radius stop on a progressive layer blur axis.
/// </summary>
[LunacySpecific]
public sealed class ProgressiveBlurPoint
{
    /// <summary>
    /// Fraction along the blur axis, from 0 at its start to 1 at its end.
    /// </summary>
    public float Position { get; set; }

    /// <summary>
    /// Blur radius at this position, from 0 to 1024 document units.
    /// </summary>
    public float Radius { get; set; }
}
