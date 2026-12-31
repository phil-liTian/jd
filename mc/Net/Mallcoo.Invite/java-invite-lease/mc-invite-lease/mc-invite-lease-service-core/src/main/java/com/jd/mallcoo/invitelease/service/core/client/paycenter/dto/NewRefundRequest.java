package com.jd.mallcoo.invitelease.service.core.client.paycenter.dto;

import java.util.List;

public class NewRefundRequest extends  RefundRequest {
    /**
     * 分账退回业务单号
     */
    private String sharingReturnNo;

    /**
     * 需要进行分账退回数据
     */
    private List<SharingReturn> sharingReturnData;

    /**
     * 补差回退数据
     */
    private SubsidyReturnEntity subsidyReturnEntity;

    public String getSharingReturnNo() {
        return sharingReturnNo;
    }

    public void setSharingReturnNo(String sharingReturnNo) {
        this.sharingReturnNo = sharingReturnNo;
    }

    public List<SharingReturn> getSharingReturnData() {
        return sharingReturnData;
    }

    public void setSharingReturnData(List<SharingReturn> sharingReturnData) {
        this.sharingReturnData = sharingReturnData;
    }

    public SubsidyReturnEntity getSubsidyReturnEntity() {
        return subsidyReturnEntity;
    }

    public void setSubsidyReturnEntity(SubsidyReturnEntity subsidyReturnEntity) {
        this.subsidyReturnEntity = subsidyReturnEntity;
    }

    public  static  class  SharingReturn{
        /**
         * 商户Id，提供更快捷的账号选择方式，这个账号的优先级比mchid的优先级高，只有当这个只传入0的时候，才会去mchid
         */
        public Long shopId;

        /**
         * 商户商户号ID
         */
        public String mchId;

        /**
         * 回退金额
         */
        public Double returnAmount;

        /**
         * 回退描述
         */
        public String description;

        public Long getShopId() {
            return shopId;
        }

        public void setShopId(Long shopId) {
            this.shopId = shopId;
        }

        public String getMchId() {
            return mchId;
        }

        public void setMchId(String mchId) {
            this.mchId = mchId;
        }

        public Double getReturnAmount() {
            return returnAmount;
        }

        public void setReturnAmount(Double returnAmount) {
            this.returnAmount = returnAmount;
        }

        public String getDescription() {
            return description;
        }

        public void setDescription(String description) {
            this.description = description;
        }
    }

    public static  class  SubsidyReturnEntity{
        /**
         * 业务补差回退订单号
         */
        private String subsidyReturnNo;

        //
        // 摘要:
        //     补差回退金额
        private Double subsidyReturnAmount;

        //
        // 摘要:
        //     根据比例进行退款（如果需要支付中心自己计算金额，请这个字段传入true）
        private Boolean returnAmountFromProportion;

        //
        // 摘要:
        //     补差回退描述
        private String subsidyReturnDescription;

        public String getSubsidyReturnNo() {
            return subsidyReturnNo;
        }

        public void setSubsidyReturnNo(String subsidyReturnNo) {
            this.subsidyReturnNo = subsidyReturnNo;
        }

        public Double getSubsidyReturnAmount() {
            return subsidyReturnAmount;
        }

        public void setSubsidyReturnAmount(Double subsidyReturnAmount) {
            this.subsidyReturnAmount = subsidyReturnAmount;
        }

        public Boolean getReturnAmountFromProportion() {
            return returnAmountFromProportion;
        }

        public void setReturnAmountFromProportion(Boolean returnAmountFromProportion) {
            this.returnAmountFromProportion = returnAmountFromProportion;
        }

        public String getSubsidyReturnDescription() {
            return subsidyReturnDescription;
        }

        public void setSubsidyReturnDescription(String subsidyReturnDescription) {
            this.subsidyReturnDescription = subsidyReturnDescription;
        }
    }
}
