package com.jd.mallcoo.custom.mp.contract.response.taikoo.vic;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.alibaba.excel.annotation.format.DateTimeFormat;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.CardTypeDto;
import com.jd.mallcoo.custom.mp.contract.desensitizeds.LocalDateConverter;
import com.jd.mallcoo.custom.mp.contract.desensitizeds.LocalDateTimeConverter;
import com.jd.mallcoo.custom.mp.contract.desensitizeds.LocalTimeConverter;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.Optional;

/**
 * 太古汇VIC预约记录响应
 * <p>
 * 返回VIC预约记录的详细信息，包括预约基本信息、桌台信息、
 * 积分抵扣情况、预约状态、时间节点等完整的预约记录数据
 * </p>
 * 
 * @author penghaiqing3
 * @date 2025/10/10
 * @version 1.0
 */
public class VicReservationRecordResponse {

    @ApiModelProperty(value = "预约记录ID", example = "123456")
    @ExcelIgnore
    private Long id;

    /**
     * 预约单号
     */
    @ApiModelProperty(value = "预约单号", example = "20251010123456")
    @ExcelProperty(value = "预约单号")
    private String reservationNo;

    @ApiModelProperty(value = "用户ID", example = "12345")
    @ExcelProperty("用户ID")
    private Long userId;

    @ApiModelProperty(value = "手机号", example = "138****8888")
    @ExcelProperty("预约手机")
    private String mobile;

    /**
     * 会员卡号
     */
    @ExcelProperty("会员卡号")
    private String cardNo;

    /**
     * 姓名
     */
    @ExcelProperty("姓名")
    private String userName;

    /**
     * 会员卡级
     */
    @ApiModelProperty(value = "会员卡级信息")
    @ExcelIgnore
    private CardTypeDto memberCardLevel;

    @ExcelProperty("会员卡级")
    private String cardTypeName;

    @ApiModelProperty(value = "预约方式（1:线上预约, 2:客服台预约）")
    @ExcelIgnore
    private Integer reservationType;

    /**
     * 预约单类型（0:预约单, 1:临时单）
     */
    @ApiModelProperty(value = "预约单类型（0:预约单, 1:临时单）")
    @ExcelIgnore
    private int reservationOrderType = 0;

    /**
     * 预约单类型（0:预约单, 1:临时单）
     */
    @ExcelProperty("单据类型")
    private String reservationOrderTypeDesc = "预约单";

    @ApiModelProperty(value = "预约方式")
    @ExcelProperty("预约方式")
    private String reservationTypeDesc;

    @ApiModelProperty(value = "预约类型（1:提前预约, 2:临时入场）")
    @ExcelIgnore
    private Integer reservationCategory;

    @ApiModelProperty(value = "预约类型")
    @ExcelProperty("预约类型")
    private String reservationCategoryDesc;

    /**
     * 预约抵扣积分
     */
    @ApiModelProperty(value = "预约抵扣积分", example = "100")
    @ExcelProperty("预约抵扣积分")
    private Integer reservationDecBonus;

    /**
     * 实际抵扣积分
     * 下午茶抵扣积分与预约抵扣积分取非零的数值，如果均为0则为0
     * 如果下午茶抵扣积分与预约抵扣积分均大于0，则取下午茶抵扣积分
     */
    @ApiModelProperty(value = "实际抵扣积分", example = "100")
    @ExcelProperty("实际抵扣积分")
    private Integer realDecBonus = 0;

    @ApiModelProperty(value = "预约人数", example = "2")
    @ExcelProperty("预约人数")
    private Integer personCount;

    @ApiModelProperty(value = "预约日期", example = "2025-10-15")
    @JsonFormat(pattern = "yyyy-MM-dd")
    @ExcelProperty(value = "预约日期",converter = LocalDateConverter.class)
    private LocalDate reservationDate;

    @ApiModelProperty(value = "预约场次", example = "14:00")
    @JsonFormat(pattern = "HH:mm")
    @ExcelProperty(value = "预约场次",converter = LocalTimeConverter.class)
    @DateTimeFormat("HH:mm")
    private LocalTime reservationSession;

    @ApiModelProperty(value = "桌台ID", example = "TABLE_001")
    @ExcelIgnore
    private String tableId;

    @ApiModelProperty(value = "桌台名称", example = "VIP桌台A")
    @ExcelProperty("桌台")
    private String tableName;

