using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;
using System.Runtime.Serialization;
using Mc.AppStore.Code;

namespace Mc.AppStore.ClientApp.Service.ContractModel
{
    #region 授权
    #region 针对单个商场
    /// <summary>
    /// 是否授权
    /// </summary>
    public class MallPluginIsGrantedRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场购买的插件ID
        /// </summary>
        public long? MallPluginID { get; set; }

        /// <summary>
        /// 插件编号
        /// </summary>
        public string SerialNo { get; set; }
    }

    /// <summary>
    /// 授权
    /// </summary>
    public class MallPluginIsGrantedResponse : ResponseModel<GrantedResponse>
    {

    }

    /// <summary>
    /// 授权返回结果
    /// </summary>
    public class GrantedResponse
    {
        /// <summary>
        /// 是否授权
        /// </summary>
        public bool IsGranted { get; set; }


        /// <summary>
        /// 插件状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 插件状态描述
        /// </summary>
        public string StatusDesc { get; set; }
    }
    #endregion

    #region 针对多个商场或集团商场
    /// <summary>
    /// 多商场是否授权
    /// </summary>
    public class MallListPluginIsGrantedRequest : RequestModel
    {
        /// <summary>
        /// 是否集团商场【0、否；1、是】 
        /// </summary>
        public int IsGroupMall { get; set; }

        /// <summary>
        /// 集团商场ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public List<long> MallIDList { get; set; }

        /// <summary>
        /// 商场购买的插件ID
        /// </summary>
        public long? MallPluginID { get; set; }

        /// <summary>
        /// 插件编号
        /// </summary>
        public string SerialNo { get; set; }
    }

    /// <summary>
    /// 授权
    /// </summary>
    public class MallListPluginIsGrantedResponse : ResponseModel<List<MallGrantedResponse>>
    {

    }

    /// <summary>
    /// 授权返回结果
    /// </summary>
    public class MallGrantedResponse
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 是否授权
        /// </summary>
        public bool IsGranted { get; set; }

        /// <summary>
        /// 插件状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 插件状态描述
        /// </summary>
        public string StatusDesc { get; set; }
    }
    #endregion

    #endregion

    #region 轮播图
    /// <summary>
    /// 请求参数暂无
    /// </summary>
    public class ScrollPictureRequest : RequestModel
    {

    }

    /// <summary>
    /// 响应
    /// </summary>
    public class ScrollPictureResponse : ResponseModel<List<ScrollPictureModel>>
    {

    }

    /// <summary>
    /// 轮播图
    /// </summary>
    public class ScrollPictureModel
    {
        /// <summary>
        /// 轮播图ID
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 移动端轮播图片
        /// </summary>
        public string Picture1 { get; set; }
        /// <summary>
        /// PC端轮播图片
        /// </summary>
        public string Picture { get; set; }
        /// <summary>
        /// 图片标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 图片跳转链接
        /// </summary>
        public string OutLink { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }
    }
    #endregion

    #region 插件列表
    /// <summary>
    /// 请求
    /// </summary>
    public class QueryPluginRequest : RequestModel
    {
        /// <summary>
        /// 插件ID
        /// </summary>
        public long? ID { get; set; }

        /// <summary>
        /// 插件编码
        /// </summary>
        public string SerialNo { get; set; }

        /// <summary>
        /// 插件类型ID
        /// </summary>
        public string PluginTypeID { get; set; }

        /// <summary>
        /// 服务商ID
        /// </summary>
        public long? DeveloperID { get; set; }
    }

    /// <summary>
    /// 列表
    /// </summary>
    public class PluginListResponse : ResponseModel<List<PluginTypeModel>>
    {

    }

    /// <summary>
    /// 
    /// </summary>
    public class PluginTypeModel
    {
        /// <summary>
        /// 应用类型ID
        /// </summary>
        public string PluginTypeID { get; set; }

        /// <summary>
        /// 应用类型名称
        /// </summary>
        public string PluginTypeName { get; set; }

        /// <summary>
        /// 插件列表
        /// </summary>
        public List<PluginShowModel> PluginList { get; set; }
    }

    /// <summary>
    /// 响应
    /// </summary>
    public class PluginDetailResponse : ResponseModel<PluginModel>
    {

    }

    /// <summary>
    /// 应用
    /// </summary>
    public class PluginModel : PluginShowModel
    {
        /// <summary>
        /// 应用描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 应用类型ID
        /// </summary>
        public string PluginTypeID { get; set; }

        /// <summary>
        /// 应用类型名称
        /// </summary>
        public string PluginTypeName { get; set; }

        /// <summary>
        /// 二级插件类型ID
        /// </summary>
        public string SubPluginTypeID { get; set; }

        /// <summary>
        /// 二级插件类型名称
        /// </summary>
        public string SubPluginTypeName { get; set; }

        /// <summary>
        /// 购买方式
        /// </summary>
        public string BuyDesc { get; set; }

        /// <summary>
        /// 应用体验URL
        /// </summary>
        public string CUrl { get; set; }

        /// <summary>
        /// 是否体验二维码
        /// </summary>
        public bool IsExperienceQRCode { get; set; }
    }




    /// <summary>
    /// 实体
    /// </summary>
    public class PluginShowModel
    {

        /// <summary>
        /// 应用ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 应用名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 应用编号
        /// </summary>
        public string SerialNo { get; set; }
        /// <summary>
        /// 应用图片
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 应用简介
        /// </summary>
        public string Introduction { get; set; }
        /// <summary>
        /// 应用权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 免费时长
        /// </summary>
        public int FreeDays { get; set; }

        /// <summary>
        /// 首年价格
        /// </summary>
        public int Price { get; set; }

        /// <summary>
        /// 多少年Or多少次
        /// </summary>
        public int QuantityUnit { get; set; }

        /// <summary>
        /// 续费价格
        /// </summary>
        public int RenewalPrice { get; set; }

        /// <summary>
        /// 多少年Or多少次（续费）
        /// </summary>
        public int RenewalQuantityUnit { get; set; }

        /// <summary>
        /// 定价方式
        /// </summary>
        public Enum.AppStorePricingPattern PricingPattern { get; set; }

    }
    #endregion

    #region 查询服务商的应用
    public class QueryDeveloperRequest : RequestModel
    {
        /// <summary>
        /// 服务商ID
        /// </summary>
        public long? ID { get; set; }

        /// <summary>
        /// 插件ID
        /// </summary>
        public long? PID { get; set; }
    }

    public class DeveloperPluginsResponse : ResponseModel<DeveloperPlugin>
    {

    }

    public class DeveloperPlugin
    {
        /// <summary>
        /// 开发者ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 开发者姓名 
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 开发者邮箱
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 真实姓名
        /// </summary>
        public string RealName { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Phone { get; set; }
        /// <summary>
        /// 插件列表
        /// </summary>
        public List<PluginShowModel> PluginList { get; set; }
    }

    #endregion

    #region 我的应用
    public class QueryMyPluginRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public List<long> MallIDList { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; } = 0;

        /// <summary>
        /// 页大小
        /// </summary>
        public int PageSize { get; set; } = 0;
    }

    public class MyPluginListResponse : ResponseModel<List<MyPluginModel>>
    {

    }

    public class MyPluginModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 插件ID
        /// </summary>
        public string PID { get; set; }
        /// <summary>
        /// 插件名称
        /// </summary>
        public string PName { get; set; }
        /// <summary>
        /// 插件编号
        /// </summary>
        public string PSerialNo { get; set; }
        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }
        /// <summary>
        ///插件URL
        /// </summary>
        public string PUrl { get; set; }
        /// <summary>
        /// 插件图片
        /// </summary>
        public string PPhoto { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndTime { get; set; }
    }
    #endregion

    #region 我的订单
    public class MyOrderListResponse : ResponseModel<List<PluginOrderModel>>
    {
        /// <summary>
        /// 数量
        /// </summary>
        [DataMember]
        public long Count { get; set; }
    }

    public class PluginOrderModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 插件ID
        /// </summary>
        public long PID { get; set; }

        /// <summary>
        /// 插件名称
        /// </summary>
        public string PName { get; set; }

        /// <summary>
        /// 插件编号
        /// </summary>
        public string PSerialNo { get; set; }

        /// <summary>
        ///开始日期
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        ///结束日期
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 服务金额
        /// </summary>
        public double Price { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public int Status { get; set; }
    }
    #endregion

    #region 同一个插件不同商场 列表
    /// <summary>
    /// 
    /// </summary>
    public class MallPluginListRequest : RequestModel
    {
        /// <summary>
        /// 商场购买的插件ID
        /// </summary>
        public long? PID { get; set; }

        /// <summary>
        /// 插件编号
        /// </summary>
        public string SerialNo { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class MallPluginListResponse : ResponseModel<List<MallPluginModel>>
    {

    }
    /// <summary>
    /// 
    /// </summary>
    public class MallPluginDetailRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 应用ID
        /// </summary>
        public long? PID { get; set; }

        /// <summary>
        /// 插件ID
        /// </summary>
        public string PSerialNo { get; set; }

    }
    /// <summary>
    /// 
    /// </summary>
    public class MallPluginDetailResponse : ResponseModel<MallPluginModel>
    {

    }

    /// <summary>
    /// 商场插件
    /// </summary>
    public class MallPluginModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 插件ID
        /// </summary>
        public string PID { get; set; }
        /// <summary>
        /// 插件名称
        /// </summary>
        public string PName { get; set; }
        /// <summary>
        /// 插件编号
        /// </summary>
        public string PSerialNo { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }
        /// <summary>
        ///插件URL
        /// </summary>
        public string PUrl { get; set; }
        /// <summary>
        /// 插件图片
        /// </summary>
        public string PPhoto { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public MallPlugInStatus Status { get; set; }
        /// <summary>
        /// 运营层插件状态
        /// </summary>
        public PlugInStatus PlugInStatus { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndTime { get; set; }
    }
    #endregion

    #region 服务商入驻
    public class ApplyEnterRequest : RequestModel
    {
        /// <summary>
        /// 公司名称
        /// </summary>
        public string  CompanyName { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        public string Contactor { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }
    }
    #endregion
}
