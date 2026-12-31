package com.jd.mallcoo.custom.contract.request.xtd;

/**
 * @author liuxiaoqing45
 * @date 2022-10-17
 */
public class RollbackStandardRightsRequest {
    /**
     * 商场ID
     */
    public long MallID;
    /**
     * 二级ID
     */
    public String BusiID;
    /**
     * 业务订单ID
     */
    public String BusinessID;
    /**
     * 猫酷会员ID
     */
    public long UID;
    /**
     *  会员卡号
     */
    public String CardNo;
    /**
     *  手机号
     */
    public String Mobile;
    /**
     *  第三方会员ID
     */
    public String RefID;
    /**
     * 会员等级
     */
    public String CardTitle;
    /**
     *  车场ID
     */
    public long ParkID;
    /**
     *  总停车费 核销时取订单信息
     */
    public long OrderId;
    /**
     *  订单记录字段
     */
    public String OrderRecord;
    /**
     * 核销ID
     */
    public String RightsID;
    /**
     *  核销状态（0:失败 1:成功 2:超时）
     */
    public int DeductStates;
}
