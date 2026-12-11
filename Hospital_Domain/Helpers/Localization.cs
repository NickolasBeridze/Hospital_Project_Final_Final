namespace Hospital_Project.Helpers
{
   
    public static class Localization
    {
        public static Func<string, string> Translate { get; set; } = text => text;

        public static string T(string text) => Translate(text);
    }
}
