package com.jd.mallcoo.mp.host.mp.contract.request.mallsite;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商场站点保存请求DTO
 * 对应 .NET MallSiteController.MallSiteDoEdit 请求参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商场站点保存请求")
public class MallSiteDoEditRequest {

    @Schema(description = "提交数据(JSON字符串)")
    private String postData;

    @Schema(description = "是否相似名称")
    private String similarName;

    @Schema(description = "商场ID")
    private Long mallID;
}
