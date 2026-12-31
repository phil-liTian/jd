package com.jd.mallcoo.track.common.web;

import org.apache.commons.lang3.StringUtils;

import java.util.Arrays;
import java.util.List;
import java.util.stream.Collectors;

/**
 * URL 模型类，用于解析和存储 URL 的各个组成部分。
 * <p>支持解析域名、路径、查询参数、哈希片段等信息。</p>
 */
public class UrlModel {

    /**
     * 原始 URL
     */
    public String url;

    /**
     * 域名/小程序 ID
     */
    public String domain;

    /**
     * 解析出的路径
     */
    public String path;

    /**
     * 解析出的查询条件
     */
    public String query;

    /**
     * 解析出的片段
     */
    public String hash;

    /**
     * 解析出的查询条件，键值对列表
     * <p>例如：a=1, b=2</p>
     */
    public List<String> params;

    /**
     * 构造函数，解析 URL 字符串
     *
     * @param url 待解析的 URL 字符串
     */
    public UrlModel(String url) {
        this.url = url;

        var pathQueryHash = StringUtils.split(url, "#");
        this.hash = pathQueryHash.length > 1 ? pathQueryHash[1] : "";

        var pathQueries = StringUtils.split(StringUtils.split(url, "#")[0], "?");
        var hostPaths = StringUtils.split(pathQueries[0].replace("http://", "").replace("https://", ""), "/");
        this.domain = hostPaths[0];
        this.path = Arrays.stream(hostPaths).skip(1).collect(Collectors.joining("/"));

        var remain = Arrays.stream(pathQueries).skip(2).collect(Collectors.joining("?"));
        var params = StringUtils.split(pathQueries.length > 1 ? pathQueries[1] : "", "&");
        if (StringUtils.isNotBlank(remain)) {
            params[params.length-1] = params[params.length-1] + "?" + remain;
        }
        this.params = List.of(params);
        this.query = String.join("&", this.params);
    }

    public String getUrl() {
        return url;
    }

    public String getDomain() {
        return domain;
    }

    public String getPath() {
        return path;
    }

    public String getQuery() {
        return query;
    }

    public String getHash() {
        return hash;
    }

    public List<String> getParams() {
        return params;
    }
}
