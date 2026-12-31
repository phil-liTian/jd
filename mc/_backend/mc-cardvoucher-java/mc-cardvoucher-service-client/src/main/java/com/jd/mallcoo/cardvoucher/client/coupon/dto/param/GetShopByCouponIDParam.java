package com.jd.mallcoo.cardvoucher.client.coupon.dto.param;

import io.swagger.v3.oas.annotations.media.Schema;
import io.swagger.v3.oas.annotations.tags.Tag;

/**
 * 根据券ID获取其对应商户以及业态基本信息 入参
 */
@Tag(name = "根据券ID获取其对应商户以及业态基本信息 入参")
public class GetShopByCouponIDParam {
    @Schema(description = "商场ID【已废弃，请使用NodeID】", required = false)
    @Deprecated
    private long MallID;

    @Schema(description = "组织架构节点ID", required = false)
    private long NodeID;

    @Schema(description = "券ID【必填】", required = true)
    private long CouponID;

    @Schema(description = "数据类型（1|更早的数据）", required = true)
    private int DataType;

    @Deprecated
    public long getMallID() {
        return MallID;
    }

    @Deprecated
    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public long getNodeID() {
        return NodeID;
    }

    public void setNodeID(long NodeID) {
        this.NodeID = NodeID;
    }

    public long getCouponID() {
        return CouponID;
    }

    public void setCouponID(long CouponID) {
        this.CouponID = CouponID;
    }

    public int getDataType() {
        return DataType;
    }

    public void setDataType(int DataType) {
        this.DataType = DataType;
    }
}
