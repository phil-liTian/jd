package com.jd.paas.custom.mp.contract.response.dto.experience;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.paas.custom.mp.contract.base.BaseDTO;
import com.jd.paas.custom.mp.contract.base.BaseEntityDTO;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 体验活动DTO
 */
public class ExperienceActivityDto extends BaseEntityDTO {

    /**
     * 活动名称
     */
    @ApiModelProperty(value = "活动名称")
    private String activityName;

    /**
     * 活动有效开始时间
     */
    @ApiModelProperty(value = "活动有效开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime activityStartTime;

    /**
     * 活动有效结束时间
     */
    @ApiModelProperty(value = "活动有效结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime activityEndTime;

    /**
     * 活动规则说明
     */
    @ApiModelProperty(value = "活动规则说明")
    private String activityRuleDescription;

    /**
     * 投放项目信息列表
     */
    @ApiModelProperty(value = "投放项目信息列表")
    private List<DeployProject> deployProjects;

    /**
     * 投放体验卡卡样编码
     */
    @ApiModelProperty(value = "投放体验卡卡样编码")
    private String deployCardTypeId;

    /**
     * 投放体验卡样类型名称
     */
    @ApiModelProperty(value = "投放体验卡样类型名称")
    private String deployCardTypeName;

    /**
     * 体验卡投放数量
     */
    @ApiModelProperty(value = "体验卡投放数量")
    private Integer deployCardCount;

    /**
     * 体验卡领取后有效期
     */
    @ApiModelProperty(value = "体验卡领取后有效期")
    private Integer cardValidDays;

    /**
     * 体验卡有效期类型
     */
    @ApiModelProperty(value = "体验卡有效期类型")
    private Integer deployCardType;

    /**
     * 体验卡生效时间
     */
    @ApiModelProperty(value = "体验卡生效时间")
    @JsonFormat(pattern = "yyyy-MM-dd")
    private LocalDate cardValidStartTime;

    /**
     * 体验卡生效时间
     */
    @ApiModelProperty(value = "体验卡生效时间")
    @JsonFormat(pattern = "yyyy-MM-dd")
    private LocalDate cardValidEndTime;

    /**
     * 活动背景图
     */
    @ApiModelProperty(value = "活动背景图")
    private String activityImage;

    /**
     * 业态 OwnerCardExchangeSettingsModule代表校验业主
     */
    @ApiModelProperty(value = "业态 OwnerCardExchangeSettingsModule代表校验业主")
    private List<String> industryList;

    /**
     * 显示图片
     */
    @ApiModelProperty(value = "显示图片")
    private String displayImage;

    /**
     * 转发标题
     */
    @ApiModelProperty(value = "转发标题")
    private String shareTitle;

    /**
     * 转发内容
     */
    @ApiModelProperty(value = "转发内容")
    private String shareContent;

    /**
     * 活动状态：0-待发布，1-启用，2-停用
     */
    @ApiModelProperty(value = "活动状态：0-待发布，1-启用，2-停用")
    private Integer activityStatus;

    /**
     * 已兑换数量
     */
    @ApiModelProperty(value = "已兑换数量")
    private Integer exchangedCount;

    /**
     * 支持按钮跳转
     */
    private Boolean supportJump;

    /**
     * 跳转配置
     */
    private JumpConfigDto jumpConfig;

    /**
     * 兑换模式
     */
    @ApiModelProperty(value = "兑换模式")
    private Integer redemptionType;

    /**
     * 是否支持分享
     */
    @ApiModelProperty(value = "是否支持分享")
    private Boolean shareEnabled;

    /**
     * 已导出兑换数量
     */
    @ApiModelProperty(value = "已导出兑换数量")
    private Integer exportRedemptionCount;

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public LocalDateTime getActivityStartTime() {
        return activityStartTime;
    }

    public void setActivityStartTime(LocalDateTime activityStartTime) {
        this.activityStartTime = activityStartTime;
    }

    public LocalDateTime getActivityEndTime() {
        return activityEndTime;
    }

    public void setActivityEndTime(LocalDateTime activityEndTime) {
        this.activityEndTime = activityEndTime;
    }

    public String getActivityRuleDescription() {
        return activityRuleDescription;
    }

    public void setActivityRuleDescription(String activityRuleDescription) {
        this.activityRuleDescription = activityRuleDescription;
    }

    public List<DeployProject> getDeployProjects() {
        return deployProjects;
    }

    public void setDeployProjects(List<DeployProject> deployProjects) {
        this.deployProjects = deployProjects;
    }

    public String getDeployCardTypeId() {
        return deployCardTypeId;
    }

    public void setDeployCardTypeId(String deployCardTypeId) {
        this.deployCardTypeId = deployCardTypeId;
    }

    public String getDeployCardTypeName() {
        return deployCardTypeName;
    }

    public void setDeployCardTypeName(String deployCardTypeName) {
        this.deployCardTypeName = deployCardTypeName;
    }

    public Integer getDeployCardCount() {
        return deployCardCount;
    }

    public void setDeployCardCount(Integer deployCardCount) {
        this.deployCardCount = deployCardCount;
    }

    public Integer getCardValidDays() {
        return cardValidDays;
    }

    public void setCardValidDays(Integer cardValidDays) {
        this.cardValidDays = cardValidDays;
    }

    public String getActivityImage() {
        return activityImage;
    }

    public void setActivityImage(String activityImage) {
        this.activityImage = activityImage;
    }

    public String getDisplayImage() {
        return displayImage;
    }

    public void setDisplayImage(String displayImage) {
        this.displayImage = displayImage;
    }

    public String getShareTitle() {
        return shareTitle;
    }

    public void setShareTitle(String shareTitle) {
        this.shareTitle = shareTitle;
    }

    public String getShareContent() {
        return shareContent;
    }

    public void setShareContent(String shareContent) {
        this.shareContent = shareContent;
    }

    public Integer getActivityStatus() {
        return activityStatus;
    }

    public void setActivityStatus(Integer activityStatus) {
        this.activityStatus = activityStatus;
    }

    public Integer getExchangedCount() {
        return exchangedCount;
    }

    public void setExchangedCount(Integer exchangedCount) {
        this.exchangedCount = exchangedCount;
    }

    public List<String> getIndustryList() {
        return industryList;
    }

    public void setIndustryList(List<String> industryList) {
        this.industryList = industryList;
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

    public Integer getDeployCardType() {
        return deployCardType;
    }

    public void setDeployCardType(Integer deployCardType) {
        this.deployCardType = deployCardType;
    }

    public LocalDate getCardValidStartTime() {
        return cardValidStartTime;
    }

    public void setCardValidStartTime(LocalDate cardValidStartTime) {
        this.cardValidStartTime = cardValidStartTime;
    }

    public LocalDate getCardValidEndTime() {
        return cardValidEndTime;
    }

    public void setCardValidEndTime(LocalDate cardValidEndTime) {
        this.cardValidEndTime = cardValidEndTime;
    }

    public Integer getRedemptionType() {
        return redemptionType;
    }

    public void setRedemptionType(Integer redemptionType) {
        this.redemptionType = redemptionType;
    }

    public Boolean getShareEnabled() {
        return shareEnabled;
    }

    public void setShareEnabled(Boolean shareEnabled) {
        this.shareEnabled = shareEnabled;
    }

    public Integer getExportRedemptionCount() {
        return exportRedemptionCount;
    }

    public void setExportRedemptionCount(Integer exportRedemptionCount) {
        this.exportRedemptionCount = exportRedemptionCount;
    }

    /**
     * 投放项目信息
     */
    public static class DeployProject {
        /**
         * 投放项目ID
         */
        @ApiModelProperty(value = "投放项目ID")
        private Long deployProjectId;

        /**
         * 投放项目名称
         */
        @ApiModelProperty(value = "投放项目名称")
        private String deployProjectName;

        /**
         * 项目所属区域code
         */
        @ApiModelProperty(value = "项目所属区域code")
        private Long projectRegionCode;

        /**
         * 项目所属区域名称
         */
        @ApiModelProperty(value = "项目所属区域名称")
        private String projectRegionName;
/**
         * 地址
         */
        @ApiModelProperty(value = "地址")
        private String address;

        /**
         * 地图坐标
         */
        @ApiModelProperty(value = "地图坐标")
        private Loc location;

        public Long getDeployProjectId() {
            return deployProjectId;
        }

        public void setDeployProjectId(Long deployProjectId) {
            this.deployProjectId = deployProjectId;
        }

        public String getDeployProjectName() {
            return deployProjectName;
        }

        public void setDeployProjectName(String deployProjectName) {
            this.deployProjectName = deployProjectName;
        }

        public Long getProjectRegionCode() {
            return projectRegionCode;
        }

        public void setProjectRegionCode(Long projectRegionCode) {
            this.projectRegionCode = projectRegionCode;
        }

        public String getProjectRegionName() {
            return projectRegionName;
        }

        public void setProjectRegionName(String projectRegionName) {
            this.projectRegionName = projectRegionName;
        }

        public String getAddress() {
            return address;
        }

        public void setAddress(String address) {
            this.address = address;
        }

        public Loc getLocation() {
            return location;
        }

        public void setLocation(Loc location) {
            this.location = location;
        }

        public static class Loc {
            private double longitude;

            private double latitude;

            public double getLongitude() {
                return longitude;
            }

            public void setLongitude(double longitude) {
                this.longitude = longitude;
            }

            public double getLatitude() {
                return latitude;
            }

            public void setLatitude(double latitude) {
                this.latitude = latitude;
            }
        }
    }
    /**
     * 跳转配置
     */
    public static class JumpConfigDto {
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