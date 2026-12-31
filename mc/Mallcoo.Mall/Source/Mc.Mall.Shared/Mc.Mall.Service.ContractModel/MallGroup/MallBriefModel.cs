using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel.MallGroup
{
    /// <summary>
    /// 商场简略信息  用于列表查询
    /// </summary>
   public class MallBriefModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        ///名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        ///英文名称
        /// </summary>
        public string ENName { get; set; }
        /// <summary>
        ///图片
        /// </summary>        
        public string Photo { get; set; }
        /// <summary>
        /// 是否上线
        /// </summary>
        public bool IsOnline { get; set; }
        /// <summary>
        /// 商场状态
        /// </summary>
        public Enum.Status Status { get; set; }
        /// <summary>
        /// 商场类型（1.正式，2.测试）
        /// </summary>
        public int MallType { get; set; }

        #region 集团组织结构
        /// <summary>
        /// 集团ID
        /// </summary>
        public long? GroupID { get; set; }
        /// <summary>
        /// 集团名称
        /// </summary>
        public string GroupName { get; set; }
        /// <summary>
        /// 子集团ID
        /// </summary>
        public long? SubGroupID { get; set; }
        /// <summary>
        /// 子集团名称
        /// </summary>
        public string SubGroupName { get; set; }

        #endregion

    }
}