    /**
     * 下午茶套餐
     */
    @ApiModelProperty(value = "下午茶套餐信息")
    @ExcelIgnore
    private VicAfternoonTeaPackageDto afternoonTeaPackage;

    /**
     * 是否预约下午茶
     */
    @ExcelIgnore
    private Boolean hasAfternoonTea;

    @ExcelProperty("下午茶")
    private String teaPackageName;

    @ApiModelProperty(value = "下午茶抵扣积分", example = "50")
    @ExcelProperty("下午茶抵扣积分")
    private Integer teaDecBonus;

    @ExcelProperty("下午茶份数")
    private int packageNum;

    @ApiModelProperty(value = "备注", example = "客户有特殊需求")
    @ExcelProperty("备注")
    private String remark;

    @ApiModelProperty(value = "预约时间", example = "2025-10-10 10:30:00")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelProperty(value = "预约时间",converter = LocalDateTimeConverter.class)
    private LocalDateTime reservationTime;

    @ApiModelProperty(value = "入场时间", example = "2025-10-15 14:05:00")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelProperty(value = "入场时间",converter = LocalDateTimeConverter.class)
    private LocalDateTime entryTime;

    @ApiModelProperty(value = "离场时间", example = "2025-10-15 15:45:00")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelProperty(value = "离场时间",converter = LocalDateTimeConverter.class)
    private LocalDateTime leaveTime;

    @ApiModelProperty(value = "更新人", example = "服务员小李")
    @ExcelProperty("更新人")
    private String Updator;

    /**
     * 更新人ID
     */
    @ApiModelProperty(value = "更新人ID", example = "789")
    @ExcelIgnore
    private Long updaterId;

    @ApiModelProperty(value = "更新时间", example = "2025-10-15 15:45:00")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelProperty(value = "更新时间",converter = LocalDateTimeConverter.class)
    private LocalDateTime updateTime;

    @ApiModelProperty(value = "是否出餐（0:否, 1:是）")
    @ExcelIgnore
    private Integer isServed;

    /**
     * 是否出餐描述
     */
    @ExcelProperty("是否出餐")
    private String servedDesc;

    @ApiModelProperty(value = "预约状态（1:待使用, 2:使用中, 3:已使用, 4:已取消, 5:已过期）")
    @ExcelIgnore
    private Integer status;

    @ExcelProperty("状态")
    private String statusDesc;

    @ExcelProperty("结单备注")
    private String orderRemark;


    public String getOrderRemark() {
        return orderRemark;
    }

