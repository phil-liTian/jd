package com.jd.mallcoo.crm.mp.contract.response.dto;

import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.enums.SensitiveTypeEnum;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-17
 */
public class MemberSimpleDTO {
    /**
     * 会员id
     */
    @ApiModelProperty(value = "会员id")
    private Long id;
    /**
     * 用户id
     */
    @ApiModelProperty(value = "用户id")
    private Long userId;
    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号")
    @Desensitized(SensitiveTypeEnum.MOBILE_PHONE)
    private String mobile;
    /**
     * 卡号
     */
    @ApiModelProperty(value = "卡号")
    private String cardNo;
    /**
     * 会员等级id
     */
    @ApiModelProperty(value = "会员等级id")
    private String memberCardConfigId;
    /**
     * 会员等级
     */
    @ApiModelProperty(value = "会员等级")
    private String title;
    /**
     * 可用积分
     */
    @ApiModelProperty(value = "可用积分")
    private String bonus;
    /**
     * 开卡时间
     */
    @ApiModelProperty(value = "开卡时间")
    private LocalDateTime createTime;
    /**
     * 姓名
     */
    @ApiModelProperty(value = "姓名")
    @Desensitized(SensitiveTypeEnum.CHINESE_NAME)
    private String userName;

    /**
     * 黑白名单
     */
    @ApiModelProperty(value = "黑白名单，0：正常用户，1：黑名单，2：白名单")
    private Integer blackOrWhite;


    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMemberCardConfigId() {
        return memberCardConfigId;
    }

    public void setMemberCardConfigId(String memberCardConfigId) {
        this.memberCardConfigId = memberCardConfigId;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getBonus() {
        return bonus;
    }

    public void setBonus(String bonus) {
        this.bonus = bonus;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public Integer getBlackOrWhite() {
        return blackOrWhite;
    }

    public void setBlackOrWhite(Integer blackOrWhite) {
        this.blackOrWhite = blackOrWhite;
    }
}
