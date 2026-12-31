package com.jd.mallcoo.custom.mp.contract.response.jinguanghua;

import java.io.Serializable;

/**
 * @author penghaiqing3
 * @date 2022/10/12 16:58
 * @desc
 */
public class StoreCardModel implements Serializable {
    private String storeCardOrderNo;
    private String storeCardNo;
    private String refundOrderNo;
    private int refundStatus;

    public String getStoreCardOrderNo() {
        return storeCardOrderNo;
    }

    public void setStoreCardOrderNo(String storeCardOrderNo) {
        this.storeCardOrderNo = storeCardOrderNo;
    }

    public String getStoreCardNo() {
        return storeCardNo;
    }

    public void setStoreCardNo(String storeCardNo) {
        this.storeCardNo = storeCardNo;
    }

    public String getRefundOrderNo() {
        return refundOrderNo;
    }

    public void setRefundOrderNo(String refundOrderNo) {
        this.refundOrderNo = refundOrderNo;
    }

    public int getRefundStatus() {
        return refundStatus;
    }

    public void setRefundStatus(int refundStatus) {
        this.refundStatus = refundStatus;
    }
}
