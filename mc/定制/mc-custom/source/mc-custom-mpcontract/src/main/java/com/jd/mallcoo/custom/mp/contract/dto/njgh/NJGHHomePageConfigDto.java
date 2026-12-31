package com.jd.mallcoo.custom.mp.contract.dto.njgh;

import java.util.List;

/**
 * 南京光环来宾楼 - 首页配置 DTO
 *
 * @author liuxiaoqing45
 */
public class NJGHHomePageConfigDto {

    /**
     * 背景图URL
     */
    private String bgImageUrl;

    /**
     * 导航按钮列表（固定3个）
     */
    private List<NavButton> navButtons;

    public String getBgImageUrl() { return bgImageUrl; }
    public void setBgImageUrl(String bgImageUrl) { this.bgImageUrl = bgImageUrl; }

    public List<NavButton> getNavButtons() { return navButtons; }
    public void setNavButtons(List<NavButton> navButtons) { this.navButtons = navButtons; }

    /**
     * 导航按钮
     */
    public static class NavButton {
        /**
         * 按钮名称（≤6字）
         */
        private String name;

        /**
         * 图标URL
         */
        private String icon;

        /**
         * 跳转地址（小程序路径或H5 URL）
         */
        private String url;

        public String getName() { return name; }
        public void setName(String name) { this.name = name; }

        public String getIcon() { return icon; }
        public void setIcon(String icon) { this.icon = icon; }

        public String getUrl() { return url; }
        public void setUrl(String url) { this.url = url; }
    }
}