package com.jd.paas.custom.api.contract.response.experience;

import io.swagger.annotations.ApiModelProperty;

/**
 * 体验卡兑换响应DTO
 */
public class ExperienceCardClaimDTO {

    /**
     * 活动ID
     */
    @ApiModelProperty(value = "活动ID")
    private Long activityId;

    /**
     * 活动名称
     */
    @ApiModelProperty(value = "活动名称")
    private String activityName;

    /**
     * 兑换时间
     */
    @ApiModelProperty(value = "兑换时间")
    private String exchangeTime;

    /**
     * 体验卡ID（兑换成功时返回）
     */
    @ApiModelProperty(value = "体验卡ID")
    private Long experienceCardId;

    /**
     * 体验卡有效截至时间
     */
    @ApiModelProperty(value = "体验卡有效截至时间")
    private String cardExpiryDate;

    /**
     * 会员卡名称
     */
    @ApiModelProperty(value = "会员卡名称")
    private String cardName;

    /**
     * 业务状态码
     * 0  - 未领取
     * 1  - 成功
     * 2  - 已兑换过（返回已有记录）
     * -1 - 您未开通会员卡
     * -2 - 当前有未到期的体验卡
     * -3 - 体验活动不存在
     * -4 - 活动已结束
     * -5 - 活动尚未开始，敬请期待
     * -6 - 本期体验卡已兑罄
     * -7 - 口令异常，请重新输入
     * -8 - 口令尚未生效，请耐心等候
     * -9 - 口令已过期
     * -10 - 当前等级已达体验卡等级
     * -11 - 此活动仅限业主参与
     */
    @ApiModelProperty(value = "业务状态码")
    private Integer businessStatus;

    /**
     * 支持按钮跳转
     */
    private Boolean supportJump;

    /**
     * 跳转配置
     */
    private JumpConfigDto jumpConfig;



    public Long getExperienceCardId() {
        return experienceCardId;
    }

    public void setExperienceCardId(Long experienceCardId) {
        this.experienceCardId = experienceCardId;
    }

    public Long getActivityId() {
        return activityId;
    }

    public void setActivityId(Long activityId) {
        this.activityId = activityId;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public String getExchangeTime() {
        return exchangeTime;
    }

    public void setExchangeTime(String exchangeTime) {
        this.exchangeTime = exchangeTime;
    }

    public String getCardExpiryDate() {
        return cardExpiryDate;
    }

    public void setCardExpiryDate(String cardExpiryDate) {
        this.cardExpiryDate = cardExpiryDate;
    }

    public Integer getBusinessStatus() {
        return businessStatus;
    }

    public void setBusinessStatus(Integer businessStatus) {
        this.businessStatus = businessStatus;
    }

    public String getCardName() {
        return cardName;
    }

    public void setCardName(String cardName) {
        this.cardName = cardName;
    }

    public Boolean getSupportJump() {
        return supportJump;
    }

    public void setSupportJump(Boolean supportJump) {
        this.supportJump = supportJump;
    }

    public JumpConfigDto getJumpConfig() {
        return jumpConfig;
    }

    public void setJumpConfig(JumpConfigDto jumpConfig) {
        this.jumpConfig = jumpConfig;
    }

    /**
     * 跳转配置
     */
    public static class JumpConfigDto{
        /**
         * 跳转按钮名称
         */
        private String jumpBtnName;

        /**
         * 跳转sysfunction-ID
         */
        private Long jumpId;

        /**
         * 跳转链接
         */
        private String jumpUrl;

        public String getJumpBtnName() {
            return jumpBtnName;
        }

        public void setJumpBtnName(String jumpBtnName) {
            this.jumpBtnName = jumpBtnName;
        }

        public Long getJumpId() {
            return jumpId;
        }

        public void setJumpId(Long jumpId) {
            this.jumpId = jumpId;
        }

        public String getJumpUrl() {
            return jumpUrl;
        }

        public void setJumpUrl(String jumpUrl) {
            this.jumpUrl = jumpUrl;
        }
    }


}