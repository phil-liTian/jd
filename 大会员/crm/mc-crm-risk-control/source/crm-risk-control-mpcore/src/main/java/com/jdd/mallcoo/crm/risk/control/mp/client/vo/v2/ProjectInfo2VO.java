package com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * crm 2.0 接口返回的项目
 *
 * @author yuanchengman
 * @date 2020-12-17
 */
public class ProjectInfo2VO {
    @JsonProperty("ID")
    private Long id;

    @JsonProperty("GroupID")
    private Long groupId;

    @JsonProperty("GroupName")
    private String groupName;

    @JsonProperty("SubGroupID")
    private Long subGroupId;

    @JsonProperty("SubGroupName")
    private String subGroupName;

    @JsonProperty("ENName")
    private String enName;

    @JsonProperty("Name")
    private String name;

    @JsonProperty("Status")
    private Integer status;

    @JsonProperty("CreateTime")
    private String createTime;

    @JsonProperty("UpdateTime")
    private String updateTime;

    @JsonProperty("Address")
    private String address;

    @JsonProperty("City")
    private String city;

    @JsonProperty("Creator")
    private String creator;

    @JsonProperty("Updator")
    private String updator;

    public void setId(Long id) {
        this.id = id;
    }

    public Long getId() {
        return this.id;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getGroupId() {
        return this.groupId;
    }

    public void setGroupName(String groupName) {
        this.groupName = groupName;
    }

    public String getGroupName() {
        return this.groupName;
    }

    public void setSubGroupId(Long subGroupId) {
        this.subGroupId = subGroupId;
    }

    public Long getSubGroupId() {
        return this.subGroupId;
    }

    public void setSubGroupName(String subGroupName) {
        this.subGroupName = subGroupName;
    }

    public String getSubGroupName() {
        return this.subGroupName;
    }

    public void setENName(String eNName) {
        this.enName = eNName;
    }

    public String getENName() {
        return this.enName;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getName() {
        return this.name;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getStatus() {
        return this.status;
    }

    public void setCreateTime(String createTime) {
        this.createTime = createTime;
    }

    public String getCreateTime() {
        return this.createTime;
    }

    public void setUpdateTime(String updateTime) {
        this.updateTime = updateTime;
    }

    public String getUpdateTime() {
        return this.updateTime;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getAddress() {
        return this.address;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public String getCity() {
        return this.city;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public String getCreator() {
        return this.creator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public String getUpdator() {
        return this.updator;
    }
}
