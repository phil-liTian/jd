using ShoppingMall.Task.OrderService.JDSend;
using ShoppingMall.Task.OrderService.Config;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ShoppingMall.Task.OrderService.PackUp;
using ShoppingMall.Task.OrderService.Group;
using ShoppingMall.Task.OrderService.ClientMessage;
using ShoppingMall.Task.OrderService.ImsMessage;

namespace ShoppingMall.Task.OrderService.Host
{
    public partial class Service1 : ServiceBase
    {
        public Service1()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            //预生产连接的正式数据库，所以在预生产中不需要启动此服务
            if (WebConfig.EnvironmentType == 1) { return; }

            try
            {
                //ThirdPartyOrderBuyTaskHandle.GetInstance.Run();
                HandleHelper.Run();
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError("OnStart Error", ex);
            }
        }

        protected override void OnStop()
        {
            if (WebConfig.EnvironmentType == 1) { return; }

            try
            {
                HandleHelper.Stop();


            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError("OnStop Error", ex);
            }
        }

        public void Start(string[] args)
        {
            this.OnStart(args);
        }
    }
}
