using System;

internal abstract class MusicalInstrument
{
    protected MusicalInstrument(string name, string characteristics)
    {
        Name = name;
        Characteristics = characteristics;
    }

    public string Name { get; set; }

    public string Characteristics { get; set; }

    public abstract void Sound();

    public abstract void History();

    public virtual void Show()
    {
        Console.WriteLine($"Інструмент: {Name}");
    }

    public virtual void Desc()
    {
        Console.WriteLine($"Опис: {Name} - {Characteristics}.");
    }
}

internal class Violin : MusicalInstrument
{
    public Violin(string name, string characteristics) : base(name, characteristics)
    {
    }

    public override void Sound()
    {
        Console.WriteLine("Скрипка співає: з-з-з-ііі-ііі-ііі...");
    }

    public override void Desc()
    {
        Console.WriteLine($"Опис: {Name} - смичковий інструмент найвищого регістру. Характеристики: {Characteristics}.");
    }

    public override void History()
    {
        Console.WriteLine("Історія: сучасна скрипка сформувалась у XVI столітті в Італії, зокрема в Кремоні, де працювали майстри родини Аматі.");
    }
}

internal class Trombone : MusicalInstrument
{
    public Trombone(string name, string characteristics) : base(name, characteristics)
    {
    }

    public override void Sound()
    {
        Console.WriteLine("Тромбон гуде: ту-у-у-ууу-уууу...");
    }

    public override void Desc()
    {
        Console.WriteLine($"Опис: {Name} - мідний духовий інструмент із висувною кулісою. Характеристики: {Characteristics}.");
    }

    public override void History()
    {
        Console.WriteLine("Історія: предок тромбона, сакбут, з'явився в Європі у XV столітті, а в сучасному вигляді інструмент закріпився в оркестрах з кінця XVIII століття.");
    }
}

internal class Ukulele : MusicalInstrument
{
    public Ukulele(string name, string characteristics) : base(name, characteristics)
    {
    }

    public override void Sound()
    {
        Console.WriteLine("Укулеле дзвенить: тринь-тринь-дзинь...");
    }

    public override void Desc()
    {
        Console.WriteLine($"Опис: {Name} - невелика щипкова гітара гавайського походження. Характеристики: {Characteristics}.");
    }

    public override void History()
    {
        Console.WriteLine("Історія: укулеле виникло на Гаваях у 1880-х роках на основі невеликих гітар, які привезли португальські переселенці.");
    }
}

internal class Cello : MusicalInstrument
{
    public Cello(string name, string characteristics) : base(name, characteristics)
    {
    }

    public override void Sound()
    {
        Console.WriteLine("Віолончель співає глибоко: ву-у-у-оооо-оооо...");
    }

    public override void Desc()
    {
        Console.WriteLine($"Опис: {Name} - великий смичковий інструмент низького регістру. Характеристики: {Characteristics}.");
    }

    public override void History()
    {
        Console.WriteLine("Історія: віолончель з'явилась в Італії на початку XVI століття, а як сольний інструмент розквітла в епоху бароко.");
    }
}
