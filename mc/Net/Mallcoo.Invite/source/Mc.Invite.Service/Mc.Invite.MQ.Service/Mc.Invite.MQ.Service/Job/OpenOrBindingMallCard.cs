using Mc.Invite.MQ.Service.Util;
using Mc.Invite.ClientApp.Service.ContractModel.Invite;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.ClientApp.Service.ContractModel.Home;

namespace Mc.Invite.MQ.Service.Job
{
    public class OpenOrBindingMallCard : BaseMQSubscribeWithChildJob<InvitSuccessRequest>
    {
        static OpenOrBindingMallCard()
        {
            _instance = new OpenOrBindingMallCard();
        }
        private static OpenOrBindingMallCard _instance;
        /// <summary>
        /// 获取实例
        /// </summary>
        public static OpenOrBindingMallCard GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行OpenOrBindingMallCard.Init初始化方法");
                }
                return _instance;
            }
        }

        public OpenOrBindingMallCard()
        {
            string exChange = "user";
            string routeKey = "user.mallcard";
            string queue = "user.mallcard.Invite";
            string mqConfigName = "OpenOrBindingMallCardJob";
            string jobName = "开绑卡事件";
            string mallExConfigKey = "Invite_MQ_OpenOrBindingMallCard";
            string connectionString = Config.MQ_User_ConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }

        public override async Task CheckUpdate()
        {
            //var mallPlugins =  await Mc.AppStore.Client.APIClient.GetInstance.GetMallPluginListByIDAsync(new AppStore.ClientApp.Service.ContractModel.MallPluginListRequest { 
            //    SerialNo = Config.OA_AppstoreID
            //});

            var mallPlugins = await Mallcoo.PMS.Client.APIClient.GetInstance.GetMaintListAsync(new Mallcoo.PMS.Contract.Request.GetMaintRequest
            {
                ProdCode = Config.PMS_InviteProdCode
            });
            if (mallPlugins.Code == Mallcoo.PMS.Code.CodeEnum.Success)
            {
                if (mallPlugins.Data == null || mallPlugins.Data.Data == null || mallPlugins.Data.Data.Count == 0)
                {
                    MallIDs = new List<long>();
                }
                else
                {
                    var mallids = mallPlugins.Data.Data.Where(e => e.ProdStatus == Mallcoo.PMS.Contract.Enums.ProdStatus.Started)
                        .Select(e => e.MallID).ToList();
                    MallIDs = mallids.Where(e => e.HasValue && e.Value > 0).Select(e => e.Value).ToList();
                }
            }

        }


        protected override bool MessageReceived(string msg)
        {
            try
            {
                var request = JsonConvert.DeserializeObject<InvitSuccessRequest>(msg);
                if (MallIDs.Contains(request.GetMallID()))
                {
                    _ = Task.Run(async () => {
                        await Mc.Invite.Client.APIClient.GetInstance.MQInviteSuccess(request);
                    });
                }
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
            }
            return true;
        }

        protected async override Task SendRequestTask(InvitSuccessRequest request)
        {
            if(request == null)
            { return; }
            var response = await Mc.Invite.Client.APIClient.GetInstance.MQInviteSuccess(request);
#if DEBUG
            if (response.Code != 1)
            {
                Mc.Util.LocalLog.GetInstance.LogInfo($"MallID:{request.MallID},UID:{request.UID},{JobName},{response.Message}");
            }
#endif
        }
    }
}
