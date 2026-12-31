package com.jd.mallcoo.tuan.api.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.Map;

/**
 * 通过商场ID+券模板ID查询券模板接口 实体
 */
@Data
public class CVRByMallIDAndIDs {

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    private Long cVRID;

    /**
     * 券名称
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 副标题
     */
    @JsonProperty("Subtitle")
    private String subtitle;

    /**
     * 内容描述
     */
    @JsonProperty("Desc")
    private String desc;

    /**
     * 使用时段
     */
    @JsonProperty("PartTime")
    private String partTime;

    /**
     * 商家电话
     */
    @JsonProperty("ConsumerHotline")
    private String consumerHotline;

    /**
     * 使用须知
     */
    @JsonProperty("UseDesc")
    private String useDesc;

    /**
     * 有效期
     */
    @JsonProperty("ExpDate")
    private String expDate;

    /**
     * 适用商户
     */
    @JsonProperty("ShopListDic")
    private Map<String, String> shopListDic;

    /**
     * 卡券模板编号
     */
    @JsonProperty("RuleNo")
    private String ruleNo;

    /**
     * 券种类
     */
    @JsonProperty("Type")
    private Integer type;

    /**
     * 口令验证
     */
    @JsonProperty("IsPwdForVerify")
    private Boolean isPwdForVerify;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     */
    @JsonProperty("Verification")
    private Integer verification;

    /**
     * 有效期类别
     */
    @JsonProperty("IndateType")
    private Integer indateType;

    /**
     * 固定日期[开始]
     */
    @JsonProperty("FixedDateBegin")
    private LocalDateTime fixedDateBegin;

    /**
     * 固定日期[结束]
     */
    @JsonProperty("FixedDateEnd")
    private LocalDateTime fixedDateEnd;

    /**
     * 延后生效天数
     */
    @JsonProperty("DelayEffectiveDays")
    private Integer delayEffectiveDays;

    /**
     * 延后生效天数的时分秒
     */
    @JsonProperty("DelayEffectiveTime")
    private LocalTime delayEffectiveTime;

    /**
     * 有效天数
     */
    @JsonProperty("EffectiveDays")
    private Integer effectiveDays;

    /**
     * 有效天数的时分秒
     */
    @JsonProperty("EffectiveTime")
    private LocalTime effectiveTime;

    /**
     * 相对有效期周期类别
     */
    @JsonProperty("DateCycleType")
    private Integer dateCycleType;

    /**
     * 是否第三方券
     */
    @JsonProperty("IsThirdVCode")
    private Boolean isThirdVCode;

    /**
     * 库存总数(大于等于0)
     */
    @JsonProperty("StoreCount")
    private Integer storeCount;

    /**
     * 剩余库存
     */
    @JsonProperty("StoreOverCount")
    private Integer storeOverCount;
}