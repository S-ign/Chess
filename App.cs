class Program {
	static void Main() {
		ChessBoard cb = new ChessBoard();
		cb.SetArmy(Color.White);
		cb.MovePiece(cb.GetGamePiece("a2"), cb.GetTile("a3"));
		Console.WriteLine(cb);
	}
}
