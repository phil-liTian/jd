package com.jd.paas.custom.mp.contract.response.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025/2/10 11:36
 * @Desc TODO
 */
@Data
public class ConsumeOrderDto {
    /**
     * 交易id
     */
    private long id;

    /**
     * 交易编号
     */
    private String tradeID;
    /**
     * 商家ID
     */
    private Long shopID;
    /**
     * 商户外部ID
     */
    private String shopCode;
    /**
     * 手机号
     */
    private String mobile;
    /**
     * 会员卡号
     */
    private String cardNo;
    /**
     * 交易单号
     */
    private String tradeNo;
    /**
     * 交易流水号
     */
    private String tradeSerialNo;

    /**
     * 交易时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime tradeTime;

    /**
     * 积分时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime bonusTime;

    /**
     * 积分渠道
     */
    private Integer bonusChannel;

    /**
     * 积分渠道
     */
    private String bonusChannelDesc;

    /**
     * 消费金额
     */
    private double amount;
    /**
     * 消费积分
     */
    private double bonus;
    /**
     * 当前可退金额
     */
    private double realAmount;
    /**
     * 商户名称
     */
    private String shopName;

    /**
     * 是否已创建
     */
    private boolean isCreated = false;

    /**
     * 是否选中
     */
    private boolean selected = false;
}
