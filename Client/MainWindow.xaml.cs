using Common;
using Grpc.Net.Client;
using System.Net.Http;
using System.Windows;

namespace Client
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }


        private void ButtonBase_OnClick(object sender, RoutedEventArgs e)
        {
            int Rows = 3;
            int Colums = 3;
            int Mines = 5;
            // CellState[] Visible = new[] { CellState.Number1, CellState.Bomb, CellState.Number3, CellState.Number2, CellState.Empty, CellState.Number4, CellState.Number5, CellState.Number6, CellState.Empty };

            new GameWindow(Rows, Colums, Mines);
            
            throw new NotImplementedException();
        }
    }
}