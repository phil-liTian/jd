package com.jd.mallcoo.cardvoucher.dto.v1.donation.param;

import com.jd.mallcoo.cardvoucher.dto.BaseParam;

/**
 * 创建券转赠 接口入参
 */
public class CreateDonationRequest extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 组织架构节点ID（可核销方节点）
     */
    private long NodeID;

    /**
     * 券ID【与"VCode"二选一】
     */
    private long CouponID;

    /**
     * 券码【与"CouponID"二选一】
     */
    private String VCode;

    /**
     * 用户ID【必填】
     */
    private long UserID;

    public long getNodeID() {
        return NodeID;
    }

    public void setNodeID(long nodeID) {
        NodeID = nodeID;
    }

    public long getCouponID() {
        return CouponID;
    }

    public void setCouponID(long couponID) {
        CouponID = couponID;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String vCode) {
        VCode = vCode;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long userID) {
        UserID = userID;
    }
}