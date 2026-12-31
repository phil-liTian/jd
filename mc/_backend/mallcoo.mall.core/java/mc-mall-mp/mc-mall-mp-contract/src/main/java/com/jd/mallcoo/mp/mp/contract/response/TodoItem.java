package com.jd.mallcoo.mp.mp.contract.response;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 待处理事项
 *
 * @author mallcoo
 */
@Data
@Schema(description = "待处理事项")
public class TodoItem {

    /**
     * 待处理名称
     */
    @Schema(description = "待处理名称")
    private String name;

    /**
     * 待处理跳转地址
     */
    @Schema(description = "待处理跳转地址")
    private String url;

    /**
     * 待处理数量
     */
    @Schema(description = "待处理数量")
    private Long count;
}
