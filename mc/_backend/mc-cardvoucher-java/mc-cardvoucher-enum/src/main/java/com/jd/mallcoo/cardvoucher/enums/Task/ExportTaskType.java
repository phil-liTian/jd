package com.jd.mallcoo.cardvoucher.enums.Task;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 导出任务类型
 */
public enum ExportTaskType implements CommonEnum {
    
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),
    
    /**
     * 券详细
     */
    CardVoucherInfoList(1, "券详细"),
    
    /**
     * 第三方券
     */
    ThirdPartyVCode(2, "第三方券"),
    
    /**
     * 渠道领取详细
     */
    VoucherChannelList(3, "渠道领取详细"),
    
    /**
     * 猫管家发券
     */
    OfflineCouponList(5, "猫管家发券"),
    
    /**
     * 线下主动发券操作记录
     */
    OfflineDeliveryList(6, "线下主动发券操作记录"),
    
    /**
     * 导出投放点数据
     */
    DeliveryPointList(7, "导出投放点数据"),
    
    /**
     * 导出发券详情数据
     */
    MPPutInCouponList(9, "导出发券详情数据"),
    
    /**
     * 猫管家发券列表
     */
    CatSendVoucherList(10, "猫管家发券列表"),
    
    /**
     * 猫管家券操作列表
     */
    OpRecordList(11, "猫管家券操作列表"),
    
    /**
     * 猫管家发券记录列表
     */
    RecordList(12, "猫管家发券记录列表"),
    
    /**
     * 撤销核销记录列表
     */
    CancelList(13, "撤销核销记录列表"),
    
    /**
     * 券库存投放渠道记录列表
     */
    PutInChannelList(14, "券库存投放渠道记录列表"),
    
    /**
     * 券码导出-纯券码
     */
    CouponCodeExport_Code(15, "券码导出-纯券码"),
    
    /**
     * 券码导出-可扫券码
     */
    CouponCodeExport_ScanCode(16, "券码导出-可扫券码"),
    
    /**
     * 券转赠记录列表
     */
    CouponDonationList(17, "券转赠记录列表"),
    
    /**
     * 猫管家券核销明细
     */
    McCardVoucherInfoList(18, "猫管家券核销明细"),
    
    /**
     * 券码导出
     */
    CouponCodeExport(19, "券码导出");
    
    private final int code;
    private final String desc;
    
    ExportTaskType(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }
    
    @Override
    public int getCode() {
        return code;
    }
    
    @Override
    public String getDesc() {
        return desc;
    }
}
