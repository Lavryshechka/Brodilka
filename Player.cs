// Объединяет игровые классы в пространство имён DungeonWalker.
namespace DungeonWalker;

// Класс Player хранит координаты героя; x и y — начальная позиция, переданная при создании.
internal sealed class Player(int x, int y)
{
    // X — горизонтальная координата; private set запрещает менять её напрямую из других классов.
    public int X { get; private set; } = x;

    // Y — вертикальная координата героя; значение при создании берётся из параметра y.
    public int Y { get; private set; } = y;

    // Переставляет героя в новую клетку карты с координатами x и y.
    public void MoveTo(int x, int y) { X = x; Y = y; }

    // Ставит героя обратно в заданную начальную клетку после столкновения.
    public void Reset(int x, int y) => MoveTo(x, y);
} // Конец класса Player.
