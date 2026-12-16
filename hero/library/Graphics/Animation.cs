using System;
using System.Collections.Generic;

namespace library.Graphics;

// Los personajes pueden compartir los fotogramas sin compartir el tiempo de reproducción.
public sealed class Animation
{
    public IReadOnlyList<TextureRegion> Frames { get; }
    public double Fps { get; }
    public bool Loop { get; }

    public Animation(IEnumerable<TextureRegion> frames, double fps, bool loop = true)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(fps);
        var copy = new List<TextureRegion>(frames);
        if (copy.Count == 0 || copy.Contains(null))
            throw new ArgumentException("Se necesitan fotogramas válidos.", nameof(frames));

        Frames = copy.AsReadOnly();
        Fps = fps;
        Loop = loop;
    }
}
