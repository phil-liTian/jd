package com.jd.mallcoo.cardvoucher.contract.dto.api.catmanager;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 返回卡券选择列表
 */
@Data
public class RefCouponListModel {

    /**
     * 主键ID
     */
    @JsonProperty("ID")
    @Schema(description = "主键ID")
    private Long id;

    /**
     * 卡券模板ID
     */
    @JsonProperty("CVRID")
    @Schema(description = "卡券模板ID")
    private Long cvrid;

    /**
     * 卡券模板名称
     */
    @JsonProperty("CVRName")
    @Schema(description = "卡券模板名称")
    private String cvrName;

    /**
     * 投放ID
     */
    @JsonProperty("PICMID")
    @Schema(description = "投放ID")
    private Long picmid;

    /**
     * 卡券类型
     *
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 投放券状态(1正常券、2无库存券、3过期券)
     */
    @JsonProperty("PutCouponStatus")
    @Schema(description = "投放券状态(1正常券、2无库存券、3过期券)")
    private Integer putCouponStatus;

    /**
     * 剩余库存
     */
    @JsonProperty("StoreOverCount")
    @Schema(description = "剩余库存")
    private Integer storeOverCount;

    /**
     * 有效期描述(拼接)
     */
    @JsonProperty("CVRValidity")
    @Schema(description = "有效期描述(拼接)")
    private String cvrValidity;
}
