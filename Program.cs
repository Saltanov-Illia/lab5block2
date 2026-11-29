using System;

namespace Lab5_Variant38
{
    class Program
    {
        static void Main()
        {
            string[] coordsStr = Console.ReadLine().Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            long[] points = new long[coordsStr.Length];
            for (int i = 0; i < points.Length; i++)
            {
                points[i] = long.Parse(coordsStr[i]);
            }

            long L = long.Parse(Console.ReadLine().Trim());

            BubbleSort(points);

            int roofsCount = CountMinRoofs(points, L);

            Console.WriteLine(roofsCount);
        }

        static void BubbleSort(long[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                bool swapped = false;
                for (int j = 0; j < arr.Length - 1 - i; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        long temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                        swapped = true;
                    }
                }
                if (!swapped) break;
            }
        }

        static int CountMinRoofs(long[] sortedPoints, long L)
        {
            if (sortedPoints.Length == 0) return 0;

            int roofs = 0;
            int i = 0;

            while (i < sortedPoints.Length)
            {
                long startPoint = sortedPoints[i];
                roofs++;
                long maxCoveredCoord = startPoint + L - 1;

                while (i < sortedPoints.Length && sortedPoints[i] <= maxCoveredCoord)
                {
                    i++;
                }
            }

            return roofs;
        }
    }
}