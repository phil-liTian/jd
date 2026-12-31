using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{
    /// <summary>
    /// 业态
    /// </summary>
    public class MallCategoryModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }
    }



    /// <summary>
    /// 业态列表参数
    /// </summary>
    public class GetMallCateListRequest : RequestModel
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
    }

    /// <summary>
    /// 业态列表结果
    /// </summary>
    public class GetMallCateListResponse : ResponseModel<List<MallCategoryModel>>
    {

    }

    /// <summary>
    /// 业态导入
    /// </summary>
    public class UpdateMallCategoryListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        public List<UpdateMallCategoryModel> MallCaregoryModelList { get; set; }
    }
    public class UpdateMallCategoryModel
    {
        /// <summary>
        /// 业态级别
        /// </summary>
        public int Level { get; set; }
        /// <summary>
        /// 业态名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 业态id
        /// </summary>
        public string CategoryID { get; set; }
        /// <summary>
        /// 父级业态名称
        /// </summary>
        public string ParentName { get; set; }
        /// <summary>
        /// 父级业态ID
        /// </summary>
        public string ParentCategoryID { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Enum.Status Status { get; set; }
    }

}
