using MonoGame.Extended.Input.InputListeners;
using MonoGame.Extended;

namespace assets {
  public class PlayerMouseController : MouseListener {
    readonly OrthographicCamera camera;


    public PlayerMouseController(MouseListenerSettings settings, OrthographicCamera camera) : base(settings) {
      this.camera = camera;
    }

    public void InitializeListeners() {
      MouseDown += (sender, e) => OnMouseDown(sender, e);
    }

    private void OnMouseDown(params object[] args) {
      var sender = args[0] as object;
      var mouse_event = args[1] as MouseEventArgs;
      var position = camera.ScreenToWorld(mouse_event.Position.ToVector2());
    }
  }
}
