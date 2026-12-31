using Mc.InvoiceCenter.ClientApp.API.HostCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.ClientApp.API.HostWinS
{
    public partial class MainService : ServiceBase
    {
        IDisposable webapp = null;

        public MainService()
        {
            this.ServiceName = "Mc.InvoiceCenter.ClientApp.API.HostWinS";
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            string host = IniFileHelper.ReadFile("startup", "Host");
            webapp = Microsoft.Owin.Hosting.WebApp.Start<Startup>(host);/*"http://localhost:8389/"*/
        }

        protected override void OnStop()
        {
            if (webapp != null)
            {
                webapp.Dispose();
                webapp = null;
            }
        }
    }
}
