package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.BasePageListParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 选券组件分页查询请求（V2）
 * <p>
 * 对齐 coupon-api GetRulesParam 可用筛选；mall/shop/group 已废弃不传；
 * nodeIDList 由服务端从登录态注入。
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "选券组件分页查询请求")
public class CardVoucherRuleV2SelectRequest extends BasePageListParam {

    @Schema(description = "券模板编号")
    private String ruleNo;

    @Schema(description = "券名称")
    private String name;

    @Schema(description = "券类型（逗号分隔，空则下游默认 1-5）")
    private String type;

    @Schema(description = "券平台类别")
    private Integer platformType;

    @Schema(description = "适用业务（逗号分隔）")
    private String applyChannel;

    @Schema(description = "是否仅获取有效可用数据")
    private Boolean isOnlyValidData = true;
}
