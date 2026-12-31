package com.jd.mallcoo.custom.contract.dto.shangjia;

import com.jd.mallcoo.custom.contract.base.BaseDto;

public class PhotoPointConfigResponse extends BaseDto {
    private Long shopId;
    private String shopName;
    private Boolean smallTicket;
    private Integer smallTicketLimt;
    private Boolean voucher;
    private Integer voucherLimt;
    private Boolean other;
    private Integer otherLimt;

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public Boolean getSmallTicket() {
        return smallTicket;
    }

    public void setSmallTicket(Boolean smallTicket) {
        this.smallTicket = smallTicket;
    }

    public Boolean getVoucher() {
        return voucher;
    }

    public void setVoucher(Boolean voucher) {
        this.voucher = voucher;
    }

    public Boolean getOther() {
        return other;
    }

    public void setOther(Boolean other) {
        this.other = other;
    }

    public Integer getSmallTicketLimt() {
        return smallTicketLimt;
    }

    public void setSmallTicketLimt(Integer smallTicketLimt) {
        this.smallTicketLimt = smallTicketLimt;
    }

    public Integer getVoucherLimt() {
        return voucherLimt;
    }

    public void setVoucherLimt(Integer voucherLimt) {
        this.voucherLimt = voucherLimt;
    }

    public Integer getOtherLimt() {
        return otherLimt;
    }

    public void setOtherLimt(Integer otherLimt) {
        this.otherLimt = otherLimt;
    }
}
