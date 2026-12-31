using Mc.Coupon.API.HostCore.Owin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.HostWinS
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
            Console.WriteLine("服务地址：{0}",host);
            Console.WriteLine("正在启动服务中...");
            webapp = Microsoft.Owin.Hosting.WebApp.Start<Startup>(host);
            Mc.Log.Log4Helper.GetInstance.Info("启动服务...");
        }

        protected override void OnStop()
        {
            if (webapp != null)
            {
                webapp.Dispose();
                webapp = null;
                Mc.Log.Log4Helper.GetInstance.Info("停止服务...");
            }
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
