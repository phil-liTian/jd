package com.jd.mallcoo.crm.mp.contract.response.dto.bonusstatement;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.util.List;

/**
 * @author zhongjianxian
 * @date 2023-03-13
 */
@ApiModel("结算单位Dto")
public class StatementUnitDTO {
    /**
     * 主键id
     */
    @ApiModelProperty("主键ID")
    private Long id;
    /**
     * 集团ID
     */
    @ApiModelProperty("集团ID")
    private Long groupId;
    /**
     * 项目ID
     */
    @ApiModelProperty("项目ID")
    private Long projectId;
    /**
     * 项目名称
     */
    @ApiModelProperty("项目名称")
    private String projectName;
    /**
     * 结算单位名称
     */
    @ApiModelProperty("结算单位名称")
    private String name;
    /**
     * 活动生产积分分摊比例
     */
    @ApiModelProperty("活动生产积分分摊比例")
    private BigDecimal rate;
    /**
     * 商户集合
     */
    @ApiModelProperty("商户集合")
    private List<Long> shopIds;

    /**
     * 结算单位类型 1|项目默认 2|结算单位
     */
    @ApiModelProperty("结算单位类型 1|项目默认 2|结算单位")
    private Integer unitType;
    /**
     * 修改人ID
     */
    @ApiModelProperty("结算单位类型 1|项目默认 2|结算单位")
    private Long updateId;
    /**
     * 创建时间
     */
    @ApiModelProperty("创建时间")
    private String createTime;
    /**
     * 修改时间
     */
    @ApiModelProperty("修改时间")
    private String updateTime;
    /**
     * 修改人
     */
    @ApiModelProperty("修改人")
    private String updater;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public BigDecimal getRate() {
        return rate;
    }

    public void setRate(BigDecimal rate) {
        this.rate = rate;
    }

    public List<Long> getShopIds() {
        return shopIds;
    }

    public void setShopIds(List<Long> shopIds) {
        this.shopIds = shopIds;
    }

    public Integer getUnitType() {
        return unitType;
    }

    public void setUnitType(Integer unitType) {
        this.unitType = unitType;
    }

    public Long getUpdateId() {
        return updateId;
    }

    public void setUpdateId(Long updateId) {
        this.updateId = updateId;
    }

    public String getCreateTime() {
        return createTime;
    }

    public void setCreateTime(String createTime) {
        this.createTime = createTime;
    }

    public String getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(String updateTime) {
        this.updateTime = updateTime;
    }

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }
}
