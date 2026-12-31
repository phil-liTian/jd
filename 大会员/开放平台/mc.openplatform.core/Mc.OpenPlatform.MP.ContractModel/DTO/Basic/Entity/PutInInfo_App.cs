using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// 投放信息[应用相关接口专用]
    /// </summary>
    public class PutInInfo_App
    {
        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 券规则ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string CouponName { get; set; }

        /// <summary>
        /// 券规则编号
        /// </summary>
        public string CouponRuleNo { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public int CouponType { get; set; }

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

        #region 详情页面返回值

        /// <summary>
        /// 状态[详情页面返回值]
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// 卡券类型名称[详情页面返回值]
        /// </summary>
        public string CouponTypeName { get; set; }

        /// <summary>
        /// 核销方[详情页面返回值]
        /// </summary>
        public string Verification { get; set; }

        /// <summary>
        /// 是否支持口令核销[详情页面返回值]
        /// </summary>
        public string IsPwdForVerify { get; set; }

        /// <summary>
        /// 每日最多领取数量剩余（输入数字正整数）[详情页面返回值]
        /// </summary>
        public int EDMaxGetOverplus { get; set; }

        /// <summary>
        /// 投放剩余库存[详情页面返回值]
        /// </summary>
        public int PutInStoreOverCount { get; set; }

        /// <summary>
        /// 库存总数
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 剩余库存
        /// </summary>
        public int StoreOverCount { get; set; }

        #endregion
    }
}
