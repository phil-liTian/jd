package com.jd.mallcoo.mp.host.mp.contract.request.weixinshare;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 微信分享应用编辑请求
 */
@Data
@Schema(description = "微信分享应用编辑请求")
public class WeixinShareAppDoEditRequest {

    @Schema(description = "ID")
    private Long id;

    @Schema(description = "商场ID")
    private Long mallID;

    @Schema(description = "应用商场ID")
    private Long appMallID;

    @Schema(description = "项目配置ID")
    private Long prjConfigID;

    @Schema(description = "名称")
    private String name;

    @Schema(description = "AppID")
    private String appID;

    @Schema(description = "AppSecret")
    private String appSecret;

    @Schema(description = "状态")
    private Integer status;

    @Schema(description = "创建时间")
    private String createTime;

    @Schema(description = "更新时间")
    private String updateTime;
}
