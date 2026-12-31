package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.openapi.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 猫管家已核销列表查询接口参数
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class GetVerifyListParam extends BaseParam {

    /**
     * 商场ID
     */
    @JsonProperty("mallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 用户ID
     */
    @JsonProperty("userID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 数量
     */
    @JsonProperty("pageSize")
    @Schema(description = "数量")
    private Integer pageSize;

    /**
     * 页数
     */
    @JsonProperty("pageIndex")
    @Schema(description = "页数")
    private Integer pageIndex;

    /**
     * 默认构造函数
     */
    public GetVerifyListParam() {
        this.pageSize = 10;
        this.pageIndex = 1;
    }
}
