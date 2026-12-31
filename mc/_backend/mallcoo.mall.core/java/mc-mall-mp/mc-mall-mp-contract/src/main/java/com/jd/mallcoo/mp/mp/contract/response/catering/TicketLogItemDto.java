package com.jd.mallcoo.mp.mp.contract.response.catering;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.Date;

/**
 * 排号日志项DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "排号日志项")
public class TicketLogItemDto {

    @Schema(description = "日志ID")
    private Long id;

    @Schema(description = "排号ID")
    private Long ticketId;

    @Schema(description = "操作类型")
    private String operationType;

    @Schema(description = "操作描述")
    private String operationDesc;

    @Schema(description = "操作前状态")
    private String beforeStatus;

    @Schema(description = "操作后状态")
    private String afterStatus;

    @Schema(description = "操作人")
    private String operator;

    @Schema(description = "操作时间")
    private Date createTime;

    @Schema(description = "备注")
    private String remark;
}
