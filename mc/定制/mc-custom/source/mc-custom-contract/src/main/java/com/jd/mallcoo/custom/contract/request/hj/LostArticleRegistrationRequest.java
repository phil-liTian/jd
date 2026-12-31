package com.jd.mallcoo.custom.contract.request.hj;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.dto.hj.ServiceRegisterRecordParameterDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDate;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-04-14
 */
public class LostArticleRegistrationRequest extends BaseMallIDRequest {
    /**
     * 类别ID
     */
    @ApiModelProperty(value = "类别ID",name = "CategoryId")
    @JsonProperty("CategoryId")
    private String categoryId;
    /**
     * 地址
     * 失物地址
     */
    @ApiModelProperty(value = "失物地址",name = "Address")
    @JsonProperty("Address")
    private String address;
    /**
     * 时间
     * 丢失时间
     * 拾捡时间
     */
    @ApiModelProperty(value = "丢失时间",name = "Time")
    @JsonProperty("Time")
    @JsonFormat(pattern = "yyyy-MM-dd",timezone = "GMT+8")
    private LocalDate time;
    /**
     * 物品描述
     */
    @ApiModelProperty(value = "物品描述",name = "Desc")
    @JsonProperty("Desc")
    private  String desc;

    /**
     * 手机号
     */
    @ApiModelProperty(value = "联系人手机号",name = "Mobile")
    @JsonProperty("Mobile")
    private String mobile;
    /**
     * 用户名
     */
    @ApiModelProperty(value = "联系人用户名",name = "UserName")
    @JsonProperty("UserName")
    private String  userName;
    /**
     * 图片
     */
    @ApiModelProperty(value = "图片",name="Photos")
    @JsonProperty(value = "Photos")
    private List<String> photos;

    /**
     * 属性
     */
    @JsonProperty(value = "Parameters")
    @ApiModelProperty(value = "属性",name="Parameters")
    private List<ServiceRegisterRecordParameterDto> parameters;

    public List<ServiceRegisterRecordParameterDto> getParameters() {
        return parameters;
    }

    public void setParameters(List<ServiceRegisterRecordParameterDto> parameters) {
        this.parameters = parameters;
    }

    public List<String> getPhotos() {
        return photos;
    }

    public void setPhotos(List<String> photos) {
        this.photos = photos;
    }

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public LocalDate getTime() {
        return time;
    }

    public void setTime(LocalDate time) {
        this.time = time;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }
}
