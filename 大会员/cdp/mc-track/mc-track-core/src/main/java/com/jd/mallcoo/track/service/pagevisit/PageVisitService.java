package com.jd.mallcoo.track.service.pagevisit;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.track.message.mq.model.TrackPageVisit;
import lombok.SneakyThrows;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.boot.autoconfigure.condition.ConditionalOnProperty;
import org.springframework.core.io.ClassPathResource;
import org.springframework.core.io.Resource;
import org.springframework.stereotype.Service;

import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStreamReader;
import java.net.MalformedURLException;
import java.net.URI;
import java.net.URISyntaxException;
import java.net.URL;
import java.nio.charset.StandardCharsets;
import java.util.Comparator;
import java.util.List;
import java.util.Optional;
import java.util.stream.Collectors;

/**
 * 页面访问服务类，负责处理页面访问埋点数据的转换。
 * <p>根据配置文件中的规则，将 URL 转换为标准的埋点标识。</p>
 */
@Service
@ConditionalOnProperty(name = "page_visit_domain_suffix")
public class PageVisitService {

    /**
     * 日志记录器
     */
    private static final Logger logger = LoggerFactory.getLogger(PageVisitService.class);

    /**
     * 网站规则列表
     */
    private final List<WebsiteRule> websiteRules;

    /**
     * 构造函数
     *
     * @param pageVisitDomainSuffix 页面访问域名后缀
     * @param pageVisitConfigResource 页面访问配置文件资源
     * @throws IOException IO 异常
     */
    public PageVisitService(
            @Value("${page_visit_domain_suffix}")
            String pageVisitDomainSuffix,
            @Value("classpath:page_visit_track_config.json") Resource pageVisitConfigResource) throws IOException {
        var reader = new BufferedReader(new InputStreamReader(pageVisitConfigResource.getInputStream(), StandardCharsets.UTF_8));
        var rawValue = reader.lines().collect(Collectors.joining());
        rawValue = rawValue.replaceAll("#domain_suffix#", pageVisitDomainSuffix);
        websiteRules = JsonUtil.json2List(rawValue, WebsiteRule.class);
    }

    /**
     * 处理页面访问埋点数据
     *
     * @param trackPageVisit 页面访问埋点数据
     */
    public void process(TrackPageVisit trackPageVisit) {
        String regexPattern = "mp[-tp]+\\.";
        String url = trackPageVisit.url.replaceAll(regexPattern, "mp.").toLowerCase();

        // 优先选择最长路径配置 startsWith
        var websiteRule = websiteRules.stream()
                .filter(x -> x.isMatch(url))
                .sorted(Comparator.comparingInt(x -> x.startsWith.length() * -1))
                .findFirst()
                .orElseGet(() -> {
                    var uri = getURL(url);
                    var defaultWebsite = new WebsiteRule();
                    defaultWebsite.domain = uri.getHost();
                    defaultWebsite.name = uri.getHost().split("\\.")[0];
                    defaultWebsite.projectTypeMark = "?mallID={mallID}";
                    defaultWebsite.mallRegex = "\\?.*mallID=(\\d+)";
                    defaultWebsite.projectType = 1;
                    return defaultWebsite;
                });

        var urlPath = getPathFromUrl(url);
        var pageRule = websiteRule.findPageRule(urlPath);
        switch (pageRule.projectType) {
            case 1:
                trackPageVisit.mallID = websiteRule.getMallID(url);
                break;
            case 2:
                trackPageVisit.projectID = websiteRule.getProjectID(url);
                break;
            default:
                break;
        }
        if (StringUtils.isBlank(trackPageVisit.mallID) && StringUtils.isBlank(trackPageVisit.projectID)) {
            pageRule.projectType = 0;
        }
        trackPageVisit.projectType = pageRule.projectType;
        trackPageVisit.mark = generateMark(url, pageRule, websiteRule).toLowerCase();
    }

    /**
     * 处理 URL 并返回页面访问埋点数据
     *
     * @param url URL 地址
     * @return 页面访问埋点数据
     */
    public TrackPageVisit process(String url) {
        var trackPageVisit = new TrackPageVisit();
        trackPageVisit.url = url;
        process(trackPageVisit);
        return trackPageVisit;
    }

