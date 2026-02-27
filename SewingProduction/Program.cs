using SewingProduction.Helpers;

namespace SewingProduction;

static class Program
{
    [STAThread]
    static void Main()
    {

        Application.SetDefaultFont(Ui.DefaultFont);

        ApplicationConfiguration.Initialize();
        Application.Run(new Forms.LoginForm());
    }
}
