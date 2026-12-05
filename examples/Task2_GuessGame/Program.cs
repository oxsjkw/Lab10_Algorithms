﻿Random random = new Random();
string playAgain;
do {
    int secret = random.Next(1, 101);
    int attempts = 0;
    bool guessed = false;
    Console.WriteLine("я загадал число от 1 до 100! угадывай!");
    while (!guessed) {
        Console.Write("введите ваше число: ");
        string input = Console.ReadLine();
        if (!int.TryParse(input, out int guess)) {
            Console.WriteLine("ошибка: введите целое число.");
            continue;
        }
        attempts++;
        if (guess < secret) {
            Console.WriteLine("больше");
        }
        else if (guess > secret) {
            Console.WriteLine("меньше");
        }
        else {
            guessed = true;
            Console.WriteLine($"поздравляю! вы угадали число {secret} за {attempts} попыток.");
        }
    }
    Console.Write("хотите сыграть снова? (да/нет): ");
    playAgain = Console.ReadLine();
} while (playAgain == "да" || playAgain == "Да");