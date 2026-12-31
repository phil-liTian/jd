package com.jd.mallcoo.custom.pojo.mongo.custom.hj;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;
import org.springframework.util.CollectionUtils;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 失物登录记录
 * @author liuxiaoqing45
 * @date 2022-04-11
 */
@Document(collection = "HJLostArticleRegistrationRecord")
public class HJLostArticleRegistrationRecord extends BaseIDEntity {
    /**
     * 订单编号
     */
    @Field(value = "OrderNo")
    private String orderNo;
    /**
     * 1：客服台失物招领
     * 2：失物登记
     * 项目类型
     */
    @Field(value = "ProjectType")
    private int projectType;

    /**
     * 类别ID
     */
    @Field(value = "CategoryId")
    private String categoryId;
    /**
     * 类别名称
     */
    @Field(value = "CategoryName")
    private String categoryName;
    //region 物品详细
    /**
     * 地址
     * 失物地址
     * 拾捡地址
     */
    @Field(value = "Address")
    private String address;
    /**
     * 时间
     * 丢失时间
     * 拾捡时间
     */
    @Field(value = "Time")
    private LocalDate time;
    /**
     * 物品描述
     */
    @Field(value = "Desc")
    private String desc;
    //endregion
    //region 用户信息
    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 用户ID
     */
    @Field(value = "UserId")
    private long userId;
    /**
     * 用户名
     */
    @Field(value = "UserName")
    private String userName;
    //endregion

    //region  登记信息
    /**
     * 登记人
     */
    @Field(value = "Registrant")
    private String registrant;
    /**
     * 登记状态
     * 0：无意义
     * 1：已登记
     */
    @Field(value = "RegistrationStatus")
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
    @Field(value = "RecruitmentStatus")
    private int recruitmentStatus;
    //endregion

    //region 失物信息
    /**
     * 失物状态
     * -1:未找到
     * 0：无意义
     * 1:已找到
     */
    @Field(value = "LostArticleStatus")
    private int lostArticleStatus;
    //endregion
    //region  订单状态
    /**
     * 下单状态
     * -2：管理员取消
     * -1：已取消
     * 0：无意义
     * 1:正常
     * 2：已关闭
     */
    @Field(value = "OrderStatus")
    private int orderStatus;
    /**
     * 领取时间
     */
    @Field(value = "ReceivingTime")
    private LocalDateTime receivingTime;
    //endregion

    /**
     * 失物对应的拾捡订单号
     * 不必填
     */
    @Field(value = "RecruitmentOrderNo")
    private String recruitmentOrderNo;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;

    //region
    /**
     * 领取人
     */
    @Field(value = "Recipient")
    private String recipient;

    /**
     * 领取人ID
     */
    @Field(value = "RecipientId")
    private long recipientId;

    /**
     * 领取人手机号
     */
    @Field(value = "RecipientMobile")
    private String recipientMobile;
    //endregion
    /**
     * 图片
     */
    @Field(value = "Photos")
    private List<String> photos;
    /**
     * 属性
     */
    @Field(value = "Parameters")
    private List<HJServiceRegisterRecordParameter> parameters;
    /**
     * 参数编码
     */
    @Field(value = "ParameterCode")
    private String  parameterCode;

    public String splitParameterCode() {
        if(CollectionUtils.isEmpty(this.parameters)){
            return  "";
        }
        var code="";
        for (var parameter: this.parameters) {
            var fieldValue=parameter.getFieldValue();
            if(parameter.getFieldType()==3){
                if(parameter.getFieldValue().equals("其他")){
                    fieldValue+=":"+parameter.getRemarks();
                }
            }
            code+=fieldValue+";";
        }
        int lastIndex = code.lastIndexOf(";");
        if(lastIndex>-1){
            return   code.substring(0, lastIndex);
        }
        return  code;
    }
    public String getParameterCode() {
        return parameterCode;
    }

    public void setParameterCode(String parameterCode) {
        this.parameterCode = parameterCode;
    }

    public List<HJServiceRegisterRecordParameter> getParameters() {
        return parameters;
    }

    public void setParameters(List<HJServiceRegisterRecordParameter> parameters) {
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
        return recipientMobile;
    }

    public void setRecipientMobile(String recipientMobile) {
        this.recipientMobile = recipientMobile;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }

    public LocalDateTime getReceivingTime() {
        return receivingTime;
    }

    public void setReceivingTime(LocalDateTime receivingTime) {
        this.receivingTime = receivingTime;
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
        return recruitmentOrderNo;
    }

    public void setRecruitmentOrderNo(String recruitmentOrderNo) {
        this.recruitmentOrderNo = recruitmentOrderNo;
    }
}
