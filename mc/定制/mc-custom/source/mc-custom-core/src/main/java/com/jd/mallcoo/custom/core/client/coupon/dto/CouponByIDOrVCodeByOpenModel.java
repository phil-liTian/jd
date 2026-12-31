package com.jd.mallcoo.custom.core.client.coupon.dto;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-03-18
 */
public class CouponByIDOrVCodeByOpenModel {

    /**
     * 券ID
     */
    public long CouponID ;

    /**
     * 券模板编码
     */
    public String CouponRuleNo ;

    /**
     *  券名称(标题)
     */
    public String Name ;

    /**
     *   副标题
     */
    public String Subtitle ;

    /**
     * 卡券类型
     */
    public Integer Type ;

    /**
     * 使用状态（单券状态）
     */
    public Integer UseState ;

    /**
     *  券码
     */
    public String VCode ;

    /**
     *  简介
     */
    public String Desc ;

    /**
     *   减免金额【代金券专用】
     */
    public Double ReduceMoney;

    /**
     *  抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
     */
    public Double Deductible ;

    /***
     *  折扣额度【折扣券专用】
     */
    public Double DiscountAmount;

    /**
     *  抵用金额(元)【停车券专用】
     */
    public double InsteadMoney ;

    /**
     *   抵消时常(分钟)【停车券专用】
     */
    public long InsteadTime ;

    /**
     *  兑换说明【兑换券专用】
     */
    public String ExchangeInfo ;

    /**
     * 优惠说明【优惠券专用】
     */
    public String YouHuiInfo ;

    /**
     *  启用时间（券明细）
     */
    public String EnableTime ;

    /**
     *  过期时间（券明细）
     */
    public String OverdueTime ;

    /**
     *   部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
     */
    public List<Integer> PartTimeList ;

    /**
     * 每日可用时段
     */
    public List<DailyPartTimeDTO> DPTList ;

    public static class DailyPartTimeDTO {

        public Integer Week;

        public String TimeEnd;

        public String TimeBegin;
    }

    /**
     *  核销（使用）时间
     */
    public String OperatorTime ;

    /**
     *  核销方（1:不用核销 2：商场 3：商家）
     */
    public Integer Verification ;

    /**
     *  参与商家集合（核销商户）
     */
    public List<JoinShopDto> JoinShopList ;
    public  static  class  JoinShopDto{

        /**
         * 商家ID
         */
        public Long ID ;

        /**
         *  商家名称
         */
        public String Name ;

        /**
         *  商家Logo
         */
        public String Logo ;
    }

    /**
     * 客服电话
     */
    public String ConsumerHotline ;

    /**
     *  是否开启口令验证[如果启用了微信券体系，没有此选项] 仅做展示用，开放平台暂不支持口令核销
     */
    public Boolean IsPwdForVerify ;

    /**
     * 展示类型
     */
    public Integer ShowType ;

    /**
     * 操作提示
     */
    public String OperationTips ;

    /**
     * 使用须知
     */
    public String UseDesc ;

    /**
     * 单张补贴[元]【优惠券专用】
     */
    public double Subsidy ;

    /**
     * 单张成本[元]【优惠券专用】
     */
    public double SingleCosts ;
    /**
     * 用户ID
     */
    public long UserID;
    /**
     * 订单编号
     */
    public String OrderNo;
}
