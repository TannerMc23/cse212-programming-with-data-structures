public static class Arrays
{
    /// <summary>
    /// This function will produce an array of size 'length' starting with 'number' followed by multiples of 'number'.  For 
    /// example, MultiplesOf(7, 5) will result in: {7, 14, 21, 28, 35}.  Assume that length is a positive
    /// integer greater than 0.
    /// </summary>
    /// <returns>array of doubles that are the multiples of the supplied number</returns>
    public static double[] MultiplesOf(double number, int length)
    {
        /// array of doubles to hold the results.  The size of the array is 'length' which is passed in as a parameter.
        double[] result = new double[length];
        /// build the array of multiples of 'number' by multiplying 'number' by the index + 1.  The index starts at 0 so we add 1 to get the correct multiple.
        for (int i = 0; i < length; i++)
        {
            result[i] = number * (i + 1);
        }

        return result;
    }

    /// <summary>
    /// Rotate the 'data' to the right by the 'amount'.  For example, if the data is 
    /// List<int>{1, 2, 3, 4, 5, 6, 7, 8, 9} and an amount is 3 then the list after the function runs should be 
    /// List<int>{7, 8, 9, 1, 2, 3, 4, 5, 6}.  The value of amount will be in the range of 1 to data.Count, inclusive.
    ///
    /// Because a list is dynamic, this function will modify the existing data list rather than returning a new list.
    /// </summary>
    public static void RotateListRight(List<int> data, int amount)
    {
        // 1. Find the index where the split will occur.  The split index is the length of the list minus the amount to rotate.
        // For example, if the list has 9 elements and the amount is 3, then the split index will be 6.  The last 3 elements will be moved to the front of the list.
        // 2. Get the last amount values from the list.
        // For example, that would be the values at index 6, 7, and 8.  The values are 7, 8, and 9.
        // 3. Get all the values before those last values.
        // For example, that would be the values at index 0, 1, 2, 3, 4, and 5.  The values are 1, 2, 3, 4, 5, and 6.
        // 4. Clear the list.
        // 5. Add the last values to the list.
        // 6. Add the first values to the list after the last values.

        int splitIndex = data.Count - amount;

        List<int> lastPart = data.GetRange(splitIndex, amount);
        List<int> firstPart = data.GetRange(0, splitIndex);

        data.Clear();

        data.AddRange(lastPart);
        data.AddRange(firstPart);
    }
}
