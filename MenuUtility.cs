namespace NarrativeGame
{
    internal static class MenuUtility
    {
        public static int ScrollMenu(Choice[] array, string history)
        {
            int selected = 0;

            // Keep the menu active until the user confirms a selection.
            while (true)
            {
                Console.Clear();
                Console.WriteLine(history);

                for (int i = 0; i < array.Length; i++)
                {
                    // Highlight the currently selected option with a '>' symbol.
                    if (selected == i)
                    {
                        Console.WriteLine($">{array[i].Text}");
                    }
                    else
                    {
                        Console.WriteLine($" {array[i].Text}");
                    }
                }

                // Read the pressed key without requiring Enter.
                ConsoleKey key = Console.ReadKey().Key;

                if (key == ConsoleKey.W || key == ConsoleKey.UpArrow)
                {
                    selected--;

                    // Prevent the selection from moving above the first item.
                    if (selected < 0)
                    {
                        selected = 0;
                    }
                }

                if (key == ConsoleKey.S || key == ConsoleKey.DownArrow)
                {
                    selected++;

                    // Prevent the selection from moving beyond the last item.
                    if (selected >= array.Length)
                    {
                        selected = array.Length - 1;
                    }
                }

                // Confirm the selection and return its index.
                if (key == ConsoleKey.Enter)
                {
                    return selected;
                }
            }
        }
    }
}
