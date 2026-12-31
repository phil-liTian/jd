package com.jd.mallcoo.custom.contract.dto.xsjc;

import java.util.ArrayList;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-03-18
 */
public class CouponByIDOrVCodeDto{
    /**
     * 券ID
     */
    public long CouponID;

    /**
     * 券模板编码
     */
    public String CouponRuleNo;

    /**
     * 券名称(标题)
     */
    public String Name;

    /**
     *  副标题
     */
    public String Subtitle;

    /**
     * 卡券类型
     */
    public Integer Type;

    /**
     * 使用状态（单券状态）
     */
    public Integer UseState;

    /**
     * 券码
     */
    public String VCode;

    /**
     *   简介
     */
    public String Desc;

    /**
     * 减免金额【代金券专用】
     */
    public Double ReduceMoney;

    /**
     * 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
     */
    public Double Deductible;

    /**
     * 折扣额度【折扣券专用】
     */
    public Double DiscountAmount;

    /**
     *  抵用金额(元)【停车券专用】
     */
    public double InsteadMoney;

    /**
     *  抵消时常(分钟)【停车券专用】
     */
    public long InsteadTime;

    /**
     * 兑换说明【兑换券专用】
     */
    public String ExchangeInfo;

    /**
     * 优惠说明【优惠券专用】
     */
    public String YouHuiInfo;

    /**
     * 启用时间（券明细）
     */
    public String EnableTime;

    /**
     * 过期时间（券明细）
     */
    public String OverdueTime;

    /**
     * 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
     */
    public List<Integer> PartTimeList;

    /**
     * 每日可用时段
     */
    public List<DailyPartTimeDTO> DPTList;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     */
    public Integer Verification;

    /**
     * 核销来源（1:猫管家 2：后台 3：口令核销 4 系统）
     */
    public Integer VerificationSource;

    /**
     * 核销商户ID
     */
    public long OperatorShopID;

    /**
     *   核销商户名称
     */
    public String OperatorShopName;

    /**
     * 核销商场ID
     */
    public long OperatorMallID;

    /**
     *  核销商场名称
     */
    public String OperatorMallName;

    /**
     *  核销人ID【如果核销渠道为开放平台，则这里存储的将是开发者ID】
     */
    public long OperatorID;

    /**
     *   核销人名称【如果核销渠道为开放平台，则这里存储的将是开发者名称】
     */
    public String OperatorName;

    /**
     * 核销时间
     */
    public String OperatorTime;

    //    //
//    // 摘要:
//    //     参与商场集合（核销商场）
//    public List<JoinMall> JoinMallList;
//
    /**
     *  参与商家集合（核销商户）
      */
    public List<JoinShop> JoinShopList=new ArrayList<>();

    /**
     *  客服电话
     */
    public String ConsumerHotline;

    /**
     * 是否开启口令验证[如果启用了微信券体系，没有此选项] 仅做展示用，开放平台暂不支持口令核销
     */
    public boolean IsPwdForVerify;

    /**
     * 展示类型
     */
    public Integer ShowType;

    /**
     * 操作提示
     */
    public String OperationTips;

    /**
     * 使用须知
     */
    public String UseDesc;

    /**
     * 单张补贴[元]【优惠券专用】
     */
    public double Subsidy;

    /**
     *  是否支持优惠金额补差 true：支持，否则不支持
     */
    public boolean IsCompensation;

    /**
     *  单张成本[元]【优惠券专用】
     */
    public double SingleCosts;

    public static class DailyPartTimeDTO {

        public  Integer Week;

        public String TimeEnd;

        public String TimeBegin;
    }
    public  static  class  JoinShop{
        /**
         * 商场ID（商家对应的商场ID）
         */
        public Long MallID ;

        /**
         *   商家ID
         */
        public Long ID ;

        /**
         * 商家名称
         */
        public String Name ;

        /**
         * 商家Logo
         */
        public String Logo ;

        /**
         * 补差比例（例：75%在此处值为 75.0）
         */
        public Double CompenScale ;
    }

    /**
     * 用户ID
     */
    public long UserID;
    /**
     *会员卡号
     */
    public String CardNo;
    /**
     * 订单编号
     */
    public String OrderNo;
}
