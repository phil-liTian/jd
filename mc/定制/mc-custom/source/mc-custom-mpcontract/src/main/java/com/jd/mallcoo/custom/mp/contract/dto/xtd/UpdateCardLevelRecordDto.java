package com.jd.mallcoo.custom.mp.contract.dto.xtd;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

/**
 * @author liuxiaoqing45
 * @date 2022-04-23
 */
public class UpdateCardLevelRecordDto extends BaseDto {
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;
    /**
     * uid
     */
    @JsonProperty("UserId")
    private  Long userId;
    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;
    /**
     * 升级之后卡等级ID
     */
    @JsonProperty("CardTypeIdAfter")
    private Integer cardTypeIdAfter;
    /**
     * 升级之后卡等级
     */
    @JsonProperty("CardTypeAfter")
    private String cardTypeAfter;
    /**
     * 升级之前卡等级ID
     */
    @JsonProperty("CardTypeIdBefore")
    private Integer cardTypeIdBefore;
    /**
     * 升级之前卡等级
     */
    @JsonProperty("CardTypeBefore")
    private String cardTypeBefore;
    /**
     * 是否调整卡级
     */
    @JsonProperty("IsUpdateCardLevel")
    private Boolean isUpdateCardLevel;
    /**
     * 标签ID
     */
    @JsonProperty("TagId")
    private Long tagId;
    /**
     * 标签名称
     */
    @JsonProperty("TagName")
    private String tagName;
    /**
     * 是否调整标签
     */
    @JsonProperty("IsAddTag")
    private  Boolean isAddTag;

    @JsonProperty("RecordId")
    private long recordId;

    public long getRecordId() {
        return recordId;
    }

    public void setRecordId(long recordId) {
        this.recordId = recordId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Integer getCardTypeIdAfter() {
        return cardTypeIdAfter;
    }

    public void setCardTypeIdAfter(Integer cardTypeIdAfter) {
        this.cardTypeIdAfter = cardTypeIdAfter;
    }

    public String getCardTypeAfter() {
        return cardTypeAfter;
    }

    public void setCardTypeAfter(String cardTypeAfter) {
        this.cardTypeAfter = cardTypeAfter;
    }

    public Integer getCardTypeIdBefore() {
        return cardTypeIdBefore;
    }

    public void setCardTypeIdBefore(Integer cardTypeIdBefore) {
        this.cardTypeIdBefore = cardTypeIdBefore;
    }

    public String getCardTypeBefore() {
        return cardTypeBefore;
    }

    public void setCardTypeBefore(String cardTypeBefore) {
        this.cardTypeBefore = cardTypeBefore;
    }

    public Boolean getUpdateCardLevel() {
        return isUpdateCardLevel;
    }

    public void setUpdateCardLevel(Boolean updateCardLevel) {
        isUpdateCardLevel = updateCardLevel;
    }

    public Long getTagId() {
        return tagId;
    }

    public void setTagId(Long tagId) {
        this.tagId = tagId;
    }

    public String getTagName() {
        return tagName;
    }

    public void setTagName(String tagName) {
        this.tagName = tagName;
    }

    public Boolean getAddTag() {
        return isAddTag;
    }

    public void setAddTag(Boolean addTag) {
        isAddTag = addTag;
    }
}
