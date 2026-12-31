package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.BasePageListParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 投放渠道列表查询请求
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "投放渠道列表查询请求")
public class UseChannelListRequest extends BasePageListParam {

    @Schema(description = "渠道名称（模糊匹配）")
    private String name;
}
