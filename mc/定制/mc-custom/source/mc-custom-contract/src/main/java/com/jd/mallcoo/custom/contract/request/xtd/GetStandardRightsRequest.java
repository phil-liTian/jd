package com.jd.mallcoo.custom.contract.request.xtd;

/**
 * @author liuxiaoqing45
 * @date 2022-10-14
 */
public class GetStandardRightsRequest {
    /**
     * 会员等级ID
     */
    public long CardTypeID ;
    /**
     * 扩展字段 {"PlateNo":"","FeeId":""}
     */
    public String ExtendFields ;
    /**
     * 优惠名称
     */
    public String DiscountName ;
    /**
     * 订单记录字段
     */
    public String OrderRecord ;
    /**
     * 停车时长 只有积分权益使用，需要传入
     */
    public int ParkingMinutes ;
    /**
     * 应付金额
     */
    public double NeedPayAmount ;
    public long ParkID ;
    /**
     *  总停车费
     */
    public long OrderId ;
    /**
     * 积分（当前可用的）只有积分权益使用，需要传入
     */
    public double Bonus ;
    public int BuyCount ;
    /**
     *  会员等级
     */
    public String CardTitle ;
    /**
     * 第三方会员ID
     */
    public String RefID ;
    public String Mobile ;
    /**
     * 会员卡号
     */
    public String CardNo ;
    /**
     * 猫酷会员ID
     */
    public long UID ;
    /**
     * 对于ID
     */
    public String BusiID ;
    /**
     * 类型
     */
    public int BusiType ;
    public long MallID ;
    public long ShopID ;
}
