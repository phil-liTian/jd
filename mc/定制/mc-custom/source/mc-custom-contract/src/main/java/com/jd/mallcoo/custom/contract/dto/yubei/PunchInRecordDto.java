package com.jd.mallcoo.custom.contract.dto.yubei;

import com.jd.mallcoo.custom.contract.base.BaseDto;
import com.jd.mallcoo.custom.contract.base.OperateLogDto;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-06-08
 */
public class PunchInRecordDto extends BaseDto {
    /**
     * 活动ID
     */
    @ApiModelProperty("活动ID")
    private long activityId;
    /**
     * 活动名称
     */
    @ApiModelProperty("活动名称")
    private String activityName;
    //region  用户信息
    /**
     * 用户ID
     */
    @ApiModelProperty("用户ID")
    private long userId;
    /**
     * 会员卡号
     */
    @ApiModelProperty("会员卡号")
    private String cardNo;
    /**
     * 手机号
     */
    @ApiModelProperty("手机号")
    private String mobile;
    /**
     * 用户名
     */
    @ApiModelProperty("用户名")
    private String userName;
    /**
     * 昵称
     */
    @ApiModelProperty("昵称")
    private String nickName;
    /**
     * 用户头像
     */
    @ApiModelProperty("用户头像")
    private  String userAvatar;
    //endregion
    /**
     * 打卡宣言
     */
    @ApiModelProperty("打卡宣言")
    private String declaration;
    /**
     * 打卡图片
     */
    @ApiModelProperty("打卡图片")
    private String picture;
    /**
     * 状态
     *-1：审核驳回
     * 0：待审核
     * 1：审核通过
     */
    @ApiModelProperty("状态-1：审核驳回；0：待审核；1：审核通过")
    private int status;
    /**
     * 审核信息
     */
    @ApiModelProperty("审核信息")
    private OperateLogDto auditInfo;

    public String getUserAvatar() {
        return userAvatar;
    }

    public void setUserAvatar(String userAvatar) {
        this.userAvatar = userAvatar;
    }

    public String getDeclaration() {
        return declaration;
    }

    public void setDeclaration(String declaration) {
        this.declaration = declaration;
    }

    public String getPicture() {
        return picture;
    }

    public void setPicture(String picture) {
        this.picture = picture;
    }

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public OperateLogDto getAuditInfo() {
        return auditInfo;
    }

    public void setAuditInfo(OperateLogDto auditInfo) {
        this.auditInfo = auditInfo;
    }
}
