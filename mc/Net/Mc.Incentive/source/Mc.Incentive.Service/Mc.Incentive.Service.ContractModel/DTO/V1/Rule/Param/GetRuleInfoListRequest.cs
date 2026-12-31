using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.ContractModel.DTO.V1.Rule
{
    /// <summary>
    /// 获取满赠规则基本信息列表入参查询DTO
    /// </summary>
    public class GetRuleInfoListRequest : BaseParam
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        
        /// <summary>
        /// 满赠基础规则ID集合【选填】
        /// 注：此列有值时
        /// </summary>
        public List<long> IBRIDList { get; set; }

        /// <summary>
        /// 查询类别，说明如下【选填，不填默认为0】：
        /// 0. 全部查询
        /// 1. 当前可用（当前查询下可以参与的满赠规则）
        /// </summary>
        public int SearchType { get; set; }

        /// <summary>
        /// 是否支持额外参与机会【选填】
        /// </summary>
        public bool? IsExtraChance { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 当前页码【选填，不填默认为1】
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页展示条数【选填，不填默认为10】
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 构造函数 赋值默认值
        /// </summary>
        public GetRuleInfoListRequest()
        {
            PageIndex = 1;
            PageSize = 10;
        }


        /// <summary>
        /// 仅是商场
        /// </summary>
        /// <returns></returns>
        public bool IsMall() => MallID > 0 && GroupID <= 0;
        
        /// <summary>
        /// 仅是集团
        /// </summary>
        /// <returns></returns>
        public bool IsGroup() => GroupID > 0 && MallID <= 0;

        /// <summary>
        /// 是否非仅为商场或集团
        /// </summary>
        /// <returns></returns>
        public bool IsNonOnlyMallAndGroup() => !(IsMall() || IsGroup());
    }
}
