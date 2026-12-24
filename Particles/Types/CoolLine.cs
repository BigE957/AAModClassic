using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria.GameContent;
using Terraria.ID;

namespace AAModClassic.Particles.Types;

public class CoolLine : Particle
{
    public Vector2 Start;
    public Color InitialColor;
    public float Acceleration;
    public override bool Additive => true;

    public CoolLine(Vector2 relativePosition, Vector2 tipVelocity, float acceleration, int lifetime, float scale, Color color)
    {
        Position = Start = relativePosition;
        Velocity = tipVelocity;
        Acceleration = acceleration;
        Scale = new Vector2(scale, 1f);
        Lifetime = lifetime;
        Color = InitialColor = color;
    }

    public override void Update()
    {
        Velocity *= Acceleration;
        Rotation = Velocity.ToRotation() + MathHelper.PiOver2;

        base.Update();
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        Texture2D texture = TextureAssets.Extra[ExtrasID.ThePerfectGlow].Value;
        Vector2 trailEnd = Vector2.Lerp(Start, Position, LifeRatio);
        float yScale = trailEnd.Distance(Position) / texture.Height;
        Vector2 scale = new(Scale.X, yScale);

        spriteBatch.Draw(texture, (Position + Start) / 2f - Main.screenPosition, null, Color, Rotation, texture.Size() * 0.5f, scale, 0, 0f);
    }
}
