package com.jd.mallcoo.invitelease.mp.contract.response.lease;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.response.leaseoa.StockAddressModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

 /**
  * 订单列表视图数据模型
  */
@Data
@Schema(description = "订单列表视图数据模型")
public class OrderListViewDataModel {

        /**
         * 主键
         */
        @JsonProperty("ID")
        @Schema(description = "主键")
        private Long id;

        /**
         * 商场ID
         */
        @JsonProperty("MallID")
        @Schema(description = "商场ID")
        private Long mallId;

        /**
         * 物品ID
         */
        @JsonProperty("LID")
        @Schema(description = "物品ID")
        private Long lid;

        /**
         * 物品名称
         */
        @JsonProperty("LName")
        @Schema(description = "物品名称")
        private String lName;

        /**
         * 订单号
         */
        @JsonProperty("OrderNo")
        @Schema(description = "订单号")
        private String orderNo;

        /**
         * 用户ID
         */
        @JsonProperty("UID")
        @Schema(description = "用户ID")
        private Long uid;

        /**
         * 手机号
         */
        @JsonProperty("Mobile")
        @Schema(description = "手机号")
        private String mobile;

        /**
         * 会员卡号
         */
        @JsonProperty("CardNo")
        @Schema(description = "会员卡号")
        private String cardNo;

        /**
         * 租借数量
         */
        @JsonProperty("Num")
        @Schema(description = "租借数量")
        private Integer num;

        /**
         * 押金金额
         */
        @JsonProperty("Amount")
        @Schema(description = "押金金额")
        private Double amount;

