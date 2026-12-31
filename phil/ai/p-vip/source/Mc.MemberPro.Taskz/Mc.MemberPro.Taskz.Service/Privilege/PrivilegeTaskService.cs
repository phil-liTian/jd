using Mc.HF.ContractModels;
using Mc.MemberPro.Code;
using Mc.MemberPro.ContractModel.Task.Privilege;
using Mc.MemberPro.Entity.Orders;
using Mc.MemberPro.Taskz.Repository.Orders;
using Newtonsoft.Json;
using Raven.Message.RabbitMQ.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Service
{
    /// <summary>
    /// 接收BI上传的权益相关
    /// </summary>
    public class PrivilegeTaskService
    {
        #region Init
        /// <summary>
        /// 会员发放权益表仓储
        /// </summary>
        private readonly MemberSendPrivilegeRepository memberSendPrivilegeRep;

        public PrivilegeTaskService(MemberSendPrivilegeRepository memberSendPrivilegeRepository)
        {
            this.memberSendPrivilegeRep = memberSendPrivilegeRepository;
        }
        #endregion

        /// <summary>
        /// 获取消息队列客户端
        /// </summary>
        private readonly IRabbitClient rabbitClient = MQClient.GetClient();

        /// <summary>
        /// 接收BI上传的权益发放记录任务 是否已经成功订阅
        /// </summary>
        private static bool BISubscribe_IsSubscribe = false;

        /// <summary>
        /// 接收BI上传的权益发放记录任务【用于退款】 是否已经成功订阅
        /// </summary>
        private static bool BISubscribe_ForRefund_IsSubscribe = false;

        #region 接收BI上传的权益发放记录任务
        /// <summary>
        /// 接收BI上传的权益发放记录任务
        /// </summary>
        /// <returns></returns>
        public JobResponse BISubscribe()
        {
            var result = new JobResponse();
            if (BISubscribe_IsSubscribe)
            {
                result.Message = "只需要订阅一次就行";
                return result;
            }

            //注：之所以不用“UpLoadDataModel”类型，是因为如果有某一列的值不能序列化导致报错，则此消息会一直不能消费
            BISubscribe_IsSubscribe = rabbitClient.Subscribe(ConfigHelper.Privilege_UpLoadData_MQ_Queue, ConfigHelper.Privilege_UpLoadData_MQ_Exchange
            , ConfigHelper.Privilege_UpLoadData_MQ_RouteKey, (x) => { return Received(x); });

            if (BISubscribe_IsSubscribe)
            {
                LogUtil.GetInstance.LogInfo("订单BI上传权益发放记录的消息队列[BISubscribe]:订阅成功");
            }
            else
            {
                LogUtil.GetInstance.LogError($"订单BI上传权益发放记录的消息队列[BISubscribe]:订阅失败");
            }
            result.Code = BISubscribe_IsSubscribe ? 1 : -1;
            result.Message = BISubscribe_IsSubscribe ? "订阅成功" : "订阅失败";
            return result;
        }

        /// <summary>
        /// 接收数据并处理保存
        /// </summary>
        /// <param name="postData">消息队列中传入的数据</param>
        /// <returns></returns>
        private bool Received(string postData)
        {
            var traceId = LogUtil.GetInstance.GetTraceId();
            //消息体拼接
            UpLoadDataModel data = ConvertToModel(postData, "BISubscribe", traceId);
            if (data == null) { return true; }

            #region 上传权益发放记录到数据库中
            var uploadDataRequest = new ContractModel.Service.V1.Privilege.UploadDataRequest()
            {
                GrantChannel = Enum.PrivilegeGrantChannel.Marketing_Automation,
                GrantType = Enum.PrivilegeGrantType.Marketing_Automation_Grant,
                Type = Enum.PrivilegeType.Marketing_Automation,
                GrantTime = data.GrandTime,
                MallID = data.MallID,
                RequestID = data.RequestID,
                RuleID = data.RuleID,
                UserID = data.UserID,
                ResourceContentList = data.ResourceContentList
            };
            var uploadDataResponse = Mc.MemberPro.Service.Client.APIClient.GetInstance.PrivilegeRecordUploadData(uploadDataRequest);
            if (uploadDataResponse.Code != CodeEnum.Success.GetValue() && uploadDataResponse.Code != CodeEnum.RepeatSubmit.GetValue())
            {
                LogUtil.GetInstance.LogError($"订单BI上传权益发放记录的消息队列[BISubscribe]:PrivilegeRecordUploadData Fail——{JsonConvert.SerializeObject(uploadDataResponse)}", traceId);
            }
            #endregion

            return true;
        }

        /// <summary>
        /// 将消息内容转换为实体
        /// </summary>
        /// <param name="postData"></param>
        /// <param name="msgType">区分是哪个任务的</param>
        /// <param name="traceId"></param>
        /// <returns></returns>
        private UpLoadDataModel ConvertToModel(string postData, string msgType, string traceId)
        {
            UpLoadDataModel data = null;
            if (string.IsNullOrEmpty(postData))
            {
                LogUtil.GetInstance.LogError($"订单BI上传权益发放记录的消息队列[{msgType}]:接收postData为空", traceId);
                return data;
            }
            LogUtil.GetInstance.LogInfo($"订单BI上传权益发放记录的消息队列[{msgType}]:接收postData——{postData}", traceId);

            #region 将消息转换为对应实体
            try
            {
                data = Newtonsoft.Json.JsonConvert.DeserializeObject<UpLoadDataModel>(postData);
            }
            catch (Exception ex)
            {
                LogUtil.GetInstance.LogError($"订单BI上传权益发放记录的消息队列[{msgType}]:postData序列化报错——{ex.Message}", traceId);
                return data;
            }
            if (data == null)
            {
                LogUtil.GetInstance.LogError($"订单BI上传权益发放记录的消息队列[{msgType}]:postData序列化后为空", traceId);
                return data;
            }
            #endregion

            return data;
        }
        #endregion


        #region 接收BI上传的权益发放记录任务【用于退款】
        /// <summary>
        /// 接收BI上传的权益发放记录任务【用于退款】
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> BISubscribe_ForRefund()
        {
            if (BISubscribe_ForRefund_IsSubscribe)
            {
                return JobResponse.Ok(null, "只需要订阅一次就行");
            }

            //注：之所以不用“UpLoadDataModel”类型，是因为如果有某一列的值不能序列化导致报错，则此消息会一直不能消费
            BISubscribe_ForRefund_IsSubscribe = rabbitClient.Subscribe(ConfigHelper.Privilege_Refund_UpLoadData_MQ_Queue, ConfigHelper.Privilege_UpLoadData_MQ_Exchange
            , ConfigHelper.Privilege_UpLoadData_MQ_RouteKey, (x) =>
            {
                Received_ForRefund(x).Wait();
                return true;
            });

            string msgEnding = BISubscribe_ForRefund_IsSubscribe ? "订阅成功" : "订阅失败";
            LogUtil.GetInstance.LogInfo($"订单BI上传权益发放记录的消息队列[BISubscribe_ForRefund]:{msgEnding}");

            return new JobResponse<string>() { Code = BISubscribe_ForRefund_IsSubscribe ? 1 : -1, Message = msgEnding };
        }

        /// <summary>
        /// 接收数据并处理保存
        /// </summary>
        /// <param name="postData">消息队列中传入的数据</param>
        /// <returns></returns>
        public async Task<bool> Received_ForRefund(string postData)
        {
            var traceId = LogUtil.GetInstance.GetTraceId();

            //消息体拼接
            UpLoadDataModel data = ConvertToModel(postData, "BISubscribe_ForRefund", traceId);
            if (data == null) { return true; }
            if (data.ResourceContentList == null || data.ResourceContentList.Count == 0)
            {
                LogUtil.GetInstance.LogError($"订单BI上传权益发放记录的消息队列[BISubscribe_ForRefund]:消息内容中的ResourceContentList字段为空——{postData}", traceId);
                return true;
            }

            List<MemberSendPrivilege> privilegeList = new List<MemberSendPrivilege>(data.ResourceContentList.Count);
            foreach (var resource in data.ResourceContentList)
            {
                //目前退款权益处理只支持券和积分
                if (resource.Type != Enum.PrivilegeResourceType.Coupon && resource.Type != Enum.PrivilegeResourceType.integral)
                {
                    continue;
                }

                //获取权益发放实体
                MemberSendPrivilege privilege = GetPrivilegeEntity(data, resource);
                privilegeList.Add(privilege);

                //多张券会聚合成一条数据，此处需要拆分成每张券一条权益数据，方便随意选择某几张券作废
                if (resource.Type == Enum.PrivilegeResourceType.Coupon && resource.Quantity > 1)
                {
                    for (int i = 1; i < resource.Quantity; i++)
                    {
                        MemberSendPrivilege copyPrivilege = Newtonsoft.Json.JsonConvert.DeserializeObject<MemberSendPrivilege>(Newtonsoft.Json.JsonConvert.SerializeObject(privilege));
                        privilegeList.Add(copyPrivilege);
                    }
                }
            }

            //批量新增到数据库中
            await memberSendPrivilegeRep.AddBatch(privilegeList);
            return true;
        }

        /// <summary>
        /// 获取会员发放权益实体
        /// </summary>
        /// <param name="data">消息体</param>
        /// <param name="resource">消息体中的资源</param>
        /// <returns></returns>
        private static MemberSendPrivilege GetPrivilegeEntity(UpLoadDataModel data, ContractModel.Service.V1.Privilege.ResourceContent resource)
        {
            MemberSendPrivilege privilege = new MemberSendPrivilege()
            {
                IdentityID = data.RequestID,
                MallID = data.MallID,
                UserID = data.UserID,
                BusinessType = Enum.BusinessType.IMS,
                ResourceType = resource.Type,
                ThirdPartyID1 = data.RuleID,
                ThirdPartyName1 = data.RuleName,
                Quantity = resource.Quantity,
                SendTime = data.GrandTime,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now
            };

            if (resource.Type == Enum.PrivilegeResourceType.Coupon)
            {
                privilege.Quantity = 1; //券是1张一条权益数据
                privilege.ThirdPartyID2 = resource.RefID;
                privilege.ThirdPartyID3 = resource.BatchID;
                privilege.ResourceContent = resource.Name;
            }
            else if (resource.Type == Enum.PrivilegeResourceType.integral)
            {
                privilege.ResourceContent = $"{resource.Quantity} 积分";
            }

            return privilege;
        }
        #endregion
    }
}
