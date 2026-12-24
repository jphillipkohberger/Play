using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;



class Result
{
    /**
     * returns the Maximum Hour Glass Sum
     */
    public static int maximumHourglassSum(List<List<int>> a)
    {
        // declare variables
        int i, j;

        // create new list
        List<int> hourGlassSums = new();

        // iterate throw rows
        for (i = 0; i < a.Count(); i++)
        {
            // 4 is max number of rows
            if (i == 4) break;

            // iterate through columns
            for (j = 0; j < a.Count(); j++)
            {
                // 4 is max number of columns
                if (j == 4) break;

                // calculation of sum added to list
                hourGlassSums.Add(

                       // in Hour Glass format
                       a[i][j]   +   a[i][j + 1]    +  a[i][j + 2]

                                + a[i + 1][j + 1]

                    + a[i + 2][j] + a[i + 2][j + 1] + a[i + 2][j + 2]

                );
            }
        }

        return hourGlassSums.Max();
    }

    public static List<int> DynamicArray(int n, List<List<int>> queries)
    {
        int i, j, lastAnswer, idx;

        lastAnswer = 0;

        // create a 2 dimensional array 
        // with n empty arrays
        // all zero-indexed
        List<List<int>> arr = [];
        for(i = 0; i < n; i++)
        {
            arr.Add(new List<int>());
        }

        // Declare a 2 - dimensional array, arr , with n empty arrays, all zero-indexed.
        // Declare an integer, lastAnswer , and initialize it to 0.

        //1. Query 1 x y
        //    Compute idx = x ^ lastAnswer
        //    Append the integer y to arr[idx]

        //2. Query 2 x y
        //    Compute idx = x ^ lastAnswer
        //    Set lastAnswer = arr[idx][y % size(arr[idx])]
        //    Store the new value of lastAnswer in an answers array

        //Here’s the key point:
        //The first number in each query(1 or 2) tells you what kind of operation to do.
        //The second number(x) is only used to calculate the index into arr.
        //Only the third number(y) in a Type 1 query is actually appended.


        List<int> answers = new();
        for (i = 0; i < queries.Count(); i++)
        {
            idx = (queries[i][1] ^ lastAnswer) % n;

            if(queries[i][0] == 1) arr[idx].Add(queries[i][2]);

            if (queries[i][0] == 2)
            {
                lastAnswer = arr[idx][queries[i][2] % arr[idx].Count()];
                answers.Add(lastAnswer);
            }
            
            Console.WriteLine("\n");
        }

        return answers;
    }

    public static long ArrayManipulationParallel(int n, List<List<int>> queries)
    {
        // return max long
        long max = 0;

        // for loop control variables
        int i = 0, j = 0;

        unsafe
        {
            fixed (byte* managedMemory = new byte[(n - 1) * sizeof(long)]) 
            {
                // iterate through all queries
                for (i = 0; i < queries.Count(); i++)
                {
                    for (j = ((queries[i][0] - 1) * sizeof(long)); j <= ((queries[i][1] - 1) * sizeof(long)); j += sizeof(long))
                    {
                        *(long*)(managedMemory + j) += (long)queries[i][2];

                        if (*(long*)(managedMemory + j) > max) 
                        {
                            max = *(long*)(managedMemory + j);
                        }
                    }
                }
            }
        }
        return max;
    }

    class SinglyLinkedListNode
    {
        public int data;
        public SinglyLinkedListNode next;

        public SinglyLinkedListNode(int nodeData)
        {
            this.data = nodeData;
            this.next = null;
        }
    }

    class SinglyLinkedList
    {
        public SinglyLinkedListNode head;
        public SinglyLinkedListNode tail;

        public SinglyLinkedList()
        {
            this.head = null;
            this.tail = null;
        }

        public void InsertNode(int nodeData)
        {
            SinglyLinkedListNode node = new SinglyLinkedListNode(nodeData);

            if (this.head == null)
            {
                this.head = node;
            }
            else
            {
                this.tail.next = node;
            }

            this.tail = node;
        }

        public void PrintLinkedList()
        {
            var current = this.head;
            while (current != null)
            {
                Console.WriteLine("Built In Print: " + current.data);
                current = current.next;
            }
        }
    }

    static void PrintLinkedList(SinglyLinkedListNode head)
    {
        var current = head;
        while (current != null)
        {
            Console.WriteLine(current.data);
            current = current.next;
        }
    }

    static void PrintLinkedListReverse(SinglyLinkedListNode head)
    {
        var current = head;
        List<int> tempContainerLinkedList = new List<int>();
        while (current != null)
        {
            tempContainerLinkedList.Add(current.data);
            current = current.next;
        }

        int originalCount = tempContainerLinkedList.Count() - 1;

        while (tempContainerLinkedList.Count() > 0)
        {
            int lastItem = tempContainerLinkedList.Last();
            tempContainerLinkedList.RemoveAt(originalCount--);
            Console.WriteLine(lastItem.ToString());
        }
    }

    static void LinkedListReverse(SinglyLinkedListNode head)
    {
        var current = head;
        List<int> tempContainerLinkedList = new List<int>();
        while (current != null)
        {
            tempContainerLinkedList.Add(current.data);
            current = current.next;
        }

        int originalCount = tempContainerLinkedList.Count() - 1;

        while (tempContainerLinkedList.Count() > 0)
        {
            int lastItem = tempContainerLinkedList.Last();
            tempContainerLinkedList.RemoveAt(originalCount--);
            Console.WriteLine(lastItem.ToString());
        }
    }

