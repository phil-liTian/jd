package com.jd.mallcoo.track.service.pagevisit;

import com.jd.mallcoo.framework.utils.JsonUtil;
import lombok.Data;

import java.util.Comparator;
import java.util.HashMap;
import java.util.List;
import java.util.regex.Pattern;

/**
 * 网站规则模型类，定义网站访问的匹配规则。
 * <p>包含域名、路径前缀、项目类型、正则表达式等配置。</p>
 */
@Data
public class WebsiteRule {

    /**
     * 网站名称
     */
    public String name;

    /**
     * 网站的域名
     */
    public String domain;

    /**
     * URL 应以此前缀开头
     */
    public String startsWith;

    /**
     * 确定是否保留 URL 的哈希部分
     */
    public boolean keepHash;

    /**
     * 项目类型：0-无类型，1-MP 商场，2-BI 项目
     */
    public int projectType;

    /**
     * 项目类型标记
     */
    public String projectTypeMark;

    /**
     * 用于提取项目 ID 或商场 ID 的正则表达式
     */
    public String mallRegex;

    /**
     * 用于提取项目 ID 的正则表达式
     */
    public String projectRegex;

    /**
     * 商场 ID 正则模式
     */
    private Pattern mallPattern;

    /**
     * 项目 ID 正则模式
     */
    private Pattern projectPattern;

    /**
     * 用于生成 URL 采集标识的规则列表
     */
    private List<PageRule> pageRules;

    /**
     * 查找页面规则
     *
     * @param urlPath URL 路径
     * @return 页面规则
     */
    public PageRule findPageRule(String urlPath) {
        if (pageRules == null)
            return toDefaultPageRule(urlPath);

        // 优先选择最长路径配置 path
        return pageRules.stream()
                .filter(x -> x.isMatch(urlPath))
                .sorted(Comparator.comparingInt(x -> x.path.length() * -1))
                .findFirst()
                .map(x -> {
                    var jsonString = JsonUtil.serialize(x);
                    var rule = JsonUtil.parseObject(jsonString, PageRule.class);
                    if (rule.projectType == null)
                        rule.projectType = this.projectType;

                    return rule;
                })
                .orElseGet(() -> toDefaultPageRule(urlPath));
    }

    /**
     * 创建默认页面规则
     *
     * @param urlPath URL 路径
     * @return 默认页面规则
     */
    private PageRule toDefaultPageRule(String urlPath) {
        var rule = new PageRule();
        rule.path = urlPath;
        rule.projectType = this.projectType;
        rule.parameterMapping = new HashMap<>();
        return rule;
    }

    /**
     * 获取商场 ID 正则模式
     *
     * @return 商场 ID 正则模式
     */
    private Pattern getMallPattern() {
        if (mallRegex == null)
            return null;

        if (mallPattern != null)
            return mallPattern;

        mallPattern = Pattern.compile(mallRegex, Pattern.CASE_INSENSITIVE);
        return mallPattern;
    }

    /**
     * 获取项目 ID 正则模式
     *
     * @return 项目 ID 正则模式
     */
    private Pattern getProjectPattern() {
        if (projectRegex == null)
            return null;

        if (projectPattern != null)
            return projectPattern;

        projectPattern = Pattern.compile(projectRegex, Pattern.CASE_INSENSITIVE);
        return projectPattern;
    }

    /**
     * 判断 URL 是否匹配规则
     *
     * @param url URL 地址
     * @return 是否匹配
     */
    public boolean isMatch(String url) {
        var finalUrl = url.replaceAll("^https?://", "");
        return finalUrl.toLowerCase().startsWith(startsWith.toLowerCase());
    }

    /**
     * 获取商场 ID
     *
     * @param url URL 地址
     * @return 商场 ID
     */
    public String getMallID(String url) {
        if (projectType != 1)
            return null;

        var matcher = getMallPattern().matcher(url);
        if (matcher.find()) {
            return matcher.group(1);
        }
        return null;
    }

    /**
     * 获取项目 ID
     *
     * @param url URL 地址
     * @return 项目 ID
     */
    public String getProjectID(String url) {
        if (projectType != 2)
            return null;

        var matcher = getProjectPattern().matcher(url);
        if (matcher.find()) {
            return matcher.group(1);
        }
        return null;
    }
}
