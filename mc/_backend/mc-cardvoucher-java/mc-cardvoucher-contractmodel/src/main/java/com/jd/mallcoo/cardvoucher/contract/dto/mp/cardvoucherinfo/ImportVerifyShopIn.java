package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 导入商户实体
 */
@Data
@Schema(description = "导入商户实体")
public class ImportVerifyShopIn {

    /**
     * 商户ID
     */
    @JsonProperty("ID")
    @Schema(description = "商户ID")
    private Long id;

    public ImportVerifyShopIn() {
    }

    public ImportVerifyShopIn(Long id) {
        this.id = id;
    }
}
