public class Program
{
    public static void Main()
    {
        Console.WriteLine("--- Настройка пульта управления ---");

        var light = new Light();
        var stereo = new Stereo();
        var remoteControl = new RemoteControl();

        //  включение света
        remoteControl.SetCommand(new LightOnCommand(light));
        remoteControl.PressButton();

        //  включение стереосистемы
        remoteControl.SetCommand(new StereoOnWithCDCommand(stereo));
        remoteControl.PressButton();

        // выключение света
        remoteControl.SetCommand(new LightOffCommand(light));
        remoteControl.PressButton();
    }
}