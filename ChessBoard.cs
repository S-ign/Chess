public enum Color {
	Black,
	White,
}

public class Tile {

	private Dictionary<int, char> colChar = new Dictionary<int, char> {
		{0, 'a'},
		{1, 'b'},
		{2, 'c'},
		{3, 'd'},
		{4, 'e'},
		{5, 'f'},
		{6, 'g'},
		{7, 'h'},
	};


	public required int row;
	public required int col;

	public required Color color;

	private GamePiece? _gamePiece;
	public GamePiece? gamePiece {
		get => _gamePiece;
		set {
			_gamePiece = value;
			if (_gamePiece != null) {
				_gamePiece.Position = this;
			}
		}
	}

	public string position {
		get => $"{colChar[col]}{row+1}";
	}


	public override string ToString() {
		string _colorabbr = "";
		string gp = (gamePiece?.abbr != "Kn" ? gamePiece + " " : gamePiece + "");
		if (gamePiece?.abbr == null) {
			gp = "     ";
		}

		string sTile = $"-------\n|{_colorabbr = (color == Color.Black ? "(B)" : "(W)")}{position}|\n|{gp}|\n-------\n";

		return sTile;
	}
}

public class ChessBoard {

	private Dictionary<string, int> charCol = new Dictionary<string, int> {
		{"a", 0},
		{"b", 1},
		{"c", 2},
		{"d", 3},
		{"e", 4},
		{"f", 5},
		{"g", 6},
		{"h", 7},
	};

	private Tile[][] _board;

	public ChessBoard() {
		_board = Enumerable.Range(0, 8)
			.Select(r => {
				bool swap = r % 2 == 0;

				return Enumerable.Range(0, 8)
					.Select(c => {
						var tile = new Tile {
							color = swap ? Color.Black : Color.White,
							row = r,
							col = c,
						};
						swap = !swap;
						return tile;
					})
					.ToArray();
			})
			.ToArray();
	}

	public void SetArmy(Color facing) {
		var whiteBackRank = BackRankFactory.Create(Color.White, facing);
		var blackBackRank = BackRankFactory.Create(Color.Black, facing);

		if (facing == Color.White) {
			_board = _board.Reverse().ToArray();
			for (int x = 0; x < 8; x++) {
				_board[7][x].gamePiece = whiteBackRank[x];
				_board[6][x].gamePiece = new Pawn(Color.White);

				_board[1][x].gamePiece = new Pawn(Color.Black);
				_board[0][x].gamePiece = blackBackRank[x];
			}
		}

		if (facing == Color.Black) {
			for (int x = 0; x < 8; x++) {
				_board[0][x].gamePiece = whiteBackRank[x];
				_board[1][x].gamePiece = new Pawn(Color.White);

				_board[6][x].gamePiece = new Pawn(Color.Black);
				_board[7][x].gamePiece = blackBackRank[x];
			}
			for (int i = 0; i < _board.Length; i++) {
				_board[i] = _board[i].Reverse().ToArray();
			}
		}
	}

	public GamePiece? GetGamePiece(string bPosition) {
		var c = bPosition.Select(i => i.ToString()).ToArray();
		int col = charCol[c[0]];
		int row = int.Parse(c[1])-1;
		return _board[row][col].gamePiece;
	}

	public Tile GetTile(string bPosition) {
		var c = bPosition.Select(i => i.ToString()).ToArray();
		int col = charCol[c[0]];
		int row = int.Parse(c[1])-1;
		return _board[row][col];
	}
	
	// TODO: change to move piece by Tile -> To next Tile if there isn't already a piece there
	public void MovePiece(GamePiece gamePiece, Tile tile) {
		// clear game piece from old Tile
		_board[gamePiece.Position.row][gamePiece.Position.col].gamePiece = null;

		// move game piece to new Tile
		tile.gamePiece = gamePiece;

		// update the current Tile in gamepiece
		gamePiece.Position = tile;
	} 

	
	public override string ToString() {
		string sBoard = "";

		foreach (Tile[] rank in _board) {
			// Convert each tile in the rank to its lines
			List<string[]> tileLines = rank
				.Select(tile => tile.ToString().Split('\n'))
				.ToList();

			int tileHeight = tileLines[0].Length;

			// Stitch together each line across all tiles
			for (int line = 0; line < tileHeight; line++) {
				foreach (var tile in tileLines) {
					sBoard += tile[line] + " ";
				}
				sBoard += "\n";
			}

			sBoard += "\n"; // Space between ranks
		}

		return sBoard;

	}

}
