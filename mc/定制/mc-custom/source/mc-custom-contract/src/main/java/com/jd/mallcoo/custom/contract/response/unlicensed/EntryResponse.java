package com.jd.mallcoo.custom.contract.response.unlicensed;

/**
 * 入场响应
 *
 * @author mallcoo
 */
public class EntryResponse {

    /**
     * 车牌号码
     */
    private String carCode;

    /**
     * 进场时间（格式 yyyy-MM-dd HH:mm:ss）
     */
    private String inTime;

    /**
     * 总金额（单位：分）=（实付金额+减免金额）
     */
    private Integer chargeMoney;

    /**
     * 实付金额（单位：分）
     */
    private Integer paidMoney;

    /**
     * 减免金额（单位：分）
     */
    private Integer JMMoney;

    /**
     * 支付时间（统一缴费时间，格式：yyyy-MM-dd HH:mm:ss）
     */
    private String payTime;

    /**
     * 图片格式暂定
     */
    private String carImage;

    /**
     * 是否允许减免(0 允许，1 不允许)
     */
    private Integer isDiscount;

    /**
     * 备注
     */
    private String note;

    /**
     * 剩余出场时间（单位：分钟）
     */
    private Integer remainLeaveTime;

    /**
     * 停车时长（单位：秒）
     */
    private String parkingSeconds;

    public String getCarCode() {
        return carCode;
    }

    public void setCarCode(String carCode) {
        this.carCode = carCode;
    }

    public String getInTime() {
        return inTime;
    }

    public void setInTime(String inTime) {
        this.inTime = inTime;
    }

    public Integer getChargeMoney() {
        return chargeMoney;
    }

    public void setChargeMoney(Integer chargeMoney) {
        this.chargeMoney = chargeMoney;
    }

    public Integer getPaidMoney() {
        return paidMoney;
    }

    public void setPaidMoney(Integer paidMoney) {
        this.paidMoney = paidMoney;
    }

    public Integer getJMMoney() {
        return JMMoney;
    }

    public void setJMMoney(Integer JMMoney) {
        this.JMMoney = JMMoney;
    }

    public String getPayTime() {
        return payTime;
    }

    public void setPayTime(String payTime) {
        this.payTime = payTime;
    }

    public String getCarImage() {
        return carImage;
    }

    public void setCarImage(String carImage) {
        this.carImage = carImage;
    }

    public Integer getIsDiscount() {
        return isDiscount;
    }

    public void setIsDiscount(Integer isDiscount) {
        this.isDiscount = isDiscount;
    }

    public String getNote() {
        return note;
    }

    public void setNote(String note) {
        this.note = note;
    }

    public Integer getRemainLeaveTime() {
        return remainLeaveTime;
    }

    public void setRemainLeaveTime(Integer remainLeaveTime) {
        this.remainLeaveTime = remainLeaveTime;
    }

    public String getParkingSeconds() {
        return parkingSeconds;
    }

    public void setParkingSeconds(String parkingSeconds) {
        this.parkingSeconds = parkingSeconds;
    }
}