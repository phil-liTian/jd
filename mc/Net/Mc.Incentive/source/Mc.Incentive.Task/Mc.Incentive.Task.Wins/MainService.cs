using Mc.Incentive.Task.Core;
using Mc.Incentive.Task.Core.Order;
using Mc.Incentive.Task.Core.Order.SendGift;
using Mc.Incentive.Task.Core.Order.UserExportTask;
using Mc.Incentive.Task.Core.UserInfo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Wins
{
    partial class MainService : ServiceBase
    {
        public MainService()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            //预发布不使用服务
            if (ConfigHelper.EnvironmentType == 1) { return; }

            //初始化相关Service的客户端
            ShardServiceClientInit();

            #region 订单扣除积分相关任务
            OrderPayPoolHandle.GetInstance.Run();
            IncentiveOrderPayHandle.GetInstance.Run();
            #endregion

            #region 订单发放赠品相关任务
            OrderSendPoolHandle.GetInstance.Run();
            SendGiftHandle.GetInstance.Run();
            #endregion

            //库存回滚任务
            StoreRollbackHandle.GetInstance.Run();

            //订单总发送状态自动更新服务
            SendStateHandle.GetInstance.Run();

            //导出数据Excel
            JoinRecordListHandle.GetInstance.Run();

            //所有表的用户信息补全
            UserCompletionHandle.GetInstance.Run();
        }

        protected override void OnStop()
        {
            //预发布不使用服务
            if (ConfigHelper.EnvironmentType == 1) { return; }

            #region 订单扣除积分相关任务
            OrderPayPoolHandle.GetInstance.Stop();
            IncentiveOrderPayHandle.GetInstance.Stop();
            #endregion

            #region 订单发放赠品相关任务
            OrderSendPoolHandle.GetInstance.Stop();
            SendGiftHandle.GetInstance.Stop();
            #endregion

            //库存回滚任务
            StoreRollbackHandle.GetInstance.Stop();

            //订单总发送状态自动更新服务
            SendStateHandle.GetInstance.Stop();

            //导出数据Excel
            JoinRecordListHandle.GetInstance.Stop();

            //所有表的用户信息补全
            UserCompletionHandle.GetInstance.Stop();
        }

        public void Start(string[] args)
        {
            this.OnStart(args);
        }

        public new void Stop()
        {
            this.OnStop();
        }

        /// <summary>
        /// 初始化相关Service的客户端
        /// </summary>
        private void ShardServiceClientInit()
        {
            //用户中心
            var userServiceRPCClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigHelper.Service_User);
            Mc.ClientUser.Service.Client.APIClient.Init(userServiceRPCClient);

            //满赠service
            var incentiveRPCClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigHelper.Service_Incentive);
            Mc.Incentive.Service.Client.APIClient.Init(incentiveRPCClient);
        }
    }
}
