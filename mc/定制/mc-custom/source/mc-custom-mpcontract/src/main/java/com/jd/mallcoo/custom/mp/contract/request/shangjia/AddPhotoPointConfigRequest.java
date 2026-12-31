package com.jd.mallcoo.custom.mp.contract.request.shangjia;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

public class AddPhotoPointConfigRequest extends IdRequest {
    private Long shopId;
    private String shopName;
    private Boolean smallTicket;
    private Integer smallTicketLimt;
    private Boolean voucher;
    private Integer voucherLimt;
    private Boolean other;
    private Integer otherLimt;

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

    @Override
    public String validate() {
        if(shopId==null||shopId==0){
            shopId=0L;
            shopName="全局配置";
        }
        if(smallTicket==null){
            smallTicket=false;
        }
        if(smallTicket&&(smallTicketLimt==null||smallTicketLimt<=0)){
            return "小票上传张数必须大于0";
        }
        if(voucher==null){
            voucher=false;
        }
        if(voucher&&(voucherLimt==null||voucherLimt<=0)){
            return "凭证上传张数必须大于0";
        }
        if(other==null){
            other=false;
        }
        if(other&&(otherLimt==null||otherLimt<=0)){
            return "发票其他凭证上传张数必须大于0";
        }
        return super.validate();
    }
}
