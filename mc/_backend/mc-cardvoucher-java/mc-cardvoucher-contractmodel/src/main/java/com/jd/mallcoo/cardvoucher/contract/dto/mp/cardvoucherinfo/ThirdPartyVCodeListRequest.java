package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;
import lombok.ToString;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * 第三方券分页查询请求
 * <p>
 * 字段对齐 {@link com.jd.mallcoo.cardvoucher.mp.repository.info.ThirdPartyVCodeRepository#getSelectWhere}
 * 支持的筛选条件，查询表为 ThirdPartyVCode。不再依赖 MallID/GroupID。
 */
@Data
@EqualsAndHashCode(callSuper = false)
@ToString
@Schema(description = "第三方券分页查询请求")
public class ThirdPartyVCodeListRequest implements Serializable {

    private static final long serialVersionUID = 1L;

    @Schema(description = "页数")
    private Integer pageIndex;

    @Schema(description = "数量")
    private Integer pageSize;

    @Schema(description = "卡券模板ID")
    private Long cardVoucherRuleID;

    @Schema(description = "卡券模板编号")
    private String ruleNo;

    @Schema(description = "券名称（关联 CardVoucherInfo.Name / CardVoucherRule.Name 模糊筛选）")
    private String name;

    @Schema(description = "三方名（关联 CardVoucherInfo.ThirdPartyName / CardVoucherRule.TprName 模糊筛选）")
    private String thirdPartyName;

    @Schema(description = "三方券模板编号（关联 CardVoucherRule.TprNo 精确筛选）")
    private String tprNo;

    @Schema(description = "卡券ID")
    private Long cardVoucherInfoID;

    @Schema(description = "卡券类型")
    private Integer type;

    @Schema(description = "券码")
    private String vCode;

    @Schema(description = "使用状态")
    private Integer useState;

    @Schema(description = "状态")
    private Integer state;

    @Schema(description = "批次编号")
    private String batchNumber;

    @Schema(description = "导入时间-开始")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime importTimeBegin;

    @Schema(description = "导入时间-结束")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime importTimeEnd;
}
