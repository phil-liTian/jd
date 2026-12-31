using Mc.Incentive.Enum.Record;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.MP.ContractModel.MP.ExtraChance
{
    /// <summary>
    /// 额外参与机会列表查询条件DTO
    /// </summary>
    public class ExtraChanceSearch
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 机会获得时间【开始】
        /// </summary>
        public DateTime? CreateTimeStart { get; set; }

        /// <summary>
        /// 机会获得时间【结束】
        /// </summary>
        public DateTime? CreateTimeEnd { get; set; }

        /// <summary>
        /// 满赠基础规则ID
        /// </summary>
        public long IBRID { get; set; }

        /// <summary>
        /// 发放渠道
        /// </summary>
        public ChannelType Channel { get; set; }

        #region 用户相关信息
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        #endregion

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 构造函数赋值默认值
        /// </summary>
        public ExtraChanceSearch()
        {
            PageIndex = 1;
            PageSize = 10;
        }
        
        /// <summary>
        /// 是否仅为商场
        /// </summary>
        /// <returns></returns>
        public bool IsMall() => GroupID <= 0 && MallID > 0;

        /// <summary>
        /// 是否仅为集团
        /// </summary>
        /// <returns></returns>
        public bool IsGroup() => GroupID > 0 && MallID <= 0;

        /// <summary>
        /// 是否非商场或者集团
        /// </summary>
        /// <returns></returns>
        public bool IsNonGroupAndMall() => !IsGroup() && !IsMall();
    }
}
