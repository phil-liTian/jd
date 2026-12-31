package com.jd.mallcoo.crm.mp.contract.request.BonusPool;

import com.jd.mallcoo.crm.mp.contract.request.PageBaseRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * 积分池列表分页接口入参
 *
 * @author gelian
 * @date 2020/9/2 16:24
 */
@ApiModel(value = "积分池列表分页接口入参")
public class GetBonusPoolPageRequest extends PageBaseRequest{

    /**
     * 集团id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;

    /**
     * 包含项目Id
     */
    @Min(1)
    @ApiModelProperty(value = "集团id", required = false)
    private Long projectId;

    /**
     * 积分池名称
     */
    @ApiModelProperty(value = "积分池名称", required = false)
    private String name;

    public Long getGroupId() {
        return this.groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public String getName() {
        return this.name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Long getProjectId() {
        return this.projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }
}
