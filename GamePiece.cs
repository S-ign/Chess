// TODO: FIX: orientation of king and queen based on color and direction
public class BackRankFactory {
	public static List<GamePiece> Create(Color pieceColor, Color facing) =>
		facing == Color.White
		? new List<GamePiece>() {
			new Rook(pieceColor),
			new Knight(pieceColor), 
			new Bishop(pieceColor), 
			new Queen(pieceColor), 
			new King(pieceColor), 
			new Bishop(pieceColor), 
			new Knight(pieceColor), 
			new Rook(pieceColor), 
		}
		: new List<GamePiece>() {
			new Rook(pieceColor),
			new Knight(pieceColor), 
			new Bishop(pieceColor), 
			new Queen(pieceColor), 
			new King(pieceColor), 
			new Bishop(pieceColor), 
			new Knight(pieceColor), 
			new Rook(pieceColor), 
		};
}

public class GamePiece {
	// The team of this peice (either white or black)
	public Color _color;
	public virtual string name { get; set; }
	public virtual string abbr { get; set; }
	public virtual string colorabbr { get; set; }

	protected List<Tile> _tile = new List<Tile>();
	public virtual Tile Position {
		get => _tile.Last();
		set => _tile.Add(value);
	}

	public GamePiece(Color color) {
		_color = color;
		name = "";
		abbr = "";
		colorabbr = (color == Color.Black) ? "B" : "W";
	}

	// // How many opposing GamePeices this peice captured
	// private int Captures;
	//
	// // GamePeices that are attacking this one
	// private GamePiece[]? Threats;
	//
	// // Opposing GamePeices this GamePiece is attacking
	// private GamePiece[]? Threatening;

    public override string ToString() => $"({colorabbr}){abbr}";
}

// TODO: Set rules to prevent Pieces from moving outside the way they were intended
//  throw new InvalidOperationException
public class King : GamePiece {
	public King(Color color) : base(color) {
		name = "King";
		abbr = "K";
		
	}

	public override Tile Position {
		get => _tile.Last();
		set {
			_tile.Add(value);
		}
	}
}

// TODO: Set rules to prevent Pieces from moving outside the way they were intended
//  throw new InvalidOperationException
public class Queen : GamePiece {
	public Queen(Color color) : base(color) {
		name = "Queen";
		abbr = "Q";
	}
}

// TODO: Set rules to prevent Pieces from moving outside the way they were intended
//  throw new InvalidOperationException
public class Rook : GamePiece {
	public Rook(Color color) : base(color) {
		_color = color;
		name = "Rook";
		abbr = "R";
	}
}

// TODO: Set rules to prevent Pieces from moving outside the way they were intended
//  throw new InvalidOperationException
public class Bishop : GamePiece {
	public Bishop(Color color) : base(color) {
		_color = color;
		name = "Bishop";
		abbr = "B";
	}
}

// TODO: Set rules to prevent Pieces from moving outside the way they were intended
//  throw new InvalidOperationException
public class Knight : GamePiece {
	public Knight(Color color) : base(color) {
		_color = color;
		name = "Knight";
		abbr = "Kn";
	}
}

// TODO: Set rules to prevent Pieces from moving outside the way they were intended
//  throw new InvalidOperationException
public class Pawn : GamePiece {
	public Pawn(Color color) : base(color) {
		_color = color;
		name = "Pawn";
		abbr = "P";
	}

	public override Tile Position {
		get => _tile.Last();
		set {
			_tile.Add(value);
		}
	}
}
