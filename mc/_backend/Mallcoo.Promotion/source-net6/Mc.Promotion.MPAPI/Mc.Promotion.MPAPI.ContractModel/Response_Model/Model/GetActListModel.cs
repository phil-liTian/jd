using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.ContractModel.Response_Model.Model
{
    /// <summary>
    /// 返回数据
    /// </summary>
    public class GetActListModel
    {
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActID { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 一级分类ID
        /// </summary>
        public long CategoryID { get; set; }
        /// <summary>
        /// 一级分类ID
        /// </summary>
        public string CategoryName { get; set; }
        /// <summary>
        /// 二级分类ID
        /// </summary>
        public long SubCategoryID { get; set; }
        /// <summary>
        /// 二级分类ID
        /// </summary>
        public string SubCategoryName { get; set; }
        /// <summary>
        /// 是否列表展示
        /// </summary>
        public bool IsShowInLine {  get; set; }
        /// <summary>
        /// 活动阶段【1、即将开始；2、进行中；3、已结束】
        /// </summary>
        public int ActStage { get; set; }
        /// <summary>
        /// 排序权重
        /// </summary>
        public int Rank { get; set; }
        /// <summary>
        /// 活动开始时间
        /// </summary>
        public string StartTime { get; set; }
        /// <summary>
        /// 活动结束时间
        /// </summary>
        public string EndTime { get; set; }
        /// <summary>
        /// 活动展示开始时间
        /// </summary>
        public string ShowStartTime { get; set; }
        /// <summary>
        /// 活动展示结束时间
        /// </summary>
        public string ShowEndTime { get; set; }
        /// <summary>
        /// 是否需要报名
        /// </summary>
        public bool IsNeedSign { get; set; }
        /// <summary>
        /// 场次类型【1、单场次；2、多场次；3、周期场次】
        /// </summary>
        public int SessionType { get; set; }
        /// <summary>
        /// 活动状态【1、启用；0、禁用；】
        /// </summary>
        public int Status {  get; set; }
    }
}
