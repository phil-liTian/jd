package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 投放渠道列表项响应 DTO
 */
@Data
@Schema(description = "投放渠道列表项")
public class UseChannelListItemDTO {

    @Schema(description = "渠道ID")
    private long id;

    @Schema(description = "渠道名称")
    private String name;

    @Schema(description = "枚举对应值")
    private int channelEnumValue;

    @Schema(description = "渠道类型：1=标准(Standard)，2=定制(Custom)")
    private int channelType;

    @Schema(description = "组织架构节点ID集合（标准渠道为空）")
    private List<Long> nodeIDList;

    @Schema(description = "描述")
    private String desc;

    @Schema(description = "创建人名称")
    private String createName;

    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    @Schema(description = "最后修改人名称")
    private String updateName;

    @Schema(description = "最后修改时间")
    private LocalDateTime updateTime;
}
