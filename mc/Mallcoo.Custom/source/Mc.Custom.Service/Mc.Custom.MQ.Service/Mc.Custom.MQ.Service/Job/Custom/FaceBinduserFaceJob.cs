using Mc.Custom.MQ.Service.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MQ.Service.Job
{
    public class FaceBinduserFaceJob : BaseMQSubscribeJob
    {
        private static FaceBinduserFaceJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new FaceBinduserFaceJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static FaceBinduserFaceJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行FaceBinduserFaceJob.Init初始化方法");
                }
                return _instance;
            }
        }

        public FaceBinduserFaceJob()
        {
            string exChange = "face";
            string routeKey = "face.binduserface";
            string queue = "face.binduserface.custom";
            string mqConfigName = "FaceBinduserFaceJob";
            string jobName = "绑定人脸与用户关系";
            string mallExConfigKey = "Custom_MQ_FaceBinduserFaceMallIDs";
            string connectionString = Config.MasterMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }

        protected override bool MessageReceived(string msg)
        {
            Mc.Util.LocalLog.GetInstance.LogInfo(msg);
            try
            {
                var requestData = JsonConvert.DeserializeObject<ClientApp.Service.ContractModel.Face.MQFaceBinduserFaceRequest>(msg);
                if (MallIDs.Contains(requestData.MallID))
                {
                    //为绑定且识别成功
                    if (requestData.Type == 1 && requestData.IsSuccess == true)
                    {
                        Mc.Custom.Client.APIClient.GetInstance.MQFaceBinduserFace(requestData);
                    }
                    //var result = Mc.Custom.Client.APIClient.GetInstance.MemberQuestClear(item).Result;
                }
                //else
                //{
                //    Mc.Util.LocalLog.GetInstance.LogInfo($"MallID:{item.MallID},UID:{item.UserID},未配置绑定人脸与用户关系订阅，忽略");
                //}

                return true;
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
            }
            return true;
        }
    }
}
