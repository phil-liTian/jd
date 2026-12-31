using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Client
{
    /// <summary>
    /// 接口地址
    /// </summary>
    internal class APIUrl
    {

        #region 标准版商场信息处理
        /// <summary>
        /// 获取商场信息
        /// </summary>
        internal const string GetMallInfo = "/Mall/GetMallInfo";
        /// <summary>
        /// 更新商场信息
        /// </summary>
        internal const string UpdateMallInfo = "/Mall/UpdateMallInfo";
        /// <summary>
        /// 获取商场信息列表
        /// </summary>
        internal const string GetMallList = "/Mall/GetMallList";
        /// <summary>
        /// 获取商场信息列表（扩展方法，返回Count）
        /// </summary>
        internal const string GetMallListExt = "/Mall/GetMallListExt";
        /// <summary>
        ///  获取集团商场列表
        /// </summary>
        internal const string GetGroupMallList = "/Mall/GetGroupMallList";
        /// <summary>
        ///  根据商场ID查询商场基础信息列表
        /// </summary>
        internal const string GetMallSimpleListByIds = "/Mall/GetMallSimpleListByIds";
        /// <summary>
        ///  根据集团ID查询集团基础信息列表
        /// </summary>
        internal const string GetMallGroupSimpleListByIds = "/Mall/GetMallGroupSimpleListByIds";
        /// <summary>
        /// 获取商户信息列表(支持分页)
        /// </summary>
        internal const string GetShopPageList = "/Shop/GetShopPageList";
        /// <summary>
        /// 获取商户信息列表
        /// </summary>
        internal const string GetShopList = "/Shop/GetShopList";
        /// <summary>
        /// 获取商户信息列表(后台分页)
        /// </summary>
        internal const string GetShopListWithTotal = "/Shop/GetShopListWithTotal";
        /// <summary>
        /// 根据ID集合获取商户信息列表
        /// </summary>
        internal const string GetShopListByIDs = "/Shop/GetShopListByIDs";
        /// <summary>
        /// 批量获取商户信息
        /// </summary>
        internal const string GetBatchShops = "/Shop/GetBatchShops";
        /// <summary>
        /// 获取商户信息
        /// </summary>
        internal const string GetShopInfo = "/Shop/GetShopInfo";
        /// <summary>
        /// 获取商户信息
        /// </summary>
        internal const string GetShopInfoByID = "/Shop/GetShopInfoByID";
        /// <summary>
        /// 判断shopID列表是否存在，返回不存在的shopID列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        internal const string ExistsShopIDs = "/Shop/ExistsShopIDs";
        /// <summary>
        /// 更新商户信息
        /// </summary>
        internal const string UpdateShopInfo = "/Shop/UpdateShopInfo";
        /// <summary>
        /// 更新商户状态
        /// </summary>
        internal const string UpdateShopStatus = "/Shop/UpdateShopStatus";
        /// <summary>
        /// 更新商户主入口
        /// </summary>
        internal const string UpdateShopDoorLoc = "/Shop/UpdateShopDoorLoc";
        /// <summary>
        /// 更新商户
        /// </summary>
        internal const string UpdateShopList = "/Shop/UpdateShopList";

        #endregion

        #region 根据商场ID获取ProjectConfigID
        /// <summary>
        /// 根据商场ID获取ProjectConfigID
        /// </summary>
        internal const string GetProjectConfigID = "/Mall/GetProjectConfigID";

        /// <summary>
        /// 根据商场ID获取ProjectConfigID及MallIDList
        /// </summary>
        internal const string GetProjectConfig = "/Mall/GetProjectConfig";
        #endregion

        #region 活动
        /// <summary>
        /// 获取用于核销的活动列表
        /// </summary>
        internal const string GetActivityList_ForConsume = "/Promotion/GetActivityList_ForConsume";
        /// <summary>
        /// 活动入场核销
        /// </summary>
        internal const string ConsumeActivity = "/Promotion/ConsumeActivity";
        /// <summary>
        /// 活动报名
        /// </summary>
        internal const string SignUp = "/Promotion/SignUp";

        #endregion

        #region 系统功能组件
        /// <summary>
        /// 从xml文件中获取系统功能列表
        /// </summary>
        internal const string GetSysFuncOptionList = "/Sysfunction/GetSysFuncOptionList";
        /// <summary>
        /// 解析系统功能组件url或js事件
        /// </summary>
        internal const string GetSysfunctionUrl = "/Sysfunction/GetSysfunctionUrl";
        /// <summary>
        /// 批量解析系统功能组件url或js事件
        /// </summary>
        internal const string GetSysfunctionUrlList = "/Sysfunction/GetSysfunctionUrlList";
        /// <summary>
        /// 保存系统功能值
        /// </summary>
        internal const string UpdateSysfunctionRes = "/Sysfunction/UpdateSysfunctionRes";
        /// <summary>
        /// 获取系统功能值
        /// </summary>
        internal const string GetSysfunctionResList = "/Sysfunction/GetSysfunctionResList";

        #endregion

        #region 商场业态

        /// <summary>
        /// 业态列表
        /// </summary>
        internal const string GetMallCategoryList = "/Mall/GetMallCategoryList";
        /// <summary>
        /// 更新业态列表
        /// </summary>
        internal const string UpdateMallCategoryList = "/Mall/UpdateMallCategoryList";

        /// <summary>
        /// 业态列表V2
        /// </summary>
        internal const string GetMallCategoryListV2 = "/Mall/GetMallCategoryListV2";

        /// <summary>
        /// 更新业态
        /// </summary>
        internal const string UpdateMallCategory = "/Mall/UpdateMallCategory";

        /// <summary>
        /// 新增业态
        /// </summary>
        internal const string InsertMallCategory = "/Mall/InsertMallCategory";

        #endregion

        #region 商场配置
        /// <summary>
        /// 获取商场配置信息
        /// </summary>
        internal const string GetMallConfig = "/MallConfig/GetMallConfig";
        #endregion

        #region 带参二维码

        /// <summary>
        /// 带参二维码扫码后处理接口
        /// </summary>
        internal const string PQRScanDeal = "/PQR/PQRScanDeal";

        /// <summary>
        /// 带参二维码猫管家扫码
        /// </summary>
        internal const string PQRScanMG = "/PQR/PQRScanMG";

        /// <summary>
        /// 带参二维码编辑投放点
        /// </summary>
        internal const string PQRUpdateLocation = "/PQR/PQRUpdateLocation";
        #endregion


        #region 商家
        /// <summary>
        /// 更新商户信息
        /// </summary>
        internal const string UpdateShopInfoData = "/Shop/UpdateShopInfoData";

        /// <summary>
        /// 获取商户数量
        /// </summary>
        internal const string GetShopCount = "/Shop/GetShopCount";


        /// <summary>
        /// 更新商户信息
        /// </summary>
        internal const string UpdateShopField = "/Shop/UpdateShopField";

        /// <summary>
        /// 新增商户信息
        /// </summary>
        internal const string AddShopField = "/Shop/AddShopField";

        /// <summary>
        /// 更新商户信息
        /// </summary>
        internal const string UpdateShopFieldV2 = "/Shop/UpdateShopFieldV2";


        #endregion

        #region 商家Ext

        /// <summary>
        /// 更新商户信息
        /// </summary>
        internal const string GetShopGrouponIDList = "/ShopExt/GetShopGrouponIDList";

        #endregion

        /// <summary>
        /// 获取待处理事项
        /// </summary>
        internal const string GetTodoList = "/Todo/GetTodoList";

        /// <summary>
        /// 根据Code获取详情(下拉html)
        /// </summary>
        internal const string GetBasicData = "/BasicData/GetBasicData";

        /// <summary>
        /// 根据ParentID查列表
        /// </summary>
        internal const string GetBasicDataList = "/BasicData/GetBasicDataList";

        #region 页面管理
        /// <summary>
        /// 获取页面管理Json，用于生成C端页面
        /// </summary>
        internal const string GetPageJson = "/Page/GetPageJson";
        /// <summary>
        /// 获取页面数据
        /// </summary>
        internal const string GetPage = "/Page/GetPage";
        /// <summary>
        /// 获取页面全局配置数据
        /// </summary>
        internal const string GetGlobalJson = "/Page/GetGlobalJson";
        /// <summary>
        /// 获取页面主题Json，用于生成C端页面
        /// </summary>
        internal const string GetPageThemeJson = "/Page/GetThemeConfig";
        #endregion

        /// <summary>
        /// 获取国际手机号代码集合
        /// </summary>
        internal const string GetInterMobileCode = "/MallConfig/GetInterMobileCode";

        /// <summary>
        /// 批量获取商户对应的商户配置信息
        /// </summary>
        internal const string GetShopConfigList = "/ShopConfig/GetShopConfigList";

        #region 招商银行授权
        /// <summary>
        /// 获取招商银行授权信息
        /// </summary>
        internal const string GetCmbchinaAuthInfo = "/Cmbchina/GetAuthInfo";
        #endregion

        /// <summary>
        /// 获取公告信息
        /// </summary>
        internal const string GetNewsList = "/News/GetNewsList";

        #region 进件信息
        /// <summary>
        /// 获取进件信息
        /// </summary>
        internal const string GetShopQualifyInfo = "/Shop/GetShopQualifyInfo";

        /// <summary>
        /// 同步进件信息
        /// </summary>
        internal const string SynchronizationShopQualify = "/Shop/SynchronizationShopQualify";

        #endregion

        #region 省市县数据
        /// <summary>
        /// 根据子类ID查询所属父类数据
        /// </summary>
        internal const string GetRegionListBySubsetID = "/Region/GetRegionListBySubsetID";

        /// <summary>
        /// 根据父类ID查询子集数据
        /// </summary>
        internal const string GetRegionListByParentID = "/Region/GetRegionListByParentID";

        /// <summary>
        ///省市区查询
        /// </summary>
        internal const string Search = "/Region/Search";

        /// <summary>
        ///根据子类名称查询所属父类数据
        /// </summary>
        internal const string GetRegionListByName = "/Region/GetRegionListByName";
        #endregion

        /// <summary>
        /// 获取带参二维码列表
        /// </summary>
        internal const string GetPQRSceneList = "/PQR/GetPQRSceneList";

        /// <summary>
        /// 获取所有集团商场及集团下的商场列表
        /// </summary>
        internal const string GetAllGroupMallList = "/Mall/GetAllGroupMallList";

        #region 小票二维码
        /// <summary>
        /// 微信回调接口
        /// </summary>
        internal const string WXCallback = "/SmallTicketQrCode/WXCallback";

        /// <summary>
        /// 获取小票二维码信息
        /// </summary>
        internal const string GetSTQrCodeInfo = "/SmallTicketQrCode/GetSTQrCodeInfo";

        /// <summary>
        /// 通过发券ID查询券模板信息
        /// </summary>
        internal const string GetCardVoucherRuleBySCIID = "/SmallTicketQrCode/GetCardVoucherRuleBySCIID";

        /// <summary>
        /// 小票二维码发券
        /// </summary>
        internal const string SendCouponBySCIID = "/SmallTicketQrCode/SendCouponBySCIID";

        #endregion

        /// <summary>
        /// 获取所有商场列表(下拉列表)
        /// </summary>
        internal const string GetAllMallList = "/Mall/GetAllMallList";

        #region 导出Excel
        /// <summary>
        /// 插入数据
        /// </summary>
        internal const string ExportInsert = "/Export/Insert";

        /// <summary>
        /// 获取数据
        /// </summary>
        internal const string ExportGet = "/Export/Get";

        /// <summary>
        /// 修改状态
        /// </summary>
        internal const string ExportUpdate = "/Export/Update";

        /// <summary>
        /// 插入数据
        /// </summary>
        internal const string ExportInsertForOpen = "/Export/InsertForOpen";

        /// <summary>
        /// 获取数据
        /// </summary>
        internal const string ExportGetForOpen = "/Export/GetForOpen";

        #endregion

        /// <summary>
        /// 获取所有商场列表(下拉列表)
        /// </summary>
        internal const string CreateMallApplication = "/Mall/CreateMallApplication";

        /// <summary>
        /// 获取商场信息列表(根据主数据系统ID、集团ID、私有化CRM系统项目ID)
        /// </summary>
        internal const string GetMallInfoList = "/Mall/GetMallInfoList";

        /// <summary>
        /// 获取所有集团 返回简略信息
        /// </summary>
        /// <returns></returns>
        internal const string GetAllMallGroup = "/Mall/GetAllMallGroup";

        /// <summary>
        /// 根据集团ID获取集团下所有商场 返回简略信息
        /// </summary>
        /// <returns></returns>
        internal const string GetAllMallByGroupID = "/Mall/GetAllMallByGroupID";

   /// <summary>
        /// 带参二维码-扫码后处理
        /// </summary>
        internal const string PQRLinkDeal = "/PQR/PQRLinkDeal";
    }
}
