namespace SearchA2DMatrix;

class Program
{
    static void Main(string[] args)
    {
        var sln = new SolutionCopied();
        Console.WriteLine(sln.SearchMatrix([[1, 3, 5, 7], [10, 11, 16, 20], [23, 30, 34, 60]], 3)); // true
        Console.WriteLine(sln.SearchMatrix([[1,3,5,7],[10,11,16,20],[23,30,34,60]], 13)); // false
        Console.WriteLine(sln.SearchMatrix([[1]], 1)); // true
        Console.WriteLine(sln.SearchMatrix([[1]], 10)); // false
        Console.WriteLine(sln.SearchMatrix([[-10,-10,-8,-10,-1],[10,10,10,10,10],[10,10,10,10,10]], -1)); // true
        Console.WriteLine(sln.SearchMatrix([[-10,-10,-8,-10,-1],[10,10,10,10,10],[10,10,10,10,10]], 80)); // false
        Console.WriteLine(sln.SearchMatrix([[-10,-10,-8,-10,-1],[10,10,10,10,10],[10,10,10,10,10]], -80)); // false
        Console.WriteLine(sln.SearchMatrix([[1],[3]], 3)); // true
        Console.WriteLine(sln.SearchMatrix([[1,3,5,7],[10,11,16,20],[23,30,34,50]], 30)); // true
    }
}

public class Solution
{
    public bool SearchMatrix(int[][] matrix, int target)
    {
        int[] firstElementsArray = new int[matrix.Length];
        for (int i = 0; i < firstElementsArray.Length; i++)
        {
            firstElementsArray[i] = matrix[i][0];
        }
        int index = SearchSubarray(firstElementsArray, 0, firstElementsArray.Length - 1, target);
        return ContainsNumber(matrix[index], 0, matrix[index].Length - 1, target);
    }

    private static int SearchSubarray(int[] arr, int leftIndex, int rightIndex, int target)
    {
        if (rightIndex - leftIndex <= 1)
        {
            return leftIndex;
        }
        int middleIndex = (leftIndex + rightIndex) / 2;
        if (arr[middleIndex] > target)
        {
            return SearchSubarray(arr, leftIndex, middleIndex, target);
        }
        if (arr[middleIndex] < target)
        {
            return SearchSubarray(arr, middleIndex, rightIndex, target);
        }
        return middleIndex;
    }

    private static bool ContainsNumber(int[] arr, int leftIndex, int rightIndex, int target)
    {
        if (leftIndex >= rightIndex)
        {
            return arr[rightIndex > 0 ? rightIndex : leftIndex] == target;
        }
        int middleIndex = (leftIndex + rightIndex) / 2;
        if (arr[middleIndex] > target)
        {
            return ContainsNumber(arr, leftIndex, middleIndex - 1, target);
        }
        if (arr[middleIndex] < target)
        {
            return ContainsNumber(arr, middleIndex + 1, rightIndex, target);
        }
        return true;
    }
}

public class SolutionFaster
{
    public bool SearchMatrix(int[][] matrix, int target)
    {
        int index = SearchSubarray(matrix, 0, matrix.Length - 1, target);
        return ContainsNumber(matrix[index], 0, matrix[index].Length - 1, target);
    }

    private static int SearchSubarray(int[][] arr, int leftIndex, int rightIndex, int target)
    {
        if (rightIndex - leftIndex <= 1)
        {
            if (rightIndex >= 0 && rightIndex <= arr.Length - 1 && arr[rightIndex][0] <= target)
            {
                return rightIndex;
            }
            return leftIndex;
        }
        int middleIndex = (leftIndex + rightIndex) / 2;
        if (arr[middleIndex][0] > target)
        {
            return SearchSubarray(arr, leftIndex, middleIndex, target);
        }
        if (arr[middleIndex][0] < target)
        {
            return SearchSubarray(arr, middleIndex, rightIndex, target);
        }
        return middleIndex;
    }

    private static bool ContainsNumber(int[] arr, int leftIndex, int rightIndex, int target)
    {
        if (leftIndex >= rightIndex)
        {
            return arr[rightIndex > 0 ? rightIndex : leftIndex] == target;
        }
        int middleIndex = (leftIndex + rightIndex) / 2;
        if (arr[middleIndex] > target)
        {
            return ContainsNumber(arr, leftIndex, middleIndex - 1, target);
        }
        if (arr[middleIndex] < target)
        {
            return ContainsNumber(arr, middleIndex + 1, rightIndex, target);
        }
        return true;
    }
}

public class SolutionCopied
{
    public bool SearchMatrix(int[][] matrix, int target)
    {
        int l = 0;
        int r = matrix.Length * matrix[0].Length - 1;

        while (l <= r)
        {
            int mid = (r + l) / 2;
            int row = mid / matrix[0].Length;
            int col = mid % matrix[0].Length;

            if (matrix[row][col] == target)
                return true;

            if (matrix[row][col] > target)
                r = mid - 1;
            else 
                l = mid + 1;
        }

        return false;
    }
}
