package com.jd.mallcoo.mp.host.mp.contract.response.weixinshare;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;
import java.util.Map;

/**
 * 微信分享应用列表视图响应
 */
@Data
@Schema(description = "微信分享应用列表视图响应")
public class WeixinShareAppListViewResponse {

    @Schema(description = "应用列表")
    private List<WeixinShareAppDto> list;

    @Schema(description = "商场字典")
    private Map<Long, String> mallDict;

    @Schema(description = "项目字典")
    private Map<Long, String> prjDict;

    @Schema(description = "分页信息")
    private PagerDto pager;

    /**
     * 微信分享应用DTO
     */
    @Data
    @Schema(description = "微信分享应用信息")
    public static class WeixinShareAppDto {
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

        @Schema(description = "状态")
        private Integer status;

        @Schema(description = "创建时间")
        private String createTime;

        @Schema(description = "更新时间")
        private String updateTime;
    }

    /**
     * 分页信息DTO
     */
    @Data
    @Schema(description = "分页信息")
    public static class PagerDto {
        @Schema(description = "页码")
        private Integer pageIndex;

        @Schema(description = "页大小")
        private Integer pageSize;

        @Schema(description = "总记录数")
        private Long totalCount;

        @Schema(description = "总页数")
        private Integer totalPages;
    }
}
