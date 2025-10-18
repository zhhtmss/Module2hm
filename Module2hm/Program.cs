using System.Text;

namespace Module2hm
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Выберите задание (1-9) или 0 для выхода:");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Task1();
                }
                else if (choice == "2")
                {
                    Task2();
                }
                else if (choice == "3")
                {
                    Task3();
                }
                else if (choice == "4")
                {
                    Task4();
                }
                else if (choice == "5")
                {
                    Task5();
                }
                else if (choice == "6")
                {
                    Task6();
                }
                else if (choice == "7")
                {
                    Task7();
                }
                else if (choice == "8")
                {
                    Task8(args);
                }
                else if (choice == "9")
                {
                    Task9(args);
                }
                else if (choice == "0")
                {
                    return;
                }
                else
                {
                    Console.WriteLine("Неверный выбор!");
                }
                Console.WriteLine();
            }
        }

        //-----------
        static void Task1()
        {
            Console.WriteLine("===Task 1===");
            double[] A = new double[5];
            Console.WriteLine("Enter 5 numbers for array A: ");
            for (int i = 0; i < A.Length; i++)
            {
                Console.Write($"A[{i}] = ");
                A[i] = double.Parse(Console.ReadLine());
            }
            double[,] B = new double[3, 4];
            Random rand = new Random();
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    B[i, j] = rand.NextDouble() * 100;
                }
            }

            Console.WriteLine("\nArray A:");
            for (int i = 0; i < A.Length; i++)
            {
                Console.Write(A[i] + " ");
            }
            Console.WriteLine();

            Console.WriteLine("\nArray B:");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    Console.Write($"{B[i, j]:F2}\t");
                }
                Console.WriteLine();
            }

            double maxElement = A[0];
            double minElement = A[0];
            double sumAll = 0;
            double productAll = 1;

            for (int i = 0; i < A.Length; i++)
            {
                if (A[i] > maxElement) maxElement = A[i];
                if (A[i] < minElement) minElement = A[i];
                sumAll += A[i];
                productAll *= A[i];
            }

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if (B[i, j] > maxElement) maxElement = B[i, j];
                    if (B[i, j] < minElement) minElement = B[i, j];
                    sumAll += B[i, j];
                    productAll *= B[i, j];
                }
            }

            double sumEvenA = 0;
            for (int i = 0; i < A.Length; i++)
            {
                if (A[i] % 2 == 0)
                {
                    sumEvenA += A[i];
                }
            }

            double sumOddColumnsB = 0;
            for (int j = 0; j < 4; j++)
            {
                if (j % 2 == 0)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        sumOddColumnsB += B[i, j];
                    }
                }
            }

            Console.WriteLine($"\nResults:");
            Console.WriteLine($"Maximum element: {maxElement:F2}");
            Console.WriteLine($"Minimum element: {minElement:F2}");
            Console.WriteLine($"Total sum: {sumAll:F2}");
            Console.WriteLine($"Total product: {productAll:F2}");
            Console.WriteLine($"Sum of even elements in A: {sumEvenA:F2}");
            Console.WriteLine($"Sum of odd columns in B: {sumOddColumnsB:F2}");
        }

        //-----------
        static void Task2()
        {
            Console.WriteLine("===Task 2===");
            int[,] array = new int[5, 5];
            Random rand = new Random();

            Console.WriteLine("Array 5x5:");
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    array[i, j] = rand.Next(-100, 101);
                    Console.Write($"{array[i, j],4}");
                }
                Console.WriteLine();
            }

            int min = array[0, 0], max = array[0, 0];
            int minIndex = 0, maxIndex = 0;

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    if (array[i, j] < min)
                    {
                        min = array[i, j];
                        minIndex = i * 5 + j;
                    }
                    if (array[i, j] > max)
                    {
                        max = array[i, j];
                        maxIndex = i * 5 + j;
                    }
                }
            }

            int start = minIndex < maxIndex ? minIndex : maxIndex;
            int end = minIndex > maxIndex ? minIndex : maxIndex;
            int sumBetween = 0;

            for (int i = start + 1; i < end; i++)
            {
                int row = i / 5;
                int col = i % 5;
                sumBetween += array[row, col];
            }

            Console.WriteLine($"\nMinimum element: {min} (position {minIndex})");
            Console.WriteLine($"Maximum element: {max} (position {maxIndex})");
            Console.WriteLine($"Sum of elements between them: {sumBetween}");
        }

        //-----------
        static void Task3()
        {
            Console.WriteLine("=== Task 3 - Caesar Cipher ===");

            Console.WriteLine("Enter text to encrypt:");
            string text = Console.ReadLine();

            Console.WriteLine("Enter key (shift):");
            int shift = int.Parse(Console.ReadLine());

            string encrypted = CaesarCipher(text, shift, true);
            string decrypted = CaesarCipher(encrypted, shift, false);

            Console.WriteLine($"\nOriginal text: {text}");
            Console.WriteLine($"Encrypted: {encrypted}");
            Console.WriteLine($"Decrypted: {decrypted}");
        }

        static string CaesarCipher(string text, int shift, bool encrypt)
        {
            char[] result = new char[text.Length];

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];

                if (char.IsLetter(c))
                {
                    char offset = char.IsUpper(c) ? 'A' : 'a';
                    int currentShift = encrypt ? shift : -shift;
                    char shifted = (char)(((c - offset + currentShift + 26) % 26) + offset);
                    result[i] = shifted;
                }
                else
                {
                    result[i] = c;
                }
            }
            return new string(result);
        }

        //-----------
        static void Task4()
        {
            Console.WriteLine("=== Task 4 - Matrix Operations ===");

            double[,] matrix1 = {
            {1, 2, 3},
            {4, 5, 6},
            {7, 8, 9}
            };

            double[,] matrix2 = {
            {9, 8, 7},
            {6, 5, 4},
            {3, 2, 1}
            };

            Console.WriteLine("Matrix 1:");
            PrintMatrix(matrix1);

            Console.WriteLine("\nMatrix 2:");
            PrintMatrix(matrix2);

            double number = 2;
            double[,] multiplied = MultiplyMatrixByNumber(matrix1, number);
            Console.WriteLine($"\nMatrix 1 × {number}:");
            PrintMatrix(multiplied);

            double[,] sum = AddMatrices(matrix1, matrix2);
            Console.WriteLine("\nMatrix sum:");
            PrintMatrix(sum);

            double[,] product = MultiplyMatrices(matrix1, matrix2);
            Console.WriteLine("\nMatrix product:");
            PrintMatrix(product);
        }

        static double[,] MultiplyMatrixByNumber(double[,] matrix, double number)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            double[,] result = new double[rows, cols];

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result[i, j] = matrix[i, j] * number;

            return result;
        }

        static double[,] AddMatrices(double[,] matrix1, double[,] matrix2)
        {
            int rows = matrix1.GetLength(0);
            int cols = matrix1.GetLength(1);
            double[,] result = new double[rows, cols];

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result[i, j] = matrix1[i, j] + matrix2[i, j];

            return result;
        }

        static double[,] MultiplyMatrices(double[,] matrix1, double[,] matrix2)
        {
            int rows1 = matrix1.GetLength(0);
            int cols1 = matrix1.GetLength(1);
            int cols2 = matrix2.GetLength(1);
            double[,] result = new double[rows1, cols2];

            for (int i = 0; i < rows1; i++)
            {
                for (int j = 0; j < cols2; j++)
                {
                    result[i, j] = 0;
                    for (int k = 0; k < cols1; k++)
                    {
                        result[i, j] += matrix1[i, k] * matrix2[k, j];
                    }
                }
            }
            return result;
        }

        static void PrintMatrix(double[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"{matrix[i, j],8:F2}");
                }
                Console.WriteLine();
            }
        }

        // -----------
        static void Task5()
        {
            Console.WriteLine("=== Task 5 - Calculator ===");

            Console.WriteLine("Enter arithmetic expression (only + and -):");
            string expression = Console.ReadLine();

            try
            {
                double result = CalculateExpression(expression);
                Console.WriteLine($"Result: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        static double CalculateExpression(string expression)
        {
            expression = expression.Replace(" ", "");

            double result = 0;
            double currentNumber = 0;
            char lastOperator = '+';
            bool hasNumber = false;
            bool isNegative = false;

            for (int i = 0; i < expression.Length; i++)
            {
                char c = expression[i];

                if (char.IsDigit(c) || c == '.')
                {
                    int start = i;
                    while (i < expression.Length && (char.IsDigit(expression[i]) || expression[i] == '.'))
                    {
                        i++;
                    }
                    currentNumber = double.Parse(expression.Substring(start, i - start));
                    if (isNegative)
                    {
                        currentNumber = -currentNumber;
                        isNegative = false;
                    }
                    i--;
                    hasNumber = true;
                }
                else if (c == '+' || c == '-')
                {
                    if (hasNumber)
                    {
                        if (lastOperator == '+')
                            result += currentNumber;
                        else
                            result -= currentNumber;
                        hasNumber = false;
                    }
                    else if (c == '-')
                    {
                        isNegative = true;
                    }
                    lastOperator = c;
                }
            }

            if (hasNumber)
            {
                if (lastOperator == '+')
                    result += currentNumber;
                else
                    result -= currentNumber;
            }

            return result;
        }

        // -----------
        static void Task6()
        {
            Console.WriteLine("=== Task 6 - Change Case ===");

            Console.WriteLine("Enter text:");
            string text = Console.ReadLine();

            string result = CapitalizeSentences(text);
            Console.WriteLine($"Result:\n{result}");
        }

        static string CapitalizeSentences(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            char[] result = text.ToCharArray();
            bool newSentence = true;

            for (int i = 0; i < result.Length; i++)
            {
                if (newSentence && char.IsLetter(result[i]))
                {
                    result[i] = char.ToUpper(result[i]);
                    newSentence = false;
                }

                if (result[i] == '.' || result[i] == '!' || result[i] == '?')
                {
                    newSentence = true;
                }
            }

            return new string(result);
        }

        //-----------

        static void Task7()
        {
            Console.WriteLine("=== Task 7 - Inappropriate Words Filter ===");

            string sampleText = @"To be, or not to be, that is the question,
Whether 'tis nobler in the mind to suffer
The slings and arrows of outrageous fortune,
Or to take arms against a sea of troubles,
And by opposing end them? To die: to sleep;
No more; and by a sleep to say we end
The heart-ache and the thousand natural shocks
That flesh is heir to, 'tis a consummation
Devoutly to be wish'd. To die, to sleep";

            Console.WriteLine("Original text:");
            Console.WriteLine(sampleText);

            Console.WriteLine("\nEnter inappropriate word:");
            string forbiddenWord = Console.ReadLine();

            string filteredText = FilterText(sampleText, forbiddenWord, out int replacementsCount);

            Console.WriteLine("\nResult:");
            Console.WriteLine(filteredText);
            Console.WriteLine($"\nStatistics:\n{replacementsCount} replacements of word '{forbiddenWord}'");
        }

        static string FilterText(string text, string forbiddenWord, out int replacementsCount)
        {
            replacementsCount = 0;
            if (string.IsNullOrEmpty(forbiddenWord))
                return text;

            string[] words = text.Split(' ');
            StringBuilder result = new StringBuilder();

            for (int i = 0; i < words.Length; i++)
            {
                string word = words[i];
                string cleanWord = word.Trim().ToLower();
                string cleanForbidden = forbiddenWord.Trim().ToLower();

                char[] punctuation = { ',', '.', '!', '?', ';', ':', '\'' };
                string wordWithoutPunctuation = cleanWord.Trim(punctuation);

                if (wordWithoutPunctuation == cleanForbidden)
                {
                    string filteredWord = "";
                    for (int j = 0; j < forbiddenWord.Length; j++)
                    {
                        filteredWord += "*";
                    }

                    if (word.Length > wordWithoutPunctuation.Length)
                    {
                        filteredWord += word.Substring(wordWithoutPunctuation.Length);
                    }

                    result.Append(filteredWord);
                    replacementsCount++;
                }
                else
                {
                    result.Append(word);
                }

                if (i < words.Length - 1)
                    result.Append(" ");
            }

            return result.ToString();
        }
        //-----------

        static void Task8(string[] args)
        {
            Console.WriteLine("=== Task 8 - Caesar Cipher (Command Line) ===");

            string text;
            int shift;

            if (args.Length >= 2)
            {
                text = args[0];
                shift = int.Parse(args[1]);
            }
            else
            {
                Console.WriteLine("Enter text to encrypt:");
                text = Console.ReadLine();

                Console.WriteLine("Enter key (shift):");
                shift = int.Parse(Console.ReadLine());
            }

            string encrypted = CaesarCipher(text, shift, true);
            Console.WriteLine($"Encrypted text: {encrypted}");
        }

        //-----------

        static void Task9(string[] args)
        {
            Console.WriteLine("=== Task 9 - Matrix Multiplication (Command Line) ===");

            int rows, cols;
            double multiplier;

            if (args.Length >= 3)
            {
                rows = int.Parse(args[0]);
                cols = int.Parse(args[1]);
                multiplier = double.Parse(args[2]);
            }
            else
            {
                Console.WriteLine("Enter number of rows:");
                rows = int.Parse(Console.ReadLine());

                Console.WriteLine("Enter number of columns:");
                cols = int.Parse(Console.ReadLine());

                Console.WriteLine("Enter multiplier:");
                multiplier = double.Parse(Console.ReadLine());
            }

            double[,] matrix = new double[rows, cols];
            Random rand = new Random();

            Console.WriteLine("\nOriginal matrix:");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = rand.Next(1, 10);
                    Console.Write($"{matrix[i, j],4}");
                }
                Console.WriteLine();
            }

            double[,] result = MultiplyMatrixByNumber(matrix, multiplier);

            Console.WriteLine($"\nMatrix × {multiplier}:");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"{result[i, j],8:F2}");
                }
                Console.WriteLine();
            }
        }
    }
}
