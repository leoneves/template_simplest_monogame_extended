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

    public GamePlay(string scene_key, OrthographicCamera camera) : base(scene_key) {
      this.camera = camera;
    }

    public override void LoadContent() {
      content = content ?? new ContentManager(SceneManager.Game.Services, "Content");

      var game = SceneManager.Game as game.WarTank;

      // add mouse controller
      var mouseListener = new PlayerMouseController(new MouseListenerSettings(), camera);
      // add Tank KeyBoard controller

      game.Components.Add(new InputListenerComponent(game, mouseListener));
    }

    public override void Update(GameTime gameTime) {
    }

    public override void Draw(GameTime gameTime) {
      var spriteBatch = new SpriteBatch(SceneManager.GraphicsDevice);

      spriteBatch.Begin(transformMatrix: camera.GetViewMatrix());

      spriteBatch.End();
    }
  }
}
