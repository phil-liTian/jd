package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.fasterxml.jackson.annotation.JsonProperty;

public class GetPresentTxnPara extends XingHeBasePara{
    /**
     * 操作卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 查询赠送、领用类型
     */
    @JsonProperty("PresentType")
    private String presentType;

    /**
     * 赠送状态
     */
    @JsonProperty("Status")
    private String status;



    /**
     * 起始日期
     */
    @JsonProperty("DateFrom")
    private String dateFrom;

    /**
     * 终止日期
     */
    @JsonProperty("DateTo")
    private String dateTo;

    public String getDateFrom() {
        return dateFrom;
    }

    public void setDateFrom(String dateFrom) {
        this.dateFrom = dateFrom;
    }

    public String getDateTo() {
        return dateTo;
    }

    public void setDateTo(String dateTo) {
        this.dateTo = dateTo;
    }


    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getPresentType() {
        return presentType;
    }

    public void setPresentType(String presentType) {
        this.presentType = presentType;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }
}
