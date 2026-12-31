using Mc.CardVoucher.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.ClientApp.WebSite.Models
{
    public class CouponInfoModel
    {
        public long ID { get; set; }

        public int TypeID { get; set; }

        public string TypeName { get; set; }

        public string Subtitle { get; set; }

        public string Name { get; set; }

        public string ValidityPeriod { get; set; }

        public string OverdueTime { get; set; }

        public string Desc { get; set; }

        public string PartTime { get; set; }

        //
        // 摘要:
        //     适用时段[开始]
        public TimeSpan[] TimeBegin { get; set; }
        //
        // 摘要:
        //     适用时段[结束]
        public TimeSpan[] TimeEnd { get; set; }
        //
        // 摘要:
        //     星期(存储：1 [代表周一]，2 [代表周二]...)
        public int[] Week { get; set; }

        /// <summary>
        /// 每日可用时段
        /// </summary>
        public List<DailyPartTime> DPTList { get; set; }

        /// <summary>
        /// 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
        /// </summary>
        public List<int> PartTimeList { get; set; }

        public string ConsumerHotline { get; set; }

        public string UseDesc { get; set; }

        /// <summary>
        /// 使用状态（单券状态）1:已使用 2:已过期 3:未使用
        /// </summary>
        public int UseState { get; set; }

        public bool IsPwdForVerify { get; set; }

        public string VCode { get; set; }

        /// <summary>
        /// 保存分割的码
        /// </summary>
        public string SplitVCode { get; set; }

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public int Verification { get; set; }

        /// <summary>
        /// 二维码or条形码地址
        /// </summary>
        public string imgUrl { get; set; }

        /// <summary>
        /// 规则ID
        /// </summary>
        public long cvrID { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        public string OperatorTime { get; set; }

        /// <summary>
        /// 商户列表
        /// </summary>
        public string[] ShopListDic { get; set; }

        /// <summary>
        /// 有效期
        /// </summary>
        public string expDate { get; set; }

        /// <summary>
        /// 券码展示
        /// </summary>
        public int showType { get; set; }

    }

   
}

