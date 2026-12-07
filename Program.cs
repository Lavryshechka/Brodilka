// Указывает, что классы этой программы относятся к пространству имён DungeonWalker.
namespace DungeonWalker;

// Объявляет главный класс приложения; static означает, что объект Program создавать не нужно.
internal static class Program
{
    // Main — первая функция, которую запускает .NET при старте программы.
    private static void Main()
    {
        // Включает UTF-8, чтобы русские буквы и рамка победы правильно показывались в консоли.
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Создаёт объект игры и запускает его главный игровой цикл.
        new Game().Run();
    } // Конец функции Main.
} // Конец класса Program.
