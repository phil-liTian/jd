package com.jd.mallcoo.tuan.task.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 多券领取接口
 */
@Data
public class SendCouponModel {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 事务ID
     */
    @JsonProperty("BussinessID")
    private String bussinessID;

    /**
     * 追踪ID
     */
    @JsonProperty("TraceID")
    private String traceID;

    /**
     * 投放ID
     */
    @JsonProperty("PICMID")
    private Long pICMID;

    /**
     * 领券返回状态
     */
    @JsonProperty("Code")
    private Integer code;

    /**
     * 领券返回状态描述
     */
    @JsonProperty("CodeMsg")
    private String codeMsg;

    /**
     * 券ID
     */
    @JsonProperty("CVIID")
    private Long cVIID;

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    private Long cVRID;

    /**
     * 卡券类型
     */
    @JsonProperty("Type")
    private Integer type;

    /**
     * 券码展示方式
     */
    @JsonProperty("ShowType")
    private Integer showType;

    /**
     * 验证码（当前正在使用的码）
     */
    @JsonProperty("VCode")
    private String vCode;

    /**
     * 券平台自己的码
     */
    @JsonProperty("PlatformVCode")
    private String platformVCode;

    /**
     * 券中心生成的唯一码
     */
    @JsonProperty("CenterVCode")
    private String centerVCode;

    /**
     * 启用时间
     */
    @JsonProperty("EnableTime")
    private LocalDateTime enableTime;

    /**
     * 过期时间
     */
    @JsonProperty("OverdueTime")
    private LocalDateTime overdueTime;

    /**
     * 券平台类别
     */
    @JsonProperty("PlatformType")
    private Integer platformType;

    /**
     * 券发放结果
     */
    @JsonProperty("SendResult")
    private Integer sendResult;
}
