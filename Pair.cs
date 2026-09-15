namespace Lab4.PartialOrder
{
    // структура Pair - хранит одну пару отношения порядка
    public struct Pair
    {
        // свойство First - первый элемент пары
        public int First { get; }

        // свойство Second - второй элемент пары
        public int Second { get; }

        // конструктор Pair - создаёт пару отношения порядка
        // параметры:
        // first (int) - первый элемент пары
        // second (int) - второй элемент пары
        // возвращаемое значение отсутствует
        public Pair(int first, int second)
        {
            First = first;
            Second = second;
        }
    }
}