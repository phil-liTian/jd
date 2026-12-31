package com.jd.mallcoo.crm.mp.contract.request.bonusstatement;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @author zhongjianxian
 * @date 2023-03-14
 */
@ApiModel("保存结算单元")
public class StatementUnitSaveRequest {
    /**
     * 主键id
     */
    private Long id;
    /**
     * 集团ID
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团ID", required = true)
    private Long groupId;
    /**
     * 项目ID
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "项目ID", required = true)
    private Long projectId;
    /**
     * 结算单位名称
     */
    @NotBlank
    @ApiModelProperty(value = "结算单位名称", required = true)
    private String name;
    /**
     * 商户ID集合
     */
    @NotEmpty
    @ApiModelProperty(value = "商户ID集合", required = true)
    private List<Long> shopIds;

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

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public List<Long> getShopIds() {
        return shopIds;
    }

    public void setShopIds(List<Long> shopIds) {
        this.shopIds = shopIds;
    }
}
