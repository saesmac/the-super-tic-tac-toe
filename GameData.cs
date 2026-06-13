// ============================================================
//  GameData.cs  –  Enums e structs globais do Super Jogo da Velha
// ============================================================
namespace SuperTicTacToe
{
    public enum PlayerMark { None, X, O }
    public enum GameMode  { TwoPlayers, VsComputer }
    public enum Difficulty { Easy, Medium, Hard }
    public enum BoardState { InProgress, WonByX, WonByO, Draw }
}
