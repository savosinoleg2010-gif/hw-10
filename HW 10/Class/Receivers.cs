// Получатель — устройство «Свет»
public class Light
{
    public void TurnOn()
    {
        Console.WriteLine("Свет включён.");
    }

    public void TurnOff()
    {
        Console.WriteLine("Свет выключен.");
    }
}

// Получатель — устройство «Стереосистема»
public class Stereo
{
    public void TurnOn()
    {
        Console.WriteLine("Стереосистема включена.");
    }

    public void SetVolume(int volume)
    {
        Console.WriteLine($"Громкость установлена на {volume}.");
    }

    public void TurnOff()
    {
        Console.WriteLine("Стереосистема выключена.");
    }

    public void SetCDMode()
    {
        Console.WriteLine("Установлен режим CD.");
    }
}