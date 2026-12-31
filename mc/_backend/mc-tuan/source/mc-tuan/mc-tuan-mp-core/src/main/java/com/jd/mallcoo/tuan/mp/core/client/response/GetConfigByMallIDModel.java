package com.jd.mallcoo.tuan.mp.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.List;

/**
 * 获取指定商场的付费会员相关配置信息DTO 出参
 */
@Data
public class GetConfigByMallIDModel {

    /**
     * 商场是否可使用付费会员应用（true：可使用，false：不能使用）
     */
    @JsonProperty("IsGranted")
    private Boolean isGranted;

    /**
     * 商场配置的付费会员名称
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 展示协议（true：展示，false：不展示）
     */
    @JsonProperty("ShowAgreement")
    private Boolean showAgreement;

    /**
     * 购买协议显示名称
     */
    @JsonProperty("AgreementName")
    private String agreementName;

    /**
     * 付费会员简称
     */
    @JsonProperty("ShortName")
    private String shortName;

    /**
     * 付费会员标签图片URL
     */
    @JsonProperty("LableUrl")
    private String lableUrl;

    /**
     * 付费会员卡级信息List
     */
    @JsonProperty("CardLevelList")
    private List<CardLevel> cardLevelList;
}
