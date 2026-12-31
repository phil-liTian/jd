package com.jd.mallcoo.custom.pojo.mongo.custom.steamerticket;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDate;

@Document(value = "SteamerTicketVisitor")
public class SteamerTicketVisitor extends BaseIDEntity {
    /**
     * 抵离港日期 填写说明：年月日8位数字，如：20230426（国际数据）
     */
    @Field("StDate")
    private LocalDate stDate;
    /**
     * 抵离港标识 	1=抵港（离船）	2=离港（登船）
     */
    @Field("StIeFlag")
    private String stIeFlag;

    /**
     * 港口信息	CNSHG=上海	CNSNZ=深圳
     */
    @Field("StIePort")
    private String stIePort;
    /**
     * 英文船名
     */
    @Field("StShipCode")
    private String stShipCode;
    /**
     * 国际国内标识 1 国内 2国际
     */
    @Field("StShipType")
    private String stShipType;

    @Field("Voyage")
    private String voyage;

    /**
     * 领队姓名
     */
    @Field("LeaderName")
    private String leaderName;
    /**
     * 证件号码
     */
    @Field("LeaderCardNo")
    private String leaderCardNo ;
    /**
     * 联系电话
     */
    @Field("LeaderMobile")
    private String leaderMobile ;
    /**
     * 证件号码
     */
    @Field("CardNo")
    private String cardNo ;
    /**
     * 中文姓名
     */
    @Field("NameCh")
    private String nameCh ;
    /**
     * 出生日期
     */
    @Field("Birthday")
    private String birthday ;
    /**
     * 房号
     */
    @Field("RoomNo")
    private String roomNo ;
    /**
     * 团号
     */
    @Field("TeamNo")
    private String teamNo ;
    /**
     * 证件类型 14-护照 24-港澳同胞回乡证 16-台湾居民来往大陆通行证
     * 10-身份证 23-往来港澳通行证15-往来台湾通行证
     */
    @Field("CardType")
    private String cardType ;
    /**
     * 联系电话
     */
    @Field("Mobile")
    private String mobile ;
    /**
     * 英文姓名
     */
    @Field("NameEn")
    private String nameEn ;
    /**
     * 备注
     */
    @Field("Remark")
    private String remark ;
    /**
     * 身份证号
     */
    @Field("IdNum")
    private String idNum ;
    /**
     * 国籍代码
     */
    @Field("Nationality")
    private String nationality ;
    /**
     * 船票认证码
     */
    @Field("TicketCode")
    private String ticketCode ;
    /**
     * 订单编号
     */
    @Field("BookingNo")
    private String bookingNo ;
    /**
     * 二维码内容
     */
    @Field("QrCode")
    private String qrCode ;
    /**
     * 抵离港时间
     */
    @Field("AdTime")
    private LocalDate adTime ;
    /**
     * 抵离港标识
     */
    @Field("IeFlag")
    private String ieFlag ;
    /**
     * 船名
     */
    @Field("ShipCode")
    private String shipCode ;
    /**
     * 条形码
     */
    @Field("BarCode")
    private String barCode ;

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

    public LocalDate getStDate() {
        return stDate;
    }

    public void setStDate(LocalDate stDate) {
        this.stDate = stDate;
    }

    public LocalDate getAdTime() {
        return adTime;
    }

    public void setAdTime(LocalDate adTime) {
        this.adTime = adTime;
    }

    public String getVoyage() {
        return voyage;
    }

    public void setVoyage(String voyage) {
        this.voyage = voyage;
    }
}
