package com.jd.mallcoo.cardvoucher.mp.website.extension;

import jakarta.servlet.http.HttpServletRequest;
import org.springframework.stereotype.Component;
import org.springframework.web.context.request.RequestContextHolder;
import org.springframework.web.context.request.ServletRequestAttributes;


/**
 * HTML Helper视图扩展类
 * 提供视图渲染相关的辅助方法
 */
@Component
public class HtmlHelperViewExtensions {

    /**
     * 获取当前请求的Controller名称
     *
     * @return Controller名称
     */
    public static String getCurrentController() {
        ServletRequestAttributes attributes = (ServletRequestAttributes) RequestContextHolder.getRequestAttributes();
        if (attributes != null) {
            HttpServletRequest request = attributes.getRequest();
            return (String) request.getAttribute("controller");
        }
        return null;
    }

    /**
     * 获取当前请求的Action名称
     *
     * @return Action名称
     */
    public static String getCurrentAction() {
        ServletRequestAttributes attributes = (ServletRequestAttributes) RequestContextHolder.getRequestAttributes();
        if (attributes != null) {
            HttpServletRequest request = attributes.getRequest();
            return (String) request.getAttribute("action");
        }
        return null;
    }

    /**
     * 获取当前请求的Area名称
     *
     * @return Area名称
     */
    public static String getCurrentArea() {
        ServletRequestAttributes attributes = (ServletRequestAttributes) RequestContextHolder.getRequestAttributes();
        if (attributes != null) {
            HttpServletRequest request = attributes.getRequest();
            return (String) request.getAttribute("area");
        }
        return null;
    }

    /**
     * 构建URL
     *
     * @param action     Action名称
     * @param controller Controller名称
     * @return 构建的URL
     */
    public static String buildUrl(String action, String controller) {
        return buildUrl(action, controller, null);
    }

    /**
     * 构建URL
     *
     * @param action     Action名称
     * @param controller Controller名称
     * @param area       Area名称
     * @return 构建的URL
     */
    public static String buildUrl(String action, String controller, String area) {
        StringBuilder url = new StringBuilder();
        
        if (area != null && !area.isEmpty()) {
            url.append("/").append(area);
        }
        
        url.append("/").append(controller).append("/").append(action);
        
        return url.toString();
    }

    /**
     * URL编码
     *
     * @param value 需要编码的值
     * @return 编码后的值
     */
    public static String urlEncode(String value) {
        if (value == null) {
            return "";
        }
        try {
            return java.net.URLEncoder.encode(value, "UTF-8");
        } catch (Exception e) {
            return value;
        }
    }

    /**
     * URL解码
     *
     * @param value 需要解码的值
     * @return 解码后的值
     */
    public static String urlDecode(String value) {
        if (value == null) {
            return "";
        }
        try {
            return java.net.URLDecoder.decode(value, "UTF-8");
        } catch (Exception e) {
            return value;
        }
    }
}
