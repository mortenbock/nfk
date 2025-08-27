namespace NFKApplication.Extensions
{
    public static class StringExtensions
    {
        public static bool IsValidString (this string str)
        {
            // Strange validation logic. Smells like a problem
            string[] illegalKeywords = { "SELECT", "DROP", "WHERE", "INSERT", "DELETE" };

            foreach (var illegalKeyword in illegalKeywords)
            {
                if (str.Contains(illegalKeyword))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
