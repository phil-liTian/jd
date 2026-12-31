package com.jd.mallcoo.crm.mp.contract.request.bonusstatement;

import com.jd.mallcoo.crm.mp.contract.request.PageBaseRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * @author zhongjianxian
 * @date 2023-03-13
 */
@ApiModel
public class StatementUnitPageRequest extends PageBaseRequest {
    /**
     * 集团ID
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;
    /**
     * 积分池ID，项目层不传该字段
     */
    @ApiModelProperty(value = "积分池ID，项目层不传该字段")
    private Long bonusPoolId;
    /**
     * 项目ID，注：传值时默认为项目层，否则为集团层
     */
    @ApiModelProperty(value = "项目ID，该字段有值时，不使用积分池ID")
    private Long projectId;
    /**
     * 结算单位名称
     */
    @ApiModelProperty(value = "结算单位名称")
    private String name;
    /**
     * 商户ID
     */
    @ApiModelProperty(value = "商户ID")
    private Long shopId;
    /**
     * 不传或者传0表示全部结算单位， 1|项目默认结算单位 2|自定义结算单位
     */
    @ApiModelProperty(value = "不传或者传0表示全部结算单位， 1|项目默认结算单位 2|自定义结算单位")
    private Integer unitType;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public Integer getUnitType() {
        return unitType;
    }

    public void setUnitType(Integer unitType) {
        this.unitType = unitType;
    }
}
