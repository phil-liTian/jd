package com.jd.mallcoo.custom.contract.dto.sanlitun;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author jiangzhiwei15
 */
public class SharingFinishOrderParam extends BaseMallIDRequest {

    /**
     * 店铺ID
     */
    private Long shopId;

    /**
     * 完结分账单号，业务完结分账单号，注意唯一
     */
    private String sharingOrderNo;

    /**
     * 业务订单号
     */
    private String orderNo;

    /**
     * 完结描述
     */
    private String description;

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public String getSharingOrderNo() {
        return sharingOrderNo;
    }

    public void setSharingOrderNo(String sharingOrderNo) {
        this.sharingOrderNo = sharingOrderNo;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

}
