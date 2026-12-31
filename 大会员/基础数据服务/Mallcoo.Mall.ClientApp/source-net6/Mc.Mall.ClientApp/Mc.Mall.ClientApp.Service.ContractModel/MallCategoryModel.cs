using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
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

    #region 获取列表
    /// <summary>
    /// 业态列表参数
    /// </summary>
    public class GetMallCateListRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return MallID.ToString();
        }
    }
    /// <summary>
    /// 业态列表结果
    /// </summary>
    public class GetMallCateListResponse : ResponseModel<GetMallCateListModel>
    {

    }

    public class GetMallCateListModel
    {
        /// <summary>
        /// 默认业务选项（“全部”）
        /// </summary>
        public string Icon { get; set; }
        /// <summary>
        /// 业态列表
        /// </summary>
        public List<MallCategoryModel> List { get; set; }
    }
    #endregion

    #region 获取二级列表
    /// <summary>
    /// 二级业态列表参数
    /// </summary>
    public class GetMallSubCateListRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }

        /// <summary>
        /// 一级业态编号（一级业态的 Code）
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return string.Format("{0}_{1}", MallID, Code);
        }
    }

    /// <summary>
    /// 二级业态列表结果
    /// </summary>
    public class GetMallSubCateListResponse : ResponseModel<List<MallCategoryModel>>
    {

    }
    #endregion
}
