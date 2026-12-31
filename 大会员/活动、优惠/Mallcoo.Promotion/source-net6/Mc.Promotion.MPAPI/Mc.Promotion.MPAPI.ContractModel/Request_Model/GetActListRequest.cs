using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.ContractModel.Request_Model
{
    /// <summary>
    /// 获取活动列表入参
    /// </summary>
    public class GetActListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 一级分类ID
        /// </summary>
        public long CategoryID { get; set; } = 0;
        /// <summary>
        /// 二级分类ID
        /// </summary>
        public long SubCategoryID { get; set; } = 0;
        /// <summary>
        /// 是否列表展示
        /// </summary>
        public bool? IsShowInline { get; set; } 
        /// <summary>
        /// 活动开始时间
        /// </summary>
        public string StartTime { get; set; }
        /// <summary>
        /// 活动结束时间
        /// </summary>
        public string EndTime { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActID { get; set; } = 0;
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 查询状态[0、全部；1、启用；2、禁用]
        /// </summary>
        public int Status { get; set; } = 0;
       /* /// <summary>
        /// 是否和报名时间一起判断
        /// </summary>
        public bool IsDeclareAndSignTime { get; set; } = false;
        /// <summary>
        /// 活动阶段-按活动时间【0、所有；1、即将开始；2、进行中；3、已结束】
        /// </summary>
        public int ActStage { get; set; } = 0;*/
        /// <summary>
        /// 场次类型【0、所有；1、单场次；2、多场次；3、周期场次】
        /// </summary>
        public int SessionType { get; set; } = 0;
        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set;} = 1;
        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize { get; set; } = 10;
    }
}
