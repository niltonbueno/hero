using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace library.Graphics;

public sealed class AnimatedSprite
{
    private double _framePosition;
    public Animation Animation { get; private set; }
    public int FrameIndex => (int)_framePosition;
    public TextureRegion CurrentFrame => Animation.Frames[FrameIndex];
    public bool IsFinished { get; private set; }

    public AnimatedSprite(Animation animation)
    {
        Animation = animation ?? throw new ArgumentNullException(nameof(animation));
    }

    // Se puede llamar en cada Update sin reiniciar la misma animación.
    public void Play(Animation animation, bool restart = false)
    {
        ArgumentNullException.ThrowIfNull(animation);
        if (Animation == animation && !restart)
            return;

        Animation = animation;
        _framePosition = 0;
        IsFinished = false;
    }

    public void Update(GameTime gameTime)
    {
        if (IsFinished || gameTime.ElapsedGameTime <= TimeSpan.Zero)
            return;

        AdvanceFrames(gameTime.ElapsedGameTime.TotalSeconds * Animation.Fps);
    }

    public void AdvanceFrames(double frames)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(frames);
        _framePosition += frames;
        int count = Animation.Frames.Count;
        if (Animation.Loop)
            _framePosition %= count;
        else if (_framePosition >= count)
        {
            _framePosition = count - 1;
            IsFinished = true;
        }
    }

    public void Draw(SpriteBatch batch, Vector2 position, float scale = 1f,
        SpriteEffects effects = SpriteEffects.None, Color? color = null)
    {
        CurrentFrame.Draw(batch, position, scale, effects, color);
    }
}
