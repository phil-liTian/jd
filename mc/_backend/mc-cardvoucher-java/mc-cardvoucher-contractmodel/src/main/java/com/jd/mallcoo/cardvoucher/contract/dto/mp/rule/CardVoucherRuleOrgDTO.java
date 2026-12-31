package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 券模板组织架构 DTO（API 入参）
 * <p>
 * 对应实体: CardVoucherRuleOrg，仅包含客户端可设置的字段
 */
@Data
@Schema(description = "券模板组织架构 DTO")
public class CardVoucherRuleOrgDTO {

    /**
     * 节点类型
     */
    @Schema(description = "节点类型")
    private Integer nodeType;

    /**
     * 节点ID
     */
    @Schema(description = "节点ID")
    private Long nodeId;

    /**
     * 父级节点ID
     */
    @Schema(description = "父级节点ID")
    private Long parentId;

    /**
     * 节点名
     */
    @Schema(description = "节点名")
    private String nodeName;

    /**
     * 是否选中（true=用户真实选择的节点，false=关联父级节点）
     */
    @Schema(description = "是否选中")
    private Boolean selected;

    @Schema(description = "节点名称描述（拼接多级节点名用于页面显示，如：项目节点名/项目子节点名）")
    private String nodeNameDesc;

    @Schema(description = "关联节点ID串，使用/分隔，例如：31/11")
    private String relatedIdStr;
}