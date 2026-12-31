package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 券发放渠道列表项响应 DTO
 */
@Data
@Schema(description = "券发放渠道列表项")
public class PutInChannelListItemDTO {

    @Schema(description = "渠道ID")
    private long id;

    @Schema(description = "渠道编号")
    private String channelNo;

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

    @Schema(description = "状态：2=禁用(Freezed)，3=启用(Normal)")
    private int state;

    @Schema(description = "创建人名称")
    private String createName;

    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    @Schema(description = "最后修改人名称")
    private String updateName;

    @Schema(description = "最后修改时间")
    private LocalDateTime updateTime;
}
