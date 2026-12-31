package com.jd.mallcoo.custom.mp.contract.dto.xgll;

import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;

/**
 * @author : penghaiqing3
 * @date : 2024/5/23 14:50
 * @desc : 文件描述
 */
public class SLCUserBindDataDto {
    /**
     * 用户名
     */
    @ExcelAttribute(order =0,headerName = "用户名")
    @ExcelProperty(value = "用户名")
    private String userName;

    /**
     * 手机号
     */
    @ExcelAttribute(order =1,headerName = "手机号")
    @ExcelProperty(value = "手机号")
    private String mobile;

    /**
     * 会员卡号
     */
    @ExcelAttribute(order =2,headerName = "会员卡号")
    @ExcelProperty(value = "会员卡号")
    private String cardNo;

    /**
     * 绑定状态
     */
    @ExcelAttribute(order =3,headerName = "绑定状态")
    @ExcelProperty(value = "绑定状态")
    private String status;

    /**
     * 激活状态
     */
    @ExcelAttribute(order =4,headerName = "激活状态")
    @ExcelProperty(value = "激活状态")
    private String activateStatus;

    /**
     * 授权注册SLC会员
     */
    @ExcelAttribute(order =5,headerName = "授权注册SLC会员")
    @ExcelProperty(value = "授权注册SLC会员")
    private String registerSLC;

    /**
     * SLC会员卡号
     */
    @ExcelAttribute(order =6,headerName = "SLC会员卡号")
    @ExcelProperty(value = "SLC会员卡号")
    private String xgllMemberNo;

    /**
     * SLC会员卡级别
     */
    @ExcelAttribute(order =7,headerName = "SLC会员卡级别")
    @ExcelProperty(value = "SLC会员卡级别")
    private String xgllMemberTier;

    /**
     * 卡级是否调整
     */
    @ExcelAttribute(order =8,headerName = "卡级是否调整")
    @ExcelProperty(value = "卡级是否调整")
    private String isGradeChange;
    /**
     * 姓
     */
    @ExcelAttribute(order =9,headerName = "姓")
    @ExcelProperty(value = "姓")
    private String firstName;

    /**
     * 名
     */
    @ExcelAttribute(order =10,headerName = "名")
    @ExcelProperty(value = "名")
    private String lastName;

    /**
     * 创建时间
     */
    @ExcelAttribute(order =11,headerName = "创建时间")
    @ExcelProperty(value = "创建时间")
    private String createTime;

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

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    public String getActivateStatus() {
        return activateStatus;
    }

    public void setActivateStatus(String activateStatus) {
        this.activateStatus = activateStatus;
    }

    public String getRegisterSLC() {
        return registerSLC;
    }

    public void setRegisterSLC(String registerSLC) {
        this.registerSLC = registerSLC;
    }

    public String getXgllMemberNo() {
        return xgllMemberNo;
    }

    public void setXgllMemberNo(String xgllMemberNo) {
        this.xgllMemberNo = xgllMemberNo;
    }

    public String getXgllMemberTier() {
        return xgllMemberTier;
    }

    public void setXgllMemberTier(String xgllMemberTier) {
        this.xgllMemberTier = xgllMemberTier;
    }

    public String getIsGradeChange() {
        return isGradeChange;
    }

    public void setIsGradeChange(String isGradeChange) {
        this.isGradeChange = isGradeChange;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
    }

    public String getLastName() {
        return lastName;
    }

    public void setLastName(String lastName) {
        this.lastName = lastName;
    }

    public String getCreateTime() {
        return createTime;
    }

    public void setCreateTime(String createTime) {
        this.createTime = createTime;
    }
}
