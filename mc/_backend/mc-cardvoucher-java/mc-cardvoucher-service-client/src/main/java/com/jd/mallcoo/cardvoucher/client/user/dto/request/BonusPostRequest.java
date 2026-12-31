package com.jd.mallcoo.cardvoucher.client.user.dto.request;

import lombok.Data;

import java.time.LocalDateTime;
import java.util.Date;

@Data
public class BonusPostRequest {
    /**
     * 应用渠道ID
     */
    private String appChannelID;

    /**
     * 应用渠道名称
     */
    private String appChannelName;

    /**
     * 商场ID
     */
    private Long mallID;

    /**
     * 用户ID
     */
    private Long userID;

    /**
     * 商户ID
     */
    private Long shopID;

    /**
     * 第三方商户编号
     */
    private String shopCode;

    /**
     * 设备编号
     */
    private String deviceID;

    /**
     * 积分
     */
    private Double bonus;

    /**
     * 消费金额
     */
    private Double cost;

    /**
     * 消费流水号
     */
    private String tradeSerialNo;

    /**
     * 关联唯一单号
     */
    private String refID;

    /**
     * 积分动作
     */
    private Integer bonusAction;

    /**
     * 积分渠道(相应的动作的渠道枚举值)
     */
    private Integer bonusChannel;

    /**
     * 积分渠道名称
     */
    private String bonusChannelName;

    /**
     * 积分原因
     */
    private String reason;

    /**
     * 预留拓展字段
     */
    private String other;

    /**
     * 第三方积分接口操作密码
     */
    private String pwd;

    /**
     * 积分操作时间
     */
    private LocalDateTime bonusTime;

    /**
     * 记录创建人ID
     */
    private Long creatorID;

    /**
     * 创建人
     */
    private String creator;

    /**
     * 是否只计算
     */
    private Boolean isOnlyCheck;

    /**
     * 订单单号
     */
    private String remark1;

    /**
     * 商户名称
     */
    private String remark2;

    /**
     * 消费金额
     */
    private String remark3;

    /**
     * 消费时间
     */
    private String remark4;

    /**
     * 支付方式
     */
    private Integer payType;

    /**
     * 业务来源ID{开放平台：1}
     */
    private Integer businessSourceID;

    /**
     * 业务来源自定义数据
     */
    private String businessSourceData;

    /**
     * 是否异步同步会员
     */
    private Boolean isAsynchronous;

    /**
     * 积分清零时间
     */
    private LocalDateTime bonusClearTime;

}
