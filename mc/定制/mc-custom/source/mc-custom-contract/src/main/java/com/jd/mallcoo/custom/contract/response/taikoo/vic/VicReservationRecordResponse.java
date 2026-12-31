package com.jd.mallcoo.custom.contract.response.taikoo.vic;

import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.vic.VicReservationConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.vic.VicReservationRecord;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.List;

/**
 * 预约记录响应
 */
public class VicReservationRecordResponse {
    @ApiModelProperty(value = "预约id")
    private long id;

    @ApiModelProperty(value = "预约单号")
    private String reservationNo;

    @ApiModelProperty(value = "用户ID")
    private Long userId;

    @ApiModelProperty(value = "手机号")
    private String mobile;

    @ApiModelProperty(value = "姓名")
    private String userName;

    @ApiModelProperty(value = "头像")
    private String avatar;

    @ApiModelProperty(value = "卡号")
    private String cardNo;

    @ApiModelProperty(value = "预约人数")
    private Integer personCount;

    @ApiModelProperty(value = "预约日期")
    private LocalDate reservationDate;

    @ApiModelProperty(value = "预约场次")
    private LocalTime reservationSession;

    @ApiModelProperty(value = "预约日期+预约时间 (冗余字段)")
    private LocalDateTime reservationDateTime;

    @ApiModelProperty(value = "桌台ID")
    private String tableId;

    @ApiModelProperty(value = "桌台名称")
    private String tableName;

    @ApiModelProperty(value = "是否预约下午茶")
    private Boolean hasAfternoonTea;

    @ApiModelProperty(value ="下午茶套餐")
    private VicReservationConfig.VicAfternoonTeaPackage afternoonTeaPackage;

    @ApiModelProperty(value ="点餐订单列表")
    private List<VicReservationRecord.VicOrderDish> orderDishes;

    @ApiModelProperty(value = "是否出餐（0:否, 1:是）")
    private Integer isServed;

    @ApiModelProperty(value = "预约是否免费")
    private Boolean reservationFree = false;

    @ApiModelProperty(value = "下午茶是否免费")
    private Boolean teaFree = false;

    @ApiModelProperty(value = "下午茶抵扣积分")
    private Integer teaDecBonus = 0;

    @ApiModelProperty(value = "预约抵扣积分")
    private Integer reservationDecBonus = 0;

    @ApiModelProperty(value = "实际抵扣积分")
    private Integer realDecBonus = 0;

    @ApiModelProperty(value = "备注")
    private String remark;

    @ApiModelProperty(value = "预约时间")
    private LocalDateTime reservationTime;

    @ApiModelProperty(value = "入场时间")
    private LocalDateTime entryTime;

    @ApiModelProperty(value = "离场时间")
    private LocalDateTime leaveTime;

    @ApiModelProperty(value = "预约状态（1:待使用, 2:使用中, 3:已使用, 4:已取消, 5:已过期, 6:预约失败, 7:未预约）")
    private Integer status;

    @ApiModelProperty(value = "预约单过期时间(自动过期或自动释放桌台时间)")
    private LocalDateTime expireTime;

    @ApiModelProperty(value = "取消时间")
    private LocalDateTime cancelTime;

    @ApiModelProperty(value = "通知第三方是否成功")
    private Boolean syncStatus = true;

    @ApiModelProperty(value = "预约单类型（0:预约单, 1:临时单）")
    private int reservationOrderType = 0;

    @ApiModelProperty(value = "下午茶套餐数量")
    private int packageNum = 0;

    @ApiModelProperty(value = "券码")
    private String vCode;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    // Getters and Setters
    public String getReservationNo() {
        return reservationNo;
    }

    public void setReservationNo(String reservationNo) {
        this.reservationNo = reservationNo;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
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

    public LocalDateTime getReservationDateTime() {
        return reservationDateTime;
    }

    public void setReservationDateTime(LocalDateTime reservationDateTime) {
        this.reservationDateTime = reservationDateTime;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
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

    public Boolean getHasAfternoonTea() {
        return hasAfternoonTea;
    }

    public void setHasAfternoonTea(Boolean hasAfternoonTea) {
        this.hasAfternoonTea = hasAfternoonTea;
    }

    public Integer getIsServed() {
        return isServed;
    }

    public void setIsServed(Integer isServed) {
        this.isServed = isServed;
    }

    public Boolean getReservationFree() {
        return reservationFree;
    }

    public void setReservationFree(Boolean reservationFree) {
        this.reservationFree = reservationFree;
    }

    public Boolean getTeaFree() {
        return teaFree;
    }

    public void setTeaFree(Boolean teaFree) {
        this.teaFree = teaFree;
    }

    public Integer getTeaDecBonus() {
        return teaDecBonus;
    }

    public void setTeaDecBonus(Integer teaDecBonus) {
        this.teaDecBonus = teaDecBonus;
    }

    public Integer getReservationDecBonus() {
        return reservationDecBonus;
    }

    public void setReservationDecBonus(Integer reservationDecBonus) {
        this.reservationDecBonus = reservationDecBonus;
    }

    public Integer getRealDecBonus() {
        return realDecBonus;
    }

    public void setRealDecBonus(Integer realDecBonus) {
        this.realDecBonus = realDecBonus;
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

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public LocalDateTime getExpireTime() {
        return expireTime;
    }

    public void setExpireTime(LocalDateTime expireTime) {
        this.expireTime = expireTime;
    }

    public LocalDateTime getCancelTime() {
        return cancelTime;
    }

    public void setCancelTime(LocalDateTime cancelTime) {
        this.cancelTime = cancelTime;
    }

    public Boolean getSyncStatus() {
        return syncStatus;
    }

    public void setSyncStatus(Boolean syncStatus) {
        this.syncStatus = syncStatus;
    }

    public int getReservationOrderType() {
        return reservationOrderType;
    }

    public void setReservationOrderType(int reservationOrderType) {
        this.reservationOrderType = reservationOrderType;
    }

    public int getPackageNum() {
        return packageNum;
    }

    public void setPackageNum(int packageNum) {
        this.packageNum = packageNum;
    }

    public VicReservationConfig.VicAfternoonTeaPackage getAfternoonTeaPackage() {
        return afternoonTeaPackage;
    }

    public void setAfternoonTeaPackage(VicReservationConfig.VicAfternoonTeaPackage afternoonTeaPackage) {
        this.afternoonTeaPackage = afternoonTeaPackage;
    }

    public List<VicReservationRecord.VicOrderDish> getOrderDishes() {
        return orderDishes;
    }

    public void setOrderDishes(List<VicReservationRecord.VicOrderDish> orderDishes) {
        this.orderDishes = orderDishes;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }
}