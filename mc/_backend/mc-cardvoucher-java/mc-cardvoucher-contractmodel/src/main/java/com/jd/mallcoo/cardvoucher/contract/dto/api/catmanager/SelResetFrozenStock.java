package com.jd.mallcoo.cardvoucher.contract.dto.api.catmanager;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 解冻数据 通过冻结表ID再次冻结一组同样的数据
 */
@Data
@Schema(description = "解冻数据 通过冻结表ID再次冻结一组同样的数据")
public class SelResetFrozenStock {

    /**
     * 冻结表ID
     */
    @JsonProperty("ID")
    @Schema(description = "冻结表ID")
    private Long id;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 是否长时效二维码
     */
    @JsonProperty("IsLongQrCode")
    @Schema(description = "是否长时效二维码")
    private Boolean isLongQrCode;

    /**
     * 是否是商场用户:默认是
     */
    @JsonProperty("IsSPMallUser")
    @Schema(description = "是否是商场用户:默认是")
    private Boolean isSPMallUser;

    /**
     * 商家名称(商家用户时传递)
     */
    @JsonProperty("ShopName")
    @Schema(description = "商家名称(商家用户时传递)")
    private String shopName;

    /**
     * 默认构造函数
     */
    public SelResetFrozenStock() {
        this.isLongQrCode = false;
        this.isSPMallUser = true;
    }
}
