using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autodesk.Revit.UI;
using Autodesk.Revit.DB;
using System.Reflection;
using System.IO;

namespace WpfControlAddin
{
    class app : IExternalApplication
    {
        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }

        public Result OnStartup(UIControlledApplication application)
        {
            application.CreateRibbonTab("qmtran");
            var pannel = application.CreateRibbonPanel("qmtran", "Quyet");

            var bottondata = new PushButtonData("button1", "Hello Work",
                Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "WpfControlAddin.dll"),
                "WpfControlAddin.command");

            pannel.AddItem(bottondata);

            var pannel1 = application.CreateRibbonPanel("qmtran", "Quyet1");
            var bottondata1 = new PushButtonData("button2", "Hello Work1",
                Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "WpfControlAddin.dll"),
                "WpfControlAddin.getelementid");

            pannel1.AddItem(bottondata1);

            return Result.Succeeded;
        }
    }
}
