using Lab4.PartialOrder;

namespace Lab4.TopologicalSort
{
    // класс TopologicalSorter - список списков для хранения
    // частичного порядка и выполнения топологической сортировки
    public class TopologicalSorter
    {
        // класс BaseNode - базовый узел для элементов и исходящих дуг
        internal class BaseNode
        {
            // поле Next - ссылка на следующий элемент
            // в общем списке элементов
            internal Element? Next;

            // поле NextPred - ссылка на следующую дугу
            // в списке исходящих дуг
            internal BaseNode? NextPred;

            // конструктор BaseNode - создаёт пустой базовый узел
            // параметры отсутствуют
            // возвращаемое значение отсутствует
            internal BaseNode()
            {
                Next = null;
                NextPred = null;
            }
        }

        // класс Element - представляет вершину множества
        internal class Element : BaseNode
        {
            // поле Value - значение элемента множества
            internal int Value;

            // поле PredecessorCount - количество непосредственных
            // предшественников элемента
            internal int PredecessorCount;

            // поле Index - индекс элемента в массиве элементов
            // используется для быстрого доступа к его счётчику
            internal int Index;

            // конструктор Element - создаёт элемент множества
            // параметры:
            // value (int) - значение элемента
            // predecessorCount (int) - начальное количество предшественников
            // index (int) - индекс элемента в массиве
            // next (Element?) - следующий элемент общего списка
            // возвращаемое значение отсутствует
            internal Element(
                int value,
                int predecessorCount,
                int index,
                Element? next)
                : base()
            {
                Value = value;
                PredecessorCount = predecessorCount;
                Index = index;
                Next = next;
                NextPred = null;
            }
        }

        // поле _head - начало общего связного списка элементов
        private Element? _head;

        // поле _elements - массив ссылок на созданные элементы
        // индекс определяется как value - _minValue
        private Element?[] _elements;

        // поле _elementCount - количество различных элементов
        private int _elementCount;

        // поле _minValue - минимальное значение элемента множества
        private int _minValue;

        // поле _sortedOrder - результат топологической сортировки
        private int[] _sortedOrder;

        // конструктор TopologicalSorter - создаёт пустой список списков
        // параметры отсутствуют
        // возвращаемое значение отсутствует
        public TopologicalSorter()
        {
            _head = null;
            _elements = new Element?[0];
            _elementCount = 0;
            _minValue = 0;
            _sortedOrder = new int[0];
        }

        // метод AddOutgoingEdge - добавляет исходящую дугу
        // от одного элемента к другому
        // параметры:
        // from (Element) - элемент, из которого выходит дуга
        // to (Element) - элемент, в который входит дуга
        // возвращаемое значение отсутствует
        private void AddOutgoingEdge(
            Element from,
            Element to)
        {
            // edge - новый узел, представляющий исходящую дугу
            BaseNode edge = new BaseNode();

            // В Next сохраняется вершина, в которую ведёт дуга
            edge.Next = to;

            // Новая дуга добавляется в начало списка исходящих дуг
            edge.NextPred = from.NextPred;

            // Обновляем начало списка исходящих дуг
            from.NextPred = edge;
        }

        // метод Initialize - создаёт список списков
        // на основе частично упорядоченного множества
        // параметры:
        // set (PartialOrderSet) - частично упорядоченное множество
        // возвращаемое значение:
        // true - инициализация выполнена успешно
        // false - обнаружена пара x < x
        public bool Initialize(PartialOrderSet set)
        {
            // Сбрасываем состояние объекта перед новой инициализацией
            _head = null;
            _elements = new Element?[0];
            _elementCount = 0;
            _minValue = 0;
            _sortedOrder = new int[0];

            // pairs - массив пар отношения порядка
            Pair[] pairs = set.Pairs;

            // Если пар нет, отношение не содержит нарушения
            // свойства антирефлексивности
            if (pairs.Length == 0)
            {
                return true;
            }

            // ШАГ 1.
            // Проверяем антирефлексивность отношения.
            // i - индекс текущей пары
            for (int i = 0; i < pairs.Length; i++)
            {
                // Если First == Second, имеем пару x < x
                if (pairs[i].First == pairs[i].Second)
                {
                    return false;
                }
            }

            // ШАГ 2.
            // Находим минимальное и максимальное значения элементов.

            // minValue - минимальное значение среди всех элементов
            int minValue = pairs[0].First;

            // maxValue - максимальное значение среди всех элементов
            int maxValue = pairs[0].First;

            // i - индекс текущей пары
            for (int i = 0; i < pairs.Length; i++)
            {
                // Обновляем минимальное значение
                if (pairs[i].First < minValue)
                {
                    minValue = pairs[i].First;
                }

                if (pairs[i].Second < minValue)
                {
                    minValue = pairs[i].Second;
                }

                // Обновляем максимальное значение
                if (pairs[i].First > maxValue)
                {
                    maxValue = pairs[i].First;
                }

                if (pairs[i].Second > maxValue)
                {
                    maxValue = pairs[i].Second;
                }
            }

            // Сохраняем минимальное значение
            _minValue = minValue;

            // range - диапазон значений от minValue до maxValue
            int range = maxValue - minValue + 1;

            // _elements - массив ссылок на элементы
            // индекс = значение элемента - минимальное значение
            _elements = new Element?[range];

            // ШАГ 3.
            // Создаём элементы и исходящие дуги.

            // i - индекс текущей пары
            for (int i = 0; i < pairs.Length; i++)
            {
                // left - первый элемент пары
                int left = pairs[i].First;

                // right - второй элемент пары
                int right = pairs[i].Second;

                // leftIndex - индекс элемента left в массиве
                int leftIndex = left - _minValue;

                // rightIndex - индекс элемента right в массиве
                int rightIndex = right - _minValue;

                // Если элемент left ещё не существует, создаём его
                if (_elements[leftIndex] == null)
                {
                    // newElement - новый элемент множества
                    Element newElement = new Element(
                        left,
                        0,
                        _elementCount,
                        _head);

                    _elements[leftIndex] = newElement;
                    _head = newElement;
                    _elementCount++;
                }

                // Если элемент right ещё не существует, создаём его
                if (_elements[rightIndex] == null)
                {
                    // newElement - новый элемент множества
                    Element newElement = new Element(
                        right,
                        0,
                        _elementCount,
                        _head);

                    _elements[rightIndex] = newElement;
                    _head = newElement;
                    _elementCount++;
                }

                // Увеличиваем количество предшественников right
                _elements[rightIndex]!.PredecessorCount++;

                // Добавляем дугу left -> right
                AddOutgoingEdge(
                    _elements[leftIndex]!,
                    _elements[rightIndex]!);
            }

            return true;
        }

