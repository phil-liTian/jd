using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Model.JCQ;
using System;

namespace ShoppingMall.ThirdParty.Service.Impl.JCQ.Service
{
    /// <summary>
    /// 售后服务单创建成功
    /// </summary>
    public class AfsCreateService : JCQBaseService<CT_AFS_Create_Body>
    {
        #region GetInstance
        private static Lazy<AfsCreateService> _instance = new Lazy<AfsCreateService>(() => new AfsCreateService());
        public static AfsCreateService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private string _ApiName = "售后服务单创建成功";

        private string _Topic = JCQTopics.ct_afs_create;

        private string _Ack = "false";

        private int _Size = 1;
        public override string ApiName { get => _ApiName; set => _ApiName = value; }
        public override string Topic { get => _Topic; set => _Topic = value; }
        public override string Ack { get => _Ack; set => _Ack = value; }
        public override int Size { get => _Size; set => _Size = value; }
    }
}
