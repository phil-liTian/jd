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
    public class MallCategoryV2Model
    {
        /// <summary>
        /// 父级业态ID(code)
        /// </summary>
        public int ParentID { get; set; }

        /// <summary>
        /// 父级业态名称
        /// </summary>
        public string ParentName { get; set; }

        /// <summary>
        /// 业态ID(code)
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// 业态名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// 业态类型，默认:0或者null，餐饮:1
        /// </summary>
        public int? CategoryType { get; set; }

    }



    /// <summary>
    /// 业态列表参数
    /// </summary>
    public class GetMallCateListV2Request : RequestModel
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 业态级别
        /// </summary>
        public int? Level { get; set; }

        /// <summary>
        /// 父级业态ID(code)
        /// </summary>
        public int? ParentID { get; set; }

        /// <summary>
        /// 页数 ，默认为1
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 分页大小，不填默认20
        /// </summary>
        public int PageSize { get; set; } = 20;
    }

    /// <summary>
    /// 业态列表结果
    /// </summary>
    public class GetMallCateListV2Response : ResponseModel<List<MallCategoryV2Model>>
    {

    }

    /// <summary>
    /// 新增业态入参
    /// </summary>
    public class InsertMallCateRequest : RequestModel
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 父业态ID（如果新增的业态是一级业态则不需要填写）
        /// </summary>
        public int? ParentID { get; set; }

        /// <summary>
        /// 业态名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Order { get; set; } = 0;

        /// <summary>
        /// 业态类型，默认:0或者null，餐饮:1
        /// </summary>
        public int? CategoryType { get; set; }

    }
    /// <summary>
    /// 新增业态返回值
    /// </summary>
    public class InsertMallCateResponse : ResponseModel<MallCategoryV2Model>
    {

    }

    /// <summary>
    /// 更新业态入参
    /// </summary>
    public class UpdateMallCateRequest : RequestModel
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 业态ID（Code）
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// 业态名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Order { get; set; } = 0;

        /// <summary>
        /// 业态类型，默认:0或者null，餐饮:1
        /// </summary>
        public int? CategoryType { get; set; }

    }

    /// <summary>
    /// 编辑业态返回值
    /// </summary>
    public class UpdateMallCateResponse : ResponseModel<MallCategoryV2Model>
    {

    }


}
