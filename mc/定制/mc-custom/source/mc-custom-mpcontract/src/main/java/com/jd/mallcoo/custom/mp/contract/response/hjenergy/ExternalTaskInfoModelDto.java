package com.jd.mallcoo.custom.mp.contract.response.hjenergy;

import io.swagger.annotations.ApiModelProperty;

public class ExternalTaskInfoModelDto {
    @ApiModelProperty(value = "ID")
    private Long id;

    @ApiModelProperty(value = "名称")
    private String name;

    /**
     * 打卡点状态
     * TaskStatusEnum
     * 1:启用
     * 2:禁用
     * 3:删除
     */
    @ApiModelProperty(value = "打卡点状态，TaskStatusEnum 1:启用 2:禁用 3:删除")
    private Integer status;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
