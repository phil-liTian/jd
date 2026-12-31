package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 卡券信息实体DTO【有页码分页】
 */
@Data
@Schema(description = "卡券信息实体DTO【有页码分页】")
@EqualsAndHashCode(callSuper = true)
public class VoucherDetailsListView extends VoucherDetailsListViewBase {


}
