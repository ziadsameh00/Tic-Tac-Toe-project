# Tic-Tac-Toe-CSharp

A classic Tic-Tac-Toe (XO) desktop game built with **C#** and **Windows Forms (.NET)**.

## Features

- **Two game modes**
  - One Player: play against the computer
  - Two Players: play locally with a friend
- **Three difficulty levels**
  - **Easy:** the computer plays random moves
  - **Medium:** the computer wins when it can, blocks your winning move, and otherwise plays randomly
  - **Hard:** the computer uses the **Minimax algorithm** and never loses
- **Custom player names** shown in the window title along with the current turn
- **Score tracking** for both players across rounds
- **Win animation:** the winning cells flash and a red line is drawn across them
- **New Game** and **Exit** buttons

## Technologies

- C#
- Windows Forms (.NET)
- Minimax algorithm for the AI

## How to run

1. Clone the repository:
   ```
   git clone https://github.com/zeyadabozaid18-prog/Tic-Tac-Toe-CSharp.git
   ```
2. Open `TicTacToe.sln` in Visual Studio 2022.
3. Build and run the project (F5).

## How to play

1. Choose the game mode (One Player or Two Players).
2. If you chose One Player, pick the difficulty level.
3. Enter your name(s) and start playing. X always goes first.