        // метод Sort - выполняет топологическую сортировку
        // алгоритмом Кана
        // параметры отсутствуют
        // возвращаемое значение:
        // true - линейный порядок построен
        // false - линейный порядок построить невозможно
        public bool Sort()
        {
            // Если множество пустое, результатом является
            // пустой линейный порядок
            if (_elementCount == 0)
            {
                _sortedOrder = new int[0];
                return true;
            }

            // queue - массив-очередь элементов,
            // у которых отсутствуют необработанные предшественники
            Element?[] queue = new Element?[_elementCount];

            // predecessorCounts - копия количества предшественников.
            // Используется для того, чтобы не изменять исходные данные.
            int[] predecessorCounts = new int[_elementCount];

            // queueStart - индекс первого элемента в очереди
            int queueStart = 0;

            // queueEnd - индекс позиции для добавления нового элемента
            int queueEnd = 0;

            // current - текущий элемент общего списка
            Element? current = _head;

            // Копируем исходные значения количества предшественников
            while (current != null)
            {
                predecessorCounts[current.Index] =
                    current.PredecessorCount;

                current = current.Next;
            }

            // Второй проход.
            // Добавляем в очередь все вершины, у которых нет предшественников.

            // current - текущий элемент общего списка
            current = _head;

            while (current != null)
            {
                if (predecessorCounts[current.Index] == 0)
                {
                    queue[queueEnd] = current;
                    queueEnd++;
                }

                current = current.Next;
            }

            // resultCount - количество обработанных вершин
            int resultCount = 0;

            // Основной цикл алгоритма Кана
            while (queueStart < queueEnd)
            {
                // currentElement - вершина, извлечённая из очереди
                Element currentElement = queue[queueStart]!;

                // Переходим к следующему элементу очереди
                queueStart++;

                // Учитываем обработанную вершину
                resultCount++;

                // edge - текущая исходящая дуга
                BaseNode? edge = currentElement.NextPred;

                // Обрабатываем все исходящие дуги текущей вершины
                while (edge != null)
                {
                    // successor - вершина, в которую ведёт текущая дуга
                    Element successor = edge.Next!;

                    // Уменьшаем количество необработанных предшественников
                    predecessorCounts[successor.Index]--;

                    // Если предшественников больше не осталось,
                    // вершина добавляется в очередь
                    if (predecessorCounts[successor.Index] == 0)
                    {
                        queue[queueEnd] = successor;
                        queueEnd++;
                    }

                    // Переходим к следующей исходящей дуге
                    edge = edge.NextPred;
                }
            }

            // Если обработаны не все вершины,
            // в графе существует цикл
            if (resultCount != _elementCount)
            {
                _sortedOrder = new int[0];
                return false;
            }

            // _sortedOrder - массив для сохранения линейного порядка
            _sortedOrder = new int[resultCount];

            // i - индекс текущего элемента результата
            for (int i = 0; i < resultCount; i++)
            {
                _sortedOrder[i] = queue[i]!.Value;
            }

            return true;
        }

        // метод GetSorted - возвращает результат топологической сортировки
        // параметры отсутствуют
        // возвращаемое значение - копия массива элементов
        // в линейном порядке
        public int[] GetSorted()
        {
            // result - копия массива результата
            int[] result = new int[_sortedOrder.Length];

            // i - индекс текущего элемента результата
            for (int i = 0; i < _sortedOrder.Length; i++)
            {
                result[i] = _sortedOrder[i];
            }

            return result;
        }
    }
}