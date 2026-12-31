using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.Enum
{
    public enum ParkPermission
    {
        /// <summary>
        /// 车场列表
        /// </summary>
        MallParkList,

        /// <summary>
        /// 车场编辑
        /// </summary>
        MallParkEdit,

        /// <summary>
        /// 停车费订单列表
        /// </summary>
        ParkFeeOrderManagerList,

        /// <summary>
        /// 发票验证
        /// </summary>
        InvoiceParticipationAudit,

        /// <summary>
        /// 接口配置
        /// </summary>
        ConfigEdit,

        /// <summary>
        /// 调用日志
        /// </summary>
        ExternCall,

        /// <summary>
        /// 熔断操作
        /// </summary>
        FuseOper,

        /// <summary>
        /// 演示车场编辑
        /// </summary>
        MallParkDemoEdit,

        /// <summary>
        /// 免密支付相关配置
        /// </summary>
        ParkAuthConfigEdit,

        /// <summary>
        /// 车牌管理
        /// </summary>
        PlateNoManage,

        /// <summary>
        /// 车牌绑定配置
        /// </summary>
        PlateNoManageConfig,

        /// <summary>
        /// 后台车牌绑定管理
        /// </summary>
        PlateNoBindManage,

        /// <summary>
        /// 优惠核心配置
        /// </summary>
        DiscountManage,
        /// <summary>
        /// 商场权益配置
        /// </summary>
        RightsSet,

        /// <summary>
        /// 商场发票设置 
        /// </summary>
        InvoiceType,

        /// <summary>
        /// 叠加/不叠加券后台配置 
        /// </summary>
        DJTCQ_Config,


        /// <summary>
        /// 敏感字符导出配置
        /// </summary>
        SensitiveDataExport,

        /// <summary>
        /// 无感停车 用户授权权益
        /// </summary>
        UserAuthInfoList,

        /// <summary>
        /// 车辆缴费记录查询-猫管家
        /// </summary>
        OrderListMGJ,

        /// <summary>
        /// 停车费减免-额度增减
        /// </summary>
        ShopReductionEdit,

        /// <summary>
        /// 停车费减免-停车费减免增减记录导出
        /// </summary>
        ShopReductionExport,

        /// <summary>
        /// 恒隆集团页配置
        /// </summary>
        HengLongRight,
        /// <summary>
        /// 后台会员权益核销
        /// </summary>
        MPParkMemberRightDeduct,

        /// <summary>
        /// 交投 - 车牌管理
        /// </summary>
        JiTouPlateNoManage,

        /// <summary>
        /// 交投 - 车牌绑定配置
        /// </summary>
        JiTouPlateNoManageConfig,
    }
}
