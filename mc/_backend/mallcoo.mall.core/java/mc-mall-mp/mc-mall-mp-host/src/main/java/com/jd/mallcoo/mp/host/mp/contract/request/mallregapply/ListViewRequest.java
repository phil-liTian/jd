package com.jd.mallcoo.mp.host.mp.contract.request.mallregapply;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.Date;

/**
 * 商场申请列表数据请求
 */
@Data
@Schema(description = "商场申请列表数据请求")
public class ListViewRequest {

    @Schema(description = "申请状态")
    private Integer applystate;

    @Schema(description = "商场名称")
    private String mallname;

    @Schema(description = "开始时间")
    private Date begintime;

    @Schema(description = "结束时间")
    private Date endtime;

    @Schema(description = "商场城市")
    private String mallcity;

    @Schema(description = "JS回调函数")
    private String jsFunc;

    @Schema(description = "页码", example = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", example = "20")
    private Integer pageSize = 20;
}
