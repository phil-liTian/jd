package com.jd.mallcoo.crm.message.api;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.crm.common.encode.UrlEncode;

import java.time.LocalDateTime;

/**
 * 会员卡级变更事件
 *
 * @author yuanchengman
 * @date 2021-08-25
 */
public class MemberCardConfigChangeApiEvent extends BaseApiMsg {
    /**
     * 会员卡等级Id
     */
    @JsonProperty("MemberCardConfigId")
    private Long cardConfigId;

    /**
     * 会员池Id
     */
    @JsonProperty("MemberPoolId")
    private Long memberPoolId;

    /**
     * 等级名称
     */
    @JsonProperty("Title")
    @UrlEncode
    private String title;

    /**
     * 等级代码
     */
    @JsonProperty("Code")
    private String code;

    /**
     * 等级
     */
    @JsonProperty("CardLevel")
    private Integer cardLevel;

    /**
     * 是否为默认等级
     */
    @JsonProperty("IsDefault")
    private Integer isDefault;

    /**
     * 卡样图片地址
     */
    @JsonProperty("Photo")
    private String photo;

    /**
     * 状态，与枚举BizStatusEnum一致
     */
    @JsonProperty("BizStatus")
    private Integer bizStatus;

    public Long getCardConfigId() {
        return cardConfigId;
    }

    public void setCardConfigId(Long cardConfigId) {
        this.cardConfigId = cardConfigId;
    }

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public Integer getIsDefault() {
        return isDefault;
    }

    public void setIsDefault(Integer isDefault) {
        this.isDefault = isDefault;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }
}
