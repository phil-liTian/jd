package com.jd.mallcoo.mp.host.mp.contract.response.weixinmallgroupmpapp;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 获取公众号列表响应
 * 对应 .NET WeixinMallGroupMpAppController.GetList 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "获取公众号列表响应")
public class GetListResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "集团ID")
    private Long mgroupId;

    @Schema(description = "公众号列表")
    private List<MpAppDto> mpAppList;

    @Schema(description = "结果消息，空字符串表示成功，非空表示错误信息")
    private String message;

    @Schema(description = "是否成功")
    private Boolean success;

    /**
     * 公众号DTO
     */
    @Data
    @Schema(description = "公众号信息")
    public static class MpAppDto {

        @Schema(description = "公众号ID")
        private String appId;

        @Schema(description = "公众号名称")
        private String appName;

        @Schema(description = "自定义名称")
        private String customName;

        @Schema(description = "绑定状态")
        private Integer bindStatus;

        @Schema(description = "授权时间")
        private String authTime;
    }
}
