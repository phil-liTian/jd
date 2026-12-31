using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MallCard
{
    public class MQOpenOrBindingMallCardRequest : RequestModel, ISearchKey
    {
        public string MallType { get; set; }
        public MQOpenOrBindingMallCardModel Data { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{Data.MallID},uid:{Data.UID}";
        }
    }
    public class MQOpenOrBindingMallCardModel
    {
        public long ID { get; set; }
        public long ProjectType { get; set; }
        public long MallID { get; set; }
        public long UID { get; set; }
        public long CardTypeID { get; set; }
        public string CardTitle { get; set; }
        public int CardLevel { get; set; }
        public string CardNo { get; set; }
        public double CacheBonus { get; set; }
        public double Bonus { get; set; }
        public double TotalBonus { get; set; }
        public double TotalConsume { get; set; }

        private DateTime? _applyTime;
        /// <summary>
        /// 开卡时间 如果为null则返回SyncTime，如果都为null，则返回当前时间
        /// </summary>
        public DateTime? ApplyTime { get { return _applyTime.HasValue ? _applyTime : SyncTime.HasValue ? SyncTime : DateTime.Now; } set { _applyTime = value; } }
        public string Mobile { get; set; }
        public string RefID { get; set; }
        public bool IsFromThird { get; set; }
        /// <summary>
        /// 是否绑卡
        /// </summary>
        public bool IsBindCard { get; set; }
        public int AuthStatus { get; set; }
        public bool IsBindUser { get; set; }
        public DateTime? SyncTime { get; set; }
        public string UserName { get; set; }
        public Mc.Mall.Enum.GenderType? Gender { get; set; }
        public string IDNum { get; set; }
        public string Birthday { get; set; }
        public string Address { get; set; }
        public string Business { get; set; }
        public string XingYUNCardNO { get; set; }
        public long CreatorID { get; set; }
        public string Creator { get; set; }
        public long UpdatorID { get; set; }
        public string Updator { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime? UpdateTime { get; set; }
        public int Status { get; set; }
        /// <summary>
        /// 用户开卡来源
        /// </summary>
        public Mc.Mall.Enum.DataSource? DataSource { get; set; }
        public bool IsActive { get; set; }
        public long InvitedUID { get; set; }
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }
    }
}
