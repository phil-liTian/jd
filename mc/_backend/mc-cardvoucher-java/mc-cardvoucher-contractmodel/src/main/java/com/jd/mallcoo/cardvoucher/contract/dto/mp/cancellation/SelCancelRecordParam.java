package com.jd.mallcoo.cardvoucher.contract.dto.mp.cancellation;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 撤销核销后台查询
 */
@Data
@Schema(description = "撤销核销后台查询")
public class SelCancelRecordParam {

    /**
     * 券名称
     */
    @JsonProperty("Name")
    @Schema(description = "券名称")
    private String name;

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 手机号码
     */
    @JsonProperty("Mobile")
    @Schema(description = "手机号码")
    private String mobile;

    /**
     * 昵称
     */
    @JsonProperty("NickName")
    @Schema(description = "昵称")
    private String nickName;

    /**
     * 操作人名称
     */
    @JsonProperty("OperatorName")
    @Schema(description = "操作人名称")
    private String operatorName;

    /**
     * 变更开始时间
     */
    @JsonProperty("StartTime")
    @Schema(description = "变更开始时间")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime startTime;

    /**
     * 变更结束时间
     */
    @JsonProperty("EndTime")
    @Schema(description = "变更结束时间")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime endTime;

    /**
     * 第几页
     */
    @JsonProperty("PageIndex")
    @Schema(description = "第几页")
    private Integer pageIndex;

    /**
     * 每页数据
     */
    @JsonProperty("PageSize")
    @Schema(description = "每页数据")
    private Integer pageSize;
}
