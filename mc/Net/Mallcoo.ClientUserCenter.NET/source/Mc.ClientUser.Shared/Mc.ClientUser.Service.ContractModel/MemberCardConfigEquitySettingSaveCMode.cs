using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel
{
    public class MemberCardConfigEquitySettingSaveResponse : ResponseModel
    { 
    
    }
    public class MemberCardConfigEquitySettingSaveRequest : RequestModel, ISearchKey
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 可见范围，详情
        /// </summary>
        public List<MemberCardConfigEquitySettingSaveCmodel> MemberCardConfigEquitySettingList { get; set; }


        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }
    public class MemberCardConfigEquitySettingSaveCmodel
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
