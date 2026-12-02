namespace Hospital_Project.Helpers
{
    // The libraries do not know the UI's Translator.
    // The UI plugs its translate method in here (a delegate), so messages
    // created inside the libraries can still be shown in the chosen language.
    public static class Localization
    {
        public static Func<string, string> Translate { get; set; } = text => text;

        public static string T(string text) => Translate(text);
    }
}
