interface MenuItem {
  title: string;
  url: string;
  permission: string;
}

interface MenuChild {
  title: string;
  child: MenuItem[];
  url: string;
}

interface MenuGroup {
  group: MenuChild[];
  mall: MenuChild[];
  shop: MenuChild[];
}

const menu: MenuGroup = {
  group: [
    {
      title: "基础配置",
      child: [
        { title: "基础配置", url: "/PCL/ShopBaseConfig/PCLIndex", permission: "PCL_OperateTool" },
        { title: "平台分账商场配置", url: "/PCL/PlatformShareConfig/Index", permission: "PlatformShareConfigEdit" }
      ],
      url: ""
    },
    {
      title: "分类管理",
      child: [
        { title: "商品分类", url: "/PCL/CustomerCategory/PCLIndex", permission: "PCL_CustomerCategoryList" }
      ],
      url: ""
    },
    {
      title: "商品管理",
      child: [
        { title: "商品新增", url: "/PCL/ShopProduct/PCLAdd", permission: "PCL_ProductEdit" },
        { title: "商品列表", url: "/PCL/PCLProduct/Index", permission: "PCL_ProductList" },
        { title: "渠道管理", url: "/PCL/PCLChannel/Index", permission: "PCL_ChannelList" }
      ],
      url: ""
    },
    {
      title: "精选",
      child: [
        { title: "精选商品", url: "/PCL/Chosen/ProductChosenCategoryListPCL", permission: "PCL_ProductChosenCategoryList" },
        { title: "精选分类", url: "/PCL/Chosen/ChosenListPCL", permission: "PCL_CustomerCategoryChosenList" }
      ],
      url: ""
    },
    {
      title: "运费管理",
      child: [
        { title: "运费模板", url: "/PCL/DeliverTemplate/PCLIndex", permission: "PCL_DeliverTemplateList" }
      ],
      url: ""
    },
    {
      title: "订单管理",
      child: [
        { title: "订单列表", url: "/PCL/Order/PCLIndex", permission: "PCL_OrderList" },
        { title: "退单列表", url: "/PCL/ReturnOrder/PCLIndex", permission: "PCL_ReturnOrderList" }
      ],
      url: ""
    },
    {
      title: "下载中心",
      child: [
        { title: "下载中心", url: "/PCL/DownLoadCenter/Index", permission: "DownLoadCenter" }
      ],
      url: ""
    },
    {
      title: "运营工具",
      child: [
        { title: "京东POP店商品", url: "/PCL/PCLProduct/JDPOPImport", permission: "PCL_OperateTool" },
        { title: "商品批量导入", url: "/PCL/ImportExcel/ProdcutImport", permission: "PCL_OperateTool" },
        { title: "西瓜券投放列表", url: "/PCL/XiGua/Coupon", permission: "PCL_OperateTool" },
        { title: "第三方接口调用日志", url: "/PCL/ThirdApilog/index", permission: "PCL_OperateTool" }
      ],
      url: ""
    },
    {
      title: "研发工具",
      child: [
        { title: "福禄账号配置", url: "/PCL/ThirdSecretKey/FuLuConfig", permission: "DevelopOperate" },
        { title: "退款中心", url: "/PCL/ReturnOrder/Refund", permission: "DevelopOperate" },
        { title: "第三接口配置", url: "/PCL/ThirdSecretKey/index", permission: "DevelopOperate" }
      ],
      url: ""
    }
  ],
  mall: [
    {
      title: "商户管理",
      child: [
        { title: "商户列表", url: "/ShopConfig/ShopList?mallID={mallID}", permission: "ShopShowList" }
      ],
      url: ""
    },
    {
      title: "分类管理",
      child: [
        { title: "商品分类", url: "/CustomerCategory/Index?mallID={mallID}", permission: "CustomerCategoryList" }
      ],
      url: ""
    },
    {
      title: "商品管理",
      child: [
        { title: "商品列表", url: "/MallProduct/Index?mallID={mallID}", permission: "MallProductList" },
        { title: "待审核商品列表", url: "/MallProduct/Approve?mallID={mallID}", permission: "MallProductCheck" },
        { title: "抖音商品列表", url: "/MallProduct/DouYin?mallID={mallID}", permission: "TiktokProduct" }
      ],
      url: ""
    },
    {
      title: "精选",
      child: [
        { title: "精选商品", url: "/Chosen/ProductChosenCategoryList?mallID={mallID}", permission: "ProductChosenCategoryList" },
        { title: "精选分类", url: "/Chosen/ChosenList?mallID={mallID}", permission: "CustomerCategoryChosenList" }
      ],
      url: ""
    },
    {
      title: "模版",
      child: [
        { title: "首页滚动屏", url: "/Template/FocusPhotosEdit?mallID={mallID}", permission: "FocusPhotosList" },
        { title: "搜索页推荐位", url: "/Template/SearchPhotosEdit?mallID={mallID}", permission: "FocusPhotosList" },
        { title: "商品服务标签", url: "/Label/ProductService?mallID={mallID}", permission: "FocusPhotosList" },
        { title: "商品营销标签", url: "/Label/Product?mallID={mallID}", permission: "FocusPhotosList" },
        { title: "驳回理由配置", url: "/MallDataDict/Index?mallID={mallID}", permission: "FocusPhotosList" }
      ],
      url: ""
    },
    {
      title: "订单列表",
      child: [
        { title: "订单列表", url: "/MallOrder/Index?mallID={mallID}", permission: "OrderMallList" },
        { title: "退单列表", url: "/MallReturnOrder/Index?mallID={mallID}", permission: "ReturnOrderList" }
      ],
      url: ""
    },
    {
      title: "订单统计",
      child: [
        { title: "订单概览", url: "/OrderStatistics/Index?mallID={mallID}", permission: "OrderMallReport" },
        { title: "交易趋势", url: "/MallTradeReport/List?mallID={mallID}", permission: "OrderMallReport" }
      ],
      url: ""
    },
    {
      title: "评论",
      child: [
        { title: "评论列表", url: "/Comment/Index?mallID={mallID}", permission: "CommentList" }
      ],
      url: ""
    },
    {
      title: "基础配置",
      child: [
        { title: "基础配置", url: "/MallConfig/Index?mallID={mallID}", permission: "MallConfigEdit" },
        { title: "消息推送配置", url: "/MallConfig/MessageConfig?mallID={mallID}", permission: "MallConfigEdit" },
        { title: "物流渠道管理", url: "/WxMiniExpressConfig/index?mallID={mallID}", permission: "WxMiniExpress" }
      ],
      url: ""
    },
    {
      title: "资质管理",
      child: [
        { title: "商户协议配置", url: "/MallAgreement/Config?mallID={mallID}", permission: "MallAgreenmentConfig" },
        { title: "经营许可管理", url: "/QualifyConfig/MallQualify?mallID={mallID}", permission: "MallConfigEdit" }
      ],
      url: ""
    },
    {
      title: "营销活动",
      child: [
        { title: "营销活动管理", url: "/PromotionCoupon/Index?mallID={mallID}", permission: "CouponPromotionList" }
      ],
      url: ""
    },
    {
      title: "品牌商品私定",
      child: [
        { title: "定制商品列表", url: "/CustomActivity/Index?mallID={mallID}", permission: "JiuCustom" },
        { title: "主题配置列表", url: "/CustomTitleConfig/Index?mallID={mallID}", permission: "TitleList" },
        { title: "寄存服务配置", url: "/DepositConfig/Index?mallID={mallID}", permission: "JiuCustom" },
        { title: "定制单列表", url: "/CustomOrder/Index?mallID={mallID}", permission: "CustomOrderList" },
        { title: "邀请好友", url: "/InviteRecord/Index?mallID={mallID}", permission: "JiuCustom" },
        { title: "私定二维码管理", url: "/QRCode/Index?mallID={mallID}", permission: "JiuCustom" },
        { title: "酒局活动列表", url: "/WineActivity/Index?mallID={mallID}", permission: "JiuCustom" },
        { title: "送酒拉新活动列表", url: "/StaffLaXinActivity/Index?mallID={mallID}", permission: "JiuCustom" },
        { title: "品鉴会活动列表", url: "/TastingActivity/Index?mallID={mallID}", permission: "JiuCustom" },
        { title: "品鉴活动申请", url: "/WineTasteActivity/Index?mallID={mallID}", permission: "JiuCustom" },
        { title: "敬酒送祝福活动列表", url: "/WineBlessActivity/Index?mallID={mallID}", permission: "BlessActList" },
        { title: "产线配置", url: "/LineConfig/Index?mallID={mallID}", permission: "JiuLineConfig" },
        { title: "批量下单列表", url: "/BatchCustomOrder/Index?mallID={mallID}", permission: "BatchCustomOrderList" },
        { title: "平台代下单", url: "/BatchCustomOrder/AgentOrder?mallID={mallID}", permission: "PlatformAgentOrder" },
        { title: "批量定制退单列表", url: "/BCustomReturnOrder/Index?mallID={mallID}", permission: "BatchCustomReturnOrderList" }
      ],
      url: ""
    },
    {
      title: "下载中心",
      child: [
        { title: "下载中心", url: "/DownLoadCenter/Index?mallID={mallID}", permission: "DownLoadCenter" }
      ],
      url: ""
    }
  ],
  shop: [
    {
      title: "订单管理",
      child: [
        { title: "订单列表", url: "/Order/Index?shopID={shopID}", permission: "OrderList" },
        { title: "退单列表", url: "/ReturnOrder/Index?shopID={shopID}", permission: "ReturnOrderList" },
        { title: "提货券", url: "/Order/DeliveryCoupon?shopID={shopID}", permission: "DeliveryCouponList" },
        { title: "定制单发货对账", url: "/CustomOrder/ShopOrder?shopID={shopID}", permission: "CustomOrderSendExport" }
      ],
      url: ""
    },
    {
      title: "餐饮分类商品管理",
      child: [
        { title: "分类列表", url: "/Category/Index?shopID={shopID}", permission: "TakeOutProductCategory" }
      ],
      url: ""
    },
    {
      title: "商品管理",
      child: [
        { title: "商品新增", url: "/ShopProduct/Add?shopID={shopID}", permission: "ProductEdit" },
        { title: "商品列表", url: "/Product/ProductList?shopID={shopID}", permission: "ProductList" },
        { title: "抖音商品列表", url: "/Product/DYProductList?shopID={shopID}", permission: "TiktokProduct" }
      ],
      url: ""
    },
    {
      title: "运费管理",
      child: [
        { title: "运费模板", url: "/DeliverTemplate/Index?shopID={shopID}", permission: "DeliverTemplateList" },
        { title: "京东速配基础信息", url: "/JDSendConfig/Index?shopID={shopID}", permission: "JDSendConfig" }
      ],
      url: ""
    },
    {
      title: "订单统计",
      child: [
        { title: "订单概览", url: "/OrderStatistics/Shop?shopID={shopID}", permission: "OrderShopReport" },
        { title: "交易趋势", url: "/ShopTradeReport/Index?shopID={shopID}", permission: "OrderShopReport" },
        { title: "订单分析", url: "/ShopReport/Index?shopID={shopID}", permission: "OrderShopReport" }
      ],
      url: ""
    },
    {
      title: "营销活动",
      child: [
        { title: "营销活动配置", url: "/ShopConfig/Index?shopID={shopID}", permission: "ShopMarketingConfig_List_Hide" }
      ],
      url: ""
    },
    {
      title: "评论",
      child: [
        { title: "评论列表", url: "/Comment/Index?shopID={shopID}", permission: "CommentList" }
      ],
      url: ""
    },
    {
      title: "基础配置",
      child: [
        { title: "基础配置", url: "/ShopBaseConfig/Index?shopID={shopID}", permission: "ShopBaseConfigEdit" },
        { title: "餐饮配置", url: "/ShopBaseConfig/repast?shopID={shopID}", permission: "TakeOutProduct" },
        { title: "地址库管理", url: "/ShopAddress/Index?shopID={shopID}", permission: "ShopBaseConfigEdit" },
        { title: "短信提醒配置", url: "/ShopMessageConfig/Index?shopID={shopID}", permission: "ShopMessageConfig" },
        { title: "经营许可管理", url: "/QualifyConfig/ShopQualify?shopID={shopID}", permission: "ShopMessageConfig" },
        { title: "物流渠道管理", url: "/WxMiniExpressConfig/Shop?shopID={shopID}", permission: "WxMiniExpress" }
      ],
      url: ""
    },
    {
      title: "下载中心",
      child: [
        { title: "下载中心", url: "/DownLoadCenter/Index?shopID={shopID}", permission: "DownLoadCenter" }
      ],
      url: ""
    }
  ]
};

export default menu;
