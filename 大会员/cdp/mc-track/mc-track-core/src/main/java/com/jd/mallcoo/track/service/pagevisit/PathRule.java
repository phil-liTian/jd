package com.jd.mallcoo.track.service.pagevisit;

import lombok.Data;
import org.apache.commons.lang3.StringUtils;

/**
 * 路径规则模型类，定义路径的转换规则。
 * <p>包含正则表达式和替换字符串。</p>
 */
@Data
public class PathRule {

    /**
     * 正则表达式
     */
    private String regex;

    /**
     * 替换字符串
     */
    private String replacement;

    /**
     * 处理路径
     *
     * @param path 原始路径
     * @return 处理后的路径
     */
    public String processPath(String path) {
        if (StringUtils.isNotBlank(path)) {
            return path.replaceAll(regex, replacement);
        }
        return path;
    }
}
