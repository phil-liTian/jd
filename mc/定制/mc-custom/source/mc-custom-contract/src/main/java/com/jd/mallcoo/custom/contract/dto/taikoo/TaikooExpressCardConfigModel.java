package com.jd.mallcoo.custom.contract.dto.taikoo;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.dto.xadyc.CardLevelMappingResponse;
import io.swagger.annotations.ApiModelProperty;

import java.util.HashMap;
import java.util.List;

public class TaikooExpressCardConfigModel {

    @ApiModelProperty(value = "标签配置")
    @JsonProperty("TagConfig")
    private List<TaikooTagConfigModel> tagConfig;

    @ApiModelProperty(value = "卡等级配置")
    @JsonProperty("CardLevelMappingConfig")
    private List<CardLevelMappingResponse> cardLevelMappingConfig;

    @ApiModelProperty(value = "保级商场配置")
    @JsonProperty("AddProtectionRecordConfig")
    private String addProtectionRecordConfig;

    @ApiModelProperty(value = "特殊生日商场配置")
    @JsonProperty("BirthdayConfig")
    private String birthdayConfig;
    @ApiModelProperty(value = "联名卡商")
    @JsonProperty("PartnerConfig")
    private HashMap<String,PartnerConfig> partnerConfig;
    @ApiModelProperty(value = "新用户是否开默认卡级")
    @JsonProperty("DefaultCard")
    private Boolean defaultCard;

    public Boolean getDefaultCard() {
        if(defaultCard==null){
            defaultCard=false;
        }
        return defaultCard;
    }

    public void setDefaultCard(Boolean defaultCard) {
        this.defaultCard = defaultCard;
    }

    public List<TaikooTagConfigModel> getTagConfig() {
        return tagConfig;
    }

    public void setTagConfig(List<TaikooTagConfigModel> tagConfig) {
        this.tagConfig = tagConfig;
    }

    public List<CardLevelMappingResponse> getCardLevelMappingConfig() {
        return cardLevelMappingConfig;
    }

    public void setCardLevelMappingConfig(List<CardLevelMappingResponse> cardLevelMappingConfig) {
        this.cardLevelMappingConfig = cardLevelMappingConfig;
    }

    public String getAddProtectionRecordConfig() {
        return addProtectionRecordConfig;
    }

    public void setAddProtectionRecordConfig(String addProtectionRecordConfig) {
        this.addProtectionRecordConfig = addProtectionRecordConfig;
    }

    public String getBirthdayConfig() {
        return birthdayConfig;
    }

    public void setBirthdayConfig(String birthdayConfig) {
        this.birthdayConfig = birthdayConfig;
    }

    public HashMap<String, PartnerConfig> getPartnerConfig() {
        return partnerConfig;
    }

    public void setPartnerConfig(HashMap<String, PartnerConfig> partnerConfig) {
        this.partnerConfig = partnerConfig;
    }
}
