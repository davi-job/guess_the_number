// Attempts
Dictionary<string, int> difficultyMap = new()
{
    { "easy", 10 },
    { "medium", 7 },
    { "hard", 5 }
};

// Highscores
Dictionary<string, int> highScores = new()
{
    { "easy", 100 },
    { "medium", 100 },
    { "hard", 100 }
};

bool playing = true;

do
{
    int difficulty;

    Console.Clear();
    Console.WriteLine("Welcome to 'Guess the Number'\n");

    Console.WriteLine("Select the difficulty level: ");
    Console.WriteLine(@$"    1. Easy ({difficultyMap["easy"]} chances)
    2. Medium ({difficultyMap["medium"]} chances)
    3. Hard ({difficultyMap["hard"]} chances.)");
    Console.WriteLine();

    difficulty = GetValidIntegerInput(requestMessage: "Enter your choice: ", bounds: new Tuple<int, int>(1, 3));
    string difficultyName = difficultyMap.Keys.ToArray()[difficulty - 1];
    int maxGuesses = difficultyMap[difficultyName];

    Console.Clear();
    Console.WriteLine("I'm thinking of a number between 1 and 100.");
    Console.WriteLine($"You have {maxGuesses} chances to guess the correct number.");
    Console.WriteLine(highScores[difficultyName] < 100 ? $"Current highscore: {highScores[difficultyName]} ({difficultyName})\n" : "");

    Console.WriteLine("Let's start!\n");

    Random numberGenerator = new();
    int selectedNumber = numberGenerator.Next(1, 101);

    int guessIndex = 1;
    bool guessedCorrectly = false;

    do
    {
        if (guessIndex > maxGuesses)
        {
            Console.Clear();
            Console.WriteLine($"Stop! You guessed {maxGuesses} times and ran out of attempts.");
            Console.WriteLine($"The number was {selectedNumber}.\n");
            Console.WriteLine("Don't give up, try again!\n");
            break;
        }

        Console.Write("Enter your guess: ");
        int userGuess = GetValidIntegerInput(bounds: new Tuple<int, int>(1, 100));

        if (userGuess > selectedNumber)
            Console.WriteLine($"Incorrect! The number is LOWER than {userGuess}");

        else if (userGuess < selectedNumber)
            Console.WriteLine($"Incorrect! The number is HIGHER than {userGuess}");

        else
        {
            Console.Clear();
            Console.WriteLine($"Congratulations! You guessed the correct number in {guessIndex} attempts!");

            // Update the current difficulty highscore
            highScores[difficultyName] = highScores[difficultyName] > guessIndex ? guessIndex : highScores[difficultyName];

            guessedCorrectly = true;
        }

        guessIndex++;
        Console.WriteLine();

    } while (!guessedCorrectly);

    Console.WriteLine(@"Do you wanna play again?
    1. Yes
    2. No");
    Console.WriteLine();

    playing = GetValidIntegerInput(requestMessage: "Enter your choice: ", bounds: new Tuple<int, int>(1, 2)) == 1;
} while (playing);

static int GetValidIntegerInput(string requestMessage = "", string failureMessage = "Invalid value, the input should be an integer number.", Tuple<int, int>? bounds = null)
{
    int inputResult;
    bool validInput = false;

    (int, int) cursorPosition = Console.GetCursorPosition();

    do
    {
        Console.Write(requestMessage);
        string? readResult = Console.ReadLine();

        if (!int.TryParse(readResult, out inputResult))
        {
            Console.SetCursorPosition(cursorPosition.Item1, cursorPosition.Item2);
            ClearFromCursor(cursorPosition);

            Console.WriteLine($"\n\n{failureMessage}");
            Console.WriteLine("Try again");

            Console.SetCursorPosition(cursorPosition.Item1, cursorPosition.Item2);
            continue;
        }

        if (bounds == null)
            break;

        if (inputResult < bounds?.Item1 || inputResult > bounds?.Item2)
        {
            Console.SetCursorPosition(cursorPosition.Item1, cursorPosition.Item2);
            ClearFromCursor(cursorPosition);

            Console.WriteLine("\n\nThe value is outside the permitted bounds.");
            Console.WriteLine("Try again");

            Console.SetCursorPosition(cursorPosition.Item1, cursorPosition.Item2);
            continue;
        }

        validInput = true;

    } while (!validInput);

    ClearFromCursor(Console.GetCursorPosition());
    return inputResult;
}

static void ClearFromCursor((int, int) cursorPosition)
{
    int clearLength = Console.WindowWidth - cursorPosition.Item1;

    if (clearLength > 0)
        Console.Write(new string(' ', clearLength));

    int currentRow = cursorPosition.Item2;

    while (currentRow < Console.WindowHeight - 1)
    {
        currentRow++;
        Console.SetCursorPosition(0, currentRow);
        Console.Write(new string(' ', Console.WindowWidth));
    }

    Console.SetCursorPosition(cursorPosition.Item1, cursorPosition.Item2);
}