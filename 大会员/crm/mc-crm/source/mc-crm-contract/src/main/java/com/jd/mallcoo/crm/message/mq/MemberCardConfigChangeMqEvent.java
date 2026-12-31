package com.jd.mallcoo.crm.message.mq;

import java.time.LocalDateTime;

/**
 * 会员卡级变更事件
 *
 * @author yuanchengman
 * @date 2021-08-25
 */
public class MemberCardConfigChangeMqEvent extends BaseMqMsg {
    /**
     * 会员卡等级Id
     */
    private Long memberCardConfigId;

    /**
     * 会员池Id
     */
    private Long memberPoolId;

    /**
     * 等级名称
     */
    private String title;

    /**
     * 等级代码
     */
    private String code;

    /**
     * 等级
     */
    private Integer cardLevel;

    /**
     * 是否为默认等级
     */
    private Integer isDefault;

    /**
     * 卡样图片地址
     */
    private String photo;

    /**
     * 状态，与枚举BizStatusEnum一致
     */
    private Integer bizStatus;

    public Long getMemberCardConfigId() {
        return memberCardConfigId;
    }

    public void setMemberCardConfigId(Long memberCardConfigId) {
        this.memberCardConfigId = memberCardConfigId;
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
