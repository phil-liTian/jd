package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 券模板中导入核销商户结果返回实体
 */
@Data
public class ImportVerifyShopOut {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 商户ID
     */
    @JsonProperty("ShopID")
    @Schema(description = "商户ID")
    private Long shopID;

    /**
     * 商户名称
     */
    @JsonProperty("ShopName")
    @Schema(description = "商户名称")
    private String shopName;

    /**
     * 导入结果描述（成功/失败 描述）
     */
    @JsonProperty("Message")
    @Schema(description = "导入结果描述（成功/失败 描述）")
    private String message;

    public ImportVerifyShopOut() {
    }

    public ImportVerifyShopOut(Long shopID, String message) {
        this.shopID = shopID;
        this.message = message;
    }

    public ImportVerifyShopOut(Long mallID, Long shopID, String shopName, String message) {
        this.mallID = mallID;
        this.shopID = shopID;
        this.shopName = shopName;
        this.message = message;
    }
}
