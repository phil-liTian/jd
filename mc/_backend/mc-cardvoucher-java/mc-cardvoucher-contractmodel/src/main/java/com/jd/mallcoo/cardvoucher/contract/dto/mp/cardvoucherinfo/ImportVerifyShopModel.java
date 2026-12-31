package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 券模板中导入核销商户结果实体
 */
@Data
public class ImportVerifyShopModel {

    /**
     * 总数量
     */
    @JsonProperty("SumCount")
    @Schema(description = "总数量")
    private Integer sumCount;

    /**
     * 成功数量
     */
    @JsonProperty("SuccessCount")
    @Schema(description = "成功数量")
    private Integer successCount;

    /**
     * 失败数量
     */
    @JsonProperty("FailCount")
    @Schema(description = "失败数量")
    private Integer failCount;

    /**
     * 成功的商户结果集合
     */
    @JsonProperty("Succ_VerifyShopList")
    @Schema(description = "成功的商户结果集合")
    private List<ImportVerifyShopOut> succVerifyShopList;

    /**
     * 失败的商户结果集合
     */
    @JsonProperty("Fail_VerifyShopList")
    @Schema(description = "失败的商户结果集合")
    private List<ImportVerifyShopOut> failVerifyShopList;
}
