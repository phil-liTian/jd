package com.jd.mallcoo.custom.mp.contract.dto.huiju;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

/**
 * @author liuxiaoqing45
 * @date 2022-08-17
 */
public class ExportLostAndFoundRecordDto {
    /**
     * 订单编号
     */
    @ExcelAttribute(order =0,headerName = "订单编号")
    @ExcelProperty(value = "订单编号")
    private String orderNo;
    /**
     * 1：客服台失物招领
     * 2：失物登记
     *项目类型
     */
    @ExcelAttribute(order =1,headerName = "项目类型")
    @ExcelIgnore
    private  int projectType;

    @ExcelProperty(value = "项目类型")
    private String projectTypeStr;

    public String getProjectTypeStr() {
        return projectTypeStr;
    }

    /**
     * 类别名称
     */
    @ExcelProperty(value = "物品名称")
    @ExcelAttribute(order =2,headerName = "物品名称")
    private String categoryName;
    /**
     * 类别名称
     */
    @ExcelProperty(value = "物品描述")
    @ExcelAttribute(order =3,headerName = "物品描述")
    private  String desc;
    /**
     * 时间
     * 丢失时间
     * 拾捡时间
     */
    @ExcelIgnore
    @ExcelAttribute(order =4,headerName = "捡拾日期",dateTimeFormatString = "yyyy-MM-dd")
    @JsonFormat(pattern = "yyyy-MM-dd")
    private LocalDate time;


    @ExcelProperty(value = "捡拾日期")
    private String timeStr;

    public String getTimeStr() {
        return this.timeStr;
    }

    /**
     * 用户名
     */
    @ExcelAttribute(order =5,headerName = "提交人")
    @ExcelProperty(value = "提交人")
    private String  userName;

    /**
     * 手机号
     */
    @ExcelAttribute(order =6,headerName = "联系人电话")
    @ExcelProperty(value = "联系人电话")
    private String mobile;

    /**
     * 登记人
     */
    @ExcelAttribute(order =7,headerName = "登记人")
    @ExcelProperty(value = "登记人")
    private String  registrant;
    /**
     * 登记状态
     * 0：无意义
     * 1：已登记
     */
    @ExcelIgnore
    private int registrationStatus;
    /**
     * 登记状态
     */
    @ExcelAttribute(order =8,headerName = "登记状态")
    @ExcelProperty(value = "登记状态")
    private String registrationStatusStr;

    /**
     * 创建时间
     */
    @ExcelIgnore
    @ExcelAttribute(order =9,headerName = "登记时间",dateTimeFormatString = "yyyy-MM-dd HH:mm:ss",defaultValue = "-")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;

    @ExcelProperty(value = "登记时间")
    private String createTimeStr;

    public String getCreateTimeStr() {
        return createTimeStr;
    }

    /**
     * 招领状态
     * -2：已销毁
     * -1：已移交
     * 0：无意义
     * 1：未领取
     * 2:已领取
     */
    @ExcelIgnore
    private  int recruitmentStatus;
    /**
     * 失物状态
     */
    @ExcelAttribute(order =10,headerName = "招领状态")
    @ExcelProperty(value = "招领状态")
    private  String recruitmentStatusStr;

    /**
     * 下单状态
     * 0：无意义
     * 1:正常
     * 2：已关闭
     */
    @ExcelIgnore
    private  int orderStatus;
    /**
     *
     */
    @ExcelAttribute(order =11,headerName = "订单状态")
    @ExcelProperty(value = "订单状态")
    private String orderStatusStr;

    /**
     * 更新时间
     */
    @ExcelAttribute(order =12,headerName = "最后操作时间")
    @ExcelIgnore
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime updateTime;

    @ExcelProperty(value = "最后操作时间")
    private String updateTimeStr;

    public String getRegistrationStatusStr() {
        return registrationStatusStr;
    }

    public String getRecruitmentStatusStr() {
        return recruitmentStatusStr;
    }

    public String getOrderStatusStr() {
        return orderStatusStr;
    }

    public String getUpdateTimeStr() {
        return updateTimeStr;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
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
        switch (projectType)
        {
            case 1:
                this.projectTypeStr="客服台失物招领";
                break;
            case 2:
                this.projectTypeStr="失物登记";
                break;
            default:
                this.orderStatusStr="--";
                break;
        }
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public LocalDate getTime() {
        return time;
    }

    public void setTime(LocalDate time) {
        this.time = time;
        if(this.time!=null){
            this.timeStr = (this.time).format(DateTimeFormatter.ofPattern("yyyy-MM-dd"));
        }
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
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
        switch (registrationStatus)
        {
            case 1:
                this.registrationStatusStr="已登记";
                break;
            default:
                this.orderStatusStr="--";
                break;
        }
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
        if(this.createTime!=null){
            this.createTimeStr = (this.createTime).format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }
    }

    public int getRecruitmentStatus() {
        return recruitmentStatus;
    }

    public void setRecruitmentStatus(int recruitmentStatus) {
        this.recruitmentStatus = recruitmentStatus;
        switch (recruitmentStatus)
        {
            case -2:
                this.recruitmentStatusStr="已销毁";
                break;
            case -1:
                this.recruitmentStatusStr="已移交";
                break;
            case 1:
                this.recruitmentStatusStr="未领取";
                break;
            case 2:
                this.recruitmentStatusStr="已领取";
                break;
            default:
                this.orderStatusStr="--";
                break;
        }
    }

    public int getOrderStatus() {
        return orderStatus;
    }

    /**
     *  0：无意义
     *      * 1:正常
     *      * 2：已关闭
     * @param orderStatus
     */
    public void setOrderStatus(int orderStatus) {
        this.orderStatus = orderStatus;
        switch (orderStatus)
        {
            case 1:
                this.orderStatusStr="正常";
                break;
            case 2:
                this.orderStatusStr="已关闭";
                break;
            case -1:
                this.orderStatusStr="已取消";
                break;
            case -2:
                this.orderStatusStr="管理员取消";
                break;
            default:
                this.orderStatusStr="--";
                break;
        }
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
        if(this.updateTime!=null){
            this.updateTimeStr = (this.updateTime).format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }
    }
}
