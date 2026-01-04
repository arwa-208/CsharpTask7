namespace CsharpTask7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter first list of numbers");
            int[] list1 = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);

            Console.WriteLine("Enter second list of numbers");
            int[] list2 = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);

            Array.Sort(list1);
            Array.Sort(list2);

            int[] mergedlist = MergeSortedLists(list1, list2);

            Console.WriteLine("Merged Sorted List");
            Console.WriteLine(string.Join(" ", mergedlist));

        }
        static int[] MergeSortedLists (int[] list1, int[] list2)
        {
            int[] result= new int[list1.Length+list2.Length];
            int i = 0, j = 0, k = 0;

            while (i < list1.Length && j < list2.Length)


            {
                if (list1[i] < list2[j])
                {
                    result[k] = list1[i];
                    i++;
                }

                else
                {
                    result[k] = list2[j];
                    j++;
                }
                k++;
            }

                while (i < list1.Length)
                {
                    result[k] = list1[i];
                    i++;
                    k++;
                }

                while (j < list2.Length)
                {
                    result[k] = list2[j];
                    j++;
                    k++;
                }

                return result;
            }
        }
    }

        
    
