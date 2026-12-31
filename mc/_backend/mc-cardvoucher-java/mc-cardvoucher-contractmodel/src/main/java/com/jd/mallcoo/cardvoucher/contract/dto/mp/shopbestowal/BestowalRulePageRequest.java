package com.jd.mallcoo.cardvoucher.contract.dto.mp.shopbestowal;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 商家券模板赠与商场列表 接口入参
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "商家券模板赠与商场列表 接口入参")
public class BestowalRulePageRequest extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【必填】
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID【必填】")
    private Long mallID;

    /**
     * 商户ID【必填】
     */
    @JsonProperty("ShopID")
    @Schema(description = "商户ID【必填】")
    private Long shopID;

    /**
     * 券名称搜索【选填】
     */
    @JsonProperty("Name")
    @Schema(description = "券名称搜索【选填】")
    private String name;

    /**
     * 券类型【选填】
     *
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "券类型【选填】")
    private Integer type;

    /**
     * 当前页码，从 1 开始【必填】
     */
    @JsonProperty("PageIndex")
    @Schema(description = "当前页码，从 1 开始【必填】")
    private Integer pageIndex;

    /**
     * 每页条数【必填】
     */
    @JsonProperty("PageSize")
    @Schema(description = "每页条数【必填】")
    private Integer pageSize;

    /**
     * 有剩余库存（true：有剩余库存，false：全部）【选填】
     */
    @JsonProperty("IsStock")
    @Schema(description = "有剩余库存（true：有剩余库存，false：全部）【选填】")
    private Boolean isStock;

    /**
     * 构造函数
     */
    public BestowalRulePageRequest() {
        this.pageIndex = 1;
        this.pageSize = 20;
        this.isStock = false;
    }
}
