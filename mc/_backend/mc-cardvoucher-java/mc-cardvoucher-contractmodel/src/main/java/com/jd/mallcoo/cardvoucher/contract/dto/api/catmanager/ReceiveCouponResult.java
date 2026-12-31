package com.jd.mallcoo.cardvoucher.contract.dto.api.catmanager;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 发券结果
 */
@Data
@Schema(description = "发券结果")
public class ReceiveCouponResult {

    /**
     * 券名称
     */
    @JsonProperty("CVRName")
    @Schema(description = "券名称")
    private String cvrName;

    /**
     * 卡券类型
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 券有效期描述
     */
    @JsonProperty("TermOfValidity")
    @Schema(description = "券有效期描述")
    private String termOfValidity;

    /**
     * 发券张数
     */
    @JsonProperty("TotalCount")
    @Schema(description = "发券张数")
    private Integer totalCount;

    /**
     * 副标题
     */
    @JsonProperty("SubTitle")
    @Schema(description = "副标题")
    private String subTitle;

    /**
     * 描述
     */
    @JsonProperty("Desc")
    @Schema(description = "描述")
    private String desc;

    /**
     * 描述对应ID1：已过期  2：已发完  3：领取成功  4：重复领取  5：已被领完
     */
    @JsonProperty("DescID")
    @Schema(description = "描述对应ID1：已过期  2：已发完  3：领取成功  4：重复领取  5：已被领完")
    private Integer descID;
}
