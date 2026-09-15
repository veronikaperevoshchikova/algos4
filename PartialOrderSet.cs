namespace Lab4.PartialOrder
{
    // класс PartialOrderSet - представляет частично упорядоченное множество
    // хранит массив пар целых чисел
    public class PartialOrderSet
    {
        // поле _pairs - массив пар отношения порядка
        private Pair[] _pairs;

        // конструктор PartialOrderSet - создаёт частично упорядоченное множество
        // параметры:
        // pairs (Pair[]) - массив пар, задающих отношение порядка
        // возвращаемое значение отсутствует
        public PartialOrderSet(Pair[] pairs)
        {
            // Копирование переданного массива
            _pairs = new Pair[pairs.Length];

            // i - индекс текущей пары
            for (int i = 0; i < pairs.Length; i++)
            {
                _pairs[i] = pairs[i];
            }
        }

        // свойство Pairs - возвращает копию массива пар
        // параметры отсутствуют
        // возвращаемое значение - копия массива пар Pair[]
        public Pair[] Pairs
        {
            get
            {
                // result - копия внутреннего массива пар
                Pair[] result = new Pair[_pairs.Length];

                // i - индекс текущей пары
                for (int i = 0; i < _pairs.Length; i++)
                {
                    result[i] = _pairs[i];
                }

                return result;
            }
        }
    }
}