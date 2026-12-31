package com.jd.mallcoo.cardvoucher.dto.v1.donation.param;

import com.jd.mallcoo.cardvoucher.dto.BaseParam;

/**
 * 领取券转赠 接口入参
 */
public class ReceiveDonationRequest extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 组织架构节点ID（可核销方节点）
     */
    private long NodeID;

    /**
     * 领取用户ID【必填】
     */
    private long UserID;

    /**
     * 转赠标识号【必填】
     */
    private String DonationNo;

    public long getNodeID() {
        return NodeID;
    }

    public void setNodeID(long nodeID) {
        NodeID = nodeID;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long userID) {
        UserID = userID;
    }

    public String getDonationNo() {
        return DonationNo;
    }

    public void setDonationNo(String donationNo) {
        DonationNo = donationNo;
    }
}