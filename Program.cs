namespace NarrativeGame
{
    internal class Program
    {
        static string GetPlayerName()
        {
            string name = "";
            do
            {
                Console.Write("Prima di iniziare la tua avventura dimmi come ti chiami: ");
                name = Console.ReadLine();
                name = name.Trim();
                if (name == "")
                {
                    Console.WriteLine("Il nome non può essere vuoto!");
                }
            } while (name == "");

            return name;
        }

        static void Main(string[] args)
        {

            Console.WriteLine("Questa avventura narrativa è stata realizzata come compito.\nPremi F per avanzare nei dialoghi e usa le frecce direzionali o WS per selezionare le risposte e invio per confermarle.");

            string name = GetPlayerName();

            Dialog dialog = Story.BuildStory(name);

            Story.PlayStory(dialog.NextLine);
        }
    }
}
