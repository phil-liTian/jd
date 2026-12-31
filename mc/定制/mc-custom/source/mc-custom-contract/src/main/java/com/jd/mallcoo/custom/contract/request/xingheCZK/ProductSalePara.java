package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

public class ProductSalePara extends XingHeBasePara{

    @JsonProperty("MerId")
    private String merId;

    @JsonProperty("TotalAmount")
    private String totalAmount;

    @JsonProperty("TotalPayAmount")
    private String totalPayAmount;

    @JsonProperty("DiscountAmount")
    private String discountAmount;

    @JsonProperty("BillNo")
    private String billNo;

    @JsonProperty("CardNum")
    private String cardNum;

    @JsonProperty("BuyChannel")
    private String buyChannel;

    /**
     * 真实姓名
     */
    @JsonProperty("RealName")
    private String realName;

    @JsonProperty("OrderDetails")
    private List<OrderDetail> orderDetails;

    @JsonProperty("AuthInfo")
    private AuthInfo authInfo;

    public String getDiscountAmount() {
        return discountAmount;
    }

    public void setDiscountAmount(String discountAmount) {
        this.discountAmount = discountAmount;
    }

    public String getMerId() {
        return merId;
    }

    public void setMerId(String merId) {
        this.merId = merId;
    }

    public String getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(String totalAmount) {
        this.totalAmount = totalAmount;
    }

    public String getTotalPayAmount() {
        return totalPayAmount;
    }

    public void setTotalPayAmount(String totalPayAmount) {
        this.totalPayAmount = totalPayAmount;
    }

    public String getBillNo() {
        return billNo;
    }

    public void setBillNo(String billNo) {
        this.billNo = billNo;
    }

    public String getCardNum() {
        return cardNum;
    }

    public void setCardNum(String cardNum) {
        this.cardNum = cardNum;
    }

    public String getBuyChannel() {
        return buyChannel;
    }

    public void setBuyChannel(String buyChannel) {
        this.buyChannel = buyChannel;
    }

    public String getRealName() {
        return realName;
    }

    public void setRealName(String realName) {
        this.realName = realName;
    }

    public List<OrderDetail> getOrderDetails() {
        return orderDetails;
    }

    public void setOrderDetails(List<OrderDetail> orderDetails) {
        this.orderDetails = orderDetails;
    }

    public AuthInfo getAuthInfo() {
        return authInfo;
    }

    public void setAuthInfo(AuthInfo authInfo) {
        this.authInfo = authInfo;
    }

    public static class OrderDetail {
        /**
         * 商品号
         */
        @JsonProperty("ProductId")
        private String productId;

        /**
         * 商品数量
         */
        @JsonProperty("Num")
        private String num;

        /**
         * 商品面值，单位元，2位小数
         */
        @JsonProperty("Amount")
        private String amount;

        /**
         * 商品支付金额，单位元，2位小数
         */
        @JsonProperty("PayAmount")
        private String payAmount;

        public String getProductId() {
            return productId;
        }

        public void setProductId(String productId) {
            this.productId = productId;
        }

        public String getNum() {
            return num;
        }

        public void setNum(String num) {
            this.num = num;
        }

        public String getAmount() {
            return amount;
        }

        public void setAmount(String amount) {
            this.amount = amount;
        }

        public String getPayAmount() {
            return payAmount;
        }

        public void setPayAmount(String payAmount) {
            this.payAmount = payAmount;
        }
    }

    public static class AuthInfo {
        /**
         * 真实姓名
         */
        @JsonProperty("RealName")
        private String realName;

        /**
         * 认证类型，可选值为P-个人，C-企业
         */
        @JsonProperty("Type")
        private String type;

        /**
         * 证件类型，可选值为身份证 01；军人身份证件 02；护照 03；户口簿 04；回乡证 05；港澳台居民通行证 06；营业执照 07；事业单位法人证书 08；税务登记证
         * 09；组织机构代码证 10；武警身份证件 11；其他证件 12；
         */
        @JsonProperty("CertType")
        private String certType;

        /**
         * 证件号码
         */
        @JsonProperty("CertNo")
        private String certNo;

        /**
         * 购买人手机号
         */
        @JsonProperty("MobilePhone")
        private String mobilePhone;

        /**
         * 代理人名称
         */
        @JsonProperty("AgentName")
        private String agentName;

        /**
         * 代理人证件类型，可选值为身份证 01；军人身份证件 02；护照 03；户口簿 04；回乡证 05；港澳台居民通行证 06；营业执照 07；事业单位法人证书 08；税务登记证
         * 09；组织机构代码证 10；武警身份证件 11；其他证件 12；
         */
        @JsonProperty("AgentCertType")
        private String agentCertType;

        /**
         * 代理人证件号码
         */
        @JsonProperty("AgentCertNo")
        private String agentCertNo;

        /**
         * 代理人联系方式
         */
        @JsonProperty("AgentMobile")
        private String agentMobile;

        public String getRealName() {
            return realName;
        }

        public void setRealName(String realName) {
            this.realName = realName;
        }

        public String getType() {
            return type;
        }

        public void setType(String type) {
            this.type = type;
        }

        public String getCertType() {
            return certType;
        }

        public void setCertType(String certType) {
            this.certType = certType;
        }

        public String getCertNo() {
            return certNo;
        }

        public void setCertNo(String certNo) {
            this.certNo = certNo;
        }

        public String getMobilePhone() {
            return mobilePhone;
        }

        public void setMobilePhone(String mobilePhone) {
            this.mobilePhone = mobilePhone;
        }

        public String getAgentName() {
            return agentName;
        }

        public void setAgentName(String agentName) {
            this.agentName = agentName;
        }

        public String getAgentCertType() {
            return agentCertType;
        }

        public void setAgentCertType(String agentCertType) {
            this.agentCertType = agentCertType;
        }

        public String getAgentCertNo() {
            return agentCertNo;
        }

        public void setAgentCertNo(String agentCertNo) {
            this.agentCertNo = agentCertNo;
        }

        public String getAgentMobile() {
            return agentMobile;
        }

        public void setAgentMobile(String agentMobile) {
            this.agentMobile = agentMobile;
        }
    }

}
