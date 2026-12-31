using Mc.Promotion.Service.HostCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.HostWinS
{
    partial class MainService : ServiceBase
    {
        IDisposable webapp = null;

        public MainService()
        {
            this.ServiceName = "Mc.Promotion.Service.HostWinS";
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            var host = IniFileHelper.ReadFile("startup", "Host");
            //webapp = Microsoft.Owin.Hosting.WebApp.Start<Startup>(host);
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
