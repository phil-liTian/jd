package com.jd.mallcoo.mp.mp.core.business.PageBuildV2;

import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.PageItemTmplViewModel;
import org.springframework.core.io.ClassPathResource;
import org.springframework.stereotype.Component;

import java.io.IOException;
import java.io.InputStream;
import java.nio.charset.StandardCharsets;
import java.util.*;

/**
 * 页面组件的dot/ejs模板
 * 对应C#: Mc.Mall.MP.Business.PageBuildV2.PageViewHelper
 *
 * <p>dot模板用于生成C端Html；ejs模板用于后台预览（row的预览也用到dot模板）</p>
 */
@Component
public class PageViewHelper {

    private static List<PageItemTmplViewModel> _DotList = null;
    private static List<PageItemTmplViewModel> _EjsList = null;

    private static final ObjectMapper OBJECT_MAPPER = new ObjectMapper();

    /**
     * 初始化V2版本模板
     * 对应C#: PageViewHelper.InitV2(dotJsonFile, ejsJsonFile)
     *
     * @param dotJsonFile classpath下的dot模板JSON文件路径
     * @param ejsJsonFile classpath下的ejs模板JSON文件路径
     */
    public static void initV2(String dotJsonFile, String ejsJsonFile) {
        if (_DotList == null) {
            _DotList = initOne(dotJsonFile, "dot");
        }
        if (_EjsList == null) {
            _EjsList = initOne(ejsJsonFile, "ejs");
        }
    }

    /**
     * 从classpath资源文件加载模板
     */
    private static List<PageItemTmplViewModel> initOne(String jsonFile, String type) {
        try {
            ClassPathResource resource = new ClassPathResource(jsonFile);
            if (!resource.exists()) {
                throw new RuntimeException("打不到模板文件(" + type + " json)！文件路径: " + jsonFile);
            }

            try (InputStream is = resource.getInputStream()) {
                String json = new String(is.readAllBytes(), StandardCharsets.UTF_8);
                // 去掉UTF-8 BOM字符（Windows文件会有U+FEFF）
                if (json.length() > 0 && json.charAt(0) == '﻿') {
                    json = json.substring(1);
                }
                List<PageItemTmplViewModel> list = OBJECT_MAPPER.readValue(json,
                        new TypeReference<List<PageItemTmplViewModel>>() {});

                if (list == null) {
                    throw new RuntimeException("模板数据为空(" + type + " json)！");
                }
                return list;
            }
        } catch (IOException e) {
            throw new RuntimeException("读取模板文件失败(" + type + " json)！文件路径: " + jsonFile, e);
        }
    }

    /**
     * 获取页面组件模板列表(dot)
     * 对应C#: PageViewHelper.GetPageItemTemplates()
     */
    public static List<PageItemTmplViewModel> getPageItemTemplates() {
        if (_DotList == null) {
            throw new RuntimeException("模板数据为空(dot json)，请初始化！");
        }
        return _DotList;
    }

    /**
     * 获取页面组件模板列表(ejs)
     * 对应C#: PageViewHelper.GetPageItemTemplates_Ejs()
     */
    public static List<PageItemTmplViewModel> getPageItemTemplatesEjs() {
        if (_EjsList == null) {
            throw new RuntimeException("模板数据为空(ejs json)，请初始化！");
        }
        return _EjsList;
    }

    /**
     * 获取页面组件CodeID字典(dot)
     * key格式: PageAsse值 + ExKey
     * 对应C#: PageViewHelper.GetPageItemCodeID()
     */
    public static Map<String, String> getPageItemCodeID() {
        List<PageItemTmplViewModel> list = getPageItemTemplates();
        Map<String, String> dict = new HashMap<>();
        for (PageItemTmplViewModel t : list) {
            String key = t.getPageAsse().getCode() + (t.getExKey() != null ? t.getExKey() : "");
            dict.put(key, t.getCodeID());
        }
        return dict;
    }

    /**
     * 获取页面组件CodeID字典(ejs)
     * key格式: PageAsse值 + ExKey
     * 对应C#: PageViewHelper.GetPageItemEjsID()
     */
    public static Map<String, String> getPageItemEjsID() {
        List<PageItemTmplViewModel> list = getPageItemTemplatesEjs();
        Map<String, String> dict = new HashMap<>();
        for (PageItemTmplViewModel t : list) {
            String key = t.getPageAsse().getCode() + (t.getExKey() != null ? t.getExKey() : "");
            dict.put(key, t.getCodeID());
        }
        return dict;
    }

    /**
     * 清除缓存（用于测试或重新加载）
     */
    public static void clear() {
        _DotList = null;
        _EjsList = null;
    }
}
