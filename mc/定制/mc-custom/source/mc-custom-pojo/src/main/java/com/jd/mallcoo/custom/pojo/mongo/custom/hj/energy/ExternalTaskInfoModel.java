package com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 任务关联外部
 */
public class ExternalTaskInfoModel {
    @Field(value = "Id")
    private Long id;
    @Field(value = "Name")
    private String name;
    /**
     * 状态
     * TaskStatusEnum
     * 1:启用
     * 2:禁用
     * 3:删除
     */
    @Field(value = "Status")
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
