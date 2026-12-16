using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace library.Graphics;

public sealed class TextureAtlas
{
    private readonly Dictionary<string, TextureRegion> _regions = new();
    public Texture2D Texture { get; }

    public TextureAtlas(Texture2D texture)
    {
        Texture = texture ?? throw new ArgumentNullException(nameof(texture));
    }

    public TextureRegion AddRegion(string name, int x, int y, int width, int height)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var region = new TextureRegion(Texture, new Rectangle(x, y, width, height));
        _regions.Add(name, region);
        return region;
    }

    private readonly Dictionary<string, Animation> _animations = new();

    public static TextureAtlas FromFile(ContentManager content, string file)
    {
        using var stream = TitleContainer.OpenStream(Path.Combine(content.RootDirectory, file));
        var root = XElement.Load(stream);
        var atlas = new TextureAtlas(content.Load<Texture2D>(root.Element("Texture").Value.Trim()));
        foreach (var region in root.Element("Regions").Elements("Region"))
        {
            atlas.AddRegion((string)region.Attribute("name"), (int)region.Attribute("x"),
                (int)region.Attribute("y"), (int)region.Attribute("width"), (int)region.Attribute("height"));
        }
        foreach (var animation in root.Element("Animations").Elements("Animation"))
        {
            var frames = animation.Elements("Frame").Select(frame => atlas.GetRegion((string)frame.Attribute("region")));
            int delay = (int)animation.Attribute("delay");
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(delay);
            atlas._animations.Add((string)animation.Attribute("name"), new Animation(frames, 1000d / delay));
        }
        return atlas;
    }

    public AnimatedSprite CreateAnimatedSprite(string name) => new(_animations[name]);

    public TextureRegion GetRegion(string name) => _regions[name];

    // Lee una fila de izquierda a derecha. Las filas empiezan en cero.
    public Animation CreateAnimation(int frameWidth, int frameHeight, int fps,
        bool loop = true, int row = 0, int firstColumn = 0, int? frameCount = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(frameWidth);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(frameHeight);
        ArgumentOutOfRangeException.ThrowIfNegative(row);
        ArgumentOutOfRangeException.ThrowIfNegative(firstColumn);
        if (row >= Texture.Height / frameHeight)
            throw new ArgumentOutOfRangeException(nameof(row));

        int available = Texture.Width / frameWidth - firstColumn;
        int count = frameCount ?? available;
        if (count <= 0 || count > available)
            throw new ArgumentOutOfRangeException(nameof(frameCount));

        var frames = new TextureRegion[count];
        for (int i = 0; i < count; i++)
        {
            var area = new Rectangle((firstColumn + i) * frameWidth,
                row * frameHeight, frameWidth, frameHeight);
            frames[i] = new TextureRegion(Texture, area);
        }
        return new Animation(frames, fps, loop);
    }
}
