package com.jd.paas.custom.api.contract.response.experience;

import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 活动详细信息响应DTO
 */
public class ExperienceActivityDetailDTO extends ExperienceCardClaimDTO{


    /**
     * 活动有效开始时间
     */
    private LocalDateTime activityStartTime;

    /**
     * 活动有效结束时间
     */
    private LocalDateTime activityEndTime;

    /**
     * 活动规则说明
     */
    private String activityRuleDescription;

    /**
     * 投放体验卡卡样编码
     */
    private Long deployCardTypeId;

    /**
     * 投放体验卡样类型名称
     */
    private String deployCardTypeName;

    /**
     * 体验卡投放数量
     */
    private Integer deployCardCount;

    /**
     * 体验卡领取后有效期
     */
    private Integer cardValidDays;

    /**
     * 投放项目信息列表
     */
    private List<DeployProject> deployProjects;

    /**
     * 活动背景图
     */
    private String activityImage;

    /**
     * 业态 OwnerCardExchangeSettingsModule代表校验业主
     */
    private List<String> industryList;

    /**
     * 显示图片
     */
    private String displayImage;

    /**
     * 转发标题
     */
    private String shareTitle;

    /**
     * 转发内容
     */
    private String shareContent;

    /**
     * 活动状态：0-待发布，1-启用，2-停用
     */
    private Integer activityStatus;

    /**
     * 主键
     */
    private Long cardId;
    
    /**
     * 会员卡名称
     */
    private String cardTitle;
    
    /**
     * 会员卡等级 [0~10 数字越大等级越高]
     */
    private Integer cardLevel;
    
    /**
     * 第三方卡关联代码
     */
    private String cardCode;
    
    /**
     * 照片
     */
    private String cardPhoto;
    
    /**
     * 设为新会员等级
     */
    private Boolean cardIsDefault;

    /**
     * 是否支持分享
     */
    private Boolean shareEnabled;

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

    public Long getDeployCardTypeId() {
        return deployCardTypeId;
    }

    public void setDeployCardTypeId(Long deployCardTypeId) {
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

    public Long getCardId() {
        return cardId;
    }

    public void setCardId(Long cardId) {
        this.cardId = cardId;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public String getCardCode() {
        return cardCode;
    }

    public void setCardCode(String cardCode) {
        this.cardCode = cardCode;
    }

    public String getCardPhoto() {
        return cardPhoto;
    }

    public void setCardPhoto(String cardPhoto) {
        this.cardPhoto = cardPhoto;
    }

    public Boolean getCardIsDefault() {
        return cardIsDefault;
    }

    public void setCardIsDefault(Boolean cardIsDefault) {
        this.cardIsDefault = cardIsDefault;
    }

    public List<String> getIndustryList() {
        return industryList;
    }

    public void setIndustryList(List<String> industryList) {
        this.industryList = industryList;
    }

    public Boolean getShareEnabled() {
        return shareEnabled;
    }

    public void setShareEnabled(Boolean shareEnabled) {
        this.shareEnabled = shareEnabled;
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

    public List<DeployProject> getDeployProjects() {
        return deployProjects;
    }

    public void setDeployProjects(List<DeployProject> deployProjects) {
        this.deployProjects = deployProjects;
    }
}