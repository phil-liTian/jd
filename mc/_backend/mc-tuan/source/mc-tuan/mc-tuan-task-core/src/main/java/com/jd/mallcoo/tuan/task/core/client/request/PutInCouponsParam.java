package com.jd.mallcoo.tuan.task.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.task.core.client.dto.PutInCouponEntity;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.ArrayList;
import java.util.List;

@Data
public class PutInCouponsParam {

    @Schema(description = "集团ID【集团业务必填，否则请勿传入】")
    @JsonProperty("GroupID")
    private Long groupID;

    @Schema(description = "商场ID【商场业务必填，集团业务请勿传入】")
    @JsonProperty("MallID")
    private Long mallID;

    @Schema(description = "商户ID【商户业务必填，其它业务请勿传入】")
    @JsonProperty("ShopID")
    private Long shopID;

    @Schema(description = "操作人ID【必填】")
    @JsonProperty("UserID")
    private Long userID;

    @Schema(description = "操作人姓名【必填】")
    @JsonProperty("UserName")
    private String userName;

    @Schema(description = "新增的卡券投放【新增必填】")
    @JsonProperty("AddPutInCoupon")
    private List<PutInCouponEntity> addPutInCoupon;

    @Schema(description = "修改的卡券投放信息【修改必填】")
    @JsonProperty("UpdatePutInCoupon")
    private List<PutInCouponEntity> updatePutInCoupon;

    @Schema(description = "删除的卡券投放信息，回收此投放的库存，并且将库存状态置为删除【删除必填】")
    @JsonProperty("DeletePutInCoupon")
    private List<PutInCouponEntity> deletePutInCoupon;

    public PutInCouponsParam() {
        this.addPutInCoupon = new ArrayList<>();
        this.updatePutInCoupon = new ArrayList<>();
        this.deletePutInCoupon = new ArrayList<>();
    }
}
