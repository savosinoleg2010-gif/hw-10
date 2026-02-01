// Пульт управления
public class RemoteControl
{
    private ICommand _currentCommand;

    public void SetCommand(ICommand command)
    {
        _currentCommand = command;
        Console.WriteLine("Кнопка запрограммирована.");
    }

    public void PressButton()
    {
        if (_currentCommand != null)
        {
            Console.WriteLine("Нажимаем кнопку...");
            _currentCommand.Execute();
        }
        else
        {
            Console.WriteLine("Команда не задана.");
        }
    }
}