package com.jd.mallcoo.custom.mp.contract.dto.huiju;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseEntityDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDate;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-04-12
 */
@ApiModel(value = "失物/拾捡登记记录")
public class LostArticleRegistrationRecordDto extends BaseEntityDto {
    /**
     * 订单编号
     */
    @ApiModelProperty(value = "订单编号",name="OrderNo")
    @JsonProperty("OrderNo")
    private String orderNo;
    /**
     * 1：客服台失物招领
     * 2：失物登记
     *项目类型
     */
    @ApiModelProperty(value = "项目类型（1：客服台失物招领，2：失物登记）",name="ProjectType")
    @JsonProperty("ProjectType")
    private  int projectType;
    /**
     * 类别ID
     */
    @ApiModelProperty(value = "类别ID",name="CategoryId")
    @JsonProperty("CategoryId")
    private String categoryId;
    /**
     * 类别名称
     */
    @ApiModelProperty(value = "类别名称",name="CategoryName")
    @JsonProperty("CategoryName")
    private String categoryName;
    //region 物品详细
    /**
     * 地址
     * 失物地址
     * 拾捡地址
     */
    @ApiModelProperty(value = "地址(失物地址,拾捡地址)",name="Address")
    @JsonProperty("Address")
    private String address;
    /**
     * 时间
     * 丢失时间
     * 拾捡时间
     */
    @ApiModelProperty(value = "时间(丢失时间,拾捡时间)",name="Time")
    @JsonProperty("Time")
    private LocalDate time;
    /**
     * 物品描述
     */
    @ApiModelProperty(value = "物品描述",name="Desc")
    @JsonProperty("Desc")
    private  String desc;
    //endregion
    //region 用户信息
    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号",name="Mobile")
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 用户ID
     */
    @ApiModelProperty(value = "用户ID",name="UserId")
    @JsonProperty("UserId")
    private long userId;
    /**
     * 用户名
     */
    @ApiModelProperty(value = "用户名",name="UserName")
    @JsonProperty("UserName")
    private String  userName;
    //endregion

    //region  登记信息
    /**
     * 登记人
     */
    @ApiModelProperty(value = "用户名",name="Registrant")
    @JsonProperty("Registrant")
    private String  registrant;
    /**
     * 登记状态
     * 0：无意义
     * 1：已登记
     */
    @ApiModelProperty(value = "登记状态(0：无意义,1：已登记)",name="RegistrationStatus")
    @JsonProperty("RegistrationStatus")
    private int registrationStatus;
    //endregion

    //region 招领信息
    /**
     * 招领状态
     * -2：已销毁
     * -1：已移交
     * 0：无意义
     * 1：未领取
     * 2:已领取
     */
    @ApiModelProperty(value = "登记状态(-2：已销毁,-1：已移交,0：无意义,1：未领取,2:已领取)",name="RecruitmentStatus")
    @JsonProperty("RecruitmentStatus")
    private  int recruitmentStatus;
    //endregion

    //region 失物信息
    /**
     * 失物状态
     * -1:未找到
     * 0：无意义
     * 1:已找到
     */
    @ApiModelProperty(value = "失物状态( -1:未找到,0：无意义,1:已找到)",name="LostArticleStatus")
    @JsonProperty("LostArticleStatus")
    private  int lostArticleStatus;
    //endregion
    //region  订单状态
    /**
     * 下单状态
     * 0：无意义
     * 1:正常
     * 2：已关闭
     */
    @ApiModelProperty(value = "下单状态( 0：无意义,1:正常,2：已关闭)",name="OrderStatus")
    @JsonProperty("OrderStatus")
    private  int orderStatus;
    //endregion

    /**
     * 失物对应的拾捡订单号
     * 不必填
     */
    @ApiModelProperty(value = "失物对应的拾捡订单号(不必填)",name="RecruitmentOrderNo")
    @JsonProperty("RecruitmentOrderNo")
    private  String RecruitmentOrderNo;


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
     * 图片
     */
    @JsonProperty(value = "photos")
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

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public int getProjectType() {
        return projectType;
    }

    public void setProjectType(int projectType) {
        this.projectType = projectType;
    }

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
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

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getRegistrant() {
        return registrant;
    }

    public void setRegistrant(String registrant) {
        this.registrant = registrant;
    }

    public int getRegistrationStatus() {
        return registrationStatus;
    }

    public void setRegistrationStatus(int registrationStatus) {
        this.registrationStatus = registrationStatus;
    }

    public int getRecruitmentStatus() {
        return recruitmentStatus;
    }

    public void setRecruitmentStatus(int recruitmentStatus) {
        this.recruitmentStatus = recruitmentStatus;
    }

    public int getLostArticleStatus() {
        return lostArticleStatus;
    }

    public void setLostArticleStatus(int lostArticleStatus) {
        this.lostArticleStatus = lostArticleStatus;
    }

    public int getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(int orderStatus) {
        this.orderStatus = orderStatus;
    }

    public String getRecruitmentOrderNo() {
        return RecruitmentOrderNo;
    }

    public void setRecruitmentOrderNo(String recruitmentOrderNo) {
        RecruitmentOrderNo = recruitmentOrderNo;
    }
}