    public static void PlusMinus(List<int> arr)
    {
        int count = arr.Count(), next = 0, counter = 0, i = 0, current = 0;
        List<KeyValuePair<string,double>> ratios = new();
        double ratio;
        arr.Sort();

        for (i = 0; i < count; i++)
        {
            current = arr[i];
            // if its not the last item we want to know 
            // what the next item in the sorted list is
            if (i != (count - 1))
            {
                next = arr[i + 1];
            }

            if (current < 0)
            {
                // if it is the last item increment counter - if its a new number
                // the ratio will be 1/count - if its a continuation of a number
                // increment counter to reflect the last instance becausse we will 
                // break after this if statement
                // IF ITS NEGATIVE AND LAST ITERATION COUNT ONCE MORE ADD RATIO TO PRINT STRUCT
                if (i == (count - 1))
                {
                    counter++;
                    ratio = (double)((double)counter / (double)count);
                    ratios.Add(new KeyValuePair<string,double>("Negative", ratio));
                    counter = 0;
                    break;
                }

                // if the current item is not equal to the next item in a sorted array
                // this indicates a change in value increment counter to reflect last
                // instance of a set of same values
                // IF ITS NEGATIVE AND NEXT ITERATION ZERO COUNT ONCE MORE ADD RATIO TO PRINT STRUCT
                if (next == 0 || next > 0)
                {
                    counter++;
                    ratio = (double)((double)counter / (double)count);
                    ratios.Add(new KeyValuePair<string, double>("Negative", ratio));
                    counter = 0;
                    continue;
                }

                // we have identified the two instances are not in a continuation
                // of the same value - 1 is the last element we wont reach this
                // far in that case, we increment one last time, calculate and leave the loop - 
                // 2 is an identification that the next element in the sorted
                // array is different than the current, we increment, calculate and move on
                // skipping this incrementation
                // IF ITS NEGATIVE, NOT LAST ITERATION, NEXT NOT ZERO AND NOT POSITIVE, COUNT ONCE MORE
                counter++;
            }

            if (current == 0)
            {
                // if it is the last item increment counter - if its a new number
                // the ratio will be 1/count - if its a continuation of a number
                // increment counter to reflect the last instance becausse we will 
                // break after this if statement
                // IF ITS 0 AND LAST ITERATION COUNT ONCE MORE ADD RATIO TO PRINT STRUCT
                if (i == (count - 1))
                {
                    counter++;
                    ratio = (double)((double)counter / (double)count);
                    ratios.Add(new KeyValuePair<string, double>("Zero", ratio));
                    counter = 0;
                    break;
                }

                // if the current item is not equal to the next item in a sorted array
                // this indicates a change in value increment counter to reflect last
                // instance of a set of same values
                // IF ITS 0 AND NEXT ITERATION POSITIVE COUNT ONCE MORE ADD RATIO TO PRINT STRUCT
                if (next > 0)
                {
                    counter++;
                    ratio = (double)((double)counter / (double)count);
                    ratios.Add(new KeyValuePair<string, double>("Zero", ratio));
                    counter = 0;
                    continue;
                }

                // we have identified the two instances are not in a continuation
                // of the same value - 1 is the last element we wont reach this
                // far in that case, we increment one last time, calculate and leave the loop - 
                // 2 is an identification that the next element in the sorted
                // array is different than the current, we increment, calculate and move on
                // skipping this incrementation
                // IF ITS ZERO AND NOT LAST ITERATION AND NEXT NOT POSITIVE COUNT ONCE MORE
                counter++;
            }

            if (current > 0)
            {
                // if it is the last item increment counter - if its a new number
                // the ratio will be 1/count - if its a continuation of a number
                // increment counter to reflect the last instance becausse we will 
                // break after this if statement
                if (i == (count - 1))
                {
                    counter++;
                    ratio = (double)((double)counter / (double)count);
                    ratios.Add(new KeyValuePair<string, double>("Positive", ratio));
                    counter = 0;
                    break;
                }

                // we have identified the two instances are not in a continuation
                // of the same value - 1 is the last element we wont reach this
                // far in that case, we increment one last time, calculate and leave the loop - 
                // 2 is an identification that the next element in the sorted
                // array is different than the current, we increment, calculate and move on
                // skipping this incrementation
                counter++;
            }

            
        }

        //ratios.Sort();
        //ratios.Reverse(); 

        if(ratios.Count() == 1)
        {
            if (ratios[0].Key == "Negative")
            {
                ratios.Add(new KeyValuePair<string, double>("Zero", 0));
                ratios.Add(new KeyValuePair<string, double>("Positive", 0));
            }
            if (ratios[0].Key == "Zero")
            {
                ratios.Add(new KeyValuePair<string, double>("Negative", 0));
                ratios.Add(new KeyValuePair<string, double>("Positive", 0));
            }
            if (ratios[0].Key == "Positive")
            {
                ratios.Add(new KeyValuePair<string, double>("Zero", 0));
                ratios.Add(new KeyValuePair<string, double>("Negative", 0));
            }
        }

    List<KeyValuePair<string, double>> ratiosForPrint = new List<KeyValuePair<string, double>>();


        bool found = false;
        List<string> labels = ["Positive", "Negative", "Zero"];
        for (int j = 0; j < labels.Count(); j++)
        {
            found = false;
            for (i = 0; i < ratios.Count(); i++)
            {
                if (labels[j] == ratios[i].Key)
                {
                    ratiosForPrint.Add(new KeyValuePair<string, double>(labels[j], ratios[i].Value));
                    found = true; break;
                }
            }
            if (found == false)
            {
                ratiosForPrint.Add(new KeyValuePair<string,double>(labels[j], 0));
            }

        }

        for (i = 0; i < ratiosForPrint.Count(); i++)
        {
            Console.WriteLine(string.Format(ratiosForPrint[i].Value.ToString("0.000000"), "F6"));
        }
    }

    public static long AVeryBigSum(List<long> ar)
    {
        return (long)ar.Sum();
    }

    /**
     * List<List<int>> arr = [
            [11, 2, 7,  4],
            [4,  5, 5,  6],
            [10, 8, 11,-12],
            [18, 5, 14,-28]
        ];
    */

    public static int DiagonalDifferenceCheck(List<List<int>> arr)
    {
        if (arr.Count() < 1 ) { return 0; }
        if (arr.Count() != arr[0].Count()) { return 0; }

        int absSumLeftToRight = 0, absSumRightToLeft = 0, rightToLeft = arr.Count() - 1,
            thisRow = 0, thisColumn = 0, nextColumn = 0, nextRow = 0;

        int i = 0;

        while (thisRow < arr.Count())
        {       
            thisColumn = 0;
            while (thisColumn < arr[thisRow].Count()) 
            {
                if(thisRow == thisColumn)
                {
                    absSumLeftToRight += arr[thisRow][thisColumn];
                }
                thisColumn++;
            }
            thisRow++;
        }

        thisRow = arr.Count() - 1;
        while (thisRow >= 0)
        {
            thisColumn = 0;
            while (thisColumn < arr[thisRow].Count())
            {
                if(thisRow ==  arr[thisRow].Count() - 1 && thisColumn == 0)
                {
                    absSumRightToLeft += arr[thisRow][thisColumn];
                    nextRow = thisRow - 1;
                    nextColumn = thisColumn + 1;
                    break;
                }
                if(thisRow == nextRow && thisColumn == nextColumn)
                {
                    absSumRightToLeft += arr[thisRow][thisColumn];
                    nextRow = thisRow - 1;
                    nextColumn = thisColumn + 1;
                    break;
                }
                thisColumn++;
            }
            thisRow--;
        }

        return Math.Abs(absSumLeftToRight - absSumRightToLeft);
    }

