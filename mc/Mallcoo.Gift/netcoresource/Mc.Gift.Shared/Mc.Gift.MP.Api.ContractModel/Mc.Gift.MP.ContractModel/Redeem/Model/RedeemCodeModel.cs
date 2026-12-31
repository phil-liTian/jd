using Mc.Gift.MP.ContractModel.Util;
using Mc.Mall.Enum;
using Mc.Redeem.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Redeem.Model
{
    public  class RedeemCodeModel
    {
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 发放方名称
        /// </summary>
        public string Provider { get; set; }
        /// <summary>
        /// 兑换码发放数量
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 兑换码类型
        /// </summary>
        public RedeemType RedeemType { get; set; }


        public string RedeemTypeName
        {
            get
            {
                return

                    RedeemType == RedeemType.Coupon && RedeemVoucher!=null ? RedeemVoucher.VorcherName : DataDict.RedeemTypeDict[RedeemType];
            }
        }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        /// 是否已导出兑换码
        /// </summary>
        public ExportCodeStatus ExportCodeStatus { get; set; }

        public string ExportCodeStatusName
        {
            get
            {
                return

                    ExportCodeStatus == ExportCodeStatus.Exported ? "已导出" : "待导出";
            }
        }
        /// <summary>
        /// 投放券
        /// </summary>
        public RedeemVoucherModel RedeemVoucher { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public long CreatorID { get; set; }
        /// <summary>
        /// 创建人名称
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 更新人
        /// </summary>
        public long UpdatorID { get; set; }
        /// <summary>
        /// 更新人姓名
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 兑换链接
        /// </summary>
        public RedeemLinkModel RedeemLink { get; set; }
    }
}
