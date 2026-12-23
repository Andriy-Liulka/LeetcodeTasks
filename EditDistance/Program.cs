namespace EditDistance;

class Program
{
    static void Main(string[] args)
    {
        var sln = new MyCopiedSolution();
        Console.WriteLine(sln.MinDistance("horse", "ros"));
        //sln.MinDistance("horses", "sos");
        //sln.MinDistance("intention", "execution");
    }
}

public class Solution
{
    public int MinDistance(string word1, string word2)
    {
        Dictionary<char, HashSet<int>> snapshot = GetSnapshot(word1);

        HashSet<int> previous = null;
        int startIndex = 0;
        int endIndex = -1;
        string theLongestSubStr = String.Empty;
        for (int i = 0; i < word2.Length; i++)
        {
            if (!snapshot.TryGetValue(word2[i], out var elems))
                continue;
            if (previous is null)
            {
                previous = elems;
                continue;
            }
            previous  = elems.Where(x => previous.Contains(x + 1)).ToHashSet();
            if (previous.Count == 0)
            {
                endIndex = i;
                startIndex = i;
                if (theLongestSubStr.Length < endIndex) ;
            }
        }

        return default(int);
    }

    private static Dictionary<char, HashSet<int>> GetSnapshot(string word)
    {
        var dict = new Dictionary<char, HashSet<int>>();
        for (int i = 0; i < word.Length; i++)
        {
            if (dict.TryGetValue(word[i], out var elems))
                elems.Add(i);
            else
                dict[word[i]] = [i];
        }
        return dict;
    }
}

public class Solution2
{
    public int MinDistance(string word1, string word2)
    {
        int[] similarities = new int[word1.Length];
        for (int i = 0; i < word1.Length; i++)
            for (int j = 0; j < word2.Length; j++)
                if (word1[i] == word2[j])
                    similarities[i]++;

        int currentSum = 0;
        int subArrayLength = word2.Length;
        int[] rangedSimilarities = new int[word1.Length];
        for (int i = 0; i < similarities.Length; i++)
        {
            if (i - subArrayLength < 0)
            {
                currentSum += similarities[i];
                rangedSimilarities[i] = currentSum;
                continue;
            }
            currentSum += similarities[i];
            currentSum -= similarities[i - subArrayLength];
            rangedSimilarities[i] = currentSum;
        }

        return 0;
    }
}

public class ReadySolution
{
    public int MinDistance(string word1, string word2) {
        int m = word1.Length;//first word length
        int n = word2.Length;///second word length
        // dp[i][j] := min # of operations to convert word1[0..i) to word2[0..j)
        int[,] dp = new int[m + 1,n + 1];

        for (int i = 1; i <= m; ++i)
            dp[i,0] = i;

        ShowCurrentState(dp);

        for (int j = 1; j <= n; ++j)
            dp[0,j] = j;

        ShowCurrentState(dp);

        for (int i = 1; i <= m; ++i)
        {
            for (int j = 1; j <= n; ++j)
            {
                if (word1[i - 1] == word2[j - 1]) //same characters
                {
                    dp[i, j] = dp[i - 1, j - 1]; //no operation
                }
                else
                {
                    int prevMin = Math.Min(dp[i - 1, j], dp[i, j - 1]);
                    int min = Math.Min(dp[i - 1, j - 1], prevMin) + 1;

                    dp[i, j] = min; //replace  
                }
                
                ShowCurrentState(dp);
            } //delete        //insert
        }

        return dp[m,n];
    }

    private static void ShowCurrentState(int[,] nums)
    {
        Console.WriteLine("==========================");
        for (int row = 0; row < nums.GetLength(0); row++)
        {
            Console.Write("     ");
            for (int col = 0; col < nums.GetLength(1); col++)
            {
                Console.Write(nums[row, col] + " ");
            }
            Console.WriteLine();
        }
        Console.WriteLine("==========================");
    }
}

public class MyCopiedSolution
{
    public int MinDistance(string word1, string word2)
    {
        int[,] reqOps = new int[word1.Length + 1, word2.Length + 1];
        reqOps[0, 0] = 0;
        for (int i = 1; i <= word1.Length; i++)
        {
            reqOps[i, 0] = i;
        }
        for (int i = 1; i <= word2.Length; i++)
        {
            reqOps[0, i] = i;
        }
        for (int i = 1; i <= word1.Length; i++)
        {
            for (int j = 1; j <= word2.Length; j++)
            {
                if (word1[i-1] == word2[j-1])
                {
                    reqOps[i,j] = reqOps[i - 1,j - 1];
                }
                else
                {
                    reqOps[i, j] = Math.Min(reqOps[i - 1, j - 1], Math.Min(reqOps[i - 1, j], reqOps[i, j - 1])) + 1;
                }
            }
        }

        ShowCurrentState(reqOps);
        return reqOps[word1.Length, word2.Length];
    }

    private static void ShowCurrentState(int[,] nums)
    {
        Console.WriteLine("==========================");
        for (int row = 0; row < nums.GetLength(0); row++)
        {
            Console.Write("     ");
            for (int col = 0; col < nums.GetLength(1); col++)
            {
                Console.Write(nums[row, col] + " ");
            }
            Console.WriteLine();
        }
        Console.WriteLine("==========================");
    }
}