    public static int DiagonalDifference(List<List<int>> arr)
    {
        int absSumLeftToRight = 0, absSumRightToLeft = 0, leftToRight = 0, rightToLeft = arr.Count() - 1, 
            thisRow = 0, lastRow = 0, thisColumn = 0, lastColumn = 0, i = 0, j = 0;

        for(i = 0; i < arr.Count(); i++)
        {
            thisRow = i;
            for (j = 0; j < arr[i].Count(); j++)
            {
                thisColumn = j;
                if(thisColumn == 0 && thisRow == 0)
                {
                    absSumLeftToRight += (arr[i][j]);
                    lastColumn = j;
                    break;
                }

                if (thisColumn == arr[i].Count() - 1 && i == arr.Count() - 1)
                {
                    absSumLeftToRight += (arr[i][j]);
                    lastColumn = j;
                    break;
                }

                if (thisColumn == lastColumn + 1)
                {
                    absSumLeftToRight += (arr[i][j]);
                    lastColumn = j;
                    break;
                }
            }
            
        }

        for (i = 0; i < arr.Count(); i++)
        {
            thisRow = i;
            for (j = arr[i].Count() - 1; j >= 0; --j)
            {
                thisColumn = j;
                if (thisColumn == arr[i].Count() - 1 && thisRow == 0)
                {
                    absSumRightToLeft += (arr[i][j]);
                    lastColumn = j;
                    break;
                }

                if (thisColumn == 0 && thisRow == arr.Count() - 1)
                {
                    absSumRightToLeft += (arr[i][j]);
                    lastColumn = j;
                    break;
                }

                if (thisColumn == lastColumn - 1)
                {
                    absSumRightToLeft += (arr[i][j]);
                    lastColumn = j;
                    break;
                }
            }
        }

        return Math.Abs(absSumLeftToRight - absSumRightToLeft);
    }

    public static long ArrayManipulation(int n, List<List<int>> queries)
    {
        // return max long
        long max = 0;
        long[] a;

        // initialized 0 indexed array
        a = new long[n];

        // for loop control variables
        int i = 0, j = 0, start = 0, end = 0;

        var quizzyMax = queries.AsParallel().Select((List<int> query, int i) =>
        {
            start = queries[i][0] - 1;
            end = queries[i][1] - 1;

            // add queries[i][2] to a[i]
            for (j = (queries[i][0] - 1); j <= (queries[i][1] - 1); j++) a[j] += queries[i][2];

            return query;
        }).ToList();

        return a.Max();
    }

    public static void StaircaseCheck(int n)
    {
        int i = 0, j = 0, k = 0, l = 0, tracker = 0;

        string buffer = "";

        tracker = n;
        List<List<string>> arr = new();
        while (i < n) 
        {
            List<string> strList = Enumerable.Repeat("#", tracker).ToList();
            int difference = n - strList.Count();
            k = 0;
            for (k = 0; k < difference; k++)
            {
                strList.Insert(0, " "); 
            }
            arr.Add(strList);
            i++;
            tracker--;
        }

        i = n - 1;
        j = 0;
        while (i >= 0) {
            buffer = "";
            j = 0;
            while (j < arr[i].Count()) 
            {
                buffer += arr[i][j];
                j++;
            }
            Console.WriteLine(buffer);
            i--;
        }
    }
        
    public static void Staircase(int n)
    {
        int absSumLeftToRight = 0, absSumRightToLeft = 0, leftToRight = 0, rightToLeft = n - 1,
            thisRow = 0, lastRow = 0, thisColumn = 0, lastColumn = 0, i = 0, j = 0;

        string writer = "";

        bool written = false;

        List<List<string>> arr = new();

        for(i = 0; i < n; i++)
        {
            arr.Add(new List<string>());
            for(j = 0; j < n; j++)
            {
                arr[i].Add("#");
            }
        }

        for (i = 0; i < n; i++)
        {
            for (j = 0; j < n; j++)
            {
                writer += arr[i][j] + " ";
            }
            Console.WriteLine(writer);
            writer = "";
        }

        Console.WriteLine("");

        Console.WriteLine("");

        for (i = 0; i < arr.Count(); i++)
        {
            thisRow = i;
            for (j = 0; j < arr[i].Count(); j++)
            {
                thisColumn = j;
                // first row, first column
                if (thisColumn == 0 && thisRow == 0)
                {
                    writer += "#";
                    lastColumn = j;
                    lastRow = i;
                    written = true;
                }

                // last row, last column
                if (thisColumn == arr[i].Count() - 1 && thisRow == arr.Count() - 1)
                {
                    writer += "#";
                    lastColumn = j;
                    lastRow = i;
                    written = true;
                }

                //  one column to the right from last position, one row to the bottom from the last position
                if (written == false && thisColumn == lastColumn + 1 && thisRow == lastRow + 1)
                {
                    writer += "#";
                    lastRow = i;
                    lastColumn = j;
                    written = true;
                }

                // thisColumn is greater than the diagonal cutoff
                if (written == false && thisColumn <= lastColumn + 1 && thisRow == lastRow + 1)
                {
                    writer = "#" + writer;
                    written = true;
                }

                // if nothing has been written and the current iteration is less than current row column count
                if (written == false && j < arr[i].Count())
                {
                    writer += " ";
                    written = true;
                }

                written = false;

            }
            Console.WriteLine(writer);
            writer = "";

        }


        for (i = 0; i < arr.Count(); i++)
        {
            thisRow = i;
            for (j = arr[i].Count() - 1; j >= 0; --j)
            {
                thisColumn = j;
                // last column, first row
                if (thisColumn == arr[i].Count() - 1 && thisRow == 0)
                {
                    writer = "#";
                    lastColumn = j;
                    lastRow = i;
                    written = true;
                }

                // last row, first column
                if (thisRow == arr.Count() - 1 && thisColumn == 0)
                {
                    writer = "#" + writer;
                    lastColumn = j;
                    lastRow = i;
                    written = true;
                    writer = writer.Trim();
                }

                //  one column to the left from last position, one row to the bottom from the last position
                if (written == false && thisColumn == lastColumn - 1 && thisRow == lastRow + 1)
                {
                    writer = "#" + writer;
                    lastRow = i;
                    lastColumn = j;
                    written = true;
                }

                // thisColumn is less than the diagonal cutoff
                if (written == false && thisColumn >= lastColumn - 1 && thisRow == lastRow + 1)
                {
                    writer = "#" + writer;
                    written = true;
                }

                // if nothing has been written and the current iteration is greater than current row column count
                if (written == false && j >= 0)
                {
                    writer = " " + writer;
                    written = true;
                }

                written = false;

            }
            Console.WriteLine(writer);
            writer = "";

        }
    }

