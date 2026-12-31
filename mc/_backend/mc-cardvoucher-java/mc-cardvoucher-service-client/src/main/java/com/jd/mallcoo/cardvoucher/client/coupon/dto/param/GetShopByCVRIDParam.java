package com.jd.mallcoo.cardvoucher.client.coupon.dto.param;

import io.swagger.v3.oas.annotations.media.Schema;

import java.io.Serializable;

/**
 * 根据券模板ID获取商户参数
 */
public class GetShopByCVRIDParam implements Serializable {
    private static final long serialVersionUID = 1L;

    @Schema(description = "商场ID【已废弃，请使用NodeID】", required = false)
    @Deprecated
    private long MallID;

    @Schema(description = "组织架构节点ID", required = false)
    private long NodeID;

    @Schema(description = "券模板ID【必填】", required = true)
    private long CVRID;

    @Deprecated
    public long getMallID() {
        return MallID;
    }

    @Deprecated
    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getNodeID() {
        return NodeID;
    }

    public void setNodeID(long NodeID) {
        this.NodeID = NodeID;
    }

    public long getCVRID() {
        return CVRID;
    }

    public void setCVRID(long CVRID) {
        this.CVRID = CVRID;
    }
}
