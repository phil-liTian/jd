package com.jd.mallcoo.custom.core.client.consume.dto;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class GetConsumeResponse {
    //
    // 摘要:
    //     消费ID
    @ApiModelProperty(value = "消费ID",name = "ID")
    public Long ID;

    //
    // 摘要:
    //     商场ID
    @ApiModelProperty(value = "商场ID", name = "MallID")
    public Long MallID;

    //
    // 摘要:
    //     用户ID
    @ApiModelProperty(value = "用户ID", name = "UserID")
    public Long UserID;

    //
    // 摘要:
    //     会员卡No
    @ApiModelProperty(value = "会员卡No", name = "CardNo")
    public String CardNo;

    //
    // 摘要:
    //     用户手机
    @ApiModelProperty(value = "用户手机", name = "Mobile")
    public String Mobile;

    //
    // 摘要:
    //     商家ID
    @ApiModelProperty(value = "商家ID", name = "ShopID")
    public Long ShopID;

    //
    // 摘要:
    //     商家名称
    @ApiModelProperty(value = "商家名称", name = "ShopName")
    public String ShopName;

    //
    // 摘要:
    //     商户编号（ShopID、ShopCode）
    @ApiModelProperty(value = "商户编号（ShopID、ShopCode）", name = "ShopCode")
    public String ShopCode;

    //
    // 摘要:
    //     消费金额
    @ApiModelProperty(value = "消费金额", name = "Amount")
    public Double Amount;

    //
    // 摘要:
    //     交易流水号
    @ApiModelProperty(value = "交易流水号", name = "TradeSerialNo")
    public String TradeSerialNo;

    //
    // 摘要:
    //     交易单号
    @ApiModelProperty(value = "交易单号", name = "TradeNO")
    public String TradeNO;

    //
    // 摘要:
    //     内部交易单号
    @ApiModelProperty(value = "内部交易单号", name = "TradeID")
    public String TradeID;


    //
    // 摘要:
    //     设备ID
    @ApiModelProperty(value = "设备ID", name = "DeviceID")
    public String DeviceID;

    //
    // 摘要:
    //     交易时间
    @ApiModelProperty(value = "交易时间", name = "TradeTime")
    public String TradeTime;

    //
    // 摘要:
    //     记录创建时间
    @ApiModelProperty(value = "记录创建时间", name = "CreateTime")
    public String CreateTime;

    //
    // 摘要:
    //     积分
    @ApiModelProperty(value = "积分", name = "Bonus")
    public Double Bonus;

    //
    // 摘要:
    //     Sku List
    @ApiModelProperty(value = "Sku List", name = "ConsumeSkuList")
    public List<ConsumeSkuCModel> ConsumeSkuList;

    //
    // 摘要:
    //     Pay List
    @ApiModelProperty(value = "Pay List", name = "ConsumePayList")
    public List<ConsumePayCModel> ConsumePayList;

    //
    // 摘要:
    //     Promotion List
    @ApiModelProperty(value = "Promotion List", name = "ConsumePromotionList")
    public List<ConsumePromotionCModel> ConsumePromotionList;
    /**
     * 退款
     */
    @ApiModelProperty(value = "Return List", name = "ReturnHistoryList")
    public List<ReturnHistoryCModel>  ReturnHistoryList;

    //
    // 摘要:
    //     订单总金额
    @ApiModelProperty(value = "订单总金额", name = "TotalAmount")
    public Double TotalAmount;

    //
    // 摘要:
    //     优惠金额
    @ApiModelProperty(value = "优惠金额", name = "PromotionAmount")
    public Double PromotionAmount;

    //
    // 摘要:
    //     预留拓展字段
    @ApiModelProperty(value = "预留拓展字段", name = "Other")
    public String Other;
    //
    // 摘要:
    //     小票图片
    @ApiModelProperty(value = "小票图片", name = "ConsumePhotoList")
    public List<String> ConsumePhotoList;
    //
    // 摘要:
    //     支付方式
    @ApiModelProperty(value = "支付方式", name = "PayType")
    public Integer PayType;

    @ApiModelProperty(value = "备注", name = "Desc")
    public String Desc;

    /**
     * 消费积分来源
     */
    @ApiModelProperty(value = "消费积分来源", name = "ConsBonusOrigin")
    public Integer ConsBonusOrigin;

    public  static  class  ConsumeSkuCModel{
        //
        // 摘要:
        //     商品名称
        @ApiModelProperty(value = "商品名称", name = "ShopName")
        public String ShopName;

        //
        // 摘要:
        //     sku编号
        @ApiModelProperty(value = "sku编号", name = "SkuNumber")
        public String SkuNumber;

        //
        // 摘要:
        //     商品类别
        @ApiModelProperty(value = "商品类别", name = "ShopType")
        public String ShopType;

        //
        // 摘要:
        //     商品单价
        @ApiModelProperty(value = "商品单价", name = "ShopUnitCost")
        public Double ShopUnitCost;

        //
        // 摘要:
        //     数量
        @ApiModelProperty(value = "数量", name = "ShopNumber")
        public Double ShopNumber;

        //
        // 摘要:
        //     总价（原价）
        @ApiModelProperty(value = "总价（原价）", name = "ShopTotalPrice")
        public Double ShopTotalPrice;

        //
        // 摘要:
        //     优惠金额
        @ApiModelProperty(value = "优惠金额", name = "DiscountsAmount")
        public Double DiscountsAmount;

        //
        // 摘要:
        //     应付金额
        @ApiModelProperty(value = "应付金额", name = "DealWithAmount")
        public Double DealWithAmount;
        //
        // 摘要:
        //     备注
        @ApiModelProperty(value = "备注", name = "Remark")
        public String Remark;

    }
    public  static  class  ConsumePayCModel{
        //
        // 摘要:
        //     交易流水号
        @ApiModelProperty(value = "交易流水号", name = "TradeSerialNo")
        public String TradeSerialNo;

        //
        // 摘要:
        //     交易单号
        @ApiModelProperty(value = "交易单号", name = "TradeNO")
        public String TradeNO;

        //
        // 摘要:
        //     支付方式
        @ApiModelProperty(value = "支付方式", name = "PayType")
        public Integer PayType;

        //
        // 摘要:
        //     支付金额
        @ApiModelProperty(value = "支付金额", name = "Amount")
        public Double Amount;

        //
        // 摘要:
        //     支付单号
        @ApiModelProperty(value = "支付单号", name = "PayNo")
        public String PayNo;

    }
    public  static  class  ConsumePromotionCModel{
        //
        // 摘要:
        //     交易流水号
        @ApiModelProperty(value = "交易流水号", name = "TradeSerialNo")
        public String TradeSerialNo;

        //
        // 摘要:
        //     交易单号
        @ApiModelProperty(value = "交易单号", name = "TradeNO")
        public String TradeNO;

        //
        // 摘要:
        //     优惠类型
        @ApiModelProperty(value = "优惠类型", name = "PromotionType")
        public Integer PromotionType;

        //
        // 摘要:
        //     优惠规则编码
        @ApiModelProperty(value = "优惠规则编码", name = "RuleNo")
        public String RuleNo;

        //
        // 摘要:
        //     优惠码
        @ApiModelProperty(value = "优惠码", name = "No")
        public String No;

        //
        // 摘要:
        //     优惠说明
        @ApiModelProperty(value = "优惠说明", name = "Desc")
        public String Desc;

        //
        // 摘要:
        //     优惠金额
        @ApiModelProperty(value = "优惠金额", name = "Amount")
        public double Amount;

    }

    public static  class  ReturnHistoryCModel{
        //
        // 摘要:
        //     退款ID
        @ApiModelProperty(value = "退款ID", name = "ID")
        public String ID;

        //
        // 摘要:
        //     退款时间
        @ApiModelProperty(value = "退款时间", name = "ReturnTime")
        public String ReturnTime;

        //
        // 摘要:
        //     退款金额
        @ApiModelProperty(value = "退款金额", name = "ReturnAmount")
        public String ReturnAmount;

        //
        // 摘要:
        //     退款积分
        @ApiModelProperty(value = "", name = "ComsumeBonus")
        public String ComsumeBonus;

        //
        // 摘要:
        //     退款积分
        @ApiModelProperty(value = "", name = "RealBonus")
        public String RealBonus;

        @ApiModelProperty(value = "", name = "BonusAmountDifference")
        public String BonusAmountDifference;


        @ApiModelProperty(value = "退款流水号", name = "ReturnSerialNo")
        public String ReturnSerialNo;
        @ApiModelProperty(value = "备注", name = "Remarks")
        public String Remarks;
    }
}
