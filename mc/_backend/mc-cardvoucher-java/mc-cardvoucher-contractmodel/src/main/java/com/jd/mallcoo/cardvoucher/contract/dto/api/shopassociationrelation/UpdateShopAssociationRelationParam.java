package com.jd.mallcoo.cardvoucher.contract.dto.api.shopassociationrelation;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;
import com.jd.mallcoo.cardvoucher.contract.dto.openapi.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.time.LocalDateTime;

/**
 * 更新商户关联关系接口参数
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class UpdateShopAssociationRelationParam extends BaseParam {

    /**
     * 更新数据类型 1：优惠 2：团购【必传】【查询值】 3:活动
     */
    @JsonProperty("Type")
    @Schema(description = "更新数据类型 1：优惠 2：团购【必传】【查询值】 3:活动")
    private Integer type;

    /**
     * 商场ID【必传】【查询值】
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID【必传】【查询值】")
    private Long mallID;

    /**
     * 第三方ID[例如：优惠ID、团购ID]【必传】【查询值】
     */
    @JsonProperty("ThirdPartyID")
    @Schema(description = "第三方ID[例如：优惠ID、团购ID]【必传】【查询值】")
    private String thirdPartyID;

    /**
     * 业务有效期开始时间【必传】【修改值】
     */
    @JsonProperty("StartTime")
    @Schema(description = "业务有效期开始时间【必传】【修改值】")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime startTime;

    /**
     * 业务有效期结束时间【必传】【修改值】
     */
    @JsonProperty("EndTime")
    @Schema(description = "业务有效期结束时间【必传】【修改值】")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime endTime;

    /**
     * 业务状态[删除|-1 冻结或禁用|0  正常或启用|1  过期|-2]【必传】【修改值】
     */
    @JsonProperty("Status")
    @Schema(description = "业务状态[删除|-1 冻结或禁用|0  正常或启用|1  过期|-2]【必传】【修改值】")
    private Integer status;
}
