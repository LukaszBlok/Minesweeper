using Common;
using Google.Protobuf.Collections;
using Grpc.Core;
using Server.Game;
using Server;

namespace Server.Services
{
    public class GameService : Common.Game.GameBase
    {
        private readonly ILogger<GameService> _logger;

        public GameService(ILogger<GameService> logger)
        {
            _logger = logger;
        }

        // SERWER JEDNAK MA TYLKO ZACZYNAC NOWĄ GRĘ, A NIE ODPOWIADAC NA AKCJĘ W ZACZĘTEJ DLATEGO TO JEST NIEPOTRZEBNE

        //public override Task<ClickEventAnswer> ClickEvent(ClickEventRequest request, ServerCallContext context)
        //{
        //    ClickEventAnswer x = new();
        //    using var session = Database.Store.OpenSession();
        //    var game = session.Load<Models.Game>(request.GameId);
        //    //game.Board
        //    // TODO LOGIC
            
        //    session.SaveChanges();
        //    return Task.FromResult(x);
        //}

        public override Task<StartGameAnswer> StartGame(StartGameRequest request, ServerCallContext context)
        {
            _logger.Log(LogLevel.Information, "New game requested.");
            
            using var session = Database.Store.OpenAsyncSession();
            var board = GameGenerator.GenerateGame(request.Row, request.Column, request.Bombs);
            var newGame = new Models.Game()
            {
                UserName = request.UserName,
                Board = board
            }; 
            session.StoreAsync(newGame);
            session.SaveChangesAsync();
            
            
            
            var answer = new StartGameAnswer()
            {
                GameId = newGame.Id,
            };
            
            answer.Board.AddRange(board.CellsToPrimitive());
            
            return Task.FromResult(answer);
        }
    }
}
