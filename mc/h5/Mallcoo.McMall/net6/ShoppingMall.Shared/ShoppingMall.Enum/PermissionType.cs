using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 权限
    /// </summary>
    public enum PermissionType
    {
        #region 商品品类
        /// <summary>
        /// 商品品类组
        /// </summary>
        ProductType_Group,

        /// <summary>
        ///  商品品类列表
        /// </summary>
        ProductTypeList,
        /// <summary>
        /// 商品品类编辑
        /// </summary>
        ProductTypeEdit,
        /// <summary>
        /// 商品品类删除
        /// </summary>
        ProductTypeDelete,
        #endregion

        #region 商品分组
        /// <summary>
        /// 商品分组
        /// </summary>
        CustomerCategory_Group,

        /// <summary>
        /// 商品分组列表
        /// </summary>
        CustomerCategoryList,
        /// <summary>
        /// 商品分组编辑
        /// </summary>
        CustomerCategoryEdit,
        /// <summary>
        /// 商品分组删除
        /// </summary>
        CustomerCategoryDelete,
        #endregion

        #region 订单
        /// <summary>
        /// 订单组
        /// </summary>
        Order_Group,

        /// <summary>
        /// 商场订单列表
        /// </summary>
        OrderMallList,

        /// <summary>
        /// 商场订单导出
        /// </summary>
        OrderMallExport,

        /// <summary>
        /// 订单列表
        /// </summary>
        OrderList,
        /// <summary>
        /// 猫管家 订单列表权限
        /// </summary>
        Shop_Order_Manage,
        /// <summary>
        /// 订单明细
        /// </summary>
        OrderDetail,
        /// <summary>
        /// 订单快递信息
        /// </summary>
        OrderExpress,
        /// <summary>
        /// 订单数据导出
        /// </summary>
        OrderExport,
        /// <summary>
        /// 订单评论
        /// </summary>
        OrderComment,
        /// <summary>
        /// 订单发货
        /// </summary>
        OrderSend,
        /// <summary>
        /// 订单受理
        /// </summary>
        OrderAccept,

        /// <summary>
        /// 订单一键受理
        /// </summary>
        OrderAcceptAll,

        /// <summary>
        /// 商场订单报表
        /// </summary>
        OrderMallReport,

        /// <summary>
        /// 商户订单报表
        /// </summary>
        OrderShopReport,
        #endregion

        /// <summary>
        /// 退单列表
        /// </summary>
        ReturnOrderList,

        /// <summary>
        /// 退款审核 -商户层、公共商品库层
        /// </summary>
        ReturnOrderProcess,

        /// <summary>
        /// 确认退款 -商户层、公共商品库层
        /// </summary>
        ReturnOrderDelivered,

        /// <summary>
        /// 退款审核 -商场层
        /// </summary>
        ReturnOrderProcessMall,

        /// <summary>
        /// 确认退款 -商场层
        /// </summary>
        ReturnOrderDeliveredMall,

        /// <summary>
        /// 退单退款
        /// </summary>
        ReturnOrderReturn,

        #region 提货券
        /// <summary>
        /// 提货券
        /// </summary>
        DeliveryCoupon_Group,

        /// <summary>
        /// 提货券列表
        /// </summary>
        DeliveryCouponList,
        /// <summary>
        /// 提货券明细
        /// </summary>
        DeliveryCouponDetail,
        /// <summary>
        /// 提货券核销
        /// </summary>
        DeliveryCouponVerify,
        /// <summary>
        /// 提货券数据导出
        /// </summary>
        DeliveryCouponExport,
        #endregion

        #region 精选商品
        /// <summary>
        /// 精选商品
        /// </summary>
        ProductChosenCategory_Group,

        /// <summary>
        /// 精选商品列表
        /// </summary>
        ProductChosenCategoryList,
        /// <summary>
        /// 精选商品编辑
        /// </summary>
        ProductChosenCategoryEdit,

        /// <summary>
        /// 精选商品删除
        /// </summary>
        ProductChosenCategoryDelete,
        #endregion

        #region 精选分类
        /// <summary>
        /// 精选分类
        /// </summary>
        CustomerCategoryChosen_Group,
        /// <summary>
        /// 精选分类列表
        /// </summary>
        CustomerCategoryChosenList,
        /// <summary>
        /// 精选分类编辑
        /// </summary>
        CustomerCategoryChosenEdit,
        #endregion

        #region 首页滚动屏
        /// <summary>
        /// 首页滚动屏
        /// </summary>
        FocusPhotos_Group,
        /// <summary>
        /// 首页滚动屏列表
        /// </summary>
        FocusPhotosList,
        /// <summary>
        /// 首页滚动屏编辑
        /// </summary>
        FocusPhotosEdit,
        #endregion

        #region 商品

        /// <summary>
        /// 商品组
        /// </summary>
        Product_Group,

        /// <summary>
        /// 商品列表
        /// </summary>
        ProductList,
        /// <summary>
        /// 商品编辑
        /// </summary>
        ProductEdit,
        /// <summary>
        ///  商品上下架
        /// </summary>
        ProductPublish,

        /// <summary>
        /// 商品复制
        /// </summary>
        ProductCopy,
        #endregion

        #region 渠道
        ProductChannelEdit,
        #endregion

        #region 运费模板
        /// <summary>
        /// 运费模板组
        /// </summary>
        DeliverTemplate_Group,

        /// <summary>
        /// 运费模板列表
        /// </summary>
        DeliverTemplateList,

        /// <summary>
        /// 运费模板编辑
        /// </summary>
        DeliverTemplateEdit,
        #endregion

        #region 京东速配基础信息

        JDSendConfig,

        IsJDSendDeliverTemplate,//京东速配运费模板配置

        #endregion

        #region
        /// <summary>
        /// 基础配置组
        /// </summary>
        MallConfig_Group,

        /// <summary>
        /// 商家基础配置编辑
        /// </summary>
        MallConfigEdit,
        #endregion

        #region 商场订单
        MallProductList,

        MallProductCheck,
        #endregion

        #region 公共商品库
        PCL_ProductEdit,
        PCL_ProductList,
        PCL_ChannelEdit,
        PCL_ChannelList,
        PCL_OrderList,
        PCL_ReturnOrderList,
        PCL_OperateTool,
        //废弃
        //PCL_VOPConfig,

        #region JD商品库
        /// <summary>
        /// 获取商品组，获取商品组商品
        /// </summary>
        JD_ProductGet,

        /// <summary>
        /// 导入JD商品组中的商品
        /// </summary>
        JD_ProductImport,
        
        #endregion

        /// <summary>
        /// 运费模板列表
        /// </summary>
        PCL_DeliverTemplateList,

        /// <summary>
        /// 运费模板编辑
        /// </summary>
        PCL_DeliverTemplateEdit,

        /// <summary>
        /// 商品分类 列表
        /// </summary>
        PCL_CustomerCategoryList,

        /// <summary>
        /// 商品分类编辑
        /// </summary>
        PCL_CustomerCategoryEdit,

        /// <summary>
        /// 精选分类列表
        /// </summary>
        PCL_CustomerCategoryChosenList,

        /// <summary>
        /// 精选分类编辑
        /// </summary>
        PCL_CustomerCategoryChosenEdit,

        /// <summary>
        /// 精选商品列表
        /// </summary>
        PCL_ProductChosenCategoryList,
        /// <summary>
        /// 精选商品编辑
        /// </summary>
        PCL_ProductChosenCategoryEdit,

        /// <summary>
        /// 精选商品删除
        /// </summary>
        PCL_ProductChosenCategoryDelete,
        #endregion

        #region 修复数据
        FixData,
        #endregion

        #region 商场协议
        MallAgreenmentConfig,
        #endregion

        /// <summary>
        ///  评论列表
        /// </summary>
        CommentList,

        /// <summary>
        /// 评论回复
        /// </summary>
        CommentEdit,

        /// <summary>
        /// 评论删除
        /// </summary>
        CommentDelete,

        /// <summary>
        /// 基础模板查看
        /// </summary>
        StandardTemplateList,

        /// <summary>
        /// 基础模板编辑
        /// </summary>
        StandardTemplateEdit,

        /// <summary>
        /// App模板列表
        /// </summary>
        StandardTemplateUseList,

        /// <summary>
        /// App模板编辑
        /// </summary>
        StandardTemplateUseEdit,

        /// <summary>
        /// App模板删除
        /// </summary>
        StandardTemplateUseDelete,

        /// <summary>
        /// 商户营销活动配置列表
        /// </summary>
        ShopMarketingConfig_List,
        /// <summary>
        /// 商户营销活动配置修改
        /// </summary>
        ShopMarketingConfig_Update,

        /// <summary>
        /// 商户展示配置列表
        /// </summary>
        ShopShowList,

        /// <summary>
        /// 集团订单导出
        /// </summary>
        OrderGroupExport,

        #region 短息提醒管理
        /// <summary>
        /// 用户下单提醒配置
        /// </summary>
        ShopMessageConfig,
        #endregion

        #region 优惠券
  
        /// <summary>
        /// 优惠券列表
        /// </summary>
        CouponPromotionList,
        /// <summary>
        /// 优惠券编辑权限
        /// </summary>
        CouponPromotionEdit,

        /// <summary>
        /// 电商发券配置列表
        /// </summary>
        SendCouponConfig,
        /// <summary>
        /// 电商发券配置 投放
        /// </summary>
        SendCouponPut,
        #endregion

        #region 秒杀
        /// <summary>
        /// 秒杀列表
        /// </summary>
        SeckillList,
        /// <summary>
        /// 秒杀编辑
        /// </summary>
        SeckillEdit,

        /// <summary>
        /// 商户层秒杀
        /// </summary>
        ShopSeckill,
        #endregion

        #region 拼团
        /// <summary>
        /// 拼团列表
        /// </summary>
        GroupActivityList,
        /// <summary>
        /// 拼团编辑
        /// </summary>
        GroupActivityEdit,

        /// <summary>
        /// 拼团订单列表
        /// </summary>
        GroupOrderList,

        /// <summary>
        /// 拼团订单导出
        /// </summary>
        GOrderExport,

        #endregion

        #region 满减
        /// <summary>
        /// 满减列表
        /// </summary>
        MoneyOffList,
        /// <summary>
        /// 满减编辑
        /// </summary>
        MoneyOffEdit,
        #endregion

        #region 补差

        /// <summary>
        /// 补差列表
        /// </summary>
        SCActivityList,

        /// <summary>
        /// 补差编辑
        /// </summary>
        SCActivityEdit,

        #endregion

        #region 会员权益

        /// <summary>
        /// 会员权益优惠
        /// </summary>
        MemberPromotion,

        #endregion

        #region 分销 MP后台
        /// <summary>
        /// 分销列表
        /// </summary>
        DistributionActivityList,
        /// <summary>
        /// 分销编辑
        /// </summary>
        DistributionActivityEdit,

        /// <summary>
        /// 分销订单列表
        /// </summary>
        DistributionOrderList,

        /// <summary>
        /// 分销员列表
        /// </summary>
        DistributerList,

        /// <summary>
        /// 分销订单导出
        /// </summary>
        DistributionExport,
        
        #endregion

        #region 分销 猫管家
        /// <summary>
        /// 分销 猫管家
        /// </summary>
        DistributionMG,

        #endregion

        #region 分账
        /// <summary>
        /// 分账配置
        /// </summary>
        RebateConfig,

        /// <summary>
        /// 分账交易查询
        /// </summary>
        TradeRebateView,

        #endregion

        #region 下载中心

        /// <summary>
        /// 下载中心
        /// </summary>
        DownLoadCenter,

        #endregion

        #region 商户基本配置
        /// <summary>
        /// 商户基本配置
        /// </summary>
        ShopBaseConfigEdit,
        #endregion

        #region 售卖猫酷券
        /// <summary>
        /// 商场自营商户配置
        /// </summary>
        MallShopConfig,
        #endregion


        #region 酒鬼酒定制权限

        ///// <summary>
        ///// 寄存配置列表
        ///// </summary>
        //DepositConfigList,

        ///// <summary>
        ///// 寄存配置编辑
        ///// </summary>
        //DepositConfigEdit,

        /// <summary>
        /// 定制订单列表（查看以及筛选查询）
        /// </summary>
        CustomOrderList,


        /// <summary>
        /// 定制订单查看发票信息
        /// </summary>
        CustomOrderInvoice,


        /// <summary>
        /// 定制订单查看详情
        /// </summary>
        CustomOrderDetail,


        /// <summary>
        /// 定制单配置
        /// </summary>
        CustomPayConfig,


        /// <summary>
        /// 寄存单查询
        /// </summary>
        WineCellarList,


        /// <summary>
        /// 寄存单详情查看
        /// </summary>
        WineCellarDetail,

        /// <summary>
        /// 定制单导出权限 （导出定制单、导出寄存单、导出对账单）
        /// </summary>
        CustomExport,

        /// <summary>
        /// 酉无忌私定（统一权限）
        /// </summary>
        JiuCustom,

        /// <summary>
        /// 酉无忌客服
        /// </summary>
        JiuCustomKF,

        /// <summary>
        /// 线下打款确认收款
        /// </summary>
        CutomConfirm,

        /// <summary>
        /// 线下打款订单取消
        /// </summary>
        CustomCancel,

        /// <summary>
        /// 产线配置
        /// </summary>
        JiuLineConfig,

        /// <summary>
        /// 批量下单列表
        /// </summary>
        BatchCustomOrderList,

        /// <summary>
        /// 批量下单导出
        /// </summary>
        BatchCustomOrderExprot,

        /// <summary>
        /// 批量下单配置
        /// </summary>
        BatchCustomOrderConfig,

        /// <summary>
        /// 批量下单编辑
        /// </summary>
        BatchCustomOrderEdit,

        /// <summary>
        /// 线下打开 确认收款
        /// </summary>
        BatchCustomOrderConfirm,

        /// <summary>
        /// 查看发票
        /// </summary>
        BatchCustomOrderInvoice,

        /// <summary>
        ///批量定制订单取消
        /// </summary>
        BatchCustomOrderCancel,
        

        /// <summary>
        /// 商户层订单发货导出
        /// </summary>
        CustomOrderSendExport,

        /// <summary>
        /// 批量下单退款列表
        /// </summary>
        BatchCustomReturnOrderList,

        /// <summary>
        /// 批量下单退款审核
        /// </summary>
        BatchCustomReturnOrderExamine,

        /// <summary>
        /// 定制单备注信息保存
        /// </summary>
        CustomOrderNoteSave,
        #endregion

        /// <summary>
        /// 邀请记录查看
        /// </summary>
        InviteRecord,

        /// <summary>
        /// 商场层批量发货
        /// </summary>
        MallSendBatch,

        /// <summary>
        /// 商户层批量发货
        /// </summary>
        ShopSendBatch,

        /// <summary>
        /// 公共商品库电商分账
        /// </summary>
        PlatformShareConfigEdit,

        /// <summary>
        /// 敬酒送祝福活动列表
        /// </summary>
        BlessActList,

        /// <summary>
        /// 敬酒送祝福活动配置
        /// </summary>
        BLessActSetting,

        /// <summary>
        /// 敬酒送祝福活动列表导出
        /// </summary>
        BlessActListExport,

        /// <summary>
        /// 主题列表
        /// </summary>
        TitleList,

        /// <summary>
        /// 主题操作
        /// </summary>
        TitleOperate,

        /// <summary>
        /// 主题详情查看
        /// </summary>
        TitleDetail,

        /// <summary>
        /// 商品定制素材库查看
        /// </summary>
        MaterialList,

        /// <summary>
        /// 商品定制素材库操作
        /// </summary>
        MaterialOperate,

        /// <summary>
        /// 平台代下单
        /// </summary>
        PlatformAgentOrder,

        /// <summary>
        /// 专属客服企业微信配置
        /// </summary>
        KfQyWxConfig,

        /// <summary>
        /// 餐饮功能
        /// </summary>
        TakeOutProduct,

        /// <summary>
        /// 研发操作工具
        /// </summary>
        DevelopOperate,

        /// <summary>
        /// 虚拟商品 通联支付
        /// </summary>
        Virtual_AllinPay,

        /// <summary>
        /// 西瓜券
        /// </summary>
        XiGuaCoupon,

        /// <summary>
        /// 微信物流助手
        /// </summary>
        WxMiniExpress,

        #region 抖音相关

        /// <summary>
        /// 抖音商品
        /// </summary>
        TiktokProduct,

        /// <summary>
        /// 抖音分账
        /// </summary>
        TiktokSubAccount,
        #endregion

        /// <summary>
        /// 积分抵现列表
        /// </summary>
        PointsCashList,

        /// <summary>
        /// 积分抵现编辑
        /// </summary>
        PointsCashEdit,

        #region 集团层

        /// <summary>
        /// 集团公共库商品管理
        /// </summary>
        GroupProduct,

        /// <summary>
        /// 集团公共库订单管理
        /// </summary>
        GroupOrder,

        /// <summary>
        /// 集团公共库运费管理
        /// </summary>
        GroupFreight,

        /// <summary>
        /// 集团商场分账管理
        /// </summary>
        GroupSubAccount,

        /// <summary>
        /// 集团公共库基础配置
        /// </summary>
        GroupBaseConfig,
        #endregion

        /// <summary>
        /// 店铺管理权限
        /// </summary>
        ShopAuthManage,

        /// <summary>
        /// 抖音码核销记录列表
        /// </summary>
        DouYinCodeVerifyRecord,
    }
}
