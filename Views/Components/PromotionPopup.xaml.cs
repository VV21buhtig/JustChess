using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using SmartChess.Models.Chess.Enums;

namespace SmartChess.Views.Components
{
    public partial class PromotionPopup : UserControl
    {
        public event Action<PieceType>? PieceSelected;

        public static readonly DependencyProperty QueenImageProperty =
            DependencyProperty.Register("QueenImage", typeof(string), typeof(PromotionPopup));
        public static readonly DependencyProperty RookImageProperty =
            DependencyProperty.Register("RookImage", typeof(string), typeof(PromotionPopup));
        public static readonly DependencyProperty BishopImageProperty =
            DependencyProperty.Register("BishopImage", typeof(string), typeof(PromotionPopup));
        public static readonly DependencyProperty KnightImageProperty =
            DependencyProperty.Register("KnightImage", typeof(string), typeof(PromotionPopup));

        public string QueenImage
        {
            get => (string)GetValue(QueenImageProperty);
            set => SetValue(QueenImageProperty, value);
        }

        public string RookImage
        {
            get => (string)GetValue(RookImageProperty);
            set => SetValue(RookImageProperty, value);
        }

        public string BishopImage
        {
            get => (string)GetValue(BishopImageProperty);
            set => SetValue(BishopImageProperty, value);
        }

        public string KnightImage
        {
            get => (string)GetValue(KnightImageProperty);
            set => SetValue(KnightImageProperty, value);
        }

        public PromotionPopup()
        {
            InitializeComponent();
        }

        private void PieceButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null && button.Tag is string pieceTypeStr)
            {
                System.Diagnostics.Trace.WriteLine($"=== PROMOTION BUTTON CLICKED: {pieceTypeStr} ===");

                if (Enum.TryParse<PieceType>(pieceTypeStr, out var pieceType))
                {
                    PieceSelected?.Invoke(pieceType);
                }
            }
        }
    }
}
