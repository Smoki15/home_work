//using System;

//class Matrica()
//{
//    static void Main()
//    {
//        int rows = 4;
//        int cols = 4;

//        int[,] matrix = new int[rows, cols];
//        Random rand = new Random();

//        // 1
//        for (int i = 0; i < rows; i++)
//        {
//            for (int j = 0; j < cols; j++)
//            {
//                matrix[i, j] = rand.Next(1, 10);
//            }
//        }

//        Console.WriteLine("Matrix:");
//        for(int i = 0; i < rows; i++)
//        {             
//            for(int j = 0; j < cols; j++)
//            {
//                Console.Write(matrix[i, j] + " ");
//            }
//            Console.WriteLine();
//        }

//        // 2
//        int Suma = 0;
//        Console.WriteLine("General diagonal: ");

//        for(int i = 0; i < rows; i++)
//        {
//            for(int j = 0; j < cols; j++)
//            {
//                if( i == j)
//                {
//                    Console.ForegroundColor = ConsoleColor.Blue;
//                    Console.Write(matrix[i, j] + "\t");
//                    Console.ResetColor();
//                    Suma += matrix[i, j];
//                }
//                else
//                {
//                    Console.Write(matrix[i, j] + "\t");
//                }
//            }
//            Console.WriteLine();
//        }

//        // 3
//        int[,] transposed = new int[cols, rows];

//        for(int i = 0; i < rows; i++)
//        {
//            for(int j = 0; j < cols; j++)
//            {
//                transposed[j, i] = matrix[i, j];
//            }
//        }

//        Console.WriteLine("Transportirovannaya matrica: ");
//        for (int i = 0; i < cols; i++)
//        {
//            for (int j = 0; j < rows; j++)
//            {
//                Console.Write(transposed[i, j] + "\t");
//            }
//            Console.WriteLine();
//        }

//        // 4
//        int cols_1 = 0;
//        int cols_2 = 2;

//        for(int i = 0; i < rows; i++)
//        {
//            int temp = matrix[i, cols_1];
//            matrix[i, cols_2] = matrix[i, cols_2];
//            matrix[i, cols_2] = temp;
//        }

//        Console.WriteLine("\n Posle obmena stolbcov 1 i 3: ");
//        for(int i = 0; i < rows; i++)
//        {
//            for(int j = 0; j < cols; j++)
//            {
//                Console.Write(matrix[i, j] + "\t");
//            }
//            Console.WriteLine();
//        }

//        // 5
//        int rows_1 = 1;
//        int rows_2 = 3;

//        for(int j = 0; j < cols; j++)
//        {
//            int temp = matrix[rows_1, j];
//            matrix[rows_1, j] = matrix[rows_2, j];
//            matrix[rows_2, j] = temp;
//        }

//        Console.WriteLine("\n Posle obmena strok 2 i 4: ");
//        for(int i = 0; i < rows; i++)
//        {
//            for(int j = 0; j < cols; j++)
//            {
//                Console.Write(matrix[i, j] + "\t");
//            }
//            Console.WriteLine();
//        }
//    }
//}