    public static void MiniMaxSum(List<int> arr)
    {
        int i = 0, j = 0;
        long sum = 0, min = 0, max = 0;

        List<long> sums = new();

        for (i = 0; i < arr.Count(); i++)
        {
            sum = 0;
            for (j = 0; j < arr.Count(); j++)
            {
                if(arr[i] == arr[j] && i == j)
                {
                    continue;
                }
                sum += arr[j];
            }
            sums.Add(sum);
        }

        min = (long)sums.Min();
        max = (long)sums.Max();

        Console.WriteLine(min.ToString() + " " + max.ToString());

        string writer = "";
    }

    public static int BirthdayCakeCandles(List<int> candles)
    {
        int i = 0, count = 0, last = 0;

        candles = candles.OrderByDescending(n => n).ToList();

        for (i = 0; i < candles.Count(); i++)
        {
            if(i != 0 && last != candles[i])
            {
                break;
            }

            count++;

            last = candles[i];
        }

        return count;
    }

    public static string TimeConversion(string s)
    {
        return DateTime.ParseExact(s, "hh:mm:sstt", System.Globalization.CultureInfo.InvariantCulture).ToString("HH:mm:ss");
    }

    public static List<int> GradingStudents(List<int> grades)
    {
        int i = 0;

        for(i = 0; i < grades.Count; i++)
        {
            if(grades[i] < 38)
            {
                continue;
            }

            if (((grades[i] + 2) % 5 == 0))
            {
                grades[i] += 2;
            }

            if (((grades[i] + 1) % 5 == 0))
            {
                grades[i] += 1;
            }
        }

        return grades;
    }

    public static string GliderExam(int N, int M, int X)
    {
        // GOLD = 1, SILVER = 0
        // X is position of GOLD in keys list
        // M is number of tries for GOLD
        // N is number of keys

        // if position of GOLD is greater than size of keys return
        if (X > N - 1) return "";

        // initialize all elements to silver in keys list
        List<int> keys = new List<int>(new int[N]);
        // set position of gold in keys list
        keys[X] = 1;

        List<string> players = new List<string>(["HARRY", "STEVE"]);

        int i = 0, j = 0, k =0, start = 0, end = 0;

        bool found = false, playerTurnEvenOdd = true;

        string playersTurn = "HARRY";

        // continue loop perpetually until one player wins
        while(found == false)
        {
            // alternate turns between STEVE and HARRY
            if(k % 2 == 0 || k == 0)
            {
                playersTurn = players[0];
            }
            else
            {
                playersTurn = players[1];
            }

            start = i;
            end = start + M;

            // each turn consists of M consecutive tries
            for (j = start; j <= end; j++)
            {
                if (j == X)
                {
                    return playersTurn;
                }

                if (j == M)
                {
                    break;
                }
            }

            // odd increement that both had chance once
            if(k % 2 != 0)
            {
                i++;
            }
            k++;
        }

        return "";
    }

    /*
     * Write a function that takes an integer as input, and returns the 
     * number of bits that are equal to one in the binary representation 
     * of that number. You can guarantee that input is non-negative.
     * Example: The binary representation of 1234 is 10011010010, 
     * so the function should return 5 in this case
    **/

    public static int BitsEqualToOne(int number)
    {
        if (number <= 0) return 0;

        int returnNumber = 0;
        string numberBinaryAsString = Convert.ToString(number, 2);
        char localNumberBinaryAsChar;
        string localNumberBinaryAsString = "";
        for (int i = 0; i < numberBinaryAsString.Length; i++)
        {
            localNumberBinaryAsChar = numberBinaryAsString[i];
            localNumberBinaryAsString = localNumberBinaryAsChar.ToString();
            if (localNumberBinaryAsString.Equals("1"))
            {
                returnNumber++;
            }
        }

        Console.WriteLine("Number: " + number.ToString() + " Converted: " + numberBinaryAsString + " Number of Bits equal to 1: " + returnNumber.ToString());
        return 0;
    }

    static int SolveMeFirst(int a, int b)
    {
        if (a >= 1 && b >= 1 && a <= 1000 && b <= 1000)
        {
            return a + b;
        }
        return 0;   
    }

    public static List<int> CompareTriplets(List<int> a, List<int> b)
    {
        int alice = 0, bob = 0;

        for (int i = 0; i < a.Count(); i++)
        {
            if (a[i] > b[i])
            {
                alice++;
            }

            if (a[i] < b[i])
            {
                bob++;
            }

            // moot point
            if (a[i] == b[i])
            {
                continue;
            }
        }
        Console.WriteLine("Alice: " + alice + " Bob: " + bob);
        return [alice, bob];
    }

    /**
     *
     * The function accepts following parameters:
     *  1. INTEGER s
     *  2. INTEGER t
     *  3. INTEGER a
     *  4. INTEGER b
     *  5. INTEGER_ARRAY apples
     *  6. INTEGER_ARRAY oranges
     **/

    public static void CountApplesAndOranges(int s, int t, int a, int b, List<int> apples, List<int> oranges)
    {
        int i;

        i = 0;
        List<int> applesSum = new List<int>();
        while (i < apples.Count())
        {
            if ((a + apples[i]) >= s && (a + apples[i]) <= t) applesSum.Add(a + apples[i]);
            i++;
        }

        i = 0;
        List<int> orangesSum = new List<int>();
        while (i < oranges.Count())
        {
            if ((b + oranges[i]) >= s && (b + oranges[i]) <= t) orangesSum.Add(b + oranges[i]);
            i++;
        }
        Console.WriteLine(applesSum.Count());
        Console.WriteLine(orangesSum.Count());
    }

    /*
     * Complete the 'kangaroo' function below.
     *
     * The function is expected to return a STRING.
     * The function accepts following parameters:
     *  1. INTEGER x1
     *  2. INTEGER v1
     *  3. INTEGER x2
     *  4. INTEGER v2
     */

