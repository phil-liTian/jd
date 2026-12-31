using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{
    public class GetSysFuncOptionListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

    }


    #region 获取系统功能url或js事件
    public class GetSysfunctionUrlRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 系统功能资源ID
        /// </summary>
        public long SysfunctionResID { get; set; }

        /// <summary>
        /// 资源对象，用于未保存时情况下获取url
        /// </summary>
        public SysfunctionResModel SysResObj { get; set; }

        /// <summary>
        /// 是否使用传入MallID
        /// </summary>
        public bool IsUseAfferentMallID { get; set; } = false;
    }


    public class GetSysfunctionUrlResponse:ResponseModel<SysfunctionModel>
    {

    }

    public class GetSysfunctionUrlListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 系统功能资源ID
        /// </summary>
        public List<long> SysfunctionResIDList { get; set; }

        /// <summary>
        /// 是否使用传入MallID
        /// </summary>
        public bool IsUseAfferentMallID { get; set; } = false;
    }
    public class GetSysfunctionUrlListResponse : ResponseModel<List<SysfunctionModel>>
    {

    }

    public class SysfunctionModel
    {
        /// <summary>
        /// 系统功能资源ID
        /// </summary>
        public long SysfunctionResID { get; set; }

        /// <summary>
        /// 链接
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// js事件，无Url时可以检查此字段是否有值
        /// </summary>
        public MJsEvent? JsEvent { get; set; }

        /// <summary>
        /// 选项（一个系统功能可能会有多级选项，此处为最后一级的选项）
        /// </summary>
        public MSysfunctionList? TarOption { get; set; }
    }

    #endregion

    #region 保存系统功能资源
    /// <summary>
    /// 保存系统功能资源
    /// </summary>
    public class UpdateSysfunctionResRequest : RequestModel
    {
        /// <summary>
        /// 要更新的列表
        /// </summary>
        public List<SysfunctionResModel> UpdateList { get; set; }
    }

    /// <summary>
    /// 要保存的系统功能资源
    /// </summary>
    public class SysfunctionResModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 系统功能资源ID
        /// </summary>
        public long ID { get; set; }


        /// <summary>
        /// 系统功能的内容类型：自定义链接或系统功能sysfunc
        /// </summary>
        public CmsType CmsType { get; set; }
        /// <summary>
        /// 自定义链接
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 最终所选的系统功能类型
        /// </summary>
        public SysfuncOptionType OptionType { get; set; }
        /// <summary>
        /// 一级选项
        /// </summary>
        public MSysfunctionList? OptionLevel1 { get; set; }
        /// <summary>
        /// 二级选项
        /// </summary>
        public MSysfunctionList? OptionLevel2 { get; set; }

        /// <summary>
        /// 自定义分类ID(一级)
        /// </summary>
        public long? CategoryID { get; set; }
        /// <summary>
        /// 自定义分类ID(二级)
        /// </summary>
        public long? SubCategoryID { get; set; }
        /// <summary>
        /// 详情ID
        /// </summary>
        public long? RefID { get; set; }
        /// <summary>
        /// 详情名称
        /// </summary>
        public string RefName { get; set; }

        /// <summary>
        /// 系统功能类型(Type)为js事件时的具体事件：wxscan|微信扫一扫,scanIntegral|扫码积分，photoIntegral|拍照积分
        /// </summary>
        public MJsEvent? JsEvent { get; set; }

        /// <summary>
        /// 小程序，仅当CmsType==Miniprogram时有效
        /// </summary>
        public SysfunctionResMiniprogram Miniprogram { get; set; }
    }

    /// <summary>
    /// 系统功能中的小程序类
    /// </summary>
    public class SysfunctionResMiniprogram
    {
        public string AppID { get; set; }
        public string Path { get; set; }
        public string ExtraData { get; set; }
    }


    public class UpdateSysfunctionResResponse : ResponseModel<List<long>>
    {

    }
    #endregion

    #region 获取系统功能资源列表
    /// <summary>
    /// 保存系统功能资源
    /// </summary>
    public class GetSysfunctionResListRequest : RequestModel
    {
        /// <summary>
        /// 资源ID列表
        /// </summary>
        public List<long> ResIDList { get; set; }
    }

    public class GetSysfunctionResListResponse : ResponseModel<List<SysfunctionResModel>>
    {

    }
    #endregion

}
