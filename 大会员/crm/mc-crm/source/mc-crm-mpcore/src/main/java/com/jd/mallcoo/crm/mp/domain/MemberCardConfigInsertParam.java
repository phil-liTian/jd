package com.jd.mallcoo.crm.mp.domain;

import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-03
 */
public class MemberCardConfigInsertParam {
    /**
     * 集团ID from group id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 会员池ID from businesspool id
     */
    private Long memberPoolId;

    /**
     * 卡样名称
     */
    private String title;

    /**
     * 卡样类别代码
     */
    private String code;

    /**
     * 卡样等级
     */
    private Integer cardLevel;

    /**
     * 是否默认等级
     */
    private Integer isDefault;

    /**
     * 卡样图片地址
     */
    private String photo;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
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
}
