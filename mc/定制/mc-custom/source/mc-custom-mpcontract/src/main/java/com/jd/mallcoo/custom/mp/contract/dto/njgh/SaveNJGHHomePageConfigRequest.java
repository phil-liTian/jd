package com.jd.mallcoo.custom.mp.contract.dto.njgh;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import javax.validation.Valid;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import javax.validation.constraints.Size;
import java.util.List;

/**
 * 南京光环来宾楼 - 保存首页配置请求
 *
 * @author liuxiaoqing45
 */
public class SaveNJGHHomePageConfigRequest extends BaseMallIDRequest {

    /**
     * 背景图URL（必填）
     */
    @NotBlank(message = "背景图URL不能为空")
    private String bgImageUrl;

    /**
     * 导航按钮列表（固定3个）
     */
    @NotNull(message = "导航按钮不能为空")
    @Size(min = 3, max = 3, message = "导航按钮必须为3个")
    @Valid
    private List<NavButtonRequest> navButtons;

    public String getBgImageUrl() { return bgImageUrl; }
    public void setBgImageUrl(String bgImageUrl) { this.bgImageUrl = bgImageUrl; }

    public List<NavButtonRequest> getNavButtons() { return navButtons; }
    public void setNavButtons(List<NavButtonRequest> navButtons) { this.navButtons = navButtons; }

    /**
     * 导航按钮请求体
     */
    public static class NavButtonRequest {

        /**
         * 按钮名称（必填，≤6字）
         */
        @NotBlank(message = "按钮名称不能为空")
        private String name;

        /**
         * 图标URL（必填）
         */
        @NotBlank(message = "图标URL不能为空")
        private String icon;

        /**
         * 跳转地址（必填）
         */
        @NotBlank(message = "跳转地址不能为空")
        private String url;

        public String getName() { return name; }
        public void setName(String name) { this.name = name; }

        public String getIcon() { return icon; }
        public void setIcon(String icon) { this.icon = icon; }

        public String getUrl() { return url; }
        public void setUrl(String url) { this.url = url; }
    }
}