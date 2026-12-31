using Mc.Mall.Service.HostCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.HostWinS
{
    public partial class Service1 : ServiceBase
    {
        //string host = System.Configuration.ConfigurationManager.AppSettings["Host"];
        string host = IniFileHelper.ReadFile("startup", "Host");
        IDisposable webapp = null;
        public Service1()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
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
