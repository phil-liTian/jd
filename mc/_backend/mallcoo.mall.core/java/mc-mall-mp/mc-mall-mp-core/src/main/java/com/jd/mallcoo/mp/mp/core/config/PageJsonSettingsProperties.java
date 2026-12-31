package com.jd.mallcoo.mp.mp.core.config;

import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.PageJsonSettings;
import lombok.Data;
import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.stereotype.Component;

/**
 * 页面 JSON 设置配置
 * 对应 .NET: Mc.Mall.MP.WebSite/WebConfig.cs 中 PageJsonSettingsV2 的组装逻辑
 *
 * <p>从 application.properties 读取 5 个基础配置项，组装成 {@link PageJsonSettings}，
 * 等价 C# {@code WebConfig.PageJsonSettingsV2} 静态属性。
 *
 * <p>基础配置项（对应 C# ConfigurationManager.AppSettings）：
 * <ul>
 *   <li>pagejson.site-domain-user-center —— SiteDomain_UserCenter</li>
 *   <li>pagejson.environment-type —— EnvironmentType（1=预览 -p，2=正式 空，其它=测试 -t）</li>
 *   <li>pagejson.dynamic-image-path —— DynamicImagePath</li>
 *   <li>pagejson.dynamic-img-folder —— DynamicImgFolder</li>
 *   <li>pagejson.dynamic-default-src —— DynamicDefaultSrc</li>
 * </ul>
 */
@Data
@Component
@ConfigurationProperties("pagejson")
public class PageJsonSettingsProperties {

    /** 个人中心站点域名（对应 C# SiteDomain_UserCenter） */
    private String siteDomainUserCenter;

    /** 环境类型（对应 C# EnvironmentType：1=预览 -p，2=正式 空串，其它=测试 -t） */
    private String environmentType;

    /** 图片虚拟目录地址（对应 C# DynamicImagePath） */
    private String dynamicImagePath ="https://i1-midend-t.mallcoo.net/";

    /** 根图片文件夹（对应 C# DynamicImgFolder / img_folder） */
    private String dynamicImgFolder;

    /** 默认图片地址（对应 C# DynamicDefaultSrc / DefaultSrc） */
    private String dynamicDefaultSrc;

    /**
     * 组装 PageJsonSettings（V2），等价 C# WebConfig.PageJsonSettingsV2
     */
    public PageJsonSettings getPageJsonSettingsV2() {
        String siteDomain = siteDomainUserCenter == null ? "" : siteDomainUserCenter;
        String envFlag = resolveEnvironmentDomainFlag();
        String dynamicPath = dynamicImagePath == null ? "" : dynamicImagePath;
        String imgFolder = dynamicImgFolder == null ? "" : dynamicImgFolder;
        String defaultSrc = dynamicDefaultSrc == null ? "" : dynamicDefaultSrc;

        PageJsonSettings settings = new PageJsonSettings();
        settings.setUcSiteDomain(siteDomain.replace("http:", "https:"));
        settings.setImgKoubei(siteDomain + "assets/images/koubei.png");
        settings.setImgLoading(String.format(
                "http://res%s.mallcoo.net/mobile/css/1.0.0/images/bt_loading.gif", envFlag));
        settings.setImageDomain(dynamicPath);
        settings.setNoImageSrc(dynamicPath + imgFolder + defaultSrc);
        return settings;
    }

    /**
     * 环境域名标记（对应 C# WebConfig.EnvironmentDomainFlag）
     * <p>测试 -t，预览发布 -p，正式空字符串
     */
    private String resolveEnvironmentDomainFlag() {
        if ("1".equals(environmentType)) {
            return "-p";
        }
        if ("2".equals(environmentType)) {
            return "";
        }
        return "-t";
    }
}
