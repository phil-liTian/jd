using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Model.JCQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JCQ.Service
{
    /// <summary>
    /// 售后服务单全流程
    /// </summary>
    public class AfsStepResultService : JCQBaseService<CT_AFS_Step_Result_Body>
    {
        #region GetInstance
        private static Lazy<AfsStepResultService> _instance = new Lazy<AfsStepResultService>(() => new AfsStepResultService());
        public static AfsStepResultService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private string _ApiName = "售后服务单全流程";

        private string _Topic = JCQTopics.ct_afs_step_result;

        private string _Ack = "false";

        private int _Size = 1;
        public override string ApiName { get => _ApiName; set => _ApiName = value; }
        public override string Topic { get => _Topic; set => _Topic = value; }
        public override string Ack { get => _Ack; set => _Ack = value; }
        public override int Size { get => _Size; set => _Size = value; }
    }
}
