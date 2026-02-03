using System.Windows;
using QuestPDF.Infrastructure;

namespace ScheduleEditor
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Configure QuestPDF to use Community license
            QuestPDF.Settings.License = LicenseType.Community;
        }
    }
}
