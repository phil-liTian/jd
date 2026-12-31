package com.jd.mallcoo.mp.mp.contract.request.mall;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 评论列表查询请求DTO
 * 对应 .NET MallController.CommentListView 参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "评论列表查询请求")
public class CommentListRequest {

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "评论类型")
    private Integer type;

    @Schema(description = "资源ID")
    private Long rid;

    @Schema(description = "JS回调函数")
    private String jsFunc;

    @Schema(description = "状态")
    private Integer status;

    @Schema(description = "开始时间")
    private LocalDateTime beginTime;

    @Schema(description = "结束时间")
    private LocalDateTime endTime;

    @Schema(description = "是否已回复")
    private Boolean isReply;

    @Schema(description = "页码", defaultValue = "1")
    private Integer pageIndex = 1;

    @Schema(description = "每页大小", defaultValue = "10")
    private Integer pageSize = 10;
}
