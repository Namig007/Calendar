using System.Windows.Forms;  
using Calendar;               

namespace Calendar;

static class Program
{
    
    [STAThread]
    static void Main()
    {
        
        ApplicationConfiguration.Initialize();
        Application.Run(new Form1());
    }
}