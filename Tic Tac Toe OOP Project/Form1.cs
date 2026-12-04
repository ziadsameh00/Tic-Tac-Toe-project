using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tic_Tac_Toe_OOP_Project
{
    public partial class Form1 : Form
    {
        int counter;
        bool checker;
        //give a random X or O most likely will be used in easy and sometomes in medium
        Random rand = new Random();
        //to make the index from 0 to 8 
        Button[] boardButtons;
        bool computerStarts;
        string humanSymbol;
        string computerSymbol;
        bool gameOver;
        string playerXName;
        string playerOName;

        //Constructor
        public Form1()
        {
            InitializeComponent();
            counter = 0;
            checker = false;
            computerStarts = false;   // False = Human plays X first; True = Computer plays X first
            humanSymbol = "X";
            computerSymbol = "O";

            // Store the 9 buttons in order 0 to 8 for easy AI access
            boardButtons = new Button[]
            {
                button1,button2,button3,button4,button5,button6,button7,button8,button9
            };

            // Default to 2 Players
            modeComboBox.SelectedIndex = 0;

            //All buttons are linked to a function called ButtonClicked
            foreach(Button b in mainPanel.Controls)
            {
                b.Click += ButtonClicked;
            }
            // Ask for names as soon as the window appears
            this.Shown += (s, e) => AskPlayerNames();
        }

        //method if any buttom in the 9 boxes in the panel is clicked
        private void ButtonClicked(object sender, EventArgs e)
        {
            Button b = sender as Button;
            if (b == null || b.Text != "" || gameOver) 
                return;

            // Mode 0 = 2 Players
            if (modeComboBox.SelectedIndex == 0)
            {
                b.Text = checker ? "O" : "X";
                checker = !checker;
                CalcOfGame();
                return;
            }

            // Vs computer: human plays, then the computer answers
            b.Text = humanSymbol;
            if (CalcOfGame()) 
                return;   // human won or draw, computer doesn't move
            MakeComputerMoves();
        }

        //small pop-up window that asks for one name
        private string AskName(string question, string defaultName)
        {
            using (Form dialog = new Form())
            {
                dialog.Text = "Tic Tac Toe";
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;
                dialog.ClientSize = new Size(300, 110);

                Label label = new Label() { Text = question, Left = 15, Top = 15, AutoSize = true };
                TextBox box = new TextBox() { Left = 15, Top = 40, Width = 270 };
                Button ok = new Button() { Text = "OK", Left = 210, Top = 72, Width = 75, DialogResult = DialogResult.OK };

                dialog.Controls.Add(label);
                dialog.Controls.Add(box);
                dialog.Controls.Add(ok);
                dialog.AcceptButton = ok;   // Enter key = OK

                dialog.ShowDialog(this);

                string name = box.Text.Trim();
                return name == "" ? defaultName : name;   // empty or closed = default name
            }
        }
        //returns the name to show for a symbol ("X" or "O")
        private string GetPlayerName(string symbol)
        {
            // In computer modes, the computer's side is called "Computer"
            if (modeComboBox.SelectedIndex > 0 && symbol == computerSymbol)
                return "Computer";

            return symbol == "X" ? playerXName : playerOName;
        }

        //asks both players for their names
        private void AskPlayerNames()
        {
            playerXName = AskName("Enter the name of Player X:", "Player X");
            playerOName = AskName("Enter the name of Player O:", "Player O");
        }

        //method to disable all buttons
        public void DisableAllButtons()
        {
            foreach(Button b in mainPanel.Controls)
            {
                b.Enabled = false;
            }
        }

        //method to show the winner to the user
        public void ShowWinner(string winner , Label score)
        {
            gameOver = true;
            //show winner to user
            MessageBox.Show($"Winner is {GetPlayerName(winner)}!");

            //update the counter
            counter = int.Parse(score.Text);
            counter++;
            score.Text = counter.ToString();

            //disable all buttons
            DisableAllButtons();
        }

        //colors the 3 winning buttons
        private void HighlightLine(Button b1, Button b2, Button b3)
        {
            foreach (Button b in new Button[] { b1, b2, b3 })
            {
                b.BackColor = Color.LightGreen;
                b.Refresh(); // repaint now, so it shows before the message box
            }
        }

        //method to know if there is a draw
        public bool Isdraw()
        {
            foreach(Button b in mainPanel.Controls)
            {
                if(b.Text == "") 
                    return false;
            }
            return true;
        }

        //method to check if there is a winner or not
        public bool CalcOfGame()
        {
            //Player X wins when
            //rows
            if(button1.Text=="X" && button2.Text=="X" && button3.Text == "X")
            {
                HighlightLine(button1, button2, button3);
                ShowWinner("X", playerXcounter);
                return true;
            }
            if (button4.Text == "X" && button5.Text == "X" && button6.Text == "X")
            {
                HighlightLine(button4, button5, button6);
                ShowWinner("X", playerXcounter);
                return true;
            }
            if (button7.Text == "X" && button8.Text == "X" && button9.Text == "X")
            {
                HighlightLine(button7, button8, button9);
                ShowWinner("X", playerXcounter);
                return true;
            }

            //columns
            if (button1.Text == "X" && button4.Text == "X" && button7.Text == "X")
            {
                HighlightLine(button1, button4, button7);
                ShowWinner("X", playerXcounter);
                return true;
            }
            if (button2.Text == "X" && button5.Text == "X" && button8.Text == "X")
            {
                HighlightLine(button2, button5, button8);
                ShowWinner("X", playerXcounter);
                return true;
            }
            if (button3.Text == "X" && button6.Text == "X" && button9.Text == "X")
            {
                HighlightLine(button3, button6, button9);
                ShowWinner("X", playerXcounter);
                return true;
            }

            //diagonals
            if (button1.Text == "X" && button5.Text == "X" && button9.Text == "X")
            {
                HighlightLine(button1, button5, button9);
                ShowWinner("X", playerXcounter);
                return true;
            }
            if (button3.Text == "X" && button5.Text == "X" && button7.Text == "X")
            {
                HighlightLine(button3, button5, button7);
                ShowWinner("X", playerXcounter);
                return true;
            }

            //Player O wins when
            //rows
            if (button1.Text == "O" && button2.Text == "O" && button3.Text == "O")
            {
                // <- the three buttons from the if
                HighlightLine(button1, button2, button3);   

                ShowWinner("O", playerOcounter);
                return true;
            }
            if (button4.Text == "O" && button5.Text == "O" && button6.Text == "O")
            {
                // <- the three buttons from the if
                HighlightLine(button4, button5, button6);

                ShowWinner("O", playerOcounter);
                return true;
            }
            if (button7.Text == "O" && button8.Text == "O" && button9.Text == "O")
            {
                // <- the three buttons from the if
                HighlightLine(button7, button8, button9);

                ShowWinner("O", playerOcounter);
                return true;
            }

            //columns
            if (button1.Text == "O" && button4.Text == "O" && button7.Text == "O")
            {
                // <- the three buttons from the if
                HighlightLine(button1, button4, button7);

                ShowWinner("O", playerOcounter);
                return true;
            }
            if (button2.Text == "O" && button5.Text == "O" && button8.Text == "O")
            {
                // <- the three buttons from the if
                HighlightLine(button2, button5, button8);

                ShowWinner("O", playerOcounter);
                return true;
            }
            if (button3.Text == "O" && button6.Text == "O" && button9.Text == "O")
            {
                // <- the three buttons from the if
                HighlightLine(button3, button6, button9);

                ShowWinner("O", playerOcounter);
                return true;
            }

            //diagonals
            if (button1.Text == "O" && button5.Text == "O" && button9.Text == "O")
            {
                // <- the three buttons from the if
                HighlightLine(button1, button5, button9);

                ShowWinner("O", playerOcounter);
                return true;
            }
            if (button3.Text == "O" && button5.Text == "O" && button7.Text == "O")
            {
                // <- the three buttons from the if
                HighlightLine(button3, button5, button7);

                ShowWinner("O", playerOcounter);
                return true;
            }

            //condition to show if its draw
            if (Isdraw())
            {
                gameOver = true;
                MessageBox.Show("this Game is Draw!");
                DisableAllButtons();
                return true;
            }
            return false;
        }

        //method if new game is clicked
        private void newgameClicked(object sender, EventArgs e)
        {
            foreach (Button button in mainPanel.Controls)
            {
                button.Text = "";
                button.Enabled = true;
                // removes the highlight
                button.UseVisualStyleBackColor = true; 
            }
            checker = false;
            gameOver = false;

            // If the computer is supposed to start, let it play first
            if (modeComboBox.SelectedIndex > 0 && computerStarts)
                MakeComputerMoves();
        }

        //method if exit is clicked
        private void exitClicked(object sender, EventArgs e)
        {
            Close();
        }

        //makes the computer to make its move based on the level choosed
        private void MakeComputerMoves()
        {
            string mode = modeComboBox.SelectedIndex.ToString();
            Button chosenButton = null;

            switch (modeComboBox.SelectedIndex)
            {
                case 1: chosenButton = GetRandomMove(); break;
                case 2: chosenButton = GetMediumMove(); break;
                case 3: chosenButton = GetTheBestMove(); break;
            }

            //safety check for the moves
            if (chosenButton != null && chosenButton.Text == "")
            {
                chosenButton.Text = computerSymbol;
                CalcOfGame();
            }
        }

        //The Easy Level
        private Button GetRandomMove()
        {

            //creating an empty list
            List<Button> available = new List<Button>();

            //finding every empty square
            foreach(Button b in boardButtons)
            {
                if (b.Text == "")
                    available.Add(b);
            }

            //checks the full board if there is any available buttons or not
            if(available.Count == 0)
                return null;

            //picking and return one button
            int randomIndex=rand.Next(available.Count);
            return available[randomIndex];
        }

        //The Medium Level
        private Button GetMediumMove()
        {
            int[,] winpattern = new int[,]
            {
                {0,1,2}, {3,4,5}, {6,7,8 }, //rows
                {0,3,6 },{ 1,4,7}, { 2,5,8 }, //columns
                {0,4,8 },{2,4,6} //diagonals
            };

            Button winMove = Find2InARow(computerSymbol, winpattern);
            if (winMove != null) 
                return winMove;
            Button blockMove = Find2InARow(humanSymbol, winpattern);
            if (blockMove != null) 
                return blockMove;
            return GetRandomMove();
        }

        //find one empty box in a row has 2 filled boxes
        private Button Find2InARow(string symbol, int[,] patterns)
        {
            for(int i = 0; i < 8; i++)
            {
                Button b1 = boardButtons[patterns[i, 0]];
                Button b2 = boardButtons[patterns[i, 1]];
                Button b3 = boardButtons[patterns[i, 2]];
                if (b1.Text == symbol && b2.Text == symbol && b3.Text == "") 
                    return b3;
                if (b1.Text == symbol && b3.Text == symbol && b2.Text == "") 
                    return b2;
                if (b2.Text == symbol && b3.Text == symbol && b1.Text == "") 
                    return b1;
            }
            return null;
        }

        //The Hard Level
        private Button GetTheBestMove()
        {
            string[] board = new string[9];
            for (int i = 0; i < 9; i++)
                board[i] = boardButtons[i].Text;

            int bestScore = int.MinValue;
            int bestIndex = -1;

            for (int i = 0; i < 9; i++)
            {
                if (board[i] == "")
                {
                    board[i] = "O"; // Try move
                    int score = Minimax(board, 0, false);
                    board[i] = "";  // Undo move

                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestIndex = i;
                    }
                }
            }

            return bestIndex != -1 ? boardButtons[bestIndex] : null;
        }

        private int Minimax(string[] board, int depth, bool isMaximizing)
        {
            int result = EvaluateVirtualBoard(board);
            if (result != 0) return result; // Someone won (+10 or -10)
            if (!board.Contains("")) return 0; // Draw

            if (isMaximizing) // Computer's turn ("O") - wants highest score
            {
                int bestScore = int.MinValue;
                for (int i = 0; i < 9; i++)
                {
                    if (board[i] == "")
                    {
                        board[i] = "O";
                        bestScore = Math.Max(bestScore, Minimax(board, depth + 1, false));
                        board[i] = "";
                    }
                }
                return bestScore;
            }
            else // Human's turn ("X") - wants lowest score
            {
                int bestScore = int.MaxValue;
                for (int i = 0; i < 9; i++)
                {
                    if (board[i] == "")
                    {
                        board[i] = "X";
                        bestScore = Math.Min(bestScore, Minimax(board, depth + 1, true));
                        board[i] = "";
                    }
                }
                return bestScore;
            }
        }
        private int EvaluateVirtualBoard(string[] b)
        {
            int[,] wins = 
            { 
                { 0, 1, 2 }, { 3, 4, 5 }, { 6, 7, 8 },
                { 0, 3, 6 }, { 1, 4, 7 }, { 2, 5, 8 },
                { 0, 4, 8 }, { 2, 4, 6 } 
            };
            for (int i = 0; i < 8; i++)
            {
                string a = b[wins[i, 0]], c = b[wins[i, 1]], d = b[wins[i, 2]];
                if (a != "" && a == c && c == d)
                {
                    return (a == "O") ? 10 : -10;
                }
            }
            return 0;
        }
    }
}
