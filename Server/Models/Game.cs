using Common;

namespace Server.Models;

public class Game
{
    public string Id { get; set; }
    public string UserName { get; set; }
    public Board Board { get; set; } // oryginalnie wygenrerowana tabllica gry
    

    // PONIŻSZE RACZEJ BĘDZIE MOŻNA USUNĄĆ 

    //public GameStatus Status { get; set;  } // status gracza
    
    //public CellState[] VisibleCells { get; set; } // Jakie komorki widoczne dla gracz
    
}