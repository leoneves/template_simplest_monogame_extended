using StoryBoardFlow;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Media;
using Myra;
using Myra.Graphics2D.UI;
using AssetManagementBase;

namespace scene.menu {
  public class MainMenu : GameScene {
    ContentManager content;
    AssetManager assetManager;
    Desktop desktop;
    Button startButton;
    Button optionsButton;

    public MainMenu(string scene_key) : base(scene_key) {
    }

    public override void LoadContent() {
      content = content ?? new ContentManager(SceneManager.Game.Services, "Content");
      MyraEnvironment.Game = SceneManager.Game as Game;

      assetManager = AssetManager.CreateFileAssetManager("Content");
      var font = assetManager.LoadFont("ussr_army.fnt");

      // menu constructing
      startButton = new Button {
        Content = new Label { Text = "Start", Font = font, TextColor = Color.White },
        Background = null,
        OverBackground = null,
        PressedBackground = null,
        FocusedBackground = null,
        Border = null
      };
      startButton.Click += (sender, args) => SceneManager.LoadScene("game_play");
      startButton.MouseEntered += (sender, args) => ((Label)startButton.Content).TextColor = new Color(80, 180, 110);
      startButton.MouseLeft += (sender, args) => ((Label)startButton.Content).TextColor = Color.White;

      optionsButton = new Button {
        Content = new Label { Text = "Options", Font = font, TextColor = Color.White },
        Background = null,
        OverBackground = null,
        PressedBackground = null,
        FocusedBackground = null,
        Border = null
      };
      optionsButton.MouseEntered += (sender, args) => ((Label)optionsButton.Content).TextColor = new Color(80, 180, 110);
      optionsButton.MouseLeft += (sender, args) => ((Label)optionsButton.Content).TextColor = Color.White;

      var menuStack = new VerticalStackPanel {
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center,
        Spacing = 12
      };
      menuStack.Widgets.Add(startButton);
      menuStack.Widgets.Add(optionsButton);

      desktop = new Desktop {
        Root = menuStack
      };
    }

    public override void Update(GameTime gameTime) {
    }

    public override void Draw(GameTime gameTime) {
      SceneManager.GraphicsDevice.Clear(Color.Black);
      desktop.Render();
    }

    public override void UnloadContent() {
      MediaPlayer.Stop();
      content.Unload();
      base.UnloadContent();
    }
  }
}
