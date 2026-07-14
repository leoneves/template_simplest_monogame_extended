using System;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using StoryBoardFlow;
using scene.menu;
using MonoGame.Extended;
using MonoGame.Extended.ViewportAdapters;
using ProjectAlpha.scene;

namespace ProjectAlpha;

public class WarTank : Game {
  private const float Zoom = 0.0f;
  GraphicsDeviceManager graphics;
  MainMenu mainMenu;
  GamePlay gamePlay;
  SceneManager sceneManager;
  OrthographicCamera camera;
  private const int VirtualWidth = 128;
  private const int VirtualHeight = 90;

  public WarTank() {
    Content.RootDirectory = "Content";
    graphics = new GraphicsDeviceManager(this) {
      IsFullScreen = false
    };
    WindowWidth = 1024;
    WindowHeight = 720;
  }

  protected override void Initialize() {
    // prepare screen
    graphics.PreferredBackBufferWidth = WindowWidth;
    graphics.PreferredBackBufferHeight = WindowHeight;
    graphics.ApplyChanges();

    // create camera
    var viewportAdapter = new BoxingViewportAdapter(Window, GraphicsDevice, VirtualWidth, VirtualHeight);
    camera = new OrthographicCamera(viewportAdapter);
    camera.ZoomOut(Zoom);

    // adjust camera position
    var minimumCameraWidthPosition = Math.Abs(camera.BoundingRectangle.X);
    var minimumCameraHeightPosition = Math.Abs(camera.BoundingRectangle.Y);
    camera.Position = new Vector2(minimumCameraWidthPosition, minimumCameraHeightPosition);

    // Config SceneManager
    sceneManager = new SceneManager(this);
    mainMenu = new MainMenu("main_menu");
    gamePlay = new GamePlay("game_play", camera);

    Components.Add(sceneManager);
    sceneManager.AddScene(mainMenu.SceneKey, mainMenu);
    sceneManager.AddScene(gamePlay.SceneKey, gamePlay);

    IsMouseVisible = true;
    base.Initialize();
  }

  protected override void LoadContent() {
  }

  protected override void BeginRun() {
    sceneManager.LoadScene(mainMenu.SceneKey);
    base.BeginRun();
  }

  protected override void Update(GameTime gameTime) {
    if (Keyboard.GetState().IsKeyDown(Keys.Escape)) {
      Exit();
      Process.GetCurrentProcess().Kill();
    }
    base.Update(gameTime);
  }

  protected override void Draw(GameTime gameTime) {
    GraphicsDevice.Clear(Color.Gray);

    base.Draw(gameTime);
  }

  protected override void OnExiting(object sender, ExitingEventArgs args) {
    base.OnExiting(sender, args);
    Process.GetCurrentProcess().Kill();
  }

  public int WindowWidth { get; }
  public int WindowHeight { get; }
}
