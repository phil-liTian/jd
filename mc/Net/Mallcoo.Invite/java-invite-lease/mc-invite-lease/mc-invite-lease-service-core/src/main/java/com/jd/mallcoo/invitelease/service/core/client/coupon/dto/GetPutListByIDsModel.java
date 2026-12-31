package com.jd.mallcoo.invitelease.service.core.client.coupon.dto;

/**
 * @author liuxiaoqing45
 * @date 2022-11-23
 */
public class GetPutListByIDsModel {
    /**
     * 投放ID
     */
    public long ID ;
    /**
     * 卡券模板ID
     */
    public long CardVoucherRuleID ;
    /**
     * 卡券类型
     */
    public int Type ;
    /**
     * 投放渠道ID
     */
    public long PutInChannelID ;
    /**
     *    库存总数(大于等于0)
     */
    public int StoreCount ;
    /**
     *  剩余库存
     */
    public int StoreOverGount ;
    /**
     *  每人最多领取数量（输入数字正整数）
     */
    public int EPMaxGet ;
    /**
     * 是否开启每人无限领取
     */
    public boolean IsEPMaxGetInfinite ;
    /**
     *  每日最多领取数量（输入数字正整数）
     */
    public int EDMaxGet ;
    /**
     * 是否开启每日无限领取
     */
    public boolean IsEDMaxGetInfinite ;
    /**
     * 每人每日最多领取数量（输入数字正整数）
     */
    public int EPEDMaxGet ;
    /**
     *  是否开启每人每日无限领取（加“?”是为了兼容老的数据和操作）
     */
    public Boolean IsEPEDMaxGetInfinite ;
    /**
     * 券平台类别
     */
    public int PlatformType ;
    /**
     * 状态
     */
    public int State ;

}
