package com.jd.mallcoo.custom.mp.contract.dto.huiju;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.common.enums.hj.BroadcastEnum;
import com.jd.mallcoo.custom.common.enums.hj.BroadcastOrderAuditEnum;
import com.jd.mallcoo.custom.common.enums.hj.BroadcastOrderEnum;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-08-16
 */
public class ExportBroadcastRegistrationRecordDto {
    /**
     * 订单编号
     */
    @ExcelAttribute(order =0,headerName = "订单编号")
    private String orderNo;

    /**
     * 类别名称
     */
    @ExcelAttribute(order =1,headerName = "广播名称")
    private String categoryName;

    /**
     * 用户名
     */
    @ExcelAttribute(order =2,headerName = "联系人姓名")
    private String  userName;

    /**
     * 手机号
     */
    @ExcelAttribute(order =3,headerName = "联系人手机号")
    private String mobile;
    /**
     * 下单状态
     * -1：已取消
     * 0：无意义
     * 1:已下单
     */
    @ExcelAttribute(order =4,headerName = "下单状态",enumValueType=2,enumClazz = BroadcastOrderEnum.class,defaultValue = "--")
    private  int orderStatus;
    /**
     * 创建时间
     */
    @ExcelAttribute(order =5,headerName = "下单时间",dateTimeFormatString = "yyyy-MM-dd HH:mm:ss",defaultValue = "-")
    private LocalDateTime createTime;

    /**
     * 审核状态
     * -1:审核驳回
     * 0：无意义
     * 1：待审核
     * 2：审核通过
     */
    @ExcelAttribute(order =6,headerName = "审核状态",enumValueType = 2,enumClazz = BroadcastOrderAuditEnum.class,defaultValue = "--")
    private  int auditStatus;

    /**
     * 审核时间
     */
    @ExcelAttribute(order =7,headerName = "审核时间",dateTimeFormatString = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime auditTime;

    /**
     * 广播状态
     * -1：取消广播
     * 0：无意义
     * 1：待广播
     * 2：已广播
     */
    @ExcelAttribute(order =8,headerName = "广播状态" ,enumValueType = 2,enumClazz = BroadcastEnum.class,defaultValue = "--")
    private  int broadcastStatus;

    /**
     * 广播时间
     */
    @ExcelAttribute(order =9,headerName = "广播时间",dateTimeFormatString = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime broadcastTime;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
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

    public int getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(int orderStatus) {
        this.orderStatus = orderStatus;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public int getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(int auditStatus) {
        this.auditStatus = auditStatus;
    }

    public LocalDateTime getAuditTime() {
        return auditTime;
    }

    public void setAuditTime(LocalDateTime auditTime) {
        this.auditTime = auditTime;
    }

    public int getBroadcastStatus() {
        return broadcastStatus;
    }

    public void setBroadcastStatus(int broadcastStatus) {
        this.broadcastStatus = broadcastStatus;
    }

    public LocalDateTime getBroadcastTime() {
        return broadcastTime;
    }

    public void setBroadcastTime(LocalDateTime broadcastTime) {
        this.broadcastTime = broadcastTime;
    }
}
