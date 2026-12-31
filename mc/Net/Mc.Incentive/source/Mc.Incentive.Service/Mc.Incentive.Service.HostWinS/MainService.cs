using Mc.Incentive.Service.HostCore;
using Mc.Incentive.Service.HostWinS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.HostWins
{
    partial class MainService : ServiceBase
    {
        IDisposable webapp = null;
        public MainService()
        {
            this.ServiceName = "Mc.Incentive.Service.HostWinS";
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            var host = IniFileHelper.ReadFile("startup", "Host");
            webapp = Microsoft.Owin.Hosting.WebApp.Start<Startup>(host);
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
