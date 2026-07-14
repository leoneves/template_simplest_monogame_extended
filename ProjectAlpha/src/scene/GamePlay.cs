using System.Collections.Generic;
using StoryBoardFlow;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Input.InputListeners;
using assets;
using ProjectAlpha.utils;
using MonoGame.Extended;

namespace ProjectAlpha.scene;

public class GamePlay : GameScene {
  ContentManager content;
  OrthographicCamera camera;
  private SpriteBatch spriteBatch;
  private Texture2D pixelTexture;
  private List<Vector2> mousePositions;

  public GamePlay(string scene_key, OrthographicCamera camera) : base(scene_key) {
    this.camera = camera;
    mousePositions = new List<Vector2>();
  }

  public override void LoadContent() {
    content = content ?? new ContentManager(SceneManager.Game.Services, "Content");
    spriteBatch = new SpriteBatch(SceneManager.GraphicsDevice);

    // add a pixel texture as a white pixel
    pixelTexture = new Texture2D(SceneManager.GraphicsDevice, 1, 1);
    pixelTexture.SetData([Color.White]);

    var game = SceneManager.Game as WarTank;

    // add mouse controller
    var mouseListener = new PlayerMouseController(new MouseListenerSettings(), camera);
    mouseListener.InitializeListeners(addDrawPosition);

    game.Components.Add(new InputListenerComponent(game, mouseListener));
  }

  private void addDrawPosition(Vector2 position) {
    mousePositions.Add(position);
  }

  public override void Update(GameTime gameTime) {
  }

  public override void Draw(GameTime gameTime) {
    spriteBatch.Begin(transformMatrix: camera.GetViewMatrix());

    // Draw a red rectangle at (10, 10) with size 100x50
    spriteBatch.Draw(pixelTexture, new Rectangle(10, 10, 10, 10), Color.Red);

    // Draw a blue rectangle at (150, 20) with size 80x60
    spriteBatch.Draw(pixelTexture, new Rectangle(80, 20, 10, 10), Color.Blue);

    // Draw an outlined rectangle (draw 4 thin rectangles for the border)
    int x = 20, y = 20, w = 40, h = 30, thickness = 2;
    spriteBatch.Draw(pixelTexture, new Rectangle(x, y, w, thickness), Color.Green); // top
    spriteBatch.Draw(pixelTexture, new Rectangle(x, y + h - thickness, w, thickness), Color.Green); // bottom
    spriteBatch.Draw(pixelTexture, new Rectangle(x, y, thickness, h), Color.Green); // left
    spriteBatch.Draw(pixelTexture, new Rectangle(x + w - thickness, y, thickness, h), Color.Green); // right

    // Draw a filled circle at center (100, 100) with radius 50
    spriteBatch.DrawCircle(new Vector2(30, 30), 10, 20, Color.Red);

    var drawUtils = new DrawFormsUtils(spriteBatch);
    drawUtils.DrawFilledCircle(new Vector2(60, 60), 5, Color.Red);

    // Draw a single pixel at (100, 50) in red
    spriteBatch.Draw(pixelTexture, new Vector2(0, 0), Color.Red);
    spriteBatch.Draw(pixelTexture, new Vector2(127, 0), Color.Red);
    spriteBatch.Draw(pixelTexture, new Vector2(0, 89), Color.Red);
    spriteBatch.Draw(pixelTexture, new Vector2(127, 89), Color.Red);
    spriteBatch.Draw(pixelTexture, new Vector2(63, 44), Color.Red);

    foreach (var position in mousePositions) {
      spriteBatch.Draw(pixelTexture, position, Color.Red);
    }

    spriteBatch.End();
  }
}
