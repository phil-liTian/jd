using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class MallAllowanceModel
    {
        /// <summary>
        /// 补贴ID
        /// </summary>
        public string AllowanceID { get; set; }

        /// <summary>
        /// 补贴类型 (0|注册用户，1|会员)
        /// </summary>
        public int AllowanceTarget { get; set; }

        /// <summary>
        /// 补贴类型 (0|现金，1|时间)
        /// </summary>
        public int AllowanceType { get; set; }

        /// <summary>
        /// 补贴抵扣时间
        /// </summary>
        public double AllowanceTime { get; set; }

        /// <summary>
        /// 补贴抵扣金额
        /// </summary>
        public double AllowanceAmount { get; set; }
    }

    public class GetMallAllowanceRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 会员卡卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 会员手机号
        /// </summary>
        public string Mobile { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{UserID}_{CardNo}_{Mobile}";
        }
    }

    public class GetMallAllowanceResponse : ResponseModel<MallAllowanceModel>
    {

    }

    public class UseMallAllowanceRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 补贴ID
        /// </summary>
        public string AllowanceID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 会员卡卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 会员手机号
        /// </summary>
        public string Mobile { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{UserID}_{CardNo}_{Mobile}";
        }
    }

    public class UseMallAllowanceResponse : ResponseModel
    {

    }
}
