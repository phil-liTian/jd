using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.ContractModel.DTO.Service.Custom
{
    public class CouponPutInParam : BaseParam

    {
        /// <summary>
        /// 券投放信息
        /// </summary>
       public List<PutInInfo> PutInfoList { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 应用ID
        /// </summary>
        public string APPID { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperatingID { get; set; }
        /// <summary>
        /// 操作人名称
        /// </summary>
        public string OperatingName { get; set; }
    }

    public class PutInInfo {

        /// <summary>
        /// 券规则ID
        /// </summary>
        public long CVRID { get; set; }
        /// <summary>
        /// 卡券类型
        /// </summary>
        public int CouponType { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string CouponName { get; set; }

        /// <summary>
        /// 券规则编号
        /// </summary>
        public string CouponRuleNo { get; set; }

        /// <summary>
        /// 投放库存
        /// </summary>
        public int PutInStoreCount { get; set; }


        /// <summary>
        /// 操作库存(库存增减)
        /// </summary>
        public int OperationCount { get; set; }

        /// <summary>
        /// 每人最多领取数量（输入数字正整数）
        /// </summary>
        public int EPMaxGet { get; set; }

        /// <summary>
        /// 是否开启每人无限领取
        /// </summary>
        public bool IsEPMaxGetInfinite { get; set; }

        /// <summary>
        /// 每日最多领取数量（输入数字正整数）
        /// </summary>
        public int EDMaxGet { get; set; }

        /// <summary>
        /// 是否开启每日无限领取
        /// </summary>
        public bool IsEDMaxGetInfinite { get; set; }
    }
}
