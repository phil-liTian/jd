using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;

namespace Mc.Mall.Service.ContractModel
{
    /// <summary>
    /// 根据父级ID取列表 入参
    /// </summary>
    public class GetBasicDataListRequest: RequestModel
    {
        /// <summary>
        /// 基础数据类型
        /// </summary>
        public BasicDataType code;

    }

    /// <summary>
    /// 
    /// </summary>
    public class BasicDataListResponse : ResponseModel<List<BasicData>>
    {

    }
    /// <summary>
    /// 基础字典
    /// </summary>
    public class BasicData 
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 编号
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///图标
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// 父节点ID
        /// </summary>
        public long ParentID { get; set; }

        /// <summary>
        /// 排序编号
        /// </summary>
        public long SortNum { get; set; }

        /// <summary>
        /// 状态 (1|正常，0|禁用，-1|删除)
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

    }

}
