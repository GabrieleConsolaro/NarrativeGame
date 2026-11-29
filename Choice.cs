namespace NarrativeGame
{
    internal class Choice
    {
        public string Text { get; set; }
        public Dialog NextLine { get; set; }
        public bool Selected { get; set; }
    }
}
