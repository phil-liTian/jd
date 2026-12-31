package com.jd.mallcoo.cardvoucher.coupon.param;

import io.swagger.v3.oas.annotations.media.Schema;
import io.swagger.v3.oas.annotations.tags.Tag;

import java.util.List;

/**
 * 获取当前用户的指定一张卡券详细信息 入参
 */
@Tag(name="获取当前用户的指定一张卡券详细信息 入参")
public class GetCVIDetailByIDAndUserParam {
    @Deprecated
    @Schema(description = "商场ID【已废弃，请使用 NodeIDList】", required = false)
    private long MallID;

    @Schema(description = "用户ID【必填】", required = true)
    private long UserID;

    @Schema(description = "券ID【与 VCode 二选一】", required = false)
    private long CouponID;

    @Schema(description = "券码【与 CouponID 二选一】", required = false)
    private String VCode;

    @Schema(description = "数据类型（1|更早的数据）", required = true)
    private int DataType;

    @Schema(description = "组织架构节点ID集合", required = false)
    private List<Long> NodeIDList;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long UserID) {
        this.UserID = UserID;
    }

    public long getCouponID() {
        return CouponID;
    }

    public void setCouponID(long CouponID) {
        this.CouponID = CouponID;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public int getDataType() {
        return DataType;
    }

    public void setDataType(int DataType) {
        this.DataType = DataType;
    }

    public List<Long> getNodeIDList() {
        return NodeIDList;
    }

    public void setNodeIDList(List<Long> NodeIDList) {
        this.NodeIDList = NodeIDList;
    }
}
