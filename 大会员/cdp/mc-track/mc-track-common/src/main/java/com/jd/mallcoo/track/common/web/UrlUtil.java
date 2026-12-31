package com.jd.mallcoo.track.common.web;

import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

import java.net.URL;
import java.util.Arrays;
import java.util.Comparator;
import java.util.stream.Collectors;

/**
 * URL 工具类，提供 URL 解析和处理功能。
 * <p>包括解析域名和路径、查询参数排序等功能。</p>
 */
public class UrlUtil {

    /**
     * 日志记录器
     */
    private static final Logger logger = LoggerFactory.getLogger(UrlUtil.class);

    /**
     * 解析 URL 中的域名和路径，不包含参数部分
     *
     * @param url 待解析的 URL
     * @return 解析后的域名和路径，解析异常时返回原始值
     */
    public static String tryParseHostPath(String url) {
        try {
            if (StringUtils.isBlank(url))
                return url;

            var parsedUrl = new URL(url);
            return parsedUrl.getHost() + parsedUrl.getPath();
        } catch (Exception e) {
            logger.error("解析URL中的域名+路径失败, url={}", url, e);
            return url;
        }
    }

    /**
     * 解析 URL 中的查询参数，并按参数名排序
     *
     * @param url 待解析的 URL
     * @return 查询参数排序后的 URL，解析异常时返回原始值
     */
    public static String sortQuery(String url) {
        if (StringUtils.isBlank(url))
            return url;

        // 埋点采集时，传输的可能不是完整的URL，例如：小程序采集时没有域名
        // 无法按常规URL解析，new URL(url)，采用特殊符号分割URL字符串
        var queryParts = StringUtils.split(url, "?", 2);
        if (queryParts.length != 2)
            return url;

        if (StringUtils.isBlank(queryParts[1]))
            return queryParts[0];

        var query = StringUtils.split(queryParts[1], "#", 2)[0];
        var sortedQuery = Arrays.stream(query.split("&"))
                .map(param -> param.split("=", 2))
                .sorted(Comparator.comparing(pair -> pair[0]))
                .map(pair -> pair.length > 1 ? pair[0] + "=" + pair[1] : pair[0])
                .collect(Collectors.joining("&"));

        return url.replace("?" + query, "?" + sortedQuery);
    }
}
