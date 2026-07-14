using ProjectAlpha;

internal class Program {
  private static void Main(string[] args) {
    using var game = new WarTank();
    game.Run();
  }
}
