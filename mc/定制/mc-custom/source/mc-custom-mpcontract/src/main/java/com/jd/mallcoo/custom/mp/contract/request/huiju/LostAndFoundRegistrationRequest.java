package com.jd.mallcoo.custom.mp.contract.request.huiju;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.dto.huiju.ServiceRegisterRecordParameterDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDate;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-04-20
 */
public class LostAndFoundRegistrationRequest extends BaseMallIDRequest {
    @ApiModelProperty(value = "ID",name = "ID")
    @JsonProperty("ID")
    private long id;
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
     * 手机号
     */
    @ApiModelProperty(value = "联系人手机号",name = "Mobile")
    @JsonProperty("UserId")
    private long userId;
    /**
     * 用户名
     */
    @ApiModelProperty(value = "联系人用户名",name = "UserName")
    @JsonProperty("UserName")
    private String  userName;

    //region

    /**
     * 领取人
     */
    @ApiModelProperty(value = "领取人",name = "Recipient")
    @JsonProperty("Recipient")
    private  String recipient;

    /**
     * 领取人ID
     */
    @ApiModelProperty(value = "领取人ID",name = "RecipientId")
    @JsonProperty("RecipientId")
    private long recipientId;

    /**
     * 领取人手机号
     */
    @ApiModelProperty(value = "领取人手机号",name = "RecipientMobile")
    @JsonProperty("RecipientMobile")
    private  String RecipientMobile;

    /**
     * 招领状态
     * -2：已销毁
     * -1：已移交
     * 0：无意义
     * 1：未领取
     * 2:已领取
     */
    @ApiModelProperty(value = "招领状态（-2：已销毁，-1：已移交，0：无意义，1：未领取，2:已领取）",name = "RecruitmentStatus")
    @JsonProperty("RecruitmentStatus")
    private  int recruitmentStatus;

    @ApiModelProperty(value = "上传图片",name = "uploadImg")
    @JsonProperty("photos")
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

    public String getRecipient() {
        return recipient;
    }

    public void setRecipient(String recipient) {
        this.recipient = recipient;
    }

    public long getRecipientId() {
        return recipientId;
    }

    public void setRecipientId(long recipientId) {
        this.recipientId = recipientId;
    }

    public String getRecipientMobile() {
        return RecipientMobile;
    }

    public void setRecipientMobile(String recipientMobile) {
        RecipientMobile = recipientMobile;
    }

    public int getRecruitmentStatus() {
        return recruitmentStatus;
    }

    public void setRecruitmentStatus(int recruitmentStatus) {
        this.recruitmentStatus = recruitmentStatus;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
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

    @Override
    public String validate() {
        if(photos!=null&&photos.size()>3){
            return "最多上传3张图片";
        }
        return super.validate();
    }
}
