using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ProjectAlpha.utils;

public class DrawFormsUtils {
  private readonly Texture2D pixelTexture;
  private readonly SpriteBatch spriteBatch;

  public DrawFormsUtils(SpriteBatch spriteBatch) {
    this.spriteBatch = spriteBatch;
    pixelTexture = new Texture2D(spriteBatch.GraphicsDevice, 1, 1);
    pixelTexture.SetData([Color.White]);
  }

  public void DrawFilledCircle(Vector2 center, float radius, Color color, int segments = 32) {
    float angleStep = MathHelper.TwoPi / segments;

    for (int i = 0; i < segments; i++) {
      float angle1 = angleStep * i;
      float angle2 = angleStep * (i + 1);

      Vector2 p1 = center + new Vector2((float)Math.Cos(angle1), (float)Math.Sin(angle1)) * radius;
      Vector2 p2 = center + new Vector2((float)Math.Cos(angle2), (float)Math.Sin(angle2)) * radius;

      // Draw a line from center to edge, creating triangular sections
      DrawLine(center, p1, 2, color);
    }
  }

  public void DrawLine(Vector2 start, Vector2 end, int thickness, Color color) {
    var direction = end - start;
    float distance = direction.Length();
    float angle = (float)Math.Atan2(direction.Y, direction.X);

    spriteBatch.Draw(pixelTexture, start, null, color, angle,
      Vector2.Zero, new Vector2(distance, thickness), SpriteEffects.None, 0);
  }

}
