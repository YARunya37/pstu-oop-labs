using Polities;

namespace DataStructuresComparison.Tests;

public class TestCollectionsTests
{
    // ---------- Конструктор ----------

    [Fact]
    public void Constructor_PopulatesAllCollectionsWith1000Elements()
    {
        var tc = new TestCollections();

        Assert.Equal(1000, tc.Col1.Count);
        Assert.Equal(1000, tc.Col2.Count);
        Assert.Equal(1000, tc.Col3.Count);
        Assert.Equal(1000, tc.Col4.Count);
    }

    [Fact]
    public void Constructor_SetsControlElements()
    {
        var tc = new TestCollections();

        Assert.NotNull(tc.First);
        Assert.NotNull(tc.Middle);
        Assert.NotNull(tc.Last);
        Assert.NotNull(tc.NotFound);
    }

    // ---------- Позиции в LinkedList ----------

    [Fact]
    public void First_IsHeadOfLinkedList()
    {
        var tc = new TestCollections();
        Assert.Same(tc.First, tc.Col1.First!.Value);
    }

    [Fact]
    public void Last_IsTailOfLinkedList()
    {
        var tc = new TestCollections();
        Assert.Same(tc.Last, tc.Col1.Last!.Value);
    }

    [Fact]
    public void Middle_IsAtPosition500()
    {
        var tc = new TestCollections();
        var node = tc.Col1.First;
        for (int i = 0; i < 500; i++) node = node!.Next;
        Assert.Same(tc.Middle, node!.Value);
    }

    // ---------- Поиск контрольных элементов ----------

    [Fact]
    public void First_IsInAllCollections()
    {
        var tc = new TestCollections();

        Assert.True(tc.Col1.Contains(tc.First));
        Assert.Contains(tc.First.ToString(), tc.Col2);
        Assert.True(tc.Col3.ContainsKey(tc.First.GetBaseCopy()));
        Assert.True(tc.Col3.ContainsValue(tc.First));
        Assert.True(tc.Col4.ContainsKey(tc.First.ToString()));
    }

    [Fact]
    public void Middle_IsInAllCollections()
    {
        var tc = new TestCollections();

        Assert.True(tc.Col1.Contains(tc.Middle));
        Assert.Contains(tc.Middle.ToString(), tc.Col2);
        Assert.True(tc.Col3.ContainsKey(tc.Middle.GetBaseCopy()));
        Assert.True(tc.Col3.ContainsValue(tc.Middle));
        Assert.True(tc.Col4.ContainsKey(tc.Middle.ToString()));
    }

    [Fact]
    public void Last_IsInAllCollections()
    {
        var tc = new TestCollections();

        Assert.True(tc.Col1.Contains(tc.Last));
        Assert.Contains(tc.Last.ToString(), tc.Col2);
        Assert.True(tc.Col3.ContainsKey(tc.Last.GetBaseCopy()));
        Assert.True(tc.Col3.ContainsValue(tc.Last));
        Assert.True(tc.Col4.ContainsKey(tc.Last.ToString()));
    }

    [Fact]
    public void NotFound_IsNotInAnyCollection()
    {
        var tc = new TestCollections();

        Assert.DoesNotContain(tc.NotFound, tc.Col1);
        Assert.DoesNotContain(tc.NotFound.ToString(), tc.Col2);
        Assert.False(tc.Col3.ContainsKey(tc.NotFound.GetBaseCopy()));
        Assert.False(tc.Col3.ContainsValue(tc.NotFound));
        Assert.False(tc.Col4.ContainsKey(tc.NotFound.ToString()));
    }

    // ---------- Уникальность и согласованность ----------

    [Fact]
    public void AllNamesAreUnique()
    {
        var tc = new TestCollections();
        var seen = new HashSet<string>();

        foreach (Monarchy m in tc.Col1)
        {
            Assert.True(seen.Add(m.Name), $"Дубликат имени: {m.Name}");
        }
    }

    [Fact]
    public void SampleElements_AreConsistentAcrossAllCollections()
    {
        var tc = new TestCollections();

        var node = tc.Col1.First;
        int taken = 0;

        while (node != null && taken < 10)
        {
            Monarchy m = node.Value;

            Assert.Contains(m.ToString(), tc.Col2);
            Assert.True(tc.Col3.ContainsKey(m.GetBaseCopy()));
            Assert.True(tc.Col3.ContainsValue(m));
            Assert.True(tc.Col4.ContainsKey(m.ToString()));

            node = node.Next;
            taken++;
        }

        Assert.Equal(10, taken);
    }

    // ---------- Add ----------

    [Fact]
    public void Add_IncreasesAllCountsByOne()
    {
        var tc = new TestCollections();
        var m = CreateUniqueMonarchy();

        int c = tc.Col1.Count;
        tc.Add(m);

        Assert.Equal(c + 1, tc.Col1.Count);
        Assert.Equal(c + 1, tc.Col2.Count);
        Assert.Equal(c + 1, tc.Col3.Count);
        Assert.Equal(c + 1, tc.Col4.Count);
    }

    [Fact]
    public void Add_MakesElementSearchableInAllCollections()
    {
        var tc = new TestCollections();
        var m = CreateUniqueMonarchy();

        tc.Add(m);

        Assert.Contains(m, tc.Col1);
        Assert.Contains(m.ToString(), tc.Col2);
        Assert.True(tc.Col3.ContainsKey(m.GetBaseCopy()));
        Assert.True(tc.Col3.ContainsValue(m));
        Assert.True(tc.Col4.ContainsKey(m.ToString()));
    }

    [Fact]
    public void Add_DuplicateKey_Throws()
    {
        var tc = new TestCollections();
        var m = CreateUniqueMonarchy();
        tc.Add(m);

        var duplicate = new Monarchy(m);   // то же имя → дубликат ключа в Col3/Col4

        bool thrown = false;
        try
        {
            tc.Add(duplicate);
        }
        catch (ArgumentException)
        {
            thrown = true;
        }

        Assert.True(thrown, "Ожидалось ArgumentException при добавлении дубликата ключа");
    }

    [Fact]
    public void Add_Null_Throws()
    {
        var tc = new TestCollections();

        bool thrown = false;
        try
        {
            tc.Add(null!);
        }
        catch (ArgumentNullException)
        {
            thrown = true;
        }

        Assert.True(thrown, "Ожидалось ArgumentNullException при добавлении null");
    }

    // ---------- Remove ----------

    [Fact]
    public void Remove_ExistingElement_ReturnsTrue()
    {
        var tc = new TestCollections();
        Assert.True(tc.Remove(tc.First));
    }

    [Fact]
    public void Remove_ExistingElement_DecreasesAllCounts()
    {
        var tc = new TestCollections();
        int c = tc.Col1.Count;

        tc.Remove(tc.First);

        Assert.Equal(c - 1, tc.Col1.Count);
        Assert.Equal(c - 1, tc.Col2.Count);
        Assert.Equal(c - 1, tc.Col3.Count);
        Assert.Equal(c - 1, tc.Col4.Count);
    }

    [Fact]
    public void Remove_ExistingElement_RemovesFromAllCollections()
    {
        var tc = new TestCollections();
        tc.Remove(tc.Middle);

        Assert.DoesNotContain(tc.Middle, tc.Col1);
        Assert.DoesNotContain(tc.Middle.ToString(), tc.Col2);
        Assert.False(tc.Col3.ContainsKey(tc.Middle.GetBaseCopy()));
        Assert.False(tc.Col3.ContainsValue(tc.Middle));
        Assert.False(tc.Col4.ContainsKey(tc.Middle.ToString()));
    }

    [Fact]
    public void Remove_NonExistentElement_ReturnsFalse()
    {
        var tc = new TestCollections();
        Assert.False(tc.Remove(tc.NotFound));
    }

    [Fact]
    public void Remove_NonExistentElement_DoesNotChangeCounts()
    {
        var tc = new TestCollections();
        int c1 = tc.Col1.Count;

        tc.Remove(tc.NotFound);

        Assert.Equal(c1, tc.Col1.Count);
    }

    [Fact]
    public void Remove_Twice_SecondReturnsFalse()
    {
        var tc = new TestCollections();

        Assert.True(tc.Remove(tc.First));
        Assert.False(tc.Remove(tc.First));
    }

    [Fact]
    public void Remove_Null_ReturnsFalse()
    {
        var tc = new TestCollections();
        Assert.False(tc.Remove(null!));
    }

    // ---------- Smoke-тест MeasureAll ----------
    [Fact]
    public void MeasureAll_DoesNotThrow()
    {
        var tc = new TestCollections();

        bool thrown = false;
        try
        {
            tc.MeasureAll(10);
        }
        catch (Exception)
        {
            thrown = true;
        }

        Assert.False(thrown, "MeasureAll не должен выбрасывать исключений");
    }

    // ---------- Вспомогательное ----------

    private static Monarchy CreateUniqueMonarchy()
    {
        var m = new Monarchy();
        m.RandomInit();
        m.Name = "ТЕСТ-УНИКУМ-" + Guid.NewGuid().ToString("N");
        return m;
    }
}