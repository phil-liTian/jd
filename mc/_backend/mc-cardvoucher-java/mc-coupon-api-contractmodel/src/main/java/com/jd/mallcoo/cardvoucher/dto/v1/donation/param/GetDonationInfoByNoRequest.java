package com.jd.mallcoo.cardvoucher.dto.v1.donation.param;

import com.jd.mallcoo.cardvoucher.dto.BaseParam;

/**
 * 获取指定转赠信息 接口入参
 */
public class GetDonationInfoByNoRequest extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 组织架构节点ID（可核销方节点）
     */
    private long NodeID;

    /**
     * 转赠标识号
     */
    private String DonationNo;

    public long getNodeID() {
        return NodeID;
    }

    public void setNodeID(long nodeID) {
        NodeID = nodeID;
    }

    public String getDonationNo() {
        return DonationNo;
    }

    public void setDonationNo(String donationNo) {
        DonationNo = donationNo;
    }
}