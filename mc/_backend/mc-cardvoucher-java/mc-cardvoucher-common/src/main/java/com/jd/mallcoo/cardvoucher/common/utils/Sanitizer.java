package com.jd.mallcoo.cardvoucher.common.utils;

import org.jsoup.Jsoup;
import org.jsoup.safety.Whitelist;
import cn.hutool.core.util.StrUtil;

/**
 * HTML 清理工具类
 * 对应 C# Sanitizer 类
 * 使用 jsoup 实现 HTML 过滤和规范化
 * 
 * @author mallcoo
 */
public class Sanitizer {
    
    /**
     * 获取安全的 HTML 内容
     * 过滤危险标签和属性，规范化 HTML 结构
     * 
     * @param input 输入的 HTML 字符串
     * @return 清理后的安全 HTML 字符串
     */
    public static String getSafeHtml(String input) {
        if (StrUtil.isEmpty(input)) {
            return "";
        }
        
        // 使用 jsoup 进行 HTML 清理和规范化
        // relaxed 白名单允许基本格式化标签
        String cleanedHtml = Jsoup.clean(input, Whitelist.relaxed());
        
        // 如果清理后内容为空，返回空字符串
        return (cleanedHtml.length() != 0) ? cleanedHtml : "";
    }
}