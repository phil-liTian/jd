package com.jd.mallcoo.custom.pojo.mongo.custom.gh;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 天环 票务预约 订单
 */
@Document(collection = "GHTicketOrder")
public class GHTicketOrder extends BaseIDEntity {

    /**
     * 订单编号
     */
    @Field(value = "OrderNo")
    private String orderNo;

    /**
     * 票务系统 - 订单编号
     */
    @Field(value = "RefOrderNo")
    private String RefOrderNo;

    /**
     * 产品编码
     */
    @Field(value = "ProductCode")
    private String productCode;

    /**
     * 游玩日期
     */
    @Field(value = "UseDate")
    private String useDate;

    /**
     * 场次名称
     */
    @Field(value = "DayPartName")
    private String dayPartName;

    /**
     * 场次开始时间(分时产品必传)
     */
    @Field(value = "DayPartStartTime")
    private String dayPartStartTime;

    /**
     * 场次结束时间(分时产品必传)
     */
    @Field(value = "DayPartEndTime")
    private String dayPartEndTime;

    /**
     * 预订数量
     */
    @Field(value = "Quantity")
    private int quantity;

    /**
     * 结算价
     */
    @Field(value = "SettlePrice")
    private double settlePrice;

    /**
     * 建议售价
     */
    @Field(value = "SuggestPrice")
    private double suggestPrice;
    /**
     * UserID
     */
    @Field(value = "UserID")
    private long userID;

    @Field(value = "NickName")
    private String nickName;

    /**
     * 猫酷会员卡号
     */
    @Field(value = "CardNo")
    private String cardNo;

    /**
     * 会员手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 预订证件类型：0身份证 1:护照 2:台胞证 3:港澳通行证
     */
    @Field(value = "ContactCertNoType")
    private int contactCertNoType;

    /**
     * 预订人证件号
     */
    @Field(value = "ContactCertNo")
    private String contactCertNo;

    /**
     * 预订备注
     */
    @Field(value = "Remark")
    private String remark;
    
    /**
     * 游玩人信息
     */
    @Field(value = "VisitorList")
    private List<VisitorInfo> visitorList;

    /**
     * 是否需支付 0需支付  1不需支付
     */
    @Field(value = "PayStatus")
    private int payStatus;

    /**
     * 订单状态 0：无效订单  1: 下单成功 2：下单失败
     */
    @Field(value = "Status")
    private int status;


    /**
     * 消费凭证列表
     */
    @Field(value = "ConsumeVoucherList")
    private List<ConsumeVoucherInfo> consumeVoucherList;


    public double getSettlePrice() {
        return settlePrice;
    }

    public void setSettlePrice(double settlePrice) {
        this.settlePrice = settlePrice;
    }

    public double getSuggestPrice() {
        return suggestPrice;
    }

    public void setSuggestPrice(double suggestPrice) {
        this.suggestPrice = suggestPrice;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getRefOrderNo() {
        return RefOrderNo;
    }

    public void setRefOrderNo(String refOrderNo) {
        RefOrderNo = refOrderNo;
    }

    public int getPayStatus() {
        return payStatus;
    }

    public void setPayStatus(int payStatus) {
        this.payStatus = payStatus;
    }

    public List<ConsumeVoucherInfo> getConsumeVoucherList() {
        return consumeVoucherList;
    }

    public void setConsumeVoucherList(List<ConsumeVoucherInfo> consumeVoucherList) {
        this.consumeVoucherList = consumeVoucherList;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getProductCode() {
        return productCode;
    }

    public void setProductCode(String productCode) {
        this.productCode = productCode;
    }

    public String getUseDate() {
        return useDate;
    }

    public void setUseDate(String useDate) {
        this.useDate = useDate;
    }

    public String getDayPartName() {
        return dayPartName;
    }

    public void setDayPartName(String dayPartName) {
        this.dayPartName = dayPartName;
    }

    public String getDayPartStartTime() {
        return dayPartStartTime;
    }

    public void setDayPartStartTime(String dayPartStartTime) {
        this.dayPartStartTime = dayPartStartTime;
    }

    public String getDayPartEndTime() {
        return dayPartEndTime;
    }

    public void setDayPartEndTime(String dayPartEndTime) {
        this.dayPartEndTime = dayPartEndTime;
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
        this.quantity = quantity;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public int getContactCertNoType() {
        return contactCertNoType;
    }

    public void setContactCertNoType(int contactCertNoType) {
        this.contactCertNoType = contactCertNoType;
    }

    public String getContactCertNo() {
        return contactCertNo;
    }

    public void setContactCertNo(String contactCertNo) {
        this.contactCertNo = contactCertNo;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public List<VisitorInfo> getVisitorList() {
        return visitorList;
    }

    public void setVisitorList(List<VisitorInfo> visitorList) {
        this.visitorList = visitorList;
    }

    public static class VisitorInfo {
        /**
         * 游玩人姓名
         */
        @Field(value = "Name")
        private String name;

        /**
         * 游玩人手机
         */
        @Field(value = "Mobile")
        private String mobile;

        /**
         * 游玩人证件类型：0身份证 1:护照 2:台胞证 3:港澳通行证
         */
        @Field(value = "CertType")
        private int certType;

        /**
         * 游玩人证件号
         */
        @Field(value = "CertNo")
        private String certNo;

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public String getMobile() {
            return mobile;
        }

        public void setMobile(String mobile) {
            this.mobile = mobile;
        }

        public int getCertType() {
            return certType;
        }

        public void setCertType(int certType) {
            this.certType = certType;
        }

        public String getCertNo() {
            return certNo;
        }

        public void setCertNo(String certNo) {
            this.certNo = certNo;
        }
    }

    public static class ConsumeVoucherInfo{

        /**
         * 电子票码
         */
        @Field(value = "ETicketNo")
        private String eTicketNo;

        /**
         * 二维码地址
         */
        @Field(value = "ETicketUrl")
        private String eTicketUrl;

        /**
         * 是否实名:0否 1:是
         */
        @Field(value = "realFlag")
        private int realFlag;

        /**
         * 实名对应使用人姓名
         */
        @Field(value = "Name")
        private String name;

        /**
         * 实名对应使用人手机号码
         */
        @Field(value = "Mobile")
        private String mobile;

        /**
         * 实名对应使用人证件号
         */
        @Field(value = "CertNo")
        private String certNo;

        /**
         * 状态 0未使用 1已使用 2已冻结(退单中) 3已退
         */
        @Field(value = "Status")
        private int status;

        public String geteTicketNo() {
            return eTicketNo;
        }

        public void seteTicketNo(String eTicketNo) {
            this.eTicketNo = eTicketNo;
        }

        public String geteTicketUrl() {
            return eTicketUrl;
        }

        public void seteTicketUrl(String eTicketUrl) {
            this.eTicketUrl = eTicketUrl;
        }

        public int getRealFlag() {
            return realFlag;
        }

        public void setRealFlag(int realFlag) {
            this.realFlag = realFlag;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public String getMobile() {
            return mobile;
        }

        public void setMobile(String mobile) {
            this.mobile = mobile;
        }

        public String getCertNo() {
            return certNo;
        }

        public void setCertNo(String certNo) {
            this.certNo = certNo;
        }

        public int getStatus() {
            return status;
        }

        public void setStatus(int status) {
            this.status = status;
        }
    }
}
