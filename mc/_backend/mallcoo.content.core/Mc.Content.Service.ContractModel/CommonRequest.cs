using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Service.ContractModel
{
    /// <summary>
    /// 公共服务入参
    /// </summary>
    public class CommonRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; } = 0;
        /// <summary>
        /// 查询类型【0、所有；1、查询已配置位置信息的服务】
        /// </summary>
        public int SearchType { get; set; } = 1;
    }
    /// <summary>
    /// 查询服务列表
    /// </summary>
    public class GetMallServiceModulesResponse : ResponseModel<List<GetMallServiceModulesItem>> { }
    /// <summary>
    /// 服务数据
    /// </summary>
    public class GetMallServiceModulesItem
    {
        /// <summary>
        /// 服务ID
        /// </summary>
        public long ItemID { get; set; }
        /// <summary>
        /// 服务名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }
    }


    #region 服务详情
    /// <summary>
    /// 服务详情入参
    /// </summary>
    public class GetMallModuleItemRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; } = 0;
        /// <summary>
        /// 服务ID
        /// </summary>
        public long ItemID { get; set; }
    }
    /// <summary>
    /// 服务详情返回
    /// </summary>
    public class GetMallModuleItemResponse : ResponseModel<GetMallModuleModel> { }
    /// <summary>
    /// 服务详情返回数据
    /// </summary>
    public class GetMallModuleModel
    {
        // <summary>
        /// 服务ID
        /// </summary>
        public long ItemID { get; set; }
        /// <summary>
        /// 服务名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }
        /// <summary>
        /// 说明
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 服务专线
        /// </summary>
        public List<ServiceLineItem> ServiceLineItems { get; set; }
        /// <summary>
        /// 相关服务【0、没有；1、文本；2、图片】
        /// </summary>
        public int RelatedServiceType { get; set; } = 0;
        /// <summary>
        /// 相关服务类型内容
        /// </summary>
        public string RelatedServiceContent { get; set; }
        /// <summary>
        /// 位置列表
        /// </summary>
        public List<LocationItem> LocationItems { get; set; }
    }

    /// <summary>
    /// 服务专线
    /// </summary>
    public class ServiceLineItem
    {
        /// <summary>
        /// 号码
        /// </summary>
        public string CallNum { get; set; }
    }
    /// <summary>
    /// 位置信息
    /// </summary>
    public class LocationItem
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string FrontTitle { get; set; }
    }
    #endregion

}