    public static string Kangaroo(int x1, int v1, int x2, int v2)
    {
        if (x1 < x2 && x2 <= 10000) { return "NO"; }

        foreach (int i in (new List<int> { x1, v1, x2, v2 }))
        {
            if(i > 10000) { return "NO"; }
        }


        int positionOneKangaroo = x1;
        int positionTwoKangaroo = x2;

        while (positionOneKangaroo != positionTwoKangaroo)
        {
            
            positionOneKangaroo += v1;
            positionTwoKangaroo += v2;

            if (positionOneKangaroo >= int.MaxValue || positionTwoKangaroo >= int.MaxValue)
            {
                return "NO";
            }

            if (positionOneKangaroo == positionTwoKangaroo)
            {
                return "YES";
            }

            /**
             *  35 MBs - set low benchmark
             */

            long memoryLimitBytes = 35 * 1024 * 1024;
            long currentMemory = System.Diagnostics.Process.GetCurrentProcess().WorkingSet64;

            if (currentMemory > memoryLimitBytes)
            {
                return "NO";
            }

            long peakMemory = System.Diagnostics.Process.GetCurrentProcess().PeakWorkingSet64;
            if (peakMemory > memoryLimitBytes)
            {
                return "NO";
            }

        }
        return "NO";
    }

//    Here’s a clear, step-by-step explanation of what that statement means and **why the answer is 4, 8, and 16**.

//---

//### Step 1: Understand the condition

//We are looking for numbers that satisfy** two rules**:

//1. **Each element of set A divides the number evenly**
//   → The number must be a** multiple of every number in A**.

//2. **The number divides each element of set B evenly**
//   → The number must be a** factor of every number in B**.

//---

//### Step 2: Apply the first rule (multiples of A)

//From the text, set** A = { 2, 4 }**.

//Numbers that are divisible by** both 2 and 4** are:

//* 4, 8, 12, 16, 20, …

//So possible candidates are:

//> **4, 8, 12, 16, …**

//---

//### Step 3: Apply the second rule (factors of B)

//From the text, set** B = { 16, 32, 96 }**.

//Numbers that divide** all** of these evenly are:

//* 1, 2, 4, 8, 16

//---

//### Step 4: Find the overlap

//Now we take the numbers that appear in **both lists**:

//* Multiples of {2,4}: **4, 8, 12, 16**
//* Factors of {16,32,96}: **1, 2, 4, 8, 16**

//**Common values:**

//> **4, 8, 16**

//---

//### Step 5: Final conclusion

//✔ **4, 8, and 16** are the **only** numbers that:

//* are divisible by** every element of A**, and
//* divide **every element of B** evenly.

//That’s why the statement concludes:

//> **4, 8, and 16 are the only three numbers** for which each element of A is a factor and each is a factor of all elements of B.

//---

//If you’d like, I can also explain this using **LCM and GCD** (the formal math method).


    public static int GetTotalX(List<int> a, List<int> b)
    {
        int i, j, multiplier = 0, GCD = 0;

        List<int> multiples = new List<int>();

        int limit = b.Max();

        for (i = 0; i < a.Count(); i++)
        {
            Console.WriteLine("" + a[i]);
        }

        //for(i = 0; i < a.Count(); i++)
        //{
        //    for (j = 1; j * multiplier <= limit; j++)
        //    {
        //        GCD = j * multiplier;
        //        multiples.Add(GCD);
        //    }
        //}

        return 0;
    }

    public static int InsertNodeAtTail()
    {
        return 0;
    }

    public static int[] InvertArray(int[] values)
    {
        // Write your code here.
        Console.WriteLine("INVERTING ARRAY 1 \n\n\n\n\n");

        int[] invertedValues = values.Select(n => n * -1).ToArray();

        Console.WriteLine(invertedValues);

        return invertedValues;
    }

    public static int[] InvertArrayX(int[] values)
    {
        // Write your code here.
        Console.WriteLine("INVERTING ARRAY 2 \n\n\n\n\n");

        int[] invertedValues = new int[values.Length];

        for (int i = 0; i < values.Length; i++)
        {
            invertedValues[i] = values[i] * -1;
        }

        return invertedValues;
    }

    public static object GetLastItem(object[] arr)
    {
        object objEle = arr.Last();
        return objEle;
    }

    public static string GiveMeSomething(string a)
    {
      return "";
    }