        /**
         * 预约时间
         */
        @JsonProperty("ReservationTime")
        @Schema(description = "预约时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
        private LocalDateTime reservationTime;

        /**
         * 支付时间
         */
        @JsonProperty("PayTime")
        @Schema(description = "支付时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
        private LocalDateTime payTime;

        /**
         * 租借时间
         */
        @JsonProperty("LeaseTime")
        @Schema(description = "租借时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
        private LocalDateTime leaseTime;

        /**
         * 归还时间
         */
        @JsonProperty("RemandTime")
        @Schema(description = "归还时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
        private LocalDateTime remandTime;

        /**
         * 限制归还时间
         */
        @JsonProperty("RemandLimitTime")
        @Schema(description = "限制归还时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
        private LocalDateTime remandLimitTime;

        /**
         * 支付方式
         */
        @JsonProperty("PayType")
        @Schema(description = "支付方式")
        private Integer payType;

        /**
         * 支付单ID
         */
        @JsonProperty("PayOrderID")
        @Schema(description = "支付单ID")
        private String payOrderId;

        /**
         * 退款ID
         */
        @JsonProperty("refundOrderID")
        @Schema(description = "退款ID")
        private String refundOrderId;

        /**
         * 支付平台交易号
         */
        @JsonProperty("PaymentPlatformTradeNo")
        @Schema(description = "支付平台交易号")
        private String paymentPlatformTradeNo;

        /**
         * 订单状态
         */
        @JsonProperty("Status")
        @Schema(description = "订单状态")
        private Integer status;

        /**
         * 操作日志
         */
        @JsonProperty("Logs")
        @Schema(description = "操作日志")
        private List<LeaseOrderRecordLogModel> logs;

        /**
         * 租借期限 (C# TimeSpan 格式字符串，如 "6.22:00:00" 或 "22:00:00")
         */
        @JsonProperty("LeaseTimeLimit")
        @Schema(description = "租借期限 (C# TimeSpan 格式字符串)")
        private String leaseTimeLimit;

        /**
         *期限临近时间-分
         */
        @JsonProperty("LeaseTimeLimitNear")
        @Schema(description = "期限临近时间-分")
        private Integer leaseTimeLimitNear;

        /**
         * 物品租借期限
         */
        @JsonProperty("DateLimitType")
        @Schema(description = "物品租借期限")
        private Integer dateLimitType;

        /**
         * 遗失备注
         */
        @JsonProperty("LossRemark")
        @Schema(description = "遗失备注")
        private String lossRemark;

        /**
         * 是否开启积分兑换
         */
        @JsonProperty("IsOpenBonusExchange")
        @Schema(description = "是否开启积分兑换")
        private boolean isOpenBonusExchange;

        /**
         * 服务费
         */
        @JsonProperty("ServiceCharge")
        @Schema(description = "服务费")
        private LeaseItemInfoModel.ServiceChargeModel serviceCharge;

        /**
         * 使用费+超时费订单号
         */
        @JsonProperty("UFOrderNo")
        @Schema(description = "使用费+超时费订单号")
        private String ufOrderNo;

        /**
         * 使用费+超时费金额
         */
        @JsonProperty("UFAmount")
        @Schema(description = "使用费+超时费金额")
        private Double ufAmount;

        /**
         * 使用费支付方式
         */
        @JsonProperty("UFPayType")
        @Schema(description = "使用费支付方式")
        private Integer ufPayType;

        /**
         * 使用费支付单ID
         */
        @JsonProperty("UFPayOrderID")
        @Schema(description = "使用费支付单ID")
        private String ufPayOrderId;

        /**
         * 使用费退款ID
         */
        @JsonProperty("UFRefundOrderID")
        @Schema(description = "使用费退款ID")
        private String ufRefundOrderId;

        /**
         * 使用费支付平台交易号
         */
        @JsonProperty("UFPaymentPlatformTradeNo")
        @Schema(description = "使用费支付平台交易号")
        private String ufPaymentPlatformTradeNo;

        /**
         * 使用费订单状态
         */
        @JsonProperty("UFStatus")
        @Schema(description = "使用费订单状态")
        private Integer ufStatus;

        /**
         * 使用费支付时间
         */
        @JsonProperty("UFPayTime")
        @Schema(description = "使用费支付时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
        private LocalDateTime ufPayTime;

        /**
         * 领取点
         */
        @JsonProperty("ReceivekAddress")
        @Schema(description = "领取点")
        private StockAddressModel receivekAddress;

        /**
         * 归还地点
         */
        @JsonProperty("RemandAddress")
        @Schema(description = "归还地点")
        private StockAddressModel remandAddress;

        /**
         * 超时费
         */
        @JsonProperty("OverTimeMoney")
        @Schema(description = "超时费")
        private Double overTimeMoney;

        /**
         * 退款成功时间
         */
        @JsonProperty("RefundTime")
        @Schema(description = "退款成功时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
        private LocalDateTime refundTime;

        /**
         * 使用费支付单创建时间
         */
        @JsonProperty("UFCreateTime")
        @Schema(description = "使用费支付单创建时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
        private LocalDateTime ufCreateTime;

        /**
         * 使用费抵扣积分
         */
        @JsonProperty("UFUseBonus")
        @Schema(description = "使用费抵扣积分")
        private Double ufUseBonus;

        /**
         * 积分兑换现金比例 1元=100积分默认
         */
        @JsonProperty("BonusExchange")
        @Schema(description = "积分兑换现金比例 1元=100积分默认")
        private Integer bonusExchange;

        /**
         * 逾期提示信息
         */
        @JsonProperty("OverdueInfo")
        @Schema(description = "逾期提示信息")
        private String overdueInfo;

        /**
         * 支付结束时间
         */
        @JsonProperty("PayEndTime")
        @Schema(description = "支付结束时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
        private LocalDateTime payEndTime;

        /**
         * 使用费
         */
        @JsonProperty("UseMoney")
        @Schema(description = "使用费")
        private Double useMoney;

        /**
         * 超时费
         */
        @JsonProperty("OverMoney")
        @Schema(description = "超时费")
        private Double overMoney;

        /**
         * 使用时长
         */
        @JsonProperty("UseTime")
        @Schema(description = "使用时长")
        private Double useTime;

        /**
         * 超时时长
         */
        @JsonProperty("OverTime")
        @Schema(description = "超时时长")
        private Double overTime;

        /**
         * 物品图片
         */
        @JsonProperty("LImage")
        @Schema(description = "物品图片")
        private String lImage;

        /**
         * 总费用 使用费+超时费
         */
        @JsonProperty("TotalMoney")
        @Schema(description = "总费用 使用费+超时费")
        private Double totalMoney;

        /**
         * 总费用：可用积分
         */
        @JsonProperty("TotalUseBonus")
        @Schema(description = "总费用：可用积分")
        private Double totalUseBonus;

        /**
         * 总费用：扣除积分后 费用
         */
        @JsonProperty("TotalUseMoney")
        @Schema(description = "总费用：扣除积分后 费用")
        private Double totalUseMoney;

        /**
         * 使用费 支付结束时间
         */
        @JsonProperty("UFPayEndTime")
        @Schema(description = "使用费 支付结束时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
        private LocalDateTime ufPayEndTime;
}
