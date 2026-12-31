package com.jd.mallcoo.mp.host.mp.contract.response.picks;

import com.jd.mallcoo.mp.pojo.entity.picks.PageTheme;
import com.jd.mallcoo.mp.pojo.entity.picks.PageThemeDraft;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 页面配色编辑响应
 */
@Data
@Schema(description = "页面配色编辑响应")
public class PageThemeEditResponse {

    @Schema(description = "当前配色配置")
    private PageThemeDto currentTheme;

    @Schema(description = "默认配色配置")
    private PageThemeDto defaultTheme;

    @Schema(description = "配色列表")
    private List<PageThemeDto> themeList;

    /**
     * 是否运营
     */
    private Boolean isOperatingUser;

    private PageThemeDraft draft;

    private PageTheme activeTheme;

    /**
     * 页面配色DTO
     */
    @Data
    @Schema(description = "页面配色信息")
    public static class PageThemeDto {
        @Schema(description = "配色ID")
        private Long id;

        @Schema(description = "配色名称")
        private String name;

        @Schema(description = "主色调")
        private String primaryColor;

        @Schema(description = "背景色")
        private String backgroundColor;

        @Schema(description = "文字颜色")
        private String textColor;

        @Schema(description = "是否默认")
        private Boolean isDefault;

        @Schema(description = "状态")
        private Integer status;

        @Schema(description = "创建时间")
        private String createTime;
    }
}
