using Mc.CardVoucher.Service.HostCore.Core;
using Mc.CardVoucher.Service.HostCore.Owin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Service.HostWinS
{
    public partial class MainService : ServiceBase
    {
        IDisposable webapp = null;
        public MainService()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            var host = IniFileHelper.ReadFile("startup", "Host");
            webapp = Microsoft.Owin.Hosting.WebApp.Start<Startup>(host);
            //LocalLoger.GetInstance.LogInfo("接口服务启动");
        }

        protected override void OnStop()
        {
            if (webapp != null)
            {
                webapp.Dispose();
                webapp = null;
            }
            //LocalLoger.GetInstance.LogInfo("接口服务停止");
        }

        public void Start(string[] args)
        {
            this.OnStart(args);
        }

        public void Stop()
        {
            this.OnStop();
        }
    }
}
