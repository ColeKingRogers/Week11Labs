namespace Week11Labs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] x = sortArray(new int[] { 2, 0, 2, 1, 2, 0 });
            foreach (int i in x)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine(isWordThere("loonbalxballpoon", "balloon"));

        }
        static int[] sortArray(int[] arr)
        {
            int backP = arr.Length - 1;
            for (int i = 0; i < arr.Length / 2 ; i++)
            {
                int temp = 0;
                
                if (arr[i] > arr[backP])
                {
                    temp = arr[i];
                    arr[i] = arr[backP];
                    arr[backP] = temp;

                }
                else if (arr[i + 1] < arr[i])
                {
                    temp = arr[i + 1];
                    arr[i + 1] = arr[i];
                    arr[i] = temp;
                }
                else
                {
                    backP--;
                }
            }
            return arr;
        }
        static int isWordThere(string word, string want)
        {
            int sum = 0;
            Dictionary<char, int> dict = new Dictionary<char, int>();
            foreach (char c in word)
            {
                if (dict.ContainsKey(c))
                {
                    dict[c]++;
                }
                else
                {
                    dict[c] = 1;
                }
            }
            while (dict.Count != 0)
            {
                foreach (char c in want)
                {
                    if (dict.ContainsKey(c) && dict[c] > 0)
                    {
                        dict[c]--;
                    }
                    else
                    {
                        return sum;
                    }
                }
                sum++;
            }
            return sum;
        }
    }
}
