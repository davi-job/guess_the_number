# Guess the number

A command-line game to guess the random selected number between 1 and 100.

## How It Works

This game randomly selects a number between 1 and 100 and asks the player to guess it. The player can choose a difficulty level, which determines how many guesses are allowed. After each guess, the game indicates whether the guess is higher or lower than the selected number. A per-session high score tracks the player's best performance (fewest guesses). After the end of each round the player is asked if he wants to continue playing or quit the game.

### Key Features

-   Randomly selects a number.
-   Displays the user's highscores for each difficulty level.
-   Allows for multiple game rounds.
-   Gracefully manages input validation.

## Tech Used

-   **C#**: The primary programming language used for development.
-   **.NET 9.0**: The framework used to build and run the application.

## How to Run

1. **Clone the Repository**:

    ```bash
    git clone https://github.com/davi-job/guess_the_number.git
    cd guess_the_number
    ```

2. **Build the Project**:
   Use the following command to build the project:

    ```bash
    dotnet build
    ```

3. **Run the Application**:

    To run the application use the following command:

    ```bash
    dotnet run
    ```

4. **Select your difficulty**:
   When prompted, select the desired difficulty by entering it's respective number (1, 2, 3).

5. **Start guessing**:
   The game will start and you can start guessing.

## Project URL

[Backend Roadmap Projects](https://roadmap.sh/projects/number-guessing-game)
