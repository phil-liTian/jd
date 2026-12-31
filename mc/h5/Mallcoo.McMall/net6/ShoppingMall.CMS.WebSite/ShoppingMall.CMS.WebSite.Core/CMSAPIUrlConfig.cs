using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.WebSite.Core
{
    public static class CMSAPIUrlConfig
    {
        #region Product

        /// <summary>
        /// 获取CMS用户
        /// </summary>
        public const string Product_Get = "product/get";

        #endregion

        #region 商品种类
        public const string ProductTypeBasicGetSubs_Get = "producttypebasic/GetSubs/{0}";
        public const string ProductTypeAddProductTypes_Post = "producttypebasic/AddProductTypes?ids={0}&mallId={1}";
        public const string ProductType_Get = "producttypebasic/ProductType?mallId={0}&productTypeId={1}";
        public const string ProductType_Get_Entity = "producttypebasic/GetEntityByIDOrBaseID?mallID={0}&productTypeID={1}&positionTypeBasicID={2}";
        public const string ProductTypeDelete_Get = "producttypebasic/DeleteProductType?mallId={0}&productTypeId={1}";
        public const string ProductType_TwoStage_Get = "producttypebasic/GetTwoStageProductType?mallId={0}&productTypeId={1}";
        #endregion

        #region 商品品牌
        public const string Brand_Get = "producttypebasic/GetBandList?productTypeID={0}";
        #endregion


        #region 商品分组
        public const string CustomerCategory_Search = "CustomerCategory/Search";
        public const string PCL_CustomerCategory_Search = "CustomerCategory/SearchForPCL";
        public const string CustomerCategory_SearchList = "CustomerCategory/SearchList";
        public const string PCL_CustomerCategory_SearchList = "CustomerCategory/SearchListForPCL";
        public const string CustomerCategory_Get = "CustomerCategory/Get/{0}";
        public const string PCL_CustomerCategory_Get = "CustomerCategory/GetForPCL/{0}";
        public const string CustomerCategory_AddUpdate = "CustomerCategory/AddUpdate";
        public const string PCL_CustomerCategory_AddUpdate = "CustomerCategory/AddUpdateForPCL";
        //public const string CustomerCategory_Delete = "CustomerCategory/Delete";
        public const string CustomerCategory_StatusChange = "CustomerCategory/StatusChange";
        public const string PCL_CustomerCategory_StatusChange = "CustomerCategory/StatusChangeForPCL";
        #endregion

        #region 订单
        public const string Order_Search = "Order/OrderSearch";
        public const string PCL_Order_Search = "Order/OrderSearchForPCL";
        public const string Order_Get = "Order/Get?orderID={0}&mallId={1}&shopId={2}";
        public const string PCL_Order_Get = "Order/GetForPCL?orderID={0}&mallId={1}&shopId={2}";
        public const string Order_GetOpenedMalls = "Order/GetOpenedMalls";
        public const string Order_OrderExpress = "Order/GetOrderExpress";
        public const string PCL_Order_OrderExpress = "Order/GetOrderExpressForPCL";
        public const string Order_OrderExpressOld = "Order/GetOldOrderExpress";
        public const string Order_Export = "Order/OrderExport";
        public const string PCL_Order_Export = "Order/PCLOrderExport";
        public const string Order_DayBookExport = "Order/OrderDaybookExport";
        public const string AccountStatement_Export = "Order/AccountStatementExport";
        public const string PCL_AccountStatement_Export = "Order/PCLAccountStatementExport";
        public const string Order_Comment = "Order/GetOrderComment";
        public const string PCL_Order_Comment = "Order/GetOrderCommentForPCL";
        public const string Order_Send = "Order/OrderSend";
        public const string PCL_Order_Send = "Order/OrderSendForPCL";
        public const string Order_JDCPTManul = "Order/JDCPTManulSend";
        public const string OrderJDSend = "Order/OrderJDSend";
        public const string OrderJDSendCancel = "Order/OrderJDSendCancel";
        public const string Order_AddOrUpdateOrderNote = "Order/AddOrUpdateOrderNote";
        public const string PCL_Order_AddOrUpdateOrderNote = "Order/AddOrUpdateOrderNoteForPCL";
        public const string Order_UpdateExpress = "Order/OrderUpdateExpress";
        public const string Order_Accept = "Order/OrderAccept";
        public const string PCL_Order_Accept = "Order/OrderAcceptForPCL";
        public const string Order_AcceptBatch = "Order/AcceptBatch";
        public const string Order_AcceptAll = "Order/AcceptAll";
        public const string Order_InformUserToReturn = "Order/InformUserToReturn";
        public const string PCL_Order_InformUserToReturn = "Order/InformUserToReturnForPCL";
        public const string Order_InboundOrder = "Order/InboundOrder";
        public const string Order_Retry3TPPay = "Order/OrderRetry3TPPay";
        public const string Order_RetrySendCoupon = "Order/RetrySendCoupon";
        public const string Order_History = "Order/GetHistory";
        public const string PCL_Order_History = "Order/GetHistoryForPCL";
        public const string Order_HistoryDetail = "Order/GetHistoryDetail";
        public const string PCL_Order_HistoryDetail = "Order/GetHistoryDetailForPCL";
        public const string Order_JDSendToOrdinary = "Order/JDSendToOrdinary";
        public const string Order_DeliveryOnline = "Order/DeliveryOnline";
        public const string ReturnOrder_Search = "ReturnOrder/Search";
        public const string ReturnOrder_SearchForPCL = "ReturnOrder/SearchForPCL";
        public const string ReturnOrder_Approve = "ReturnOrder/Approve";
        public const string PCL_ReturnOrder_Approve = "ReturnOrder/ApproveForPCL";
        public const string ReturnOrder_RegainShopAddress = "ReturnOrder/RegainShopAddress";
        public const string PCL_ReturnOrder_RegainShopAddress = "ReturnOrder/RegainShopAddressForPCL";
        public const string ReturnOrder_Delivered = "ReturnOrder/Delivered/{0}";
        public const string PCL_ReturnOrder_Delivered = "ReturnOrder/DeliveredForPCL/{0}";
        public const string ReturnOrder_BatchDelivered = "ReturnOrder/DeliveredBatch";
        public const string ReturnOrder_ReDelivered = "ReturnOrder/ReDelivered/{0}";
        public const string PCL_ReturnOrder_ReDelivered = "ReturnOrder/ReDeliveredForPCL/{0}";
        public const string ReturnOrder_ApproveReset = "ReturnOrder/ApproveReset/{0}";
        public const string PCL_ReturnOrder_ApproveReset = "ReturnOrder/ApproveResetForPCL/{0}";
        public const string ReturnOrder_Reject = "ReturnOrder/Reject/{0}";
        public const string PCL_ReturnOrder_Reject = "ReturnOrder/RejectForPCL/{0}";
        public const string ReturnOrder_ApproveMall = "ReturnOrder/Approve_Mall";
        public const string ReturnOrder_DeliveredMall = "ReturnOrder/Delivered_Mall/{0}";
        public const string ReturnOrder_RejectMall = "ReturnOrder/Reject_Mall/{0}";
        public const string ReturnOrder_Return = "ReturnOrder/Return/{0}";
        public const string ReturnOrder_Retry3TPRefund = "ReturnOrder/Retry3TPRefund/{0}";
        public const string ReturnOrder_Export = "ReturnOrder/OrderExport";
        public const string PCL_ReturnOrder_Export = "ReturnOrder/PCLOrderExport";
        public const string Order_GetCouponDetailList = "Order/GetCouponDetailList?orderID={0}";
        public const string PCL_Order_GetCouponDetailList = "Order/GetCouponDetailListForPCL?orderID={0}";
        public const string ReturnOrder_RefundRemark = "ReturnOrder/RefundRemark?mallId={0}";
        public const string PCL_ReturnOrder_RefundRemark = "ReturnOrder/RefundRemarkForPCL?mallId={0}";
        public const string ReturnOrder_GetRefundRemark = "ReturnOrder/GetRefundRemark?mallId={0}&returnOrderId={1}";
        public const string PCL_ReturnOrder_GetRefundRemark = "ReturnOrder/GetRefundRemarkForPCL?mallId={0}&returnOrderId={1}";
        public const string ReturnOrder_JDOrderRefundByHand = "ReturnOrder/JDOrderRefundByHand";
        public const string ReturnOrder_RefundByHand = "ReturnOrder/RefundByHand";
        public const string ReturnOrder_RefundPostFee = "ReturnOrder/RefundPostFee";
        public const string ReturnOrder_GetOrderProduct = "ReturnOrder/GetOrderProduct";
        #endregion

        #region 首页精选分类

        public const string ProductChosenCategory_Get = "productchosencategory/GetCategoryTree/?mallid={0}";
        public const string PCL_ProductChosenCategory_Get = "productchosencategory/GetCategoryTreeForPCL/?mallid={0}";
        public const string ProductChosenCategory_Get_ID = "productchosencategory/Get/?id={0}";
        public const string PCL_ProductChosenCategory_Get_ID = "productchosencategory/GetForPCL/?id={0}";
        public const string ProductChosenCategory_Del = "productchosencategory/CategoryDel";
        public const string PCL_ProductChosenCategory_Del = "productchosencategory/CategoryDelForPCL";


        #endregion

        #region 新增、修改

        public const string ProductChosenCategory_Post = "productchosencategory/CategoryAdd";
        public const string PCL_ProductChosenCategory_Post = "productchosencategory/CategoryAddForPCL";
        public const string ProductChosenCategory_Update = "productchosencategory/CategoryUpdate";
        public const string PCL_ProductChosenCategory_Update = "productchosencategory/CategoryUpdateForPCL";
        public const string ProductChosenCategory_ChangeSort = "productchosencategory/ChangeCategorySort";
        public const string PCL_ProductChosenCategory_ChangeSort = "productchosencategory/ChangeCategorySortForPCL";



        #endregion


        #region 精选商品

        public const string ProductChosen_Get = "productchosen/GetChildren/?mallid={0}";
        public const string PCL_ProductChosen_Get = "productchosen/GetChildrenForPCL/?mallid={0}";
        public const string ProductChosen_Get_ID = "productchosen/GetEntity/?id={0}";
        public const string PCL_ProductChosen_Get_ID = "productchosen/GetEntityForPCL/?id={0}";
        public const string ProductChosen_Get_Declare = "productchosen/GetRepeat/?mallID={0}&categoryID={1}&itemID={2}";

        public const string ProductChosen_Del_ID = "productchosen/DelEntity";
        public const string PCL_ProductChosen_Del_ID = "productchosen/DelEntityForPCL";
        public const string ProductChosen_Del_Batch = "productchosen/DelBacth";
        public const string PCL_ProductChosen_Del_Batch = "productchosen/DelBacthForPCL";

        public const string ProductChosen_Post = "productchosen/AddEntity";
        public const string ProductChosen_AddBatch = "productchosen/AddBatch";
        public const string PCL_ProductChosen_AddBatch = "productchosen/AddBatchForPCL";
        public const string ProductChosen_Update = "productchosen/UpdateEntity";
        public const string PCL_ProductChosen_Update = "productchosen/UpdateEntityForPCL";
        public const string ProductChosen_ChangeItemSort = "productchosen/ChangeItemSort";

        #endregion

        #region 分类精选

        public const string CustomerCategoryChosen_Get = "customercategorychosen/GetListByMallID/?mallId={0}";
        public const string CustomerCategoryChosen_Post = "customercategorychosen/AddEntity";
        public const string PCL_CustomerCategoryChosen_Post = "customercategorychosen/AddEntityForPCL";
        public const string CustomerCategoryChosen_Update = "customercategorychosen/UpdateEntity";
        public const string PCL_CustomerCategoryChosen_Update = "customercategorychosen/UpdateEntityForPCL";

        #endregion

        #region 商品

        public const string ProductGetEntity_Get = "product/GetEntity/?id={0}&mallid={1}";
        public const string PCL_ProductGetEntity_Get = "product/GetEntityForPCL/?id={0}&mallid={1}";
        public const string ProductGetList_Get = "product/GetList/?mallID={0}&shopID={1}&keyword={2}&pt={3}&ifPagging={4}&pageIndex={5}&pageSize={6}";
        public const string Product_Search = "product/GetProductList/?mallID={0}&shopID={1}&onSaleStatus={2}&needBooking={3}&status={4}&name={5}&code={6}&ifPaging={7}&pageIndex={8}&pageSize={9}";
        public const string Product_ChosenSearch = "product/ChosenSearch";
        public const string PCL_Product_ChosenSearch = "product/ChosenSearchForPCL";
        public const string Product_GetProductAndSpecList = "product/GetProductAndSpecList";
        //DeclareProduct
        //public const string ProductDeclareProduct_Get = "product/GetDeclareProduct/?ShopID={0}&ProductTypeID={1}&BrandID={2}";

        public const string ProductAddEntity_Post = "product/AddEntity";
        public const string ProductUpdateEntity_Update = "product/UpdateOnSaleStatus";
        public const string PCL_ProductUpdateEntity_Update = "product/UpdateOnSaleStatusForPCL";
        public const string ProductUpdateEntity_UpdateBulkAsync = "product/UpdateOnSaleStatusBulkAsync";

        public const string ProductInterfix_Get = "product/GetProductInterfix/?shopid={0}&productid={1}";
        public const string ProductInterfix_Post = "product/ShopProductUpdate"; //商品整体修改
        public const string ProductInterfixAdd_Post = "product/ShopProductAdd"; //商品整体修改

        public const string ShopProduct_AddUpdate = "ShopProduct/AddUpdate";
        public const string ShopProduct_AddUpdate_PreCheck = "ShopProduct/PreCheck";
        public const string PCL_ShopProduct_AddUpdate = "ShopProduct/AddUpdateForPCL";
        public const string DY_ShopProduct_AddUpdate = "ShopProduct/AddUpdateForDY";
        public const string ShopProduct_GetProductOneDomain = "ShopProduct/GetProductOneDomain/{0}?mallId={1}";
        public const string PCL_ShopProduct_GetProductOneDomain = "ShopProduct/GetProductOneDomainForPCL/{0}?mallId={1}";
        public const string DY_ShopProduct_GetProductOneDomain = "ShopProduct/GetProductOneDomainForDY/{0}?mallId={1}";
        public const string ShopProduct_PickUpConfigIsBind = "ShopProduct/PickUpConfigIsBind";

        /// <summary>
        /// 商品上下架状态修改 - 批量
        /// </summary>
        public const string Product_UpdateOnSaleStatusBatch = "product/UpdateOnSaleStatusBatch/{0}";
        public const string PCL_Product_UpdateOnSaleStatusBatch = "product/UpdateOnSaleStatusBatchForPCL/{0}";

        /// <summary>
        /// 申请上架
        /// </summary>
        public const string Product_ApplyOnSale = "product/ApplyOnSale/{0}?mallId={1}";

        /// <summary>
        /// 根据商品ID获取商品基本信息
        /// </summary>
        public const string Product_GetInfoByID = "product/GetInfoByID?productID={0}&mallID={1}";

        /// <summary>
        /// 根据公共商品ID获取其对应的本商场配置的价格体系
        /// </summary>
        public const string Product_GetPubSpecInfoByProductID = "product/GetPubSpecInfoByProductID";

        /// <summary>
        /// 修改本商场对应的公共商品中配置的价格体系
        /// </summary>
        public const string Product_AdjustPrice = "product/AdjustPrice";

        /// <summary>
        /// 修改本商户对应的商品中配置的价格体系
        /// </summary>
        public const string Product_AdjustPriceForShop = "product/AdjustPriceForShop";


        /// <summary>
        /// 修改公共库对应的商品中配置的价格体系
        /// </summary>
        public const string Product_AdjustPriceForCommon = "product/AdjustPriceForCommon";


        /// <summary>
        /// 获取商场下该商品的会员权限配置
        /// </summary>
        public const string Product_GetVipRights = "product/GetVipRights";

        /// <summary>
        /// 修改该商品的会员权限
        /// </summary>
        public const string Product_UpdateVipRights = "product/UpdateVipRights";

        /// <summary>
        /// 批量修改公共商品价格
        /// </summary>
        public const string Product_BatchChangePrice = "product/BatchChangePrice";

        /// <summary>
        /// 根据指定商品ID集合获取其对应的商品分类对应关系
        /// </summary>
        public const string Product_GetCategoryMapListByProductIDs = "product/GetCategoryMapListByProductIDs";

        /// <summary>
        /// 设置公共商品在本商场的 显示/隐藏
        /// </summary>
        public const string Product_ProductDisplay = "product/ProductDisplay";

        #region 商品属性以及属性值

        public const string ProductAddPropertyEntity_Post = "product/AddPropertyEntity";

        public const string ProductAddPropertyValueEntity_Post = "product/AddPropertyValueEntity";
        public const string ProductPropertyValueEntity_Get = "product/GetValueList/?productID={0}";


        #endregion

        #region 商品规格以及计费方式

        public const string ProductAddSpecEntity_Post = "product/AddSpecEntity";
        //public const string ProductSpecEntity_Get = "product/AddSpecEntity";

        public const string ProductAddSpecExpEntity_Post = "product/AddSpecExpEntity";

        #endregion

        #region 图片
        public const string ProductPhotoEntity_Post = "product/PhotoAddEndity";
        public const string ProductListPhoto_Get = "product/GetPhotoList/?ids={0}&isDefault={1}&pt={2}";

        public const string ProductListByProductID_Get = "product/GetPhototListByProductID/?productID={0}";
        //GetPhototListByProductID
        #endregion

        #region 商品介绍说明 PhotoDescAdd
        public const string ProductDesc_Post = "product/PhotoDescAdd"; //GetDesc
        public const string ProductDesc_Get = "product/GetDesc/?productID={0}";
        #endregion

        /// <summary>
        /// 商品导出 显示/隐藏
        /// </summary>
        public const string Product_Export = "product/ProductExport";


        /// <summary>
        /// 商品导出 显示/隐藏
        /// </summary>
        public const string PCL_Product_Export = "product/PCLProductExport";

        /// <summary>
        /// 商品弹框选择数据
        /// </summary>
        public const string Product_GetSkuForSelect = "product/GetSkuForSelect";

        /// <summary>
        /// 保存商品税率
        /// </summary>
        public const string Product_SaveTax = "product/SaveTax";

        /// <summary>
        /// 商户保存商品税率
        /// </summary>
        public const string ShopProduct_SaveTax = "ShopProduct/SaveTax";

        /// <summary>
        /// 获取昂捷商品价格信息
        /// </summary>
        public const string ShopProduct_GetRIMSProductInfo = "ShopProduct/RIMSProductInfo";

        /// <summary>
        /// 商品导出 显示/隐藏
        /// </summary>
        public const string ShopProduct_UpdateRank = "ShopProduct/UpdateProductRank";
        #endregion

        #region APP首页滚动屏
        public const string FocusPhotos_Search = "FocusPhotos/Search";

        public const string FocusPhotos_ID_Get = "focusphotos/GetByID/?id={0}";
        public const string FocusPhotos_Add_Post = "focusphotos/FocusAdd";
        public const string FocusPhotos_Update_Post = "focusphotos/FocusUpdate";


        #endregion

        #region 基础信息只读
        /// <summary>
        /// 根据类型ID查询属性信息
        /// </summary>
        public const string categorybasicGetPropertyList_Get = "categorybasic/GetPropertyList/?productTypeID={0}";

        /// <summary>
        /// 根据类型ID查询属性与属性值信息
        /// </summary>
        public const string categorybasicGetPropertyAndValueList_Get = "categorybasic/GetBasePropertyValueByTypeBasicID/?productTypeID={0}&mallID={1}&shopID={2}&productID={3}";


        /// <summary>
        /// 根据属性ID查询值信息
        /// </summary>
        public const string categorybasicGetValueList_Get = "categorybasic/GetValueList/?propertyID={0}&typeBasicID={1}";

        #endregion

        #region Other
        public const string Region_Get = "Region/Get";
        public const string Region_GetByIDs = "Region/GetByIDs";
        public const string Region_GetBySelectForDT = "Region/GetBySelectForDT";
        public const string DeliverTemplate_AddUpdate = "DeliverTemplate/AddUpdate";
        public const string PCL_DeliverTemplate_AddUpdate = "DeliverTemplate/AddUpdateForPCL";
        public const string DeliverTemplate_Get = "DeliverTemplate/Get";
        public const string PCL_DeliverTemplate_Get = "DeliverTemplate/GetForPCL";
        public const string DeliverTemplate_Search = "DeliverTemplate/Search";
        public const string PCL_DeliverTemplate_Search = "DeliverTemplate/SearchForPCL";
        public const string DeliverTemplate_GetListByTierType = "DeliverTemplate/GetListByTierType";
        //public const string DeliverTemplateByShopID_Search = "DeliverTemplate/SearchByShopID/?shopID={0}";
        public const string MallShop_GetShopCompact = "MallShop/GetShopCompact";
        public const string MallShop_GetMallCompact = "MallShop/GetMallCompact";
        public const string MallShop_GetShops = "MallShop/GetShops?mallID={0}";
        public const string MallShop_GetECShops = "MallShop/GetECShops?mallID={0}";
        public const string MallShop_GetShopsAll = "MallShop/GetShopsAll";
        public const string MallShop_GetMalls = "MallShop/GetMalls";
        public const string MallcooBrand_Search = "MallcooBrand/Search";
        public const string MallcooBrand_Get = "MallcooBrand/Get/{0}";
        public const string MallShop_GetShopsByLocal = "OrderStatistics/GetShopByMallId?mallID={0}";

        public const string ShopConfig_GetByShopID = "ShopConfig/GetByShopID";
        public const string ShopConfig_AddOrUpdate = "ShopConfig/AddOrUpdate";
        public const string ShopConfig_ExportShopList = "ShopConfig/ExportShopList";
        public const string ShopConfig_GetShowListByMallID = "ShopConfig/GetShowShopList";
        public const string ShopConfig_AddOrUpdateShopShow = "ShopConfig/AddOrUpdateShopShow";
        public const string ShopConfig_GetShopShowConfigByShopID = "ShopConfig/GetShopShowConfigByShopID";
        public const string ShopConfig_UpdateMallBrokerageScale = "ShopConfig/UpdateMallBrokerageScale";
        public const string ShopConfig_UpdProductChangeOnSale = "ShopConfig/UpdProductChangeOnSale";
        public const string ShopConfig_UpdQwKfStatus = "ShopConfig/UpdQwKfStatus";
        public const string ShopConfig_UpdQwKfID = "ShopConfig/UpdQwKfID";
        public const string ShopConfig_BatchUpdateSettings = "ShopConfig/BatchUpdateSettings";

        public const string ShopConfig_UpdWxExpressStatus = "ShopConfig/UpdWxExpressStatus";
        public const string ShopConfig_UpdWxExpressConfig = "ShopConfig/UpdWxExpressConfig";

        public const string ShopConfig_GetSharePayAccountForDDL = "ShopConfig/GetSharePayAccountForDDL";

        public const string StorePickUpConfig_List = "StorePickUpConfig/GetList";
        public const string StorePickUpConfig_Save = "StorePickUpConfig/Save";
        public const string StorePickUpConfig_DelPickUpConfig = "StorePickUpConfig/DelPickUpConfig";
        public const string ShopPickUpTimeConfig_GetConfig = "ShopPickUpTimeConfig/GetConfig";
        public const string ShopPickUpTimeConfig_SaveConfig = "ShopPickUpTimeConfig/SaveConfig";

        public const string MallShop_Get = "MallShopApi/GetShopList";
        public const string MallChannels_Get = "MallProductApi/GetProductChangels";
        public const string MallProductList_Get = "MallProductApi/GetMallProductListByMallID";
        public const string MpVersionFunc_Get = "MpVersionFunc/GetListByMallID";
        public const string MpVersionFunc_Add = "MpVersionFunc/SetMpVersionFunc";

        public const string PlatformShareConfig_GetList = "PlatformShareConfig/GetList";
        public const string PlatformShareConfig_GetNotShopIdList = "PlatformShareConfig/GetNotShopIdList?mallID={0}&id={1}";
        public const string PlatformShareConfig_UpdateConfig = "PlatformShareConfig/UpdateConfig";
        public const string PlatformShareConfig_GetShopIDsByMallAndChannel = "PlatformShareConfig/GetShopIDsByMallAndChannel";

        #endregion

        #region 分账配置管理
        public const string RebateConfig_Get = "RebateConfig/Get?mallId={0}&shopId={1}";
        public const string RebateConfig_AddOrUpdate = "RebateConfig/AddOrUpdate";
        #endregion

        #region 交易分账
        public const string OrderRebate_Get = "TradeRebate/GetOrderRebateInfo?orderId={0}";
        #endregion

        #region 提货券

        /// <summary>
        /// 提货券列表查询
        /// </summary>
        public const string DeliveryCoupon_Search = "DeliveryCoupon/Search";
        /// <summary>
        /// 提货券单个明细
        /// </summary>
        public const string DeliveryCoupon_Detail = "DeliveryCoupon/DeliveryDetail";
        /// <summary>
        ///  验证
        /// </summary>
        public const string DeliveryCoupon_Verify = "DeliveryCoupon/Verify";
        /// <summary>
        /// 导出
        /// </summary>
        public const string DeliveryCoupon_Export = "DeliveryCoupon/Export";
        /// <summary>
        /// 单个SKU的操作日志
        /// </summary>
        public const string DeliveryCoupon_Log = "DeliveryCoupon/GetDeliveryLog";
        #endregion

        #region 快递
        public const string Express_Companys = "Express/GetCompanys";
        public const string Express_SaveCompany = "Express/SaveCompany";
        #endregion


        #region Report
        public const string Report_ShopOrderStatusReport = "Report/ShopOrderStatusReport"; //商铺订单状态报表
        public const string Report_ShopProductReport = "Report/ShopProductReport"; //商铺订单产品报表
        public const string Report_ShopOrderReport = "Report/ShopOrderReport"; //商铺订单概括报表       
        public const string Report_ShopTradeReport = "Report/ShopTradeReport"; //商铺订单交易趋势报表      
        public const string Report_MallOrderReport = "Report/MallOrderReport"; //商场订单概括报表      
        public const string Report_MallTradeReport = "Report/MallTradeReport"; //商场订单交易趋势报表            
        public const string Report_MallTradeReportExport = "Report/MallTradeReportExport"; //商场订单交易趋势报表导出            
        #endregion

        #region UserSearch
        public const string User_Search = "User/Search";
        #endregion

        #region Mall Config
        public const string MallConfig_AddUpdate = "MallConfig/AddUpdate";
        public const string MallConfig_Get = "MallConfig/Get?mallID={0}";
        public const string MallConfig_GetAll = "MallConfig/GetAll";
        public const string MallConfig_GetMallConfig = "MallConfig/GetMallConfig?mallID={0}";
        public const string MallConfig_UpdateShopShowSetting = "MallConfig/UpdateShopShowSetting";
        public const string MallConfig_AdjustBonusRate = "MallConfig/AdjustBonusRate";
        public const string MallConfig_MessageConfig = "MallConfig/GetMessageConfig";
        public const string MallConfig_SaveMessageConfig = "MallConfig/SaveMessageConfig";
        public const string MallConfig_ResetBonusRate = "MallConfig/ResetBonusRate";
        public const string MallConfig_GetMallFloors = "MallConfig/GetMallFloors";
        public const string MallConfig_SaveQyWxConfig = "MallConfig/SaveQyWxConfig";
        public const string MallConfig_GetMallAccount = "MallConfig/GetMallAccount?mallID={0}";
        public const string MallConfig_GetMallFloor = "MallConfig/GetMallFloor?mallID={0}";
        public const string MallConfig_GetMallShopList = "MallConfig/GetMallShopList?mallID={0}";
        public const string MallConfig_GetAccountList = "MallConfig/GetAccountList";
        public const string MallConfig_SaveAccountAuth = "MallConfig/SaveAccountAuth";
        public const string MallConfig_AuthStatusChange = "MallConfig/AuthStatusChange";
        public const string MallConfig_AccountAuthExport = "MallConfig/AccountAuthExport";
        public const string MallConfig_CheckInAccountAuth = "MallConfig/CheckInAccountAuth?mallID={0}";
        #endregion

        #region JDSendConfig
        public const string JDSendConfig_AddUpdate = "JDSendConfig/AddUpdate";
        public const string JDSendConfig_Get = "JDSendConfig/Get?mallID={0}&shopID={1}";
        #endregion

        #region MallProduct
        /// <summary>
        /// 商场商品查询
        /// </summary>
        public const string MallProduct_Search = "MallProduct/Search";
        public const string MallProductApprove_Search = "MallProduct/SearchForApprove";
        public const string DY_MallProduct_Search = "MallProduct/SearchForDY";
        public const string MallProduct_GetShops = "MallProduct/GetShops/{0}?excludeDel={1}&includeGroup={2}";
        public const string PCL_MallProduct_GetShops = "MallProduct/GetShopsForPCL/{0}?excludeDel={1}";
        public const string MallProduct_Export = "MallProduct/Export";
        public const string MallProduct_SearchSpu = "MallProduct/SearchSpu";
        public const string MallProduct_GetProductSku = "MallProduct/ProductSku";
        /// <summary>
        /// 商场申请上架通过
        /// </summary>
        public const string MallProduct_ApproveOnSale = "MallProduct/ApproveOnSale/{0}?mallId={1}";
        /// <summary>
        /// 商场申请上架驳回
        /// </summary>
        public const string MallProduct_RejctOnSale = "MallProduct/RejctOnSale/{0}?mallId={1}";

        /// <summary>
        /// 新商场申请上架驳回
        /// </summary>
        public const string MallProduct_RejctOnSaleNew = "MallProduct/RejctOnSaleNew";

        /// <summary>
        /// 商场批量申请上架通过/驳回
        /// </summary>
        public const string MallProduct_ProductExamineBatch = "MallProduct/ProductExamineBatch";

        /// <summary>
        /// 商品的商场排序修改
        /// </summary>
        public const string MallProduct_ChangeMallRank = "MallProduct/ChangeMallRank";
        #endregion

        #region Record
        /// <summary>
        /// 通过商场ID查询最新的批量改价比例设置记录
        /// </summary>
        public const string Record_GetPriceScaleByMallID = "Record/GetPriceScaleByMallID?mallID={0}&channelID={1}";

        /// <summary>
        /// 通过商场ID查询渠道所有的调价比例
        /// </summary>
        public const string Record_GetMallPriceScale = "Record/GetMallPriceScale?mallID={0}&channelID={1}";
        #endregion

        #region 公共商品库

        public const string PCL_ProductList = "PCL/Search";
        public const string PCL_GetChannels = "ProductChannel/GetChannels/{0}";
        public const string PCL_GetChannelsBySourceType = "ProductChannel/GetChannelsBySourceType";
        public const string PCL_ChannelEdit = "ProductChannel/AddUpdateEntity";
        public const string PCL_ChannelList = "ProductChannel/GetList";
        public const string PCL_PCL_ChannelList = "ProductChannel/GetListForPCL";
        public const string PCL_OrderList = "#";
        public const string PCL_ReturnOrderList = "#";
        public const string PCL_Channel_VOP_Balance = "ProductChannel/GetAccountBalance";
        public const string PCL_Channel_Settlement_Balance = "ProductChannel/GetSettlementBalanceList";

        #endregion

        #region 对接第三方
        public const string GetChannelScale = "Product/GetChannelScale?channelID={0}";

        public const string BatchChange3TPPrice = "Product/BatchChange3TPPrice";

        public const string JD_FindWareGroups = "PCL/FindWareGroups?pageNo={0}&pageSize={1}";

        public const string JD_FindSkusByGroupCode = "PCL/FindSkusByGroupCode?groupCode={0}&pageNo={1}&pageSize={2}&sourceType={3}";

        public const string JD_ImportJDProducts = "PCL/ImportJDProducts";

        public const string JD_ImportRetry = "PCL/ImportRetry?taskID={0}";

        public const string JD_GetOneImportTask = "PCL/GetOneJDImportTask?taskID={0}";

        public const string JD_SearchImportJDProductTask = "PCL/SearchJDProductImpoartTask";

        public const string RMIS_FindRMISProductList = "MallProduct/FindRMISProductList?mallId={0}&pageNo={1}&pageSize={2}";

        public const string Third_ImportProducts = "MallProduct/Import3tpProducts";

        public const string Sync3tpProduct = "MallProduct/Sync3tpProduct";

        public const string Fulu_FindProductList = "MallProduct/FindFuluProductList";

        #endregion

        public const string OrListBySearch = "OrderRecorded/OrListBySearch";
        public const string OrderRecorded_Send = "OrderRecorded/Send";
        public const string OrderRecorded_SendSingle = "OrderRecorded/SendSingle/{0}";

        public const string OrListBySearch_lsj = "OrderRecorded/OrListBySearch_lsj";
        public const string OrderRecorded_SendSingle_lsj = "OrderRecorded/SendSingle_lsj/{0}";


        public const string Comment_Search = "Comment/CommentSearch";
        public const string Comment_Delete = "Comment/CommentDelete";
        public const string Commont_SetConfig = "Comment/setCommontConfig";

        public const string DownLoadCenter_Search = "DownLoadCenter/Search";
        public const string DownLoadCenter_SearchForGroup = "DownLoadCenter/SearchForGroup";

        public const string DownLoadCenter_GetData = "DownLoadCenter/GetData?id={0}";

        public const string StandardTemplate_AddUpdate = "StandardTemplate/AddUpdate";
        public const string StandardTemplate_Search = "StandardTemplate/Search";
        public const string StandardTemplate_Get = "StandardTemplate/Get/{0}";


        public const string StandardTemplateUse_AddUpdate = "StandardTemplateUse/AddUpdate";
        public const string StandardTemplateUse_Search = "StandardTemplateUse/Search";
        public const string StandardTemplateUse_Delete = "StandardTemplateUse/StandardTemplateUseDelete";

        #region 商户提醒短信配置
        public const string ShopMessageConfig_AddUpdate = "ShopMessageConfig/Save";
        public const string ShopMessageConfig_Get = "ShopMessageConfig/Get";

        #endregion


        #region 商户协议
        public const string AmInfo_Get = "MallAgreement/GetInfo";
        public const string AmInfo_Save = "MallAgreement/Save";
        public const string AmshopRecord_Save = "MallAgreement/SetRecord";

        #endregion

        #region 优惠核心
        public const string DCoupon_Get = "PromotionCoupon/Get";
        public const string DCoupon_GetCouponInfo = "PromotionCoupon/GetCouponInfo";
        public const string DCoupon_GetList = "PromotionCoupon/GetCouponList";
        public const string DCoupon_AddOrUpdate = "PromotionCoupon/AddOrUpdate";
        public const string DCoupon_UpdateStatus = "PromotionCoupon/UpdateStatus";
        public const string DCoupon_CheckCouponExist = "PromotionCoupon/CheckCouponExist";
        public const string DCoupon_GetReceiveList = "PromotionCoupon/GetReceiveList";
        public const string DCoupon_SetPromotionSetting = "PromotionCoupon/SetPromotionSetting";
        public const string DCoupon_CouponReceive = "PromotionCoupon/CouponReceive";
        public const string MallConfig_SavePromotionFold = "MallConfig/SavePromotionFold";
        public const string PromotionCoupon_BatchOnline = "PromotionCoupon/BatchOnline";
        public const string PromotionCoupon_BatchOffline = "PromotionCoupon/BatchOffline";

        #endregion


        #region 秒杀
        public const string SeckillGetList = "Seckill/GetList";
        public const string SeckillGetDetail = "Seckill/GetDetail";
        public const string SeckillSave = "Seckill/Save";
        public const string SeckillOnline = "Seckill/Online";
        public const string SeckillOffline = "Seckill/Offline";
        public const string SeckillDelete = "Seckill/Delete";
        public const string SeckillChangeRank = "Seckill/ChangeRank";
        public const string SeckillExistSamePeriod = "Seckill/ExistSamePeriod";
        public const string SeckillStock = "Seckill/GetSeckillStock";

        // 秒杀配置
        public const string SeckillSaveSetting = "Seckill/SaveSetting";
        public const string SeckillGetSetting = "Seckill/GetSetting";

        //秒杀选则商品
        public const string GetSeckillSelectProduct = "Seckill/GetSeckillSelectProduct";

        public const string Seckill_Approve = "Seckill/Approve";
        public const string Seckill_Reject = "Seckill/Reject";
        #endregion

        #region 分销

        public const string DisGetList = "Distribution/GetList";
        public const string DisGetDetail = "Distribution/GetDetail";
        public const string DisGetDItemList = "Distribution/GetDItemList";
        public const string DisSave = "Distribution/Save";
        public const string DisOnline = "Distribution/Online";
        public const string DisOffline = "Distribution/Offline";
        public const string DisDelete = "Distribution/Delete";
        public const string DisGetProductAndSpecList = "Distribution/GetProductAndSpecList";

        public const string DisOrderList = "DisOrder/GetDOrderList";
        public const string DisOrderDetail = "DisOrder/GetDOrderDetail";
        public const string DisOrderExport = "DisOrder/DisOrderExport";
        public const string DisOrderReleaseRetry = "DisOrder/ReleaseRetry?dTradeID={0}";

        public const string DistributerList = "Distributer/GetDistributerList";
        public const string DistributerExport = "Distributer/DistributerExport";

        public const string DisCustomerList = "Distributer/GetDisCustomerList";
        public const string DisCustomerExport = "Distributer/DisCustomerExport";

        public const string DisGetConfig = "Distribution/GetDistributionConfig";
        public const string DisEditConfig = "Distribution/EditDistributionConfig";

        public const string DisUnbind = "Distributer/Unbind";

        #endregion

        #region 拼团
        public const string GroupActivitySaveSetting = "GroupActivity/SaveSetting";
        public const string GroupActivityGetSetting = "GroupActivity/GetSetting";

        public const string GroupActivityGetList = "GroupActivity/GetList";
        public const string GroupActivityGetDetail = "GroupActivity/GetDetail";
        public const string GroupActivitySave = "GroupActivity/Save";
        public const string GroupActivityOnline = "GroupActivity/Online";
        public const string GroupActivityDelete = "GroupActivity/Delete";
        public const string GroupActivityChangeRank = "GroupActivity/ChangeRank";


        public const string GetGroupProductAndSpecList = "GroupActivity/GetGroupProductAndSpecList";

        public const string GOrder_GetList = "GroupOrder/GetList";
        public const string PCL_GOrder_GetList = "GroupOrder/GetListForPCL";
        public const string GOrder_Export = "GroupOrder/GOrderExport";
        public const string PCL_GOrder_Export = "GroupOrder/PCLGOrderExport";

        #endregion

        #region 满减/满折
        public const string MoneyOffGetList = "MoneyOff/GetList";
        public const string MoneyOffGetDetail = "MoneyOff/GetDetail";
        public const string MoneyOffSave = "MoneyOff/Save";
        public const string MoneyOffOnline = "MoneyOff/Online";
        public const string MoneyOffOffline = "MoneyOff/Offline";
        public const string MoneyOffDelete = "MoneyOff/Delete";
        #endregion

        #region 补差

        public const string SCGetList = "SCActivity/GetList";
        public const string SCGetDetail = "SCActivity/GetDetail";
        public const string SCSave = "SCActivity/Save";
        public const string SCOnline = "SCActivity/Online";
        public const string SCOffline = "SCActivity/Offline";
        public const string SCDelete = "SCActivity/Delete";
        public const string SCGetSCRefList = "SCActivity/GetSCRefList";
        public const string SCGetRefShopList = "SCActivity/GetRefShopList";

        #endregion

        #region 商户基础配置
        public const string ShopBaseConfig_AddUpdate = "ShopBaseConfig/AddOrUpdateShopConfig";
        public const string PCL_ShopBaseConfig_AddUpdate = "ShopBaseConfig/AddOrUpdateShopConfigForPCL";
        public const string Group_ShopBaseConfig_AddUpdate = "ShopBaseConfig/AddOrUpdateShopConfigForGroup";
        public const string ShopBaseConfig_SaveRepastConfig = "ShopBaseConfig/SaveRepastConfig";
        public const string ShopBaseConfig_Get = "ShopBaseConfig/Get";
        public const string PCL_ShopBaseConfig_Get = "ShopBaseConfig/GetForPCL";
        public const string Group_ShopBaseConfig_Get = "ShopBaseConfig/GetForGroup";

        public const string ShopBaseConfig_GetShopAccount = "MallShop/GetShopAccount?mallID={0}&&shopID={1}";

        public const string ShopAddress_Search = "ShopAddress/Search";//商户地址列表查询
        public const string ShopAddress_Get = "ShopAddress/Get/{0}";//商户地址查询
        public const string ShopAddress_Save = "ShopAddress/Save";//商户地址保存

        public const string Shop_SettleIn = "MallShop/ShopSettleIn";//商户入驻
        public const string Shop_GetByIds = "MallShop/GetShopByIds";//获取商场商户信息
        #endregion

        #region  订单统计
        public const string OrderStatistics_Search = "OrderStatistics/GetStatistics";
        public const string MallShop_OrderStatisticsToExcel = "OrderStatistics/OrderStatisticsExport";

        public const string OrderStatistics_SearchForShop = "OrderStatistics/GetStatisticsForShop";
        public const string MallShop_OrderStatisticsToExcelForShop = "OrderStatistics/OrderStatisticsExportForShop";
        #endregion

        #region Excel导入相关 

        public const string Delivery_ImportExcel = "ImportExcel/GetImportDeliveryRecords";
        public const string PCL_Delivery_ImportExcel = "ImportExcel/GetImportDeliveryRecordsForPCL";
        #endregion

        #region PhoteManage

        public const string Photo_Get = "PhotoManage/GetById";
        public const string Photo_Save = "PhotoManage/AddOrUpdate";
        public const string Photo_Del = "PhotoManage/DelById";

        #endregion

        #region Label
        public const string Label_GetSources = "Label/GetSources";
        public const string Label_DelSources = "Label/DelSources";
        public const string Label_AddSource = "Label/AddSource";
        public const string Label_GetLabels = "Label/GetLabels";
        public const string Label_GetServiceLabels = "Label/GetServiceLabels";
        public const string Label_UpdateLabelStatus = "Label/UpdateLabelStatus";
        public const string Label_UpdateLabelScope = "Label/UpdateLabelScope";
        public const string Label_AddOrUpdate = "Label/AddOrUpdate";
        public const string Label_GetLabelsForSelect = "Label/GetLabelsForSelect";
        public const string Label_GetLabelPhotos = "Label/GetLabelPhotos";
        public const string Product_GetProductForSelectView = "Product/GetProductForSelectView";
        public const string Product_SaveProductLabelActivity = "Product/SaveProductLabelActivity";
        public const string Product_GetLabelActivity = "Product/GetLabelActivities";
        public const string Product_UpdLabelActivityStatus = "Product/UpdLabelActivityStatus";
        public const string Product_GetProductLabelActivity = "Product/GetProductLabelActivity";

        #endregion

        #region Qualify
        public const string Qualify_Get = "QualifyConfig/GetQualify";
        public const string Qualify_Save = "QualifyConfig/SaveQualify";

        #endregion

        #region 导出

        public const string Group_Export = "GroupActivity/Export";
        public const string PromotionCoupon_Export = "PromotionCoupon/Export";
        public const string Distribution_Export = "Distribution/Export";
        public const string Seckill_Export = "Seckill/Export";
        public const string SCActivity_Export = "SCActivity/Export";
        public const string MoneyOff_Export = "MoneyOff/Export";

        #endregion

        #region ThirdApi
        public const string ThirdApiLog = "ThirdApiLog/GetList";
        public const string ThirdSecretKey_Get = "ThirdSecretKey/Get";
        public const string ThirdSecretKey_Save = "ThirdSecretKey/Save";
        public const string ThirdSecretKey_SaveFuluConfig = "ThirdSecretKey/SaveFuluConfig";
        public const string ThirdSecretKey_SaveXGConfig = "ThirdSecretKey/SaveXiGuaConfig";
        public const string ThirdSecretKey_GetXGConfig = "ThirdSecretKey/GetXiGuaConfigList";
        #endregion

        #region 会员权益
        public const string Member_MedalList = "MemberActivity/GetMedals";
        public const string Member_MedalSave = "MemberActivity/Save";
        public const string Member_MedalInfo = "MemberActivity/GetInfo";
        public const string Member_MallMedals = "MemberActivity/GetMallMedals";
        public const string Member_Online = "MemberActivity/Online";
        public const string Member_DelActivity = "MemberActivity/DelActivity";
        public const string Member_GetSamePeriod = "MemberActivity/GetSamePeriod";
        public const string Member_Export = "MemberActivity/Export";

        public const string Member_GetListForMemberAct = "MemberActivity/GetListForMemberAct";
        public const string Member_MemberActSave = "MemberActivity/SaveMemebrAct";
        public const string Member_MemberActInfo = "MemberActivity/GetMemberAct";
        public const string Member_OnlineForMemberAct = "MemberActivity/OnlineForMemberAct";
        public const string Member_DeleteForMemberAct = "MemberActivity/DeleteForMemberAct";
        public const string Member_ExportForMemberAct = "MemberActivity/ExportForMemberAct";
        #endregion

        #region 定制商品活动相关
        public const string Custom_ActivitySave = "CustomActivity/SaveActivity";
        public const string Custom_ActivityGetInfo = "CustomActivity/GetInfo";
        public const string Custom_ActivityPageList = "CustomActivity/GetPageList";
        public const string Custom_ActivityOnline = "CustomActivity/Online";
        public const string Custom_ActivityOffline = "CustomActivity/Offline";
        public const string Custom_ActivityDel = "CustomActivity/Del";

        public const string Custom_CreationActSave = "CustomActivity/SaveCreationAct";


        public const string Custom_DepositList = "DepositConfig/GetList";
        public const string Custom_DepositGetOne = "DepositConfig/GetOne";
        public const string Custom_DepositSave = "DepositConfig/Save";
        public const string Custom_DepositRecommend = "DepositConfig/Recommend";
        public const string Custom_DepositCancelRecommend = "DepositConfig/CancelRecommend";
        public const string Custom_SaveExpressWay = "DepositConfig/SaveExpressWay";

        public const string Custom_OrderList = "CustomOrder/GetCOrderList";
        public const string Custom_OrderListExport = "CustomOrder/Export";
        public const string Custom_OrderSendExport = "CustomOrder/OrderSendExport";
        public const string Custom_OrderListStatementExport = "CustomOrder/AccountStatementExport";
        public const string Custom_OrderDetail = "CustomOrder/GetCustomOrderDetail?customOrderID={0}";
        public const string Custom_WineCellarList = "WineCellar/GetWineCellarList";
        public const string Custom_WineCellarExport = "WineCellar/Export";
        public const string Custom_WineCellarDetail = "WineCellar/GetWineCellarDetail?wineCellarID={0}";
        public const string Custom_GiftRecordList = "GiftRecord/GetGiftList";

        public const string Custom_ActListForSelect = "CustomPrePhoto/GetActListForSelect";
        public const string Custom_GetCustomPrePhoto = "CustomPrePhoto/GetCustomPrePhoto";
        public const string Custom_SaveCustomPrePhoto = "CustomPrePhoto/SaveCustomPrePhoto";

        public const string Custom_GetBarCodeRecord = "CustomBarCode/GetNewestRecord";
        public const string Custom_CreateBarCode = "CustomBarCode/CreateBarCode";
        public const string Custom_GetList = "CustomBarCode/GetList";
        public const string Custom_GetInfo = "CustomBarCode/GetInfo";
        public const string Custom_GetProductBatch = "CustomBarCode/GetProductBatch";

        public const string Custom_LineConfigList = "LineConfig/GetLineList";
        public const string Custom_ChangeLineStatus = "LineConfig/ChangeLineStatus";
        public const string Custom_SavePrintProgram = "LineConfig/SavePrintProgram";
        public const string Custom_SaveWorkShopConfig = "LineConfig/SaveWorkShopConfig";
        public const string Custom_GetWorkShopConfig = "LineConfig/GetWorkShopConfig";
        public const string Custom_GetPrinters = "LineConfig/GetPrinters";
        public const string Custom_SavePrinter = "LineConfig/SavePrinter";
        public const string Custom_OrderNote_Save = "CustomOrder/SaveOrderNote";
        public const string Custom_ReturnDeposit = "CustomOrder/ReturnDeposit";

        public const string Custom_GetCustomProducts = "CustomActivity/GetCustomProducts";
        public const string Custom_GetLabelConfigs = "CustomActivity/GetLabelConfigs";
        public const string Custom_GetLabelBackConfigs = "CustomActivity/GetLabelBackConfigs";
        public const string Custom_GetWineBodyDesc = "CustomActivity/WineBodyDesc";
        public const string Custom_UpdateActWorkShop = "CustomActivity/UpdateActWorkShop";
        #endregion

        #region 邀请好友相关
        public const string InviteRecord_GetList = "InviteRecord/GetList";
        public const string InviteRecord_Detail = "InviteRecord/GetInviteDetails";
        public const string InviteRecord_Export = "InviteRecord/Export";
        #endregion

        #region 三五好友组局活动
        public const string WineActivity_GetPageList_Url = "WineActivity/GetPageList";
        public const string WineActivity_ExportExcel_Url = "WineActivity/ExportExcel";
        public const string WineActivity_GetWinePartListByWa_Url = "WineActivity/GetWinePartListByWa";
        public const string WineActivity_GetWineActConfig_Url = "WineActivity/GetWineActConfig";
        public const string WineActivity_SaveWineActConfig_Url = "WineActivity/SaveWineActConfig";
        public const string WineActivity_ResetWineActStore_Url = "WineActivity/ResetWineActStore";
        #endregion


        #region 品鉴会组局活动
        public const string TastingActivity_GetTastingActConfigList_Url = "TastingActivity/GetTastingActConfigList";
        public const string TastingActivity_GetTastingActList_Url = "TastingActivity/GetTastingActList";
        public const string TastingActivity_ExportConfigExcel_Url = "TastingActivity/ExportConfigExcel";
        public const string TastingActivity_ExportTastingActListExcel_Url = "TastingActivity/ExportTastingActListExcel";
        public const string TastingActivity_GetTastingPartListByTa_Url = "TastingActivity/GetTastingPartListByTa";
        public const string TastingActivity_GetTastingActConfig_Url = "TastingActivity/GetTastingActConfig";
        public const string TastingActivity_SaveTastingActConfig_Url = "TastingActivity/SaveTastingActConfig";
        public const string TastingActivity_ResetTastingActStore_Url = "TastingActivity/ResetTastingActStore";
        public const string TastingActivity_OnOffLine_Url = "TastingActivity/OnOffLine";
        public const string TastingActivity_CheckConfigOverlap_Url = "TastingActivity/CheckConfigOverlap";
        public const string TastingActivity_ExportTableCard_Url = "TastingActivity/ExportTableCard";
        #endregion

        #region 品鉴会申请表
        public const string WineTasteActivity_GetWineTasteActList_Url = "WineTasteActivity/GetWineTasteActList";
        public const string WineTasteActivity_ExportExcel_Url = "WineTasteActivity/ExportExcel";
        public const string WineTasteActivity_SaveAddConfigSuccess_Url = "WineTasteActivity/SaveAddConfigSuccess";
        #endregion

        #region 敬酒送祝福活动
        public const string WineBlessActivity_GetPageList_Url = "WineBlessActivity/GetPageList";
        public const string WineBlessActivity_ExportExcel_Url = "WineBlessActivity/ExportExcel";
        public const string WineBlessActivity_GetDetailPageList_Url = "WineBlessActivity/GetWineBlessDetail";
        public const string WineBlessActivity_GetWineBlessCouponDetail_Url = "WineBlessActivity/GetWineBlessCouponDetail";
        public const string WineBlessActivity_GetNextActConfigRoundNo_Url = "WineBlessActivity/GetNextActConfigRoundNo";
        public const string WineBlessActivity_UpdateActConfig_Url = "WineBlessActivity/UpdateActConfig";
        public const string WineBlessActivity_GetActConfigList_Url = "WineBlessActivity/GetActConfigList";
        #endregion

        #region 邀请好友分享配置相关
        public const string ShareConfig_Save = "ShareConfig/Save";
        public const string ShareConfig_Get = "ShareConfig/Get?mallId={0}";
        #endregion

        #region 私定二维码管理
        public const string QRCodeActivity_Save = "QRCodeActivity/Save";
        public const string QRCodeActivity_PageList = "QRCodeActivity/GetPageList";
        public const string QRCodeActivity_Online = "QRCodeActivity/Online";
        public const string QRCodeActivity_Offline = "QRCodeActivity/Offline";
        public const string QRCodeActivity_Get = "QRCodeActivity/Get";
        #endregion

        #region 线下支付配置
        public const string PayConfig_Get = "PayConfig/GetConfig";
        public const string PayConfig_Save = "PayConfig/Save";
        public const string PayConfig_ConfirmRemit = "PayConfig/ConfirmRemit";
        public const string customOrder_OrderCancel = "CustomOrder/OrderCancel";
        #endregion

        #region VOP商场配置
        public const string VOPMallConfig_GetList = "VOPMallConfig/GetList";
        public const string VOPMallConfig_GetItem = "VOPMallConfig/GetItem";
        public const string VOPMallConfig_AddOrUpdate = "VOPMallConfig/AddOrUpdate";
        #endregion

        #region 产线配置

        #endregion
        #region 批量定制
        public const string BatchCustom_GetOrderList = "BatchCustomOrder/GetPageList";
        public const string BatchCustom_GetInvoice = "BatchCustomOrder/GetInvoice";
        public const string BatchCustom_OrderExport = "BatchCustomOrder/Export";
        public const string BatchCustom_CreateCustomOrderTask = "BatchCustomOrder/CreateCustomOrderTask";
        public const string BatchCustom_Config = "BatchCustomConfig/Config";
        public const string BatchCustom_Config_Save = "BatchCustomConfig/SaveConfig";
        public const string BatchCustom_GetWineLabel = "BCOrderImport/GetWineLabel";
        public const string BatchCustom_Import = "BCOrderImport/Import";
        public const string BatchCustom_GetImportList = "BCOrderImport/GetImportList";
        public const string BatchCustom_UpdBCImportDetailQty = "BCOrderImport/UpdBCImportDetailQty";
        public const string BatchCustom_UpdateBCWish = "BCOrderImport/UpdateBCWish";
        public const string BatchCustom_UpdBCImportDetailAddr = "BCOrderImport/UpdBCImportDetailAddr";
        public const string BatchCustom_UpdBCImportDetailLabel = "BCOrderImport/UpdBCImportDetailLabel";

        public const string BatchCustom_ConfirmRemit = "BatchCustomOrder/ConfirmRemit";
        public const string BatchCustom_ImportHistory = "BCOrderImport/GetImportHistory";
        public const string BatchCustom_ImportExport = "BCOrderImport/Export";

        public const string BatchCustom_GetReturnOrderList = "BCReturnOrder/GetPageList";
        public const string BatchCustom_OrderReturn_Approve = "BCReturnOrder/Approve";
        public const string BatchCustom_OrderReturn_Reject = "BCReturnOrder/Reject";
        public const string BatchCustom_OrderReturn_Delivered = "BCReturnOrder/Delivered";
        public const string BatchCustom_Order_RemarkReturn = "BatchCustomOrder/RemarkReturn";
        public const string BatchCustom_Order_OrderCancel = "BatchCustomOrder/OrderCancel";
        public const string BatchCustom_Order_AgentOrderSubmit = "BatchCustomOrder/AgentOrderSubmit";

        public const string Custom_ActProductListForSelect = "BatchCustomOrder/GetActListForSelect";
        #endregion

        #region 商品定制 - 素材库
        public const string Material_PubWish_GetList = "Material/PubWish_GetList";
        public const string Material_PubWish_GetOne = "Material/PubWish_GetOne";
        public const string Material_PubWish_Save = "Material/PubWish_Save";
        public const string Material_PubWish_Del = "Material/PubWish_Del";

        public const string Material_PubLabel_GetList = "Material/PubLabel_GetList";
        public const string Material_PubLabel_GetOne = "Material/PubLabel_GetOne";
        public const string Material_PubLabel_Save = "Material/PubLabel_Save";
        public const string Material_PubLabel_Del = "Material/PubLabel_Del";

        public const string Material_PubPrePhoto_GetList = "Material/PubPrePhoto_GetList";
        #endregion

        #region 定制商品--主题
        public const string Custom_Title_GetList = "CustomTitle/GetPageList";
        public const string Custom_Title_Save = "CustomTitle/SaveCustomTitleConfig";
        public const string Custom_Title_GetInfo = "CustomTitle/GetInfo";
        public const string Custom_Title_Online = "CustomTitle/Online";
        public const string Custom_Title_Offline = "CustomTitle/Offline";
        public const string Custom_Title_Delete = "CustomTitle/Delete";
        public const string Custom_Title_GetLabelConfigs = "CustomTitle/GetLabelConfigs";
        public const string Custom_Title_GetLabelBackConfigs = "CustomTitle/GetLabelBackConfigs";

        public const string Custom_Template_GetList = "CustomTitleTemple/GetPageList";
        public const string Custom_Template_Save = "CustomTitleTemple/SaveData";
        public const string Custom_Template_GetInfo = "CustomTitleTemple/GetInfo";
        public const string Custom_Template_Delete = "CustomTitleTemple/Delete";
        public const string Custom_Template_Online = "CustomTitleTemple/Online";
        public const string Custom_Template_Offline = "CustomTitleTemple/Offline";
        #endregion

        #region 商场数据字典

        public const string MallDataDict_GetList = "MallDataDict/GetList";
        public const string MallDataDict_SaveData = "MallDataDict/SaveData";
        public const string MallDataDict_UpdateDate = "MallDataDict/UpdateDate";
        public const string MallDataDict_GetSelectData = "MallDataDict/GetSelectData";

        #endregion

        #region 员工开单作业
        public const string Staff_Act_List = "StaffLaXinActivity/GetPageList";
        public const string Staff_Act_Item_List = "StaffLaXinActivity/GetItemList";
        public const string Staff_Act_Config = "StaffLaXinActivity/GetInfo";
        public const string Staff_Act_Save_Config = "StaffLaXinActivity/SaveConfig";
        public const string Staff_Act_List_Export = "StaffLaXinActivity/ExportExcel";
        public const string Staff_Act_List_ResetActStore = "StaffLaXinActivity/ResetActStore";
        #endregion

        #region 餐饮分类
        public const string Category_GetList = "Category/GetList";
        public const string Category_Save = "Category/SaveData";
        public const string Category_Online = "Category/Online";
        public const string Category_Offline = "Category/Offline";
        public const string Category_GetCategorySelect = "Category/GetCategorySelect";
        #endregion

        #region 西瓜券

        public const string XGCoupon_GetList = "XGCouponPutIn/GetList";
        public const string XGCoupon_Export = "XGCouponPutIn/Export";
        public const string XGCoupon_ConfirmPutIn = "XGCouponPutIn/ConfirmPutIn";
        #endregion

        #region 微信物流助手配置

        public const string WxMiniExpressConfig_GetList = "WxMiniExpressConfig/GetList";
        public const string WxMiniExpressConfig_SaveConfig = "WxMiniExpressConfig/SaveConfig";
        public const string WxMiniExpressConfig_UpdConfigStatus = "WxMiniExpressConfig/UpdConfigStatus";
        public const string WxMiniExpressConfig_GetMallWxAppID = "WxMiniExpressConfig/GetMallWxAppID";
        public const string WxMiniExpressConfig_GetExpressCompany = "WxMiniExpressConfig/GetExpressCompany";

        public const string WxMiniExpressConfig_GetListForShop = "WxMiniExpressConfig/GetListForShop";
        public const string WxMiniExpressConfig_SaveConfigForShop = "WxMiniExpressConfig/SaveConfigForShop";
        public const string WxMiniExpressConfig_UpdConfigStatusForShop = "WxMiniExpressConfig/UpdConfigStatusForShop";
        public const string WxMiniExpressConfig_GetConfigDelivery = "WxMiniExpressConfig/GetConfigDelivery";
        public const string WxMiniExpressConfig_CheckPermission = "WxMiniExpressConfig/CheckPermission";
        public const string Order_GetOrderOnlieDelivery = "Order/GetOrderOnlieDelivery";
        public const string Order_OnlineDeliveryCancel = "Order/OnlineDeliveryCancel";
        public const string WxMiniExpressConfig_BindPrinter = "WxMiniExpressConfig/BindPrinter";
        public const string WxMiniExpressConfig_UnBindPrinter = "WxMiniExpressConfig/UnBindPrinter";
        public const string WxMiniExpressConfig_GetPrinterList = "WxMiniExpressConfig/GetPrinterList";

        #endregion

        #region 抖音配置
        public const string TiktokApplet_SaveConfig = "TiktokAppletConfig/SaveConfig";
        public const string TiktokApplet_GetOne = "TiktokAppletConfig/GetOne?mallId={0}";
        public const string TiktokSolution_SetTemplate = "TiktokSolution/SetTemplate";
        public const string TiktokSolution_BuildTemplate = "TiktokSolution/BuildTemplate";
        public const string TiktokSolution_DeployTemplate = "TiktokSolution/DeployTemplate";
        public const string TiktokOrder_RefundForceForTiktok = "ReturnOrder/RefundForceForTiktok";
        #endregion

        #region 第三方协议

        public const string ThirdAgreement_Get = "ThirdAgreement/GetInfo";
        public const string ThirdAgreement_Save = "ThirdAgreement/Save";

        #endregion

        #region 积分抵现

        public const string PointsCash_GetList = "PointsCash/GetList";
        public const string PointsCash_Get = "PointsCash/GetInfo?mallId={0}&id={1}";
        public const string PointsCash_Online = "PointsCash/Online?mallId={0}&id={1}";
        public const string PointsCash_Offline = "PointsCash/Offline?mallId={0}&id={1}";
        public const string PointsCash_Del = "PointsCash/Del?mallId={0}&id={1}";
        public const string PointsCash_Save = "PointsCash/Save";
        public const string PointsCash_AdjustBudget = "PointsCash/AdjustBudget";
        public const string PointsCash_Export = "PointsCash/Export";
        public const string PointsCash_GetConfig = "PointsCash/GetConfig?mallId={0}";
        public const string PointsCash_SaveConfig = "PointsCash/SaveConfig";

        #endregion

        #region 集团

        public const string Group_Get_name = "GroupConfig/GetGroupName?groupId=";//获取集团名 

        public const string Group_GetChannelsBySourceType = "ProductChannel/GetChannelsBySourceTypeForGroup";

        public const string Group_CustomerCategory_Get = "CustomerCategory/GetForGroup/{0}";

        public const string Group_PlatformShareConfig_GetList = "PlatformShareConfig/GetListForGroup";

        public const string Group_Order_GetOpenedMalls = "Order/GetOpenedMallsForGroup?groupId=";

        public const string Group_PlatformShareConfig_UpdateConfig = "PlatformShareConfig/UpdateConfigForGroup";

        public const string Group_ChannelList = "ProductChannel/GetListForGroup";

        public const string Group_DeliverTemplate_GetListByTierType = "DeliverTemplate/GetListByTierTypeForGroup?groupId=";

        public const string Group_DeliverTemplate_Search = "DeliverTemplate/SearchForGroup";

        public const string Group_ChannelEdit = "ProductChannel/AddUpdateEntityForGroup";

        public const string Group_DeliverTemplate_AddUpdate = "DeliverTemplate/AddUpdateForGroup";

        public const string Group_DeliverTemplate_Get = "DeliverTemplate/GetForGroup";

        public const string Group_CustomerCategory_SearchList = "CustomerCategory/SearchListForGroup";

        public const string Group_CustomerCategory_AddUpdate = "CustomerCategory/AddUpdateForGroup";

        public const string Group_CustomerCategory_StatusChange = "CustomerCategory/StatusChangeForGroup";

        public const string Group_Label_GetServiceLabels = "Label/GetServiceLabelsForGroup";

        public const string Group_Label_AddOrUpdate = "Label/AddOrUpdateForGroup";

        public const string Group_Label_UpdateLabelScope = "Label/UpdateLabelScopeForGroup";

        public const string Group_Label_UpdateLabelStatus = "Label/UpdateLabelStatusForGroup";

        public const string Group_ShopPickUpTimeConfig_GetConfig = "ShopPickUpTimeConfig/GetConfigForGroup";

        public const string Group_ShopPickUpTimeConfig_SaveConfig = "ShopPickUpTimeConfig/SaveConfigForGroup";

        public const string Group_StorePickUpConfig_List = "StorePickUpConfig/GetListForGroup";
        public const string Group_StorePickUpConfig_Save = "StorePickUpConfig/SaveForGroup";
        public const string Group_StorePickUpConfig_DelPickUpConfig = "StorePickUpConfig/DelPickUpConfigForGroup";
        public const string Group_ShopProduct_PickUpConfigIsBind = "ShopProduct/PickUpConfigIsBindForGroup";

        public const string Group_ShopProduct_AddUpdate = "ShopProduct/AddUpdateForGroup";

        public const string Group_GetChannels = "ProductChannel/GetChannelsForGroup?id={0}&groupId=";

        public const string Group_CustomerCategory_Search = "CustomerCategory/SearchForGroup";

        public const string Group_ProductList = "PCL/SearchForGroup";

        public const string Group_ShopProduct_GetProductOneDomain = "ShopProduct/GetProductOneDomainForGroup/{0}?groupId={1}";

        public const string Group_ProductGetEntity_Get = "product/GetEntityForGroup/?id={0}&groupid={1}";

        public const string Group_ProductUpdateEntity_Update = "product/UpdateOnSaleStatusForGroup";

        public const string Group_Product_UpdateOnSaleStatusBatch = "product/UpdateOnSaleStatusBatchForGroup";

        public const string Group_Order_Search = "Order/OrderSearchForGroup";


        public const string Group_ReturnOrder_Search = "ReturnOrder/SearchForGroup";

        public const string Group_GOrder_GetList = "GroupOrder/GetListForGroup";

        public const string Group_Order_Get = "Order/GetForGroup?orderID={0}&mallId={1}&shopId={2}&groupId={3}";

        public const string Group_Order_OrderExpress = "Order/GetOrderExpressForGroup";

        /// <summary>
        /// 商品导出 显示/隐藏
        /// </summary>
        public const string Group_Product_Export = "product/GroupProductExport";

        public const string Group_Order_Export = "Order/GroupOrderExport";

        public const string Group_AccountStatement_Export = "Order/GroupAccountStatementExport";

        public const string Group_GetGroupMallProduct = "PCL/GetGroupMallProduct";

        public const string Group_GroupImportMallProduct = "PCL/GroupImportMallProduct";

        public const string Group_GroupImportRecord = "PCL/GetImportRecord";

        public const string Group_RemoveFromGroup = "PCL/RemoveFromGroup";

        public const string Group_Order_Accept = "Order/OrderAcceptForGroup";

        public const string Group_Order_AcceptBatch = "Order/AcceptBatchForGroup";

        public const string Group_Order_InformUserToReturn = "Order/InformUserToReturnForGroup";

        public const string Group_Order_Send = "Order/OrderSendForGroup";

        public const string Group_Order_UpdateExpress = "Order/OrderUpdateExpressForGroup";

        public const string Group_Order_History = "Order/GetHistoryForGroup";

        public const string Group_Order_HistoryDetail = "Order/GetHistoryDetailForGroup";

        public const string Group_Delivery_ImportExcel = "ImportExcel/GetImportDeliveryRecordsForGroup";

        public const string Group_ShopAddress_Get = "ShopAddress/GetForGroup/{0}";//商户地址查询
        public const string Group_ShopAddress_Search = "ShopAddress/SearchForGroup";//商户地址列表查询
        public const string Group_ShopAddress_Save = "ShopAddress/SaveForGroup";//商户地址保存
        public const string Group_ReturnOrder_Approve = "ReturnOrder/ApproveForGroup";

        public const string Group_ReturnOrder_Reject = "ReturnOrder/RejectForGroup/{0}";

        public const string Group_ReturnOrder_Delivered = "ReturnOrder/DeliveredForGroup/{0}";

        public const string Group_ReturnOrder_BatchDelivered = "ReturnOrder/DeliveredBatchForGroup";

        public const string Group_ReturnOrder_ReDelivered = "ReturnOrder/ReDeliveredForGroup/{0}";

        public const string Group_ReturnOrder_RefundRemark = "ReturnOrder/RefundRemarkForGroup";

        public const string Group_ReturnOrder_Export = "ReturnOrder/GroupOrderExport";
        public const string Group_PlatformShareConfig_ConfigEnable = "PlatformShareConfig/ConfigEnableForGroup";
        public const string Group_PlatformShareConfig_ConfigDisEnable = "PlatformShareConfig/ConfigDisEnableForGroup";


        public const string Group_ShopConfig_GetSharePayAccount = "ShopConfig/GetSharePayAccountForGroup";

        public const string Group_ReturnOrder_GetRefundRemark = "ReturnOrder/GetRefundRemarkForGroup?mallId={0}&returnOrderId={1}&groupId={2}";

        #endregion

        #region 订单券相关
        public const string Order_Coupon_Search = "OrderCoupon/GetList";
        public const string Order_Coupon_Export = "OrderCoupon/Export";


        #endregion
    }
}
