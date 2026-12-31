using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel
{
    public class MemberCardConfigEquitySettingRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    public class MemberCardConfigEquitySettingResponse : ResponseModel<MemberCardConfigEquitySettingCModel>
    { 
        
    }
    public class MemberCardConfigEquitySettingCModel
    {
        /// <summary>
        ///自增主键
        /// </summary>        
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>        
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>        
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 可见范围详情
        /// </summary>
        public List<MemberCardConfigEquitySettingDetailCModel> MemberCardConfigEquitySettingDetailList { get; set; }
    }

    /// <summary>
    /// 可见范围详情
    /// </summary>
    public class MemberCardConfigEquitySettingDetailCModel
    {
        /// <summary>
        /// 会员卡ID
        /// </summary>
        public long MemberCardConfigID { get; set; }

        /// <summary>
        /// 可见范围（会员卡IDs）
        /// </summary>
        public List<long> VisibilityCardTypeIDs { get; set; }
    }
}
