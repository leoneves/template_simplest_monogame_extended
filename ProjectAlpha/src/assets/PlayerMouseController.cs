using System;
using Microsoft.Xna.Framework;
using MonoGame.Extended.Input.InputListeners;
using MonoGame.Extended;

namespace assets {
  public class PlayerMouseController : MouseListener {
    readonly OrthographicCamera camera;

    public PlayerMouseController(MouseListenerSettings settings, OrthographicCamera camera) : base(settings) {
      this.camera = camera;
    }

    public void InitializeListeners(Action<Vector2> addPositions) {
      MouseDown += (sender, e) => OnMouseDown(addPositions, sender, e);
    }

    private void OnMouseDown(Action<Vector2> addPositions, params object[] args) {
      var sender = args[0] as object;
      var mouse_event = args[1] as MouseEventArgs;
      var position = camera.ScreenToWorld(mouse_event.Position.ToVector2());
      System.Console.WriteLine("Mouse down: " + (int)position.X + ", " + (int)position.Y);
      addPositions(position);
    }
  }
}
