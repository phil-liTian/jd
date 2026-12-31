package com.jd.paas.custom.pojo.mongo.experience;

import com.jd.paas.custom.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 体验活动实体类
 */
@Document(collection = "ExperienceActivity")
public class ExperienceActivity extends BaseEntity {

    /**
     * 活动名称
     */
    private String activityName;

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
     * 业态 OwnerCardExchangeSettingsModule代表校验业主
     */
    private List<String> industryList;

    /**
     * 投放项目信息列表
     */
    private List<DeployProject> deployProjects;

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

    //2026.4.2调整
    /**
     * 体验卡有效期天数
     */
    private Integer cardValidDays;

    /**
     * 体验卡有效期类型
     */
    private Integer deployCardType;

    /**
     * 体验卡生效时间
     */
    private LocalDate cardValidStartTime;

    /**
     * 体验卡结束时间
     */
    private LocalDate cardValidEndTime;

    /**
     * 活动背景图
     */
    private String activityImage;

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
     * 是否支持分享
     */
    private Boolean shareEnabled;

    /**
     * 活动状态：0-待发布，1-启用，2-停用
     */
    private Integer activityStatus;

    /**
     * 已兑换数量
     */
    private Integer exchangedCount;


    /**
     * 支持按钮跳转
     */
    private Boolean supportJump;

    /**
     * 跳转配置
     */
    private JumpConfig jumpConfig;

    /**
     * 兑换模式 0口令 1兑换
     */
    private Integer redemptionType;

    /**
     * 已导出兑换数量
     */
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

    public JumpConfig getJumpConfig() {
        return jumpConfig;
    }

    public void setJumpConfig(JumpConfig jumpConfig) {
        this.jumpConfig = jumpConfig;
    }

    public Boolean getSupportJump() {
        return supportJump;
    }

    public void setSupportJump(Boolean supportJump) {
        this.supportJump = supportJump;
    }

    public Integer getDeployCardType() {
        return deployCardType;
    }

    public void setDeployCardType(Integer deployCardType) {
        this.deployCardType = deployCardType;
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
        private Long deployProjectId;

        /**
         * 投放项目名称
         */
        private String deployProjectName;

        /**
         * 项目所属区域code
         */
        private Long projectRegionCode;

        /**
         * 项目所属区域名称
         */
        private String projectRegionName;

        /**
         * 地址
         */
        private String address;

        /**
         * 地图坐标
         */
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

        /**
         * 地理位置类
         */
        public static class Loc {
            /** 经度 **/
            private double longitude;

            /** 纬度 **/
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
    public static class JumpConfig{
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