    /**
     * 生成埋点标识
     *
     * @param url URL 地址
     * @param pageRule 页面规则
     * @param websiteRule 网站规则
     * @return 埋点标识
     */
    public String generateMark(String url, PageRule pageRule, WebsiteRule websiteRule) {
        try {
            var path = getPathFromUrl(url);
            var query = getQueryFromUrl(url);
            var processedPath = processPath(path, pageRule, websiteRule);
            var processedQuery = pageRule.processQuery(query);
            if (websiteRule.name.equals("ims")) {
                if (url.contains("atype=1&scene=consumebonus")) {
                    var consumebonus = "&scene=consumebonus";
                    if (processedQuery.contains("ptype=2&atype=1")) {
                        processedQuery += consumebonus;//营销计划新建 - 消费满赠
                    } else if (processedQuery.contains("ptype=2&planid&atype=1")) {
                        processedQuery += consumebonus;//营销计划编辑 - 消费满赠
                    } else if (processedQuery.contains("type=2&atype=1") && url.contains("marketingplan/newlist")) {
                        processedQuery += consumebonus;//营销计划列表 - 消费满赠
                    }
                }
            }

            if (pageRule.projectType > 0) {
                if (websiteRule.projectTypeMark.contains("?")) {
                    processedQuery = StringUtils.isBlank(processedQuery) ? websiteRule.projectTypeMark : websiteRule.projectTypeMark + "&" + processedQuery;
                } else {
                    processedPath = processedPath + websiteRule.projectTypeMark;
                }
            }

            if (StringUtils.isNotBlank(processedQuery) && !processedQuery.startsWith("?")) {
                processedQuery = "?" + processedQuery;
            }

            var mark = websiteRule.domain + processedPath + processedQuery;
            var hash = getFragmentFromUrl(url);

            if (websiteRule.keepHash && StringUtils.isNotBlank(hash)) {
                return mark + "#" + hash;
            }

            return mark;
        } catch (Exception e) {
            logger.info(url);
            logger.warn("generateMark exception", e);
            return websiteRule.domain + getPathFromUrl(url);
        }
    }

    /**
     * 处理路径
     *
     * @param path 原始路径
     * @param pageRule 页面规则
     * @param websiteRule 网站规则
     * @return 处理后的路径
     */
    private String processPath(String path, PageRule pageRule, WebsiteRule websiteRule) {
        var processedPath = pageRule.processPath(path);
        final String[] strings = processedPath.split("\\/$");
        if (strings.length == 0)
            return "";

        processedPath = strings[0];
        if (processedPath.contains("？")) {
            return processedPath;
        }
        if (pageRule.projectType.equals(0)) {
            return processedPath.split("/\\d+")[0];
        }
        if (pageRule.projectType.equals(1)) {
            return processedPath.split(websiteRule.mallRegex)[0];
        }
        if (pageRule.projectType.equals(2)) {
            return processedPath.split(websiteRule.projectRegex)[0];
        }
        return processedPath;
    }

    /**
     * 获取 URL 的片段部分
     *
     * @param url URL 地址
     * @return URL 片段
     */
    private String getFragmentFromUrl(String url) {
        return getURL(url).getRef();
    }

    /**
     * 获取 URL 的路径部分
     *
     * @param url URL 地址
     * @return URL 路径
     */
    private String getPathFromUrl(String url) {
        return getURL(url).getPath();
    }

    /**
     * 获取 URL 的查询参数部分
     *
     * @param url URL 地址
     * @return URL 查询参数
     */
    private String getQueryFromUrl(String url) {
        return getURL(url).getQuery();
    }

    /**
     * 获取 URL 对象
     *
     * @param url URL 地址
     * @return URL 对象
     */
    private URL getURL(String url) {
        if (!url.startsWith("http://") && !url.startsWith("https://")) {
            url = "https://" + url;
        }
        try {
            return new URL(url);
        } catch (MalformedURLException e) {
            throw new IllegalArgumentException(String.format("%s, url解析异常", url), e);
        }
    }

    /**
     * 测试方法，用于验证页面访问配置
     *
     * @throws IOException IO 异常
     */
    @SneakyThrows
    public void test() throws IOException {
        var pages = new ClassPathResource("page_visit_track_test.json");
        var reader = new BufferedReader(new InputStreamReader(pages.getInputStream(), StandardCharsets.UTF_8));
        var rawValue = reader.lines().collect(Collectors.joining());
        var pageList = JsonUtil.json2List(rawValue, PageExample.class);
        for (var page : pageList) {
            var trackPageVisit = new TrackPageVisit();
            trackPageVisit.url = page.url;
            process(trackPageVisit);
            //System.out.println(trackPageVisit);
            var id = Optional.ofNullable(trackPageVisit.projectID).orElse(trackPageVisit.mallID);
            if (!page.mark.equalsIgnoreCase(trackPageVisit.mark) || (page.projectID > 0 && !String.valueOf(page.projectID).equals(id))) {
                System.out.println(page.url);
                System.out.println(page.mark);
                System.out.println(trackPageVisit.mark);
                System.out.println(String.format("MallID:%s ProjectID:%s", trackPageVisit.mallID, trackPageVisit.projectID));
            }
        }
    }
}
