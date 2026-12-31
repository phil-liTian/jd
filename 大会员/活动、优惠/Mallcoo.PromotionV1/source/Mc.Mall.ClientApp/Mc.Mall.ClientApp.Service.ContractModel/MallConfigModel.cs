using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class MallConfigModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 是否有美食模块
        /// </summary>
        public bool HasFood { get; set; }
        /// <summary>
        /// 注册是否需要图形验证码
        /// </summary>
        public bool IsRegVerifiCode { get; set; }
        /// <summary>
        /// 街区是否有独立地图
        /// </summary>
        public bool IsUseBlockMap { get; set; }
        #region 商户排序List
        /// <summary>
        /// 商户排序List
        /// </summary>
        public List<ShopCollateModel> ShopCollateList { get; set; }
        #endregion
        /// <summary>
        /// CRM支持的平台方
        /// </summary>
        public List<SNSType> CRMSNSTypeList { get; set; }
    }

    /// <summary>
    /// 商户排序
    /// </summary>
    public class ShopCollateModel
    {
        /// <summary>
        /// 是否选中
        /// </summary>
        public bool IsChecked { get; set; }
        /// <summary>
        /// 对应Enum.ShopSort
        /// </summary>
        public Enum.ShopSort ShopSort { get; set; }

        /// <summary>
        /// 排序名称
        /// </summary>
        public string Name { get; set; }
    }

    /// <summary>
    /// 产品模块
    /// </summary>
    public class ProductModuleModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 编号
        /// </summary>
        public string ModuleCode { get; set; }

        /// <summary>
        /// 模块名称
        /// </summary>
        public string ModuleName { get; set; }

        /// <summary>
        ///父级
        /// </summary>
        public long? ParentID { get; set; }

        /// <summary>
        /// 版本名称
        /// </summary>
        public string VersionName { get; set; }
    }

    #region get
    public class GetMallConfigRequest : RequestModel
    {
        public long MallID { get; set; }
        public long ShopID { get; set; }
    }

    public class GetMallConfigResponse : ResponseModel<MallConfigModel>
    {

    }

    //public class GetMallConfigResponse : ResponseModel<ShopQueueConfigModel>
    //{

    //}
    #endregion
}
