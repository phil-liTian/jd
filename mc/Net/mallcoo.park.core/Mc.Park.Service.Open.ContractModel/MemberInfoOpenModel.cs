using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Open.ContractModel
{
    public class MemberInfoOpenModel
    {
        /// <summary>
        /// 会员卡等级
        /// </summary>
        public string MemberGrade { get; set; }
    }

    public class GetMemberInfoOpenRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 商场MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 停车场场系统车场编码
        /// </summary>
        public string ParkCode { get; set; }

        /// <summary>
        /// 车牌号码
        /// </summary>
        public string PlateNo { get; set; }

        public string GetSearchKey()
        {
            return PlateNo;
        }
    }

    public class GetMemberInfoOpenResponse : ResponseModel<MemberInfoOpenModel>
    {

    }


    public class MemberCardNoOpenModel
    {
        /// <summary>
        /// 会员卡上卡号
        /// </summary>
        public string CardNo { get; set; }
    }

    public class GetMemberCardNoOpenRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 停车场场系统车场编码
        /// </summary>
        public string ParkCode { get; set; }

        /// <summary>
        /// 车牌号码
        /// </summary>
        public string PlateNo { get; set; }

        public string GetSearchKey()
        {
            return PlateNo;
        }
    }

    public class GetMemberCardNoOpenResponse : ResponseModel<MemberCardNoOpenModel>
    {

    }
}
