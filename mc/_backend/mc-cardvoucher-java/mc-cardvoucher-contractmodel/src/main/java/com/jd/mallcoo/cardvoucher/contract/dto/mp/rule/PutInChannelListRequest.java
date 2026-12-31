package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.BasePageListParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 券发放渠道列表查询请求
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "券发放渠道列表查询请求")
public class PutInChannelListRequest extends BasePageListParam {

    @Schema(description = "渠道编号（精确匹配）")
    private String channelNo;

    @Schema(description = "渠道名称（精确匹配）")
    private String name;

    @Schema(description = "状态：2=禁用(Freezed)，3=启用(Normal)")
    private Integer state;
}
