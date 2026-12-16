using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace library.Graphics;

public class TextureRegion
{
    public Texture2D Texture { get; }
    public Rectangle SourceRectangle { get; }
    public int Width => SourceRectangle.Width;
    public int Height => SourceRectangle.Height;

    public TextureRegion(Texture2D texture, Rectangle sourceRectangle)
    {
        ArgumentNullException.ThrowIfNull(texture);
        if (sourceRectangle.X < 0 || sourceRectangle.Y < 0 ||
            sourceRectangle.Width <= 0 || sourceRectangle.Height <= 0 ||
            sourceRectangle.X > texture.Width - sourceRectangle.Width ||
            sourceRectangle.Y > texture.Height - sourceRectangle.Height)
            throw new ArgumentOutOfRangeException(nameof(sourceRectangle),
                "La región debe quedar dentro de la textura.");

        Texture = texture;
        SourceRectangle = sourceRectangle;
    }

    public void Draw(SpriteBatch batch, Vector2 position, float scale = 1f,
        SpriteEffects effects = SpriteEffects.None, Color? color = null)
    {
        batch.Draw(Texture, position, SourceRectangle, color ?? Color.White,
            0f, Vector2.Zero, scale, effects, 0f);
    }
}
