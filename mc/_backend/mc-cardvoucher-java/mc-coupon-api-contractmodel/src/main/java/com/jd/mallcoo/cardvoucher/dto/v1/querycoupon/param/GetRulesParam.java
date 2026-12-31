package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 获取可用券模板入参[参数]
 * 对应C#: GetRulesParam
 */
@Data
@Schema(description = "获取可用券模板入参")
public class GetRulesParam implements Serializable {

    private static final long serialVersionUID = 1L;

    @Deprecated
    @Schema(description = "集团ID（已废弃，请使用NodeIDList）")
    private Long groupID;

    @Deprecated
    @Schema(description = "商场ID（已废弃，请使用NodeIDList）")
    private Long mallID;

    @Deprecated
    @Schema(description = "商家ID（已废弃，请使用NodeIDList）")
    private Long shopID;

    @Schema(description = "组织架构节点ID集合")
    private List<Long> nodeIDList;

    @Schema(description = "券模板名称（标题）")
    private String name;

    @Schema(description = "券模板编号(各券模块自己的编号)")
    private String platformRuleNo;

    @Schema(description = "每页数量，默认为10")
    private int pageSize = 10;

    @Schema(description = "分页 页码，默认为1")
    private int pageIndex = 1;

    @Schema(description = "卡券类型")
    private String type;

    @Deprecated
    @Schema(description = "核销方（已废弃）")
    private Integer verification;

    @Schema(description = "券模板状态")
    private Integer cardVoucherRuleStatus;

    @Schema(description = "是否仅获取有效可用的数据")
    private Boolean isOnlyValidData = false;

    @Deprecated
    @Schema(description = "集团券模板编号（已废弃）")
    private String groupRuleNo;

    @Deprecated
    @Schema(description = "所属方类别（已废弃）")
    private int blevelType;

    @Schema(description = "支持的适用业务集合")
    private List<Integer> applyChannelList;

    @Schema(description = "创建时间-开始时间")
    private LocalDateTime createTimeStart;

    @Schema(description = "创建时间-结束时间")
    private LocalDateTime createTimeEnd;

    @Schema(description = "修改时间-开始时间")
    private LocalDateTime updateTimeStart;

    @Schema(description = "修改时间-结束时间")
    private LocalDateTime updateTimeEnd;


    @Schema(description = "券平台类别")
    private int platformType;

    public GetRulesParam() {
        this.pageSize = 10;
        this.pageIndex = 1;
        this.verification = 0;
        this.isOnlyValidData = false;
    }
}
