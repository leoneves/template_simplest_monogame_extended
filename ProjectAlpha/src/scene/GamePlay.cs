using StoryBoardFlow;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Input.InputListeners;
using assets;
using MonoGame.Extended;

namespace scene.menu {
  public class GamePlay : GameScene {
    ContentManager content;
    OrthographicCamera camera;
    private SpriteBatch spriteBatch;
    private Texture2D pixelTexture;

    public GamePlay(string scene_key, OrthographicCamera camera) : base(scene_key) {
      this.camera = camera;
    }

    public override void LoadContent() {
      content = content ?? new ContentManager(SceneManager.Game.Services, "Content");
      spriteBatch = new SpriteBatch(SceneManager.GraphicsDevice);

      // add a pixel texture as a white pixel
      pixelTexture = new Texture2D(SceneManager.GraphicsDevice, 1, 1);
      pixelTexture.SetData([Color.White]);

      var game = SceneManager.Game as game.WarTank;

      // add mouse controller
      var mouseListener = new PlayerMouseController(new MouseListenerSettings(), camera);
      // add Tank KeyBoard controller

      game.Components.Add(new InputListenerComponent(game, mouseListener));
    }

    public override void Update(GameTime gameTime) {
    }

    public override void Draw(GameTime gameTime) {
      spriteBatch.Begin(transformMatrix: camera.GetViewMatrix());

      // Draw a single pixel at (100, 50) in red
      spriteBatch.Draw(pixelTexture, new Vector2(11, 50), Color.Red);
      spriteBatch.Draw(pixelTexture, new Vector2(10, 51), Color.Red);
      spriteBatch.Draw(pixelTexture, new Vector2(10, 52), Color.Red);
      spriteBatch.Draw(pixelTexture, new Vector2(10, 53), Color.Red);
      spriteBatch.Draw(pixelTexture, new Vector2(10, 54), Color.Red);

      spriteBatch.End();
    }
  }
}
