namespace NarrativeGame
{
    internal class Dialog
    {
        public string Line { get; set; }
        public Dialog NextLine { get; set; }
        public Character Speaker { get; set; }
        public Choice[] Choices { get; set; }
        public Choice RequiredMenuChoice { get; set; }

        public void DisplayLine()
        {
            Console.WriteLine($"{Speaker.Name}: {Line}");
        }

        public Dialog AddLine(Character character, string line)
        {
            var newLine = new Dialog();
            newLine.Line = line;
            newLine.Speaker = character;

            Dialog currentLine = this;
            while (currentLine.NextLine != null)
            {
                currentLine = currentLine.NextLine;
            }
            currentLine.NextLine = newLine;

            return newLine;
        }

        public Choice AddChoice(string txt, Dialog dialog)
        {
            Choice choice = new Choice();
            choice.Text = txt;
            choice.NextLine = dialog;

            for(int i = 0; i < Choices.Length; i++)
            {
                if (Choices[i] != null)
                {
                    continue;
                }

                Choices[i] = choice;
                break;
            }

            return choice;
        }


    }
}
