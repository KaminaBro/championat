using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using System.Linq;


namespace ToAndR.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Gmail { get; set;}
    [ObservableProperty]
    public partial string Password { get; set;}
    [RelayCommand]
    private async Task Enter()
    {    
        using(ToandRContext db = new ToandRContext())
        {
            Personal personal=db.Personals.FirstOrDefault(p=>p.Gmail == Gmail && p.Password == Password);
            if(personal != null)
            {
                var defWindow = new DefWindow();
                defWindow.Show();
             //   CloseRequest?.Invoke(true);
            }
            else 
            {
                var box = MessageBoxManager.GetMessageBoxStandart("Ошибка! Нет такого пользователя или пароль не правильный", ButtonEnum.Ok);
                await box.ShowAsync();
            }
        }
    }
}
