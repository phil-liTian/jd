package com.jd.mallcoo.mp.host.mp.contract.response.alipaymini;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 支付宝小程序列表响应
 * 对应 .NET AlipayMiniController.List 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "支付宝小程序列表响应")
public class AlipayMiniListResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "支付宝小程序授权URL")
    private String alipayMiniAuthUrl;

    @Schema(description = "小程序列表")
    private List<AlipayMiniDto> miniList;

    @Schema(description = "结果消息，空字符串表示成功，非空表示错误信息")
    private String message;

    @Schema(description = "是否成功")
    private Boolean success;

    /**
     * 支付宝小程序DTO
     */
    @Data
    @Schema(description = "支付宝小程序信息")
    public static class AlipayMiniDto {

        @Schema(description = "小程序ID")
        private String appId;

        @Schema(description = "小程序名称")
        private String appName;

        @Schema(description = "小程序状态")
        private Integer status;

        @Schema(description = "创建时间")
        private String createTime;
    }
}
