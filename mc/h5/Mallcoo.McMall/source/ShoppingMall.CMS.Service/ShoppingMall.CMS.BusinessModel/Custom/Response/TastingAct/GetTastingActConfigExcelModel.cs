using ShoppingMall.CMS.BusinessModel.ExcelModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 获取品鉴会活动分页列表 导出ExcelModel
    /// </summary>
    public class GetTastingActConfigExcelModel : ExcelModelBase
    {
        /// <summary>
        /// 主键
        /// </summary>
        [ExcelField("活动ID", 0)]
        public string ID { get; set; }

        /// <summary>
        /// 活动主办方类型描述
        /// </summary>
        [ExcelField("活动主办方类型", 1)]
        public string OrganizerTypeDesc { get; set; }

        /// <summary>
        /// 活动主办方名称
        /// </summary>
        [ExcelField("主办方名称", 2)]
        public string OrganizerName { get; set; }

        /// <summary>
        /// 联系人手机号
        /// </summary>
        [ExcelField("联系人手机号", 3)]
        public string Mobile { get; set; }

        /// <summary>
        /// 投放库存
        /// </summary>
        [ExcelField("活动投放库存（瓶）", 4)]
        public int StoreCount { get; set; }

        /// <summary>
        /// 剩余库存
        /// </summary>
        [ExcelField("活动剩余库存（瓶）", 5)]
        public int StoreOverCount { get; set; }

        /// <summary>
        /// 用户最大创建酒局数量
        /// </summary>
        [ExcelField("活动发起酒局上限", 6)]
        public int UserLimitCount { get; set; }

        /// <summary>
        /// 活动有效期描述
        /// </summary>
        [ExcelField("活动有效期", 7)]
        public string ActTimeDesc { get; set; }

        /// <summary>
        /// 活动状态描述
        /// </summary>
        [ExcelField("活动状态", 8)]
        public string ConfigStatusDesc { get; set; }

        /// <summary>
        /// 上下线状态描述
        /// </summary>
        [ExcelField("上下线状态", 9)]
        public string OnlineStateDesc { get; set; }

        /// <summary>
        /// 企微码ID
        /// </summary>
        [ExcelField("企微码ID", 10)]
        public string EnChatCodeID { get; set; }
    }
}
