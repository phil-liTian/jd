package com.jd.mallcoo.track.service.pagevisit;

import lombok.Data;
import org.apache.commons.lang3.StringUtils;

import java.util.Arrays;
import java.util.HashMap;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 页面规则模型类，定义页面访问的匹配规则。
 * <p>包含路径匹配、项目类型、参数映射等功能。</p>
 */
@Data
public class PageRule {

    /**
     * 路径
     */
    public String path;

    /**
     * 路径规则
     */
    public PathRule pathRule;

    /**
     * 项目类型：0-无类型，1-MP 商场，2-BI 项目
     */
    public Integer projectType;

    /**
     * 参数映射
     */
    public Map<String, Boolean> parameterMapping;

    /**
     * 判断 URL 路径是否匹配规则
     *
     * @param urlPath URL 路径
     * @return 是否匹配
     */
    public boolean isMatch(String urlPath) {
        return urlPath.toLowerCase().contains(path.toLowerCase());
    }

    /**
     * 处理路径
     *
     * @param path 原始路径
     * @return 处理后的路径
     */
    public String processPath(String path) {
        if (pathRule != null) {
            return pathRule.processPath(path);
        }
        return path;
    }

    /**
     * 处理查询参数
     *
     * @param urlQuery URL 查询参数
     * @return 处理后的查询参数
     */
    public String processQuery(String urlQuery) {
        if (StringUtils.isBlank(urlQuery))
            return "";

        if (parameterMapping == null) {
            parameterMapping = new HashMap<>();
        }

        return Arrays.stream(urlQuery.toLowerCase().split("&"))
                .map(str -> str.split("="))
                .filter(parts -> parameterMapping.containsKey(parts[0]))
                .map(parts -> parameterMapping.get(parts[0]) ? String.join("=", parts) : parts[0])
                .collect(Collectors.joining("&"));
    }
}
