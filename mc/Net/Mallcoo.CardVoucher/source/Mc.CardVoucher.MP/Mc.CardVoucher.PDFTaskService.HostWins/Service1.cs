using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.PDFTaskService.HostWins
{
    partial class Service1 : ServiceBase
    {
        public Service1()
        {
            //Loger.GetInstance.LogInfo("Service1");
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            //Loger.GetInstance.LogInfo("服务启动");
            // TODO: 在此处添加代码以启动服务。
            CreatePDFHandle.GetInstance.Run();
        }

        protected override void OnStop()
        {
            // TODO: 在此处添加代码以执行停止服务所需的关闭操作。
            CreatePDFHandle.GetInstance.Stop();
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
