using Newtonsoft.Json;
using ShoppingMall.ContractModel.Message.Mg;
using ShoppingMall.Entity.Other;
using ShoppingMall.Entity.Task;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.MPMessage.SDK.request;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.MPMessage.SDK.Service
{
    public class AfterSaleMgMsgService : IServiceBase
    {
        #region 仓储
        private MPMessageTaskRepository mPMessageTaskRep => RepositoryContainer.Resolve<MPMessageTaskRepository>();
        #endregion
        private MPMessageTask _task;
        private MgMessageRequest request = new MgMessageRequest();
        private bool needSend = true;
        public void GetParam(MPMessageTask task, List<long> userIds)
        {
            request = new MgMessageRequest();
            request.UserIds = userIds;
            _task = task;
            needSend = true;
            if (userIds == null || userIds.Count == 0)
            {
                TaskFinish("没有配置");
                needSend = false;
                return;
            }
            var obj = JsonConvert.DeserializeObject<ReturnOrderMessageMv>(task.JsonStr);
            obj.Title = ConfigurationManager.AppSettings["AfterSaleMessageTitle"];
            request.Parameters = SendMgMessageHepler.ReturnOrderMessageMvToDic(obj);
            request.TemplateMsgType = MPMessageTemplateType.AftersaleHandle.ToString();
        }

        public void Send()
        {
            try
            {
                if (!needSend)
                {
                    return;
                }
                var res = SendMgMessageHepler.SendMgMessage(request);
                TaskFinish(res);
            }
            catch (Exception ex)
            {

                TaskFinish(ex.Message);
            }
        }

        public void TaskFinish(string msg)
        {
            mPMessageTaskRep.TaskFinish(_task.ID, msg, request.UserIds);
        }
    }
}
