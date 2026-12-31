package com.jd.mallcoo.sms.center.service.core.client.pmsapi.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2024-03-12
 */
@ApiModel("运营信息详情信息")
public class MallOperateInfoDetailDTO {
        @ApiModelProperty("主键id")
        private Integer id;

        @ApiModelProperty("商场ID")
        private Long mallId;

        @ApiModelProperty("商场名称")
        private String mallName;

        @ApiModelProperty("运营区域ID")
        private Integer optAreaId;

        @ApiModelProperty("运营区域")
        private String optArea;

        @ApiModelProperty("运营城市片区ID")
        private Integer optAreaCityId;

        @ApiModelProperty("运营城市片区")
        private String optAreaCity;

        @ApiModelProperty("签约区域ID")
        private Integer signAreaId;

        @ApiModelProperty("签约区域")
        private String signArea;

        @ApiModelProperty("签约城市片区ID")
        private Integer signAreaCityId;

        @ApiModelProperty("签约城市片区")
        private String signAreaCity;

        @ApiModelProperty("项目分级ID")
        private Integer projectTypeId;

        @ApiModelProperty("项目分级")
        private String projectType;

        @ApiModelProperty("项目能级ID")
        private Integer projectLevelId;

        @ApiModelProperty("项目能级")
        private String projectLevel;

        /**
         * 项目经理id
         */
        @ApiModelProperty("项目经理id")
        private Integer projectManagerId;
        /**
         * 项目经理
         */
        @ApiModelProperty("项目经理")
        private String projectManager;
        /**
         * 项目经理名称
         */
        @ApiModelProperty("项目经理名称")
        private String projectManagerName;
        /**
         * 项目经理邮箱
         */
        @ApiModelProperty("项目经理邮箱")
        private String projectManagerEmail;
        /**
         * 项目经理手机号
         */
        @ApiModelProperty("项目经理手机号")
        private String projectManagerMobile;
        /**
         * 客户经理 => 运营经理
         */
        @ApiModelProperty("运营经理")
        private String custManager;

        /**
         * 客户经理id=> 运营经理id
         */
        @ApiModelProperty("运营经理id")
        private Integer custManagerId;

        /**
         * 客户经理=> 运营经理名称
         */
        @ApiModelProperty("运营经理名称")
        private String custManagerName;
        /**
         * 运营经理邮箱
         */
        @ApiModelProperty("运营经理邮箱")
        private String custManagerEmail;
        /**
         * 运营经理手机号
         */
        @ApiModelProperty("运营经理手机号")
        private String custManagerMobile;
        /**
         * 商务经理id
         */
        @ApiModelProperty("商务经理id")
        private Integer bizManagerId;
        /**
         * 商务经理
         */
        @ApiModelProperty("商务经理")
        private String bizManager;
        /**
         * 商务经理名称
         */
        @ApiModelProperty("商务经理名称")
        private String bizManagerName;
        /**
         * 商务经理邮箱
         */
        @ApiModelProperty("商务经理邮箱")
        private String bizManagerEmail;
        /**
         * 商务经理手机号
         */
        @ApiModelProperty("商务经理手机号")
        private String bizManagerMobile;

        @ApiModelProperty("客户负责人")
        private String managerName;

        @ApiModelProperty("负责人职位")
        private String managerPosition;

        @ApiModelProperty("负责人电话")
        private String managerPhone;

        @ApiModelProperty("负责人邮箱")
        private String managerEmail;

        @ApiModelProperty("客户对接人")
        private String connectorName;

        @ApiModelProperty("对接人职位")
        private String connectorPosition;

        @ApiModelProperty("对接人电话")
        private String connectorPhone;

        @ApiModelProperty("对接人邮箱")
        private String connectorEmail;

        /**
         * 流失情况
         * 1-未流失 2-已流失 3-潜在流失
         */
        @ApiModelProperty("流失情况")
        private Integer lossStatus;

        @ApiModelProperty("商场面积")
        private BigDecimal mallArea;