    public void setOrderRemark(String orderRemark) {
        this.orderRemark = orderRemark;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getReservationType() {
        return reservationType;
    }

    public void setReservationType(Integer reservationType) {
        this.reservationType = reservationType;
    }

    public Integer getReservationCategory() {
        return reservationCategory;
    }

    public void setReservationCategory(Integer reservationCategory) {
        this.reservationCategory = reservationCategory;
    }

    public Integer getReservationDecBonus() {
        return reservationDecBonus;
    }

    public void setReservationDecBonus(Integer reservationDecBonus) {
        this.reservationDecBonus = reservationDecBonus;
    }

    public Integer getPersonCount() {
        return personCount;
    }

    public void setPersonCount(Integer personCount) {
        this.personCount = personCount;
    }

    public LocalDate getReservationDate() {
        return reservationDate;
    }

    public void setReservationDate(LocalDate reservationDate) {
        this.reservationDate = reservationDate;
    }

    public LocalTime getReservationSession() {
        return reservationSession;
    }

    public void setReservationSession(LocalTime reservationSession) {
        this.reservationSession = reservationSession;
    }

    public String getTableId() {
        return tableId;
    }

    public void setTableId(String tableId) {
        this.tableId = tableId;
    }

    public String getTableName() {
        return tableName;
    }

    public void setTableName(String tableName) {
        this.tableName = tableName;
    }

    public Integer getTeaDecBonus() {
        return teaDecBonus;
    }

    public void setTeaDecBonus(Integer teaDecBonus) {
        this.teaDecBonus = teaDecBonus;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public LocalDateTime getReservationTime() {
        return reservationTime;
    }

    public void setReservationTime(LocalDateTime reservationTime) {
        this.reservationTime = reservationTime;
    }

    public LocalDateTime getEntryTime() {
        return entryTime;
    }

    public void setEntryTime(LocalDateTime entryTime) {
        this.entryTime = entryTime;
    }

    public LocalDateTime getLeaveTime() {
        return leaveTime;
    }

    public void setLeaveTime(LocalDateTime leaveTime) {
        this.leaveTime = leaveTime;
    }

    public String getUpdator() {
        return Updator;
    }

    public void setUpdator(String updator) {
        Updator = updator;
    }

    public Integer getIsServed() {
        return isServed;
    }

    public void setIsServed(Integer isServed) {
        this.isServed = isServed;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public CardTypeDto getMemberCardLevel() {
        return memberCardLevel;
    }

    public void setMemberCardLevel(CardTypeDto memberCardLevel) {
        this.memberCardLevel = memberCardLevel;
    }

    public VicAfternoonTeaPackageDto getAfternoonTeaPackage() {
        return afternoonTeaPackage;
    }

    public void setAfternoonTeaPackage(VicAfternoonTeaPackageDto afternoonTeaPackage) {
        this.afternoonTeaPackage = afternoonTeaPackage;
    }

    public Long getUpdaterId() {
        return updaterId;
    }

    public void setUpdaterId(Long updaterId) {
        this.updaterId = updaterId;
    }

    public String getCardTypeName() {
        cardTypeName = memberCardLevel == null ? "" : memberCardLevel.getCardTypeName();
        return cardTypeName;
    }

    public void setCardTypeName(String cardTypeName) {
        this.cardTypeName = cardTypeName;
    }

    public String getReservationTypeDesc() {
        return (reservationType == null || reservationType == 1)?"线上预约":"客服台预约";
    }

    public void setReservationTypeDesc(String reservationTypeDesc) {
        this.reservationTypeDesc = reservationTypeDesc;
    }

    public String getReservationCategoryDesc() {
        // （1:提前预约, 2:临时入场）
        return (reservationCategory == null || reservationCategory == 1) ? "提前预约" :  "临时入场";
    }

    public void setReservationCategoryDesc(String reservationCategoryDesc) {
        this.reservationCategoryDesc = reservationCategoryDesc;
    }

    public String getTeaPackageName() {
        return afternoonTeaPackage == null?"":afternoonTeaPackage.getPackageName();
    }

    public void setTeaPackageName(String teaPackageName) {
        this.teaPackageName = teaPackageName;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public String getServedDesc() {
        if(!Optional.ofNullable(hasAfternoonTea).orElse(false))
        {
            return "";
        }

        return (isServed == null || isServed == 0) ? "否" : "是";
    }

    public int getPackageNum() {
        if(Optional.ofNullable(hasAfternoonTea).orElse(false) && packageNum == 0)
        {
            return 1;
        }
        return packageNum;
    }

    public void setPackageNum(int packageNum) {
        this.packageNum = packageNum;
    }

    public void setServedDesc(String servedDesc) {
        this.servedDesc = servedDesc;
    }

    public String getStatusDesc() {
        // 预约状态（1:待使用, 2:使用中, 3:已使用, 4:已取消, 5:已过期）
        String desc = "";
        switch (status) {
            case 1:
                desc = "待使用";
                break;
            case 2:
                desc = "使用中";
                break;
            case 3:
                desc = "已使用";
                break;
            case 4:
                desc = "已取消";
                break;
            case 5:
                desc = "已过期";
                break;
        }
        return desc;
    }

    public void setStatusDesc(String statusDesc) {
        this.statusDesc = statusDesc;
    }

    public String getReservationNo() {
        return reservationNo;
    }

    public void setReservationNo(String reservationNo) {
        this.reservationNo = reservationNo;
    }

    public Integer getRealDecBonus() {
        return realDecBonus;
    }

    public void setRealDecBonus(Integer realDecBonus) {
        this.realDecBonus = realDecBonus;
    }

    public Boolean getHasAfternoonTea() {
        return hasAfternoonTea;
    }

    public void setHasAfternoonTea(Boolean hasAfternoonTea) {
        this.hasAfternoonTea = hasAfternoonTea;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public int getReservationOrderType() {
        return reservationOrderType;
    }

    public void setReservationOrderType(int reservationOrderType) {
        this.reservationOrderType = reservationOrderType;
    }

    public String getReservationOrderTypeDesc() {
        if(reservationOrderType == 1)
            return "临时单";
        return "预约单";
    }

    public void setReservationOrderTypeDesc(String reservationOrderTypeDesc) {
        this.reservationOrderTypeDesc = reservationOrderTypeDesc;
    }
}