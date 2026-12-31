package com.jd.mallcoo.custom.contract.response.steamerticket;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDate;

public class GetUserTicketResponse {
    /**
     * 抵离港日期 填写说明：年月日8位数字，如：20230426（国际数据）
     */
    @JsonFormat(pattern = "yyyy-MM-dd",timezone = "GMT+8")
    @ApiModelProperty(value = "抵离港日期")
    private LocalDate stDate;
    /**
     * 抵离港标识 	1=抵港（离船）	2=离港（登船）
     */
    @ApiModelProperty(value = "抵离港标识：1=抵港（离船）2=离港（登船）")
    private String stIeFlag;

    /**
     * 港口信息	CNSHG=上海	CNSNZ=深圳
     */
    @ApiModelProperty(value = "港口信息")
    private String stIePort;
    /**
     * 英文船名
     */
    @ApiModelProperty(value = "英文船名")
    private String stShipCode;
    /**
     * 国际国内标识 1 国内 2国际
     */
    @ApiModelProperty(value = "国际国内标识")
    private String stShipType;

    @ApiModelProperty(value = "航次")
    private String voyage;

    /**
     * 领队姓名
     */
    @ApiModelProperty(value = "领队姓名")
    private String leaderName;
    /**
     * 证件号码
     */
    @ApiModelProperty(value = "证件号码")
    private String leaderCardNo ;
    /**
     * 联系电话
     */
    @ApiModelProperty(value = "联系电话")
    private String leaderMobile ;
    /**
     * 证件号码
     */
    @ApiModelProperty(value = "证件号码")
    private String cardNo ;
    /**
     * 中文姓名
     */
    @ApiModelProperty(value = "中文姓名")
    private String nameCh ;
    /**
     * 出生日期
     */
    @ApiModelProperty(value = "出生日期")
    private String birthday ;
    /**
     * 房号
     */
    @ApiModelProperty(value = "房号")
    private String roomNo ;
    /**
     * 团号
     */
    @ApiModelProperty(value = "团号")
    private String teamNo ;
    /**
     * 证件类型 14-护照 24-港澳同胞回乡证 16-台湾居民来往大陆通行证
     * 10-身份证 23-往来港澳通行证15-往来台湾通行证
     */
    @ApiModelProperty(value = "证件类型")
    private String cardType ;
    /**
     * 联系电话
     */
    @ApiModelProperty(value = "联系电话")
    private String mobile ;
    /**
     * 英文姓名
     */
    @ApiModelProperty(value = "英文姓名")
    private String nameEn ;
    /**
     * 备注
     */
    @ApiModelProperty(value = "备注")
    private String remark ;
    /**
     * 身份证号
     */
    @ApiModelProperty(value = "身份证号")
    private String idNum ;
    /**
     * 国籍代码
     */
    @ApiModelProperty(value = "国籍代码")
    private String nationality ;
    /**
     * 船票认证码
     */
    @ApiModelProperty(value = "船票认证码")
    private String ticketCode ;
    /**
     * 订单编号
     */
    @ApiModelProperty(value = "订单编号")
    private String bookingNo ;
    /**
     * 二维码内容
     */
    @ApiModelProperty(value = "二维码内容")
    private String qrCode ;
    /**
     * 抵离港时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd",timezone = "GMT+8")
    @ApiModelProperty(value = "抵离港时间")
    private LocalDate adTime ;
    /**
     * 抵离港标识
     */
    @ApiModelProperty(value = "抵离港标识")
    private String ieFlag ;
    /**
     * 船名
     */
    @ApiModelProperty(value = "船名")
    private String shipCode ;
    /**
     * 条形码
     */
    @ApiModelProperty(value = "条形码")
    private String barCode ;

    public LocalDate getStDate() {
        return stDate;
    }

    public void setStDate(LocalDate stDate) {
        this.stDate = stDate;
    }

    public String getStIeFlag() {
        return stIeFlag;
    }

    public void setStIeFlag(String stIeFlag) {
        this.stIeFlag = stIeFlag;
    }

    public String getStIePort() {
        return stIePort;
    }

    public void setStIePort(String stIePort) {
        this.stIePort = stIePort;
    }

    public String getStShipCode() {
        return stShipCode;
    }

    public void setStShipCode(String stShipCode) {
        this.stShipCode = stShipCode;
    }

    public String getStShipType() {
        return stShipType;
    }

    public void setStShipType(String stShipType) {
        this.stShipType = stShipType;
    }

    public String getLeaderName() {
        return leaderName;
    }

    public void setLeaderName(String leaderName) {
        this.leaderName = leaderName;
    }

    public String getLeaderCardNo() {
        return leaderCardNo;
    }

    public void setLeaderCardNo(String leaderCardNo) {
        this.leaderCardNo = leaderCardNo;
    }

    public String getLeaderMobile() {
        return leaderMobile;
    }

    public void setLeaderMobile(String leaderMobile) {
        this.leaderMobile = leaderMobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getNameCh() {
        return nameCh;
    }

    public void setNameCh(String nameCh) {
        this.nameCh = nameCh;
    }

    public String getBirthday() {
        return birthday;
    }

    public void setBirthday(String birthday) {
        this.birthday = birthday;
    }

    public String getRoomNo() {
        return roomNo;
    }

    public void setRoomNo(String roomNo) {
        this.roomNo = roomNo;
    }

    public String getTeamNo() {
        return teamNo;
    }

    public void setTeamNo(String teamNo) {
        this.teamNo = teamNo;
    }

    public String getCardType() {
        return cardType;
    }

    public void setCardType(String cardType) {
        this.cardType = cardType;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getNameEn() {
        return nameEn;
    }

    public void setNameEn(String nameEn) {
        this.nameEn = nameEn;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public String getIdNum() {
        return idNum;
    }

    public void setIdNum(String idNum) {
        this.idNum = idNum;
    }

    public String getNationality() {
        return nationality;
    }

    public void setNationality(String nationality) {
        this.nationality = nationality;
    }

    public String getTicketCode() {
        return ticketCode;
    }

    public void setTicketCode(String ticketCode) {
        this.ticketCode = ticketCode;
    }

    public String getBookingNo() {
        return bookingNo;
    }

    public void setBookingNo(String bookingNo) {
        this.bookingNo = bookingNo;
    }

    public String getQrCode() {
        return qrCode;
    }

    public void setQrCode(String qrCode) {
        this.qrCode = qrCode;
    }

    public LocalDate getAdTime() {
        return adTime;
    }

    public void setAdTime(LocalDate adTime) {
        this.adTime = adTime;
    }

    public String getIeFlag() {
        return ieFlag;
    }

    public void setIeFlag(String ieFlag) {
        this.ieFlag = ieFlag;
    }

    public String getShipCode() {
        return shipCode;
    }

    public void setShipCode(String shipCode) {
        this.shipCode = shipCode;
    }

    public String getBarCode() {
        return barCode;
    }

    public void setBarCode(String barCode) {
        this.barCode = barCode;
    }

    public String getVoyage() {
        return voyage;
    }

    public void setVoyage(String voyage) {
        this.voyage = voyage;
    }
}
