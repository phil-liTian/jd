using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Activity
{
    /// <summary>
    /// 活动优惠详情
    /// </summary>
    public class ActivityDetailModel
    {
        public long ActivityID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 活动详情（富文本框）
        /// </summary>
        public string Article { get; set; }

        /// <summary>
        /// 规则
        /// </summary>
        public string Pact { get; set; }

        /// <summary>
        ///活动开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        ///活动结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 排序权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 一级分类ID
        /// </summary>
        public long? ActivityCategoryID { get; set; }

        /// <summary>
        /// 二级分类ID
        /// </summary>
        public long? ActivitySubCategoryID { get; set; }

        /// <summary>
        /// 是否需要报名
        /// </summary>
        public bool IsNeedSign { get; set; }

        /// <summary>
        /// 是否需要审核
        /// </summary>
        public bool IsAudit { get; set; }

        /// <summary>
        ///报名开始时间
        /// </summary>
        public DateTime? SignStartTime { get; set; }

        /// <summary>
        ///报名结束时间
        /// </summary>
        public DateTime? SignEndTime { get; set; }

        #region 拼接报名条件
        /// <summary>
        /// 是否需要绑定手机号
        /// </summary>
        public bool IsBindMobile { get; set; }

        /// <summary>
        /// 是否限制会员等级
        /// </summary>
        public bool IsNeedCardType { get; set; }

        /// <summary>
        /// 是否选择了所有会员等级（前提是IsNeedCardType=ture（限制了会员等级））
        /// </summary>
        public bool IsAllCardType { get; set; }

        /// <summary>
        ///参与商场会员卡类型名称,逗号分隔
        /// </summary>
        public string MallCardTypeName { get; set; }
        /// <summary>
        /// 报名条件
        /// </summary>
        public string SignCondition
        {
            get
            {
                string condition = "";
                if (IsBindMobile)
                    condition = "报名时需提供手机号";
                if (IsNeedCardType)
                {
                    if (condition.Length > 0)
                        condition += "，";
                    if (IsAllCardType)
                        condition += "限会员参与";
                    else
                        condition += "限" + MallCardTypeName.Substring(0, MallCardTypeName.Length - 1) + "会员参与。";
                }
                return condition;
            }
        }
        #endregion

        /// <summary>
        /// 是否需要扣减积分
        /// </summary>
        public bool IsDeductionBonus { get; set; }

        /// <summary>
        /// 扣减的积分值，与IsDeductionBonus组合使用（正数）
        /// </summary>
        public double DeductionBonus { get; set; }

        /// <summary>
        ///总人数限制
        /// </summary>
        public int? TotalCountLimit { get; set; }

        /// <summary>
        /// 对应的url
        /// </summary>
        public string PageUrl { get; set; }


        /// <summary>
        /// 对应的小程序url
        /// </summary>
        public string MiniPageUrl { get; set; }
    }
}