        @ApiModelProperty("开业时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
        private LocalDateTime mallOpenTime;

        @ApiModelProperty("服务到期时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
        private LocalDateTime mallEndTime;

        @ApiModelProperty("流失时间")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
        private LocalDateTime lossTime;

        @ApiModelProperty("流失原因")
        private String lossReason;

        /**
         * 流失分类ID
         * 1: "被收购",
         * 2: "倒闭",
         * 3: "更换供应商",
         * 4: "经营问题",
         * 5: "未知原因",
         * 6: "项目夭折",
         * 8: "资金断裂",
         * 9: "自建平台",
         * 0: "其他",
         */
        @ApiModelProperty("流失原因分类")
        private Integer lossTypeId;

        @ApiModelProperty("流失原因分类")
        private String lossType;

        @ApiModelProperty("第三方供应商")
        private String thirdSupplier;

        @ApiModelProperty("项目类型一级分类id")
        private Integer itemTypePrimaryId;

        /**
         * 项目类型一级分类
         * * 实体商业
         * * 平台
         * * 虚拟
         * * 其他
         */
        @ApiModelProperty("项目类型一级分类")
        private String itemTypePrimary;

        @ApiModelProperty("项目类型二级分类id")
        private Integer itemTypeSecondId;

        /**
         * 项目类型二级分类
         * 目前只有实体商业会有二级分类：购物中心，百货，奥特莱斯，专业市场，商超
         */
        @ApiModelProperty("项目类型二级分类")
        private String itemTypeSecond;

        public Integer getId() {
            return id;
        }

        public void setId(Integer id) {
            this.id = id;
        }

        public Long getMallId() {
            return mallId;
        }

        public void setMallId(Long mallId) {
            this.mallId = mallId;
        }

        public String getMallName() {
            return mallName;
        }

        public void setMallName(String mallName) {
            this.mallName = mallName;
        }

        public Integer getOptAreaId() {
            return optAreaId;
        }

        public void setOptAreaId(Integer optAreaId) {
            this.optAreaId = optAreaId;
        }

        public String getOptArea() {
            return optArea;
        }

        public void setOptArea(String optArea) {
            this.optArea = optArea;
        }

        public Integer getOptAreaCityId() {
            return optAreaCityId;
        }

        public void setOptAreaCityId(Integer optAreaCityId) {
            this.optAreaCityId = optAreaCityId;
        }

        public String getOptAreaCity() {
            return optAreaCity;
        }

        public void setOptAreaCity(String optAreaCity) {
            this.optAreaCity = optAreaCity;
        }

        public Integer getSignAreaId() {
            return signAreaId;
        }

        public void setSignAreaId(Integer signAreaId) {
            this.signAreaId = signAreaId;
        }

        public String getSignArea() {
            return signArea;
        }

        public void setSignArea(String signArea) {
            this.signArea = signArea;
        }

        public Integer getSignAreaCityId() {
            return signAreaCityId;
        }

        public void setSignAreaCityId(Integer signAreaCityId) {
            this.signAreaCityId = signAreaCityId;
        }

        public String getSignAreaCity() {
            return signAreaCity;
        }

        public void setSignAreaCity(String signAreaCity) {
            this.signAreaCity = signAreaCity;
        }

        public Integer getProjectTypeId() {
            return projectTypeId;
        }

        public void setProjectTypeId(Integer projectTypeId) {
            this.projectTypeId = projectTypeId;
        }

        public String getProjectType() {
            return projectType;
        }

        public void setProjectType(String projectType) {
            this.projectType = projectType;
        }

        public Integer getProjectLevelId() {
            return projectLevelId;
        }

        public void setProjectLevelId(Integer projectLevelId) {
            this.projectLevelId = projectLevelId;
        }

        public String getProjectLevel() {
            return projectLevel;
        }

        public void setProjectLevel(String projectLevel) {
            this.projectLevel = projectLevel;
        }

        public Integer getProjectManagerId() {
            return projectManagerId;
        }

        public void setProjectManagerId(Integer projectManagerId) {
            this.projectManagerId = projectManagerId;
        }

        public String getProjectManager() {
            return projectManager;
        }

        public void setProjectManager(String projectManager) {
            this.projectManager = projectManager;
        }

        public String getProjectManagerName() {
            return projectManagerName;
        }

        public void setProjectManagerName(String projectManagerName) {
            this.projectManagerName = projectManagerName;
        }

        public String getProjectManagerEmail() {
            return projectManagerEmail;
        }

        public void setProjectManagerEmail(String projectManagerEmail) {
            this.projectManagerEmail = projectManagerEmail;
        }

        public String getProjectManagerMobile() {
            return projectManagerMobile;
        }

        public void setProjectManagerMobile(String projectManagerMobile) {
            this.projectManagerMobile = projectManagerMobile;
        }

        public String getCustManager() {
            return custManager;
        }

        public void setCustManager(String custManager) {
            this.custManager = custManager;
        }

        public Integer getCustManagerId() {
            return custManagerId;
        }

        public void setCustManagerId(Integer custManagerId) {
            this.custManagerId = custManagerId;
        }

        public String getCustManagerName() {
            return custManagerName;
        }

        public void setCustManagerName(String custManagerName) {
            this.custManagerName = custManagerName;
        }

        public String getCustManagerEmail() {
            return custManagerEmail;
        }

        public void setCustManagerEmail(String custManagerEmail) {
            this.custManagerEmail = custManagerEmail;
        }

        public String getCustManagerMobile() {
            return custManagerMobile;
        }

        public void setCustManagerMobile(String custManagerMobile) {
            this.custManagerMobile = custManagerMobile;
        }

        public Integer getBizManagerId() {
            return bizManagerId;
        }

        public void setBizManagerId(Integer bizManagerId) {
            this.bizManagerId = bizManagerId;
        }

        public String getBizManager() {
            return bizManager;
        }

        public void setBizManager(String bizManager) {
            this.bizManager = bizManager;
        }

        public String getBizManagerName() {
            return bizManagerName;
        }

        public void setBizManagerName(String bizManagerName) {
            this.bizManagerName = bizManagerName;
        }

        public String getBizManagerEmail() {
            return bizManagerEmail;
        }

        public void setBizManagerEmail(String bizManagerEmail) {
            this.bizManagerEmail = bizManagerEmail;
        }

        public String getBizManagerMobile() {
            return bizManagerMobile;
        }

        public void setBizManagerMobile(String bizManagerMobile) {
            this.bizManagerMobile = bizManagerMobile;
        }

        public String getManagerName() {
            return managerName;
        }

        public void setManagerName(String managerName) {
            this.managerName = managerName;
        }

        public String getManagerPosition() {
            return managerPosition;
        }

        public void setManagerPosition(String managerPosition) {
            this.managerPosition = managerPosition;
        }

        public String getManagerPhone() {
            return managerPhone;
        }

        public void setManagerPhone(String managerPhone) {
            this.managerPhone = managerPhone;
        }

        public String getManagerEmail() {
            return managerEmail;
        }

        public void setManagerEmail(String managerEmail) {
            this.managerEmail = managerEmail;
        }

        public String getConnectorName() {
            return connectorName;
        }

        public void setConnectorName(String connectorName) {
            this.connectorName = connectorName;
        }

        public String getConnectorPosition() {
            return connectorPosition;
        }

        public void setConnectorPosition(String connectorPosition) {
            this.connectorPosition = connectorPosition;
        }

        public String getConnectorPhone() {
            return connectorPhone;
        }

        public void setConnectorPhone(String connectorPhone) {
            this.connectorPhone = connectorPhone;
        }

        public String getConnectorEmail() {
            return connectorEmail;
        }

        public void setConnectorEmail(String connectorEmail) {
            this.connectorEmail = connectorEmail;
        }

        public Integer getLossStatus() {
            return lossStatus;
        }

        public void setLossStatus(Integer lossStatus) {
            this.lossStatus = lossStatus;
        }

        public BigDecimal getMallArea() {
            return mallArea;
        }

        public void setMallArea(BigDecimal mallArea) {
            this.mallArea = mallArea;
        }

        public LocalDateTime getMallOpenTime() {
            return mallOpenTime;
        }

        public void setMallOpenTime(LocalDateTime mallOpenTime) {
            this.mallOpenTime = mallOpenTime;
        }

        public LocalDateTime getMallEndTime() {
            return mallEndTime;
        }

        public void setMallEndTime(LocalDateTime mallEndTime) {
            this.mallEndTime = mallEndTime;
        }

        public LocalDateTime getLossTime() {
            return lossTime;
        }

        public void setLossTime(LocalDateTime lossTime) {
            this.lossTime = lossTime;
        }

        public String getLossReason() {
            return lossReason;
        }

        public void setLossReason(String lossReason) {
            this.lossReason = lossReason;
        }

        public Integer getLossTypeId() {
            return lossTypeId;
        }

        public void setLossTypeId(Integer lossTypeId) {
            this.lossTypeId = lossTypeId;
        }

        public String getLossType() {
            return lossType;
        }

        public void setLossType(String lossType) {
            this.lossType = lossType;
        }

        public String getThirdSupplier() {
            return thirdSupplier;
        }

        public void setThirdSupplier(String thirdSupplier) {
            this.thirdSupplier = thirdSupplier;
        }

        public Integer getItemTypePrimaryId() {
            return itemTypePrimaryId;
        }

        public void setItemTypePrimaryId(Integer itemTypePrimaryId) {
            this.itemTypePrimaryId = itemTypePrimaryId;
        }

        public String getItemTypePrimary() {
            return itemTypePrimary;
        }

        public void setItemTypePrimary(String itemTypePrimary) {
            this.itemTypePrimary = itemTypePrimary;
        }

        public Integer getItemTypeSecondId() {
            return itemTypeSecondId;
        }

        public void setItemTypeSecondId(Integer itemTypeSecondId) {
            this.itemTypeSecondId = itemTypeSecondId;
        }

        public String getItemTypeSecond() {
            return itemTypeSecond;
        }

        public void setItemTypeSecond(String itemTypeSecond) {
            this.itemTypeSecond = itemTypeSecond;
        }
    }
