package com.jd.mallcoo.track.service.pagevisit;

import lombok.Data;

/**
 * 页面访问示例类，用于测试页面访问配置。
 */
@Data
public class PageExample {

    /**
     * 埋点标识
     */
    public String mark;

    /**
     * 页面名称
     */
    public String name;

    /**
     * 模块名称
     */
    public String module;

    /**
     * 网站名称
     */
    public String website;

    /**
     * URL 地址
     */
    public String url;

    /**
     * 项目 ID
     */
    public long projectID;
}
