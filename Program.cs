using System;
using System.Diagnostics;

class HeavyPmpu
{
    private static int _nextId = 1;
    private static int _finalizedCount = 0;

    public int Id { get; private set; }

    private String[] _data = new String[10000];
    
    public HeavyPmpu()
    {
        Id = _nextId++;

        for (int i = 0; i < _data.Length; i++)
        {
            _data[i] = "PMPU";
        }

        if (Id % 100 == 0)
        {
            Console.WriteLine($"Создан объект №{Id}");
        }
    }

    ~HeavyPmpu()
    {
        _finalizedCount++;
        if (_finalizedCount % 100 == 0)
        {
            Console.WriteLine($"Финализирован №{Id}. Всего: {_finalizedCount}");
        }
    }
}

class Program
{
    static void Main()
    {

        int objectCount = 500;  
        Console.WriteLine($"Общее количество объектов: {objectCount}\n");

        var stopwatch = Stopwatch.StartNew();
        bool firstCheck = true;
        
        for (int i = 0; i < objectCount; i++)
        {

            var MassiveObj = new HeavyPmpu();

            if (i % 50 == 0 && i > 0)
            {
                int gen0Collections = GC.CollectionCount(0);
                
                if (gen0Collections > 0 && firstCheck)
                {
                    firstCheck = false;
                    Console.WriteLine($"\nПервая сборка мусора на {i}");



                }
            }
        }
        
        stopwatch.Stop();
        Console.WriteLine($"\nВремя создания {stopwatch.ElapsedMilliseconds} мс");
        
        stopwatch.Restart();

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        
        stopwatch.Stop();
        
        Console.WriteLine($"\nВремя сборки GC {stopwatch.ElapsedMilliseconds} мс");
        
        Console.WriteLine($"Gen0 сборок: {GC.CollectionCount(0)}");
        Console.WriteLine($"Gen1 сборок: {GC.CollectionCount(1)}");
        Console.WriteLine($"Gen2 сборок: {GC.CollectionCount(2)}");
        

        long memoryAfter = GC.GetTotalMemory(true);
        Console.WriteLine($"\nПамять после полной очистки: {memoryAfter / 1024} КБ");
        Console.ReadKey();
    }
}