package com.jd.mallcoo.crm.mp.contract.response.dto;

import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.ShopSimple;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2022-10-18
 */
@ApiModel
public class ProjectShopSimpleDTO {
    /**
     * 项目Id
     */
    @ApiModelProperty("项目Id")
    private Long projectId;

    /**
     * 项目名称
     */
    @ApiModelProperty("项目名称")
    private String projectName;

    /**
     * 商户列表
     */
    @ApiModelProperty("商户列表")
    private List<ShopSimple> shops;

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

    public List<ShopSimple> getShops() {
        return shops;
    }

    public void setShops(List<ShopSimple> shops) {
        this.shops = shops;
    }
}
