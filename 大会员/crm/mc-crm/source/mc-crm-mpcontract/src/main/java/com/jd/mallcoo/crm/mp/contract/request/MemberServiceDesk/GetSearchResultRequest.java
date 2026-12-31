package com.jd.mallcoo.crm.mp.contract.request.MemberServiceDesk;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 客服台查询入参DTO
 *
 * @author wangchongfei
 * @date 2024/04/24 10:35
 */
@ApiModel(value = "客服台查询入参DTO")
public class GetSearchResultRequest {
    /**
     * 集团id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;

    /**
     * 项目id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "项目id", required = true)
    private Long projectId;

    @NotNull
    @Min(0)
    @ApiModelProperty(value = "类型", required = true)
    private int type;

    @NotNull
    @ApiModelProperty(value = "搜索关键字", required = true)
    private String key;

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

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public String getKey() {
        return key;
    }

    public void setKey(String key) {
        this.key = key;
    }
}
