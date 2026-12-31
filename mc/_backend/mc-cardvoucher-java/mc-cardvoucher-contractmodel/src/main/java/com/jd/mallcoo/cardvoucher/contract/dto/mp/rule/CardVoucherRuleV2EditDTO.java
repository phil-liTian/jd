package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 券模板编辑数据响应 DTO
 * <p>
 * 有草稿 → 返回草稿数据；无草稿 → 返回主表数据
 */
@Data
@Schema(description = "券模板编辑数据响应")
public class CardVoucherRuleV2EditDTO {

    /** 模板为激活状态时可勾选应用至全部（applyToAll） */
    @Schema(description = "是否可勾选应用至全部（仅 ruleStatus=Active 时为 true）")
    private Boolean canApplayAll;

    /** 是否应用至所有已发出的券 */
    @Schema(description = "是否应用至所有已发出的券")
    private Boolean applyToAll;

    /** 券模板数据 */
    @Schema(description = "券模板数据")
    private CardVoucherRuleV2DTO rule;

    /** 可发放方组织架构列表 */
    @Schema(description = "可发放方组织架构列表")
    private List<CardVoucherRuleOrgDTO> orgSendList;

    /** 可核销方组织架构列表 */
    @Schema(description = "可核销方组织架构列表")
    private List<CardVoucherRuleOrgDTO> orgVerifyList;
}
