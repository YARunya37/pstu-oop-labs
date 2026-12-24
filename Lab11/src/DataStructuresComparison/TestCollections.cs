using Polities;
using System.Diagnostics;

namespace DataStructuresComparison;

public class TestCollections
{

    // Коллекция_1<TValue>, Коллекция_1<string>,
    // Коллекция_2<TKey,TValue>, Коллекция_2<string,TValue>
    public LinkedList<Monarchy> Col1 { get; } = new();
    public LinkedList<string> Col2 { get; } = new();
    public SortedDictionary<Polity, Monarchy> Col3 { get; } = new();
    public SortedDictionary<string, Monarchy> Col4 { get; } = new();

    // Контрольные элементы для замеров
    public Monarchy First { get; private set; } = null!;
    public Monarchy Middle { get; private set; } = null!;
    public Monarchy Last { get; private set; } = null!;
    public Monarchy NotFound { get; private set; } = null!;
    private const int Count = 1000;

    public TestCollections()
    {
        for (int i = 0; i < Count; i++)
        {
            var m = new Monarchy();
            m.RandomInit();

            // Гарантируем уникальность имени: индекс уникален,
            // значит и Name, и ToString(), и ключ Polity — уникальны
            m.Name = $"{m.Name}-{i}";

            // Заполняем все четыре коллекции одним и тем же элементом
            Col1.AddLast(m);                 // LinkedList<Monarchy>
            Col2.AddLast(m.ToString());      // LinkedList<string>
            Col3.Add(m.GetBaseCopy(), m);        // SortedDictionary<Polity, Monarchy>
            Col4.Add(m.ToString(), m);       // SortedDictionary<string, Monarchy>

            // Запоминаем контрольные элементы
            if (i == 0) First = m;
            if (i == Count / 2) Middle = m;
            if (i == Count - 1) Last = m;
        }

        // Элемент, которого нет в коллекциях
        NotFound = new Monarchy();
        NotFound.RandomInit();
        NotFound.Name = $"{NotFound.Name}-notfound";
    }

    public void Add(Monarchy m)
    {
        ArgumentNullException.ThrowIfNull(m);

        Col1.AddLast(m);                 // LinkedList<Monarchy>
        Col2.AddLast(m.ToString());      // LinkedList<string>
        Col3.Add(m.GetBaseCopy(), m);    // SortedDictionary<Polity, Monarchy>
        Col4.Add(m.ToString(), m);       // SortedDictionary<string, Monarchy>
    }

    public bool Remove(Monarchy m)
    {
        if (m is null) return false;

        string key = m.ToString();

        bool r1 = Col1.Remove(m);                // по значению (Equals)
        bool r2 = Col2.Remove(key);              // по значению строки
        bool r3 = Col3.Remove(m.GetBaseCopy());  // по ключу (CompareTo по Name)
        bool r4 = Col4.Remove(key);              // по строковому ключу

        return r1 && r2 && r3 && r4;
    }

    public void MeasureAll(int repeats = 1000)
    {
        Monarchy[] elems = { First, Middle, Last, NotFound };
        string[] names = { "First", "Middle", "Last", "NotFound" };

        Console.WriteLine($"Замеры времени поиска: среднее за {repeats} повторов, в тиках");
        Console.WriteLine(new string('-', 102));
        Console.WriteLine($"{"Элемент",-10}| {"Col1.Contains",-14}| {"Col2.Contains",-14}| {"Col3.ContainsKey",-18}| {"Col4.ContainsKey",-18}| {"Col3.ContainsValue",-18}");
        Console.WriteLine(new string('-', 102));

        for (int idx = 0; idx < elems.Length; idx++)
        {
            Monarchy element = elems[idx];

            // Аргументы для поиска — копии, а не ссылки из коллекций
            Monarchy monarchyCopy = new Monarchy(element);
            string stringCopy = element.ToString();
            Polity polityCopy = element.GetBaseCopy();

            double t1 = MeasureContains(Col1, monarchyCopy, repeats);
            double t2 = MeasureContains(Col2, stringCopy, repeats);
            double t3 = MeasureContainsKey(Col3, polityCopy, repeats);
            double t4 = MeasureContainsKey(Col4, stringCopy, repeats);
            double t5 = MeasureContainsValue(Col3, monarchyCopy, repeats);

            Console.WriteLine($"{names[idx],-10}| {t1,-14:0.###}| {t2,-14:0.###}| {t3,-18:0.###}| {t4,-18:0.###}| {t5,-18:0.###}");
        }
    }

    private static double MeasureContains<T>(LinkedList<T> list, T value, int repeats)
    {
        list.Contains(value);   // прогрев
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < repeats; i++)
            list.Contains(value);
        sw.Stop();
        return sw.ElapsedTicks / (double)repeats;
    }

    private static double MeasureContainsKey<K, V>(SortedDictionary<K, V> dict, K key, int repeats)
        where K : notnull
    {
        dict.ContainsKey(key);   // прогрев
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < repeats; i++)
            dict.ContainsKey(key);
        sw.Stop();
        return sw.ElapsedTicks / (double)repeats;
    }

    private static double MeasureContainsValue<K, V>(SortedDictionary<K, V> dict, V value, int repeats)
        where K : notnull
    {
        dict.ContainsValue(value);   // прогрев
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < repeats; i++)
            dict.ContainsValue(value);
        sw.Stop();
        return sw.ElapsedTicks / (double)repeats;
    }
}