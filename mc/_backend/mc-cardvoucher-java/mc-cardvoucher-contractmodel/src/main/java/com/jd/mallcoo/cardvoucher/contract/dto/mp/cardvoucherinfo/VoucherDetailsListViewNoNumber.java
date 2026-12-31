package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.enums.PageType;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 券明细列表查询实体【支持无页码分页】
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "券明细列表查询实体【支持无页码分页】")
public class VoucherDetailsListViewNoNumber extends VoucherDetailsListViewBase {

    /**
     * 分页ID【主键ID】
     */
    @JsonProperty("PageID")
    @Schema(description = "分页ID【主键ID】")
    private Long pageID;

    /**
     * 分页类别
     */
    @JsonProperty("PageType")
    @Schema(description = "分页类别")
    private int pageType;


}