    public static int TrimmedAverage(int[] numbers)
    {
        int maxValue = numbers[0];
        int minValue = numbers[0];
        //Array.Sort(numbers);
        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] > maxValue)
            {
                maxValue = numbers[i];
            }
            if (numbers[i] < minValue)
            {
                minValue = numbers[i];
            }
        }

        bool maxFound = false, minFound = false;
        List<double> ret = [];
        int min, max;
        for(int j = 0; j < numbers.Length; j++ )
        {
            if (numbers[j] == maxValue && maxFound == false)
            {
                //ret.Add(numbers[j]);
                maxFound = true;
                continue;
            }
            if (numbers[j] == minValue && minFound == false)
            {
                //ret.Add(numbers[j]);
                minFound = true;
                continue;
            }
            ret.Add(numbers[j]);
        }

        int avg = (int)Math.Round(ret.Average());
        return avg;
    }

    public static string Mumbling(string text)
    {
        string buffer = "";
        
        for (int i = 0; i < text.Length; i++)
        {
            char letter = text[i];
            string singleLetter = letter.ToString();
            if(i == 0)
            {
                buffer += singleLetter.ToUpper();
            } 
            else 
            {
                buffer += singleLetter.ToUpper();
            }
            for(int j = 0; j < i; j++)
            {
                buffer += singleLetter.ToLower();
            }
            if(i != text.Length - 1)
            {
                buffer += "-";
            }
        }
        return buffer;
    }

    public static int CountDigits(int n, int d)
    {
        string buffer = "";
        int c = 0,count = 0;
        for (int i = 0; i <= n; i++)
        {
            //convert to string for scan
            buffer += (i * i).ToString();
        }

        c = buffer.AsSpan().Count(d.ToString());

        return c;
    }

    public static int CountDigitsX(int n, int d)
    {

        Console.WriteLine("\nCounting Digits Function::::\n");
        Console.WriteLine("Squared Ints");
        decimal[] squaredInts = new decimal[n+1];
        Console.WriteLine("\nCounting Digits in Decimals\n");
        int count = 0;
        int[] digitCounts = new int[n];
        string buffer = "";
        for(int j = 0;j < n;j++)
        {
            squaredInts[j] = j * j;

            for (int k = 0;k < squaredInts.Length;k++)
            {
                buffer = squaredInts[k].ToString();
                int c = buffer.AsSpan().Count(j.ToString());
                if (c > 0) count++;
            }
            digitCounts[j] = count;
            count = 0;
        }

        int totalDigitCounts = 0;
        for (int x = 0; x < digitCounts.Length; x++) 
        {
            totalDigitCounts += digitCounts[x];
        }

        return totalDigitCounts;
    }

    public static bool IsNarcissistic(int number)
    {
        // Write your code here.
        Console.WriteLine("Is Narcissistic Method");

        string str = number.ToString();
        string[] digits = new string[str.Length];
        double[] digitsExped = new double[digits.Length];

        for (int i = 0; i < str.Length; i++)
        {
            digits[i] = str[i].ToString();
        }

        for (int j = 0; j < digits.Length; j++)
        {
            if(int.TryParse(digits[j], out int result))
            {
                digitsExped[j] = Math.Pow(result,digits.Length);
            }
            
        }

        double sum = 0;
        for (int k = 0; k < digitsExped.Length; k++)
        {
            sum += digitsExped[k];
        }

        return sum == number;
    }

    public static string Edaabit(int n)
    {
        if (n < 0) return "";
        string a = "";
        for(int i = 0;i < n;i++)
        {
            a += "a";
        }
        return "Ed" + a + "bit";
    }

    public static double ArraySum(int[] numbers)
    {
        Console.WriteLine("ArraySum");

        double[] numbersTransformed = new double[numbers.Length];
        int total = 0;
        for (int i = 0; i < numbers.Length;i++)
        {
            // negative
            if (numbers[i] < 0) numbersTransformed[i] = 0;

            //even
            if (numbers[i] % 2 == 0) numbersTransformed[i] = System.Math.Pow(numbers[i], 2);

            //odd
            if (numbers[i] % 2 != 0) numbersTransformed[i] = System.Math.Sqrt(numbers[i]);
        }

        return System.Math.Round(numbersTransformed.Sum(),2);
    }

    /* 
        syllable_count = 0
        vowels = 'aeiouy'
        if word[0] in vowels:
            syllable_count += 1
        for index in range(1, len(word)):
            if word[index] in vowels and word[index - 1] not in vowels:
                syllable_count += 1
        if word.endswith('e'):
            syllable_count -= 1
        if word.endswith('le') and len(word) > 2 and word[-3] not in vowels:
            syllable_count += 1
        if syllable_count == 0:
            syllable_count += 1 
    */

    public static int NumberSyllables(string word)
    {
        int count = 0;

        for (int i = 0; i < word.Length; i++) 
        {
            if (word[i].ToString() == "-")
            {
                count++;
            }
        }
        return count + 1;
    }

    public static bool HasKey<TValue>(IReadOnlyDictionary<string, TValue> dictionary, string key)
    {
        return dictionary.ContainsKey(key);
    }

    public static int[] UniquePositive(int[] numbers)
    {
        // Write your code here.
        List<int> result = new List<int>();
        for (int i = 0; i < numbers.Length; i++) 
        {
            if (numbers[i] > 0)
            {
                result.Add(numbers[i]);
            }
        }

        return result.Distinct().ToArray();
    }

    public static int CubesSum(int[] nums_arr)
    {
        int[] nums_cubed_arr = nums_arr.Select((num) => {
            double cubed = Math.Pow(num, 3);
            return (int)cubed;
        }).ToArray();

        return nums_cubed_arr.Sum();
    }

    public static int[][] PyramidLists(int n)
    {
        int[][] ints = new int[n + 1][];
        for (int i = 1; i <= n; i++)
        {
            int[] row = new int[i + 1];
            for (int j = 1; j <= i; j++)
            {
                row[j] = i;
            }
            ints[i] = row;
        }

        for(int i = 0; i <= n;i++) 
        {
            if (ints[i] != null)
            {
                List<int> list = ints[i].ToList();
                list.RemoveAt(0);
                ints[i] = list.ToArray();
            }
        }

        List<int[]> list_parent = ints.ToList();
        list_parent.RemoveAt(0);
        ints = list_parent.ToArray();

        return ints;
    }

    public static int SumFoundIndexes(int[] numbers, int target)
    {
        int sum = 0;
        for (int i = 0; i < numbers.Length; i++)
        {
            if (target == numbers[i])
            {
                sum += i;
            }
        }
        return sum;
    }

    public static int JourneyDistance(int cost)
    {
        if (cost == 3)
        {
            return 1;
        }
        int count = 0;

        //add 1 to count for first 3
        count++;

        //remove 3 from cost for first 3
        cost = cost - 3;

        //divide remainder by 2
        count += cost / 2;

        //return result
        return count;
    }

    public static int SumFive(int[] numbers)
    {
        return numbers.ToList().Select((int number) => { return number > 5 ? number : 0; }).Sum();
    }

    public static string FromCString(char[] characters)
    {
        // Write your code here.
        return string.Join("", characters.ToList().Select((char character) => { 
            //must match return type of parent which is char
            return character.ToString() != "\0" ? character : char.Parse(" "); 
        })).Trim();
    }

    public static int Calculate(int num1, int num2, string operation)
    {
        if (operation == "+")
        {
            return num1 + num2;
        }
        else
        if (operation == "-")
            {
                return num1 - num2;
            }
            else
        if (operation == "*")
            {
                return num1 * num2;
            }
            else
        if (operation == "%")
            {
                return num1 % num2;
            }
            else
        if (operation == "/")
        {
            return num1 / num2;
        }
        return 0;
    }

    public static int BinaryToDecimal(int[] bits)
    {
        // Write your code here.
        return 0;
    }

    public static Dictionary<string, int> CheckSummary(string[] results)
    {
        //objects
        string[] stages = new string[] { "fail", "pass", "skip" };
        Dictionary<string, int> ret_result = new Dictionary<string, int>(StringComparer.Ordinal) { };

        //for faster iterating
        results = results.OrderBy((string stage) => { return stage; }).ToArray();

        //work
        int count = 1;
        string check = "";
        for (int i = 0; i < results.Length; i++) 
        {
            //if the current row + 1 for
            //looking into the future for changes
            // is one less than results count we
            // bail out of this logic
            if ((i + 1) < results.Length)
            {
                check = results[i + 1];
            }

            //this iteration value does not
            //equal next iteration value,
            if (results[i] != check || i == results.Length - 1)
            {
                ret_result.Add(results[i], count);
                count = 0;
            }
            //save into ret_results
            count++;
            
        }

        //normalize the new object's keys
        if (ret_result.ContainsKey("fail") == false)
        {
            ret_result.Add("fail", 0);
        }
        if (ret_result.ContainsKey("pass") == false)
        {
            ret_result.Add("pass", 0);
        }
        if (ret_result.ContainsKey("skip") == false)
        {
            ret_result.Add("skip", 0);
        }

        return ret_result;
    }

    public static bool MeetingFits(int[] available, int[] meeting)
    {
        int avail0 = available[0];
        int avail1 = available[1];
        int meeting0 = meeting[0];
        int meeting1 = meeting[1];

        //final //capacity             //throughput
        //return//time avail           //scheduled time
        return ((avail1 - avail0) >= (meeting1 - meeting0));

    }

    public static int[] ArrayOperation(int x, int y, int n)
    {
        List<int> arr_op_result = new List<int>();
        for (int i = x; i <= y; i++)
        {
            if (i % n == 0) arr_op_result.Add(i);
        }
        return arr_op_result.ToArray();
    }

    public static int SpotlightSum(int number)
    {
        return number * 9;
    }

    public static bool Same(int[] first, int[] second)
    {

        return first.Distinct().ToArray().Length == second.Distinct().ToArray().Length;
    }

    public static string ReplaceVowels(string word)
    {
        string[] vowels = {"", "a", "e", "i", "o", "u" };
        string[] wordArray = word.Select((val, idx) => {
            int firstIndex = Array.IndexOf(vowels, val.ToString());
            return (firstIndex > 0) ? (firstIndex).ToString() : val.ToString();
        }).ToArray();
        return string.Join("", wordArray);
    }

    public static int[] OccupiedByRow(int[][] rows)
    {
        // Write your code here.
        List<int> counts = new List<int>();
        rows.Select((inner) => {
              counts.Add(inner.Sum());
              return inner;
          })
          .ToArray();
        return counts.ToArray();
    }

    //Console.WriteLine(Result.LongestSuccessRun(new string[] { "pass", "pass", "fail", "pass" }));
    //Console.WriteLine(Result.LongestSuccessRun(new string[] { "fail", "fail" }));
    //Console.WriteLine(Result.LongestSuccessRun(new string[] { "pass", "pass", "pass" }));

    public static int LongestSuccessRun(string[] results)
    {
        if (results.Count() <= 0) return 0;
        int runId = 1;
        List<string> counts = new List<string>();

        //iterate over each result
        var re = results.Select((val, idx) =>
        {
            //accumulate
            if (val == "pass" && idx > 0 && val == results[idx - 1])
            {
                runId++;
            }
            //new grouping
            else
            if ((idx == 0 || ((idx > 0 && val != results[idx - 1]))))
            {
                counts.Add(val.ToString() + ":" + runId.ToString());
                runId = 1;
                if (val == "fail") runId = 0;
            }

            Console.WriteLine(val + ":" + runId);
            return runId;
        }).ToArray();

        return re.Max();
    }

    public static int MissingPage(int[] pages, int total)
    {

        Array.Sort(pages);
        if (pages.Length < 1) return 1;

        int count = 0;
        for (int i = 0; i < pages.Length; i++)
        {
            if (++count != pages[i])
            {
                return count;
            }

        }
        if (pages.Length < total) return pages.Length + 1;
        return count;
    }

    public static int CountDs(string str)
    {
        return str.ToLower().Where(x => x.ToString() == "d").Count();
    }

    public static string RemoveFirstLast(string str)
    {
        if (str.Length <= 2) return str;
        return str.Substring(1, str.Length - 2);
    }

    public static int Main(string[] args)
    {
        /**
         * 
         * 
         * PROGRAM ENTRYPOINT
         * 
         * 
         */
        Console.WriteLine("\n\n\n\nMumbling!!!!!!");
        Console.WriteLine(Result.Mumbling("MubAshIr"));
        Console.WriteLine(Result.Mumbling("maTT"));
        Console.WriteLine(Result.Mumbling("EdaBit"));
        Console.WriteLine(Result.CountDigits(10, 1));
        Console.WriteLine(Result.IsNarcissistic(153)); 
        Console.WriteLine(Result.Edaabit(3));
        Console.WriteLine(Result.ArraySum([1, 31, 3, 11, 0]));
        Console.WriteLine(Result.UniquePositive([-1, 31, 31, 3, 11, 0]));
        Console.WriteLine("\n\nCubesSum");
        Console.WriteLine(Result.CubesSum([1,5,9]));
        Console.WriteLine(Result.PyramidLists(3));
        Console.WriteLine("Result.SumFoundIndexes");
        Console.WriteLine(Result.SumFoundIndexes([0, 3, 3, 0, 0, 3],3));
        Console.WriteLine(Result.HasKey(new Dictionary<string, int> { ["a"] = 44 }, "d"));// ➞ false
        Console.WriteLine("Result.JourneyDistance");
        Console.WriteLine(Result.JourneyDistance(3));
        Console.WriteLine(Result.JourneyDistance(9));
        Console.WriteLine(Result.JourneyDistance(5));
        Console.WriteLine("Result.JourneyDistance");
        Console.WriteLine("Result.SumFive");
        Console.WriteLine(Result.SumFive(new[] { 1, 5, 20, 30, 4, 9, 18 }));
        Console.WriteLine(Result.SumFive(new[] { 1, 2, 3, 4 }));
        Console.WriteLine(Result.SumFive(new[] { 10, 12, 28, 47, 55, 100 }));
        Console.WriteLine("Result.SumFive");
        Console.WriteLine("Result.FromCString");
        Console.WriteLine(Result.FromCString(new[] { 'H', 'i', '!', '\0' }));
        Console.WriteLine(Result.FromCString(new[] { 'H', 'e', 'l', 'l', 'o', '!', '\0' }));
        Console.WriteLine(Result.FromCString(new[] { 'J', 'A', 'V', 'a', '\0' }));
        Console.WriteLine("Result.FromCString");
        Console.WriteLine("Result.BinaryToDecimal");
        Result.BinaryToDecimal(new[] { 0, 0, 0, 1 });
        Result.BinaryToDecimal(new[] { 0, 0, 1, 0 });
        Result.BinaryToDecimal(new[] { 1, 1, 1, 1, 1, 0, 1, 1, 0, 1 });
        Console.WriteLine("Result.BinaryToDecimal");
        Console.WriteLine("Result.CheckSummary");
        Result.CheckSummary(new string[] { "pass", "fail", "pass", "skip" });
        Result.CheckSummary(new string[] { "pass", "pass" });
        Result.CheckSummary(new string[] { });
        Console.WriteLine("Result.CheckSummary");
        Console.WriteLine("Result.MeetingFits");
        Console.WriteLine(Result.MeetingFits(new int[] { 9, 12 }, new int[] { 10, 11 }));
        Console.WriteLine(Result.MeetingFits(new int[] { 9, 12 }, new int[] { 8, 10 }));
        Console.WriteLine(Result.MeetingFits(new int[] { 9, 12 }, new int[] { 9, 12 }));
        Console.WriteLine("Result.MeetingFits");
        Console.WriteLine("Result.ArrayOperation");
        Console.WriteLine(Result.ArrayOperation(1, 10, 3));
        Console.WriteLine(Result.ArrayOperation(7, 9, 2));
        Console.WriteLine(Result.ArrayOperation(15, 20, 7));
        Console.WriteLine("Result.ArrayOperation");
        Console.WriteLine("Result.Same");
        int[] first = { 1, 3, 4, 4, 4 };
        int[] second = { 2, 5, 7 };
        Console.WriteLine(Result.Same(first,second));
        Console.WriteLine("Result.Same");
        Console.WriteLine("Result.ReplaceVowels");
        Console.WriteLine(Result.ReplaceVowels("karachi"));
        Console.WriteLine(Result.ReplaceVowels("chembur"));
        Console.WriteLine(Result.ReplaceVowels("khandbari"));
        Console.WriteLine("Result.ReplaceVowels");
        Console.WriteLine("Result.LongestSuccessRun");
        Console.WriteLine(Result.LongestSuccessRun(new string[] { "pass", "pass", "fail", "pass" }));
        Console.WriteLine(Result.LongestSuccessRun(new string[] { "fail", "fail" }));
        Console.WriteLine(Result.LongestSuccessRun(new string[] { "pass", "pass", "pass" }));
        Console.WriteLine("Result.LongestSuccessRun");


        Console.WriteLine(Result.GetLastItem([1, 2, 3]));

        Console.WriteLine(Result.GetLastItem(["cat", "dog", "duck"]));

        Console.WriteLine("Trimmed Average");
        Console.WriteLine(Result.TrimmedAverage(new[] { 4, 5, 7, 100, 100 })); 

        //Console.WriteLine(Result.TrimmedAverage([true, false, true])); 


        int[] inverted = Result.InvertArrayX(new[] { 1,2,3,4,5 });

        // new 2 dimensional array
        List<List<int>> a = new List<List<int>>();

        // input
        a = [
            [1,2,3,4,5,6],
            [7,8,9,10,11,12],
            [14,15,16,17,18,19],
            [20,21,22,23,24,25],
            [27,28,29,30,31,32],
            [33,34,35,36,37,38]
        ];

        //print
        Console.WriteLine("Maximum of Hour Glass Sums: " + Result.maximumHourglassSum(a) + "\n");



        /**
         * 
         * 
         * HOUR GLASS SUM
         * 
         * 
         */

        // XOR with 2 inputs
        //int a = 5;  // Binary: 0101
        //int b = 3;  // Binary: 0011
        //int result = a ^ b; // Binary: 0110 (decimal 6)  

        // chain XOR with ultiple inputs
        //int a = 5;  // Binary: 0101
        //int b = 3;  // Binary: 0011
        //int c = 6;  // Binary: 0110

        // Chaining bitwise XOR operations
        // int result = a ^ b ^ c;
        // (0101 ^ 0011) = 0110 (6)
        // (0110 ^ 0110) = 0000 (0)
        //int result = 0000 = 0

        int n = 3;
        List<List<int>> queries = [[1, 0, 5], [1, 1, 7], [1, 0, 3], [2, 1, 0], [2, 1, 1]];

        List<int> answers = Result.DynamicArray(n, queries);

        for (int x = 0; x < answers.Count(); x++) Console.WriteLine(answers[x]);

        n = 10;
        queries = [[1, 5, 3], [4, 8, 7], [6, 9, 1]];
        long max = Result.ArrayManipulation(n, queries);

        Console.WriteLine("Max Bottom: " + max);

        SinglyLinkedList llist = new Result.SinglyLinkedList();
        llist.InsertNode(101);
        llist.InsertNode(302);
        llist.InsertNode(164);
        llist.InsertNode(530);
        llist.InsertNode(474);

        llist.PrintLinkedList();

        Result.PrintLinkedList(llist.head);
        Result.PrintLinkedListReverse(llist.head);
        Result.LinkedListReverse(llist.head);


        //string spacedNumbers = "55 48 48 45 91 97 45 1 39 54 36 6 19 35 66 36 72 93 38 21 65 70 36 63 39 76 82 26 67 29 24 82 62 53 1 50 47 65 67 19 66 90 77";

        string spacedNumbers = "0 100 35 0 94 40 42 87 59 0";

        List<int> numberList = spacedNumbers.Split(' ') // Split by space
            .Select(s => int.Parse(s)) // Parse each substring to an int
            .ToList();

        numberList = [-4, 3, -9, 0, 4, 1];
        Result.PlusMinus(numberList);

        List<List<int>> arr = [
            [11, 2, 7,  4],
            [4,  5, 5,  6],
            [10, 8, 11,-12],
            [18, 5, 14,-28]
        ];

        int diagonalDifferenceAbsoluteSum = Result.DiagonalDifference(arr);

        Console.WriteLine("Diagonal Difference Absolute Sum: " + diagonalDifferenceAbsoluteSum);

        int diagonalDifferenceAbsoluteSumCheck = Result.DiagonalDifferenceCheck(arr);

        Console.WriteLine("Diagonal Difference Absolute Sum Check: " + diagonalDifferenceAbsoluteSumCheck);

        Result.Staircase(6);
        Result.StaircaseCheck(6);

        Result.MiniMaxSum([1, 2, 3, 4, 5]);

        Result.BirthdayCakeCandles([3, 2, 1, 4 ,3, 5 , 5 , 5]);

        Result.GradingStudents([73, 67, 38, 33]);

        // Result.GliderExam(20,5,15);

        int number = 7819;

        Result.BitsEqualToOne(number);

        Console.WriteLine("Solve Me First called last: " + Result.SolveMeFirst(1, 3));

        Console.WriteLine("Comparing Triplets: " + CompareTriplets([17, 28, 30], [99, 16, 8]));

        /**
         * 
         * Variables for CountApplesAndOranges function
         * 
         **/

        int s = 7, t = 10, aa = 4, b = 12;
        List<int> apples = new List<int> { 2, 3, -4 };
        List<int> oranges = new List<int> { 3, -2, -4 };

        Result.CountApplesAndOranges(s,t, aa, b, apples, oranges);

        string answer0 = Result.Kangaroo(0, 3, 4, 2);

        string answer1 = Result.Kangaroo(0, 2, 5, 3);

        string answer3 = Result.GetTotalX(
            new List<int>{ 2, 4 }, new List<int> { 16, 32, 96 }).ToString();

        Result.InsertNodeAtTail();

        return 0;
    }   

}


//What's wrong
//The repeated string growth in your squaredIntsString loop is a likely cause of the timeout.

//Why it fails
//C# strings are immutable, so each += creates and copies a larger string; combining and printing every square this way does a lot of unnecessary work.

//Try next
//Skip building the combined string and process each square as you visit it: inspect its digits, compare each digit with d,
//and increment the total when they match.


//What changed
//You removed the repeated string-building step, but the timeout remains because the counting loop still repeats once for every value of n.

//Why it fails
//The outer loop scans every j from 0 to n - 1, and for each one it scans every square; this creates roughly quadratic work and
//counts digits other than the requested d.

//Try next
//Use the requested digit d directly while examining each square, and make sure your count increases for each matching
//occurrence rather than only once per square.