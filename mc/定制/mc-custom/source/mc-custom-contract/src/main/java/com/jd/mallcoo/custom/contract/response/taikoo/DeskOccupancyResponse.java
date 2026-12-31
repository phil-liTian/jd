package com.jd.mallcoo.custom.contract.response.taikoo;

import io.swagger.annotations.ApiModelProperty;

/**
 * 桌位占用情况响应
 */
public class DeskOccupancyResponse {

    @ApiModelProperty(value = "桌位ID")
    private Long id;

    @ApiModelProperty(value = "桌号分类")
    private String cateName;

    @ApiModelProperty(value = "桌号名称")
    private String title;

    @ApiModelProperty(value = "状态")
    private String status;

    @ApiModelProperty(value = "状态中文描述")
    private String statusStr;

    @ApiModelProperty(value = "可坐人数")
    private Integer people;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getCateName() {
        return cateName;
    }

    public void setCateName(String cateName) {
        this.cateName = cateName;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    public String getStatusStr() {
        return statusStr;
    }

    public void setStatusStr(String statusStr) {
        this.statusStr = statusStr;
    }

    public Integer getPeople() {
        return people;
    }

    public void setPeople(Integer people) {
        this.people = people;
    }
}