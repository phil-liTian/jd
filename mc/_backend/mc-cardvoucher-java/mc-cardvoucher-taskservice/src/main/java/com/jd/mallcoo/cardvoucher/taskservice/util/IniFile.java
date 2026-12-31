package com.jd.mallcoo.cardvoucher.taskservice.util;

import lombok.extern.slf4j.Slf4j;

import java.io.IOException;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Paths;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * INI 文件操作类
 * 对应 C#: Mc.CardVoucher.TaskService.Util.IniFile
 */
@Slf4j
public class IniFile {

    private static final Object lockObj = new Object();
    private String path;  // INI文件路径

    /**
     * 类的构造函数，传递INI文件名
     *
     * @param iniPath ini文件路径
     */
    public IniFile(String iniPath) {
        this.path = iniPath;
    }

    /**
     * 初始化 INI 文件内容
     *
     * @param filePath 文件路径
     * @return 解析后的字典结构
     */
    private Map<String, Map<String, String>> initIniFileContent(String filePath) {
        Map<String, Map<String, String>> dict = new HashMap<>();

        try {
            String content = null;

            if (Files.exists(Paths.get(filePath))) {
                content = new String(Files.readAllBytes(Paths.get(filePath)), StandardCharsets.UTF_8);
            } else {
                return dict;
            }

            String[] items = content.split("\\r?\\n");

            if (items.length > 0) {
                String currentSection = "";
                for (String item : items) {
                    String trimmedItem = item.trim();
                    // 检查是否是节名 [SectionName]
                    if (trimmedItem.length() >= 3 && trimmedItem.startsWith("[") && trimmedItem.endsWith("]")) {
                        currentSection = trimmedItem.substring(1, trimmedItem.length() - 1);
                    } else if (!trimmedItem.isEmpty() && !trimmedItem.startsWith(";")) {
                        // 不是空行且不是注释
                        dict.putIfAbsent(currentSection, new HashMap<>());

                        int index = trimmedItem.indexOf('=');
                        if (index > -1) {
                            String key = trimmedItem.substring(0, index).trim();
                            String value = trimmedItem.substring(index + 1).trim();
                            dict.get(currentSection).put(key, value);
                        }
                    }
                }
            }

            return dict;
        } catch (IOException e) {
            log.error("读取 INI 文件失败: {}", filePath, e);
            return dict;
        }
    }

    /**
     * 写入 INI 文件
     *
     * @param section  键位（节名）
     * @param key      键名
     * @param value    键值
     * @param filePath 文件路径
     */
    private void writePrivateProfileString(String section, String key, String value, String filePath) {
        String val = value != null ? value : "";
        if (key == null || key.trim().isEmpty()) {
            return;
        }

        synchronized (lockObj) {
            Map<String, Map<String, String>> dict = initIniFileContent(filePath);

            dict.putIfAbsent(section, new HashMap<>());
            dict.get(section).put(key, val);

            StringBuilder sb = new StringBuilder();
            for (Map.Entry<String, Map<String, String>> sectionEntry : dict.entrySet()) {
                sb.append("[").append(sectionEntry.getKey()).append("]").append("\r\n");
                for (Map.Entry<String, String> kv : sectionEntry.getValue().entrySet()) {
                    sb.append(kv.getKey()).append("=").append(kv.getValue()).append("\r\n");
                }
                sb.append("\r\n");
            }

            try {
                Files.write(Paths.get(path), sb.toString().getBytes(StandardCharsets.UTF_8));
            } catch (IOException e) {
                log.error("写入 INI 文件失败: {}", path, e);
            }
        }
    }

    /**
     * 写 INI 文件
     *
     * @param section 键位（节名）
     * @param key     键名
     * @param value   键值
     */
    public void iniWriteValue(String section, String key, String value) {
        writePrivateProfileString(section, key, value, this.path);
    }

    /**
     * 读取 INI 文件指定值
     *
     * @param section 键位（节名）
     * @param key     键名
     * @return 键值
     */
    public String iniReadValue(String section, String key) {
        String val = null;
        if (key == null || key.trim().isEmpty()) {
            return null;
        }

        Map<String, Map<String, String>> dict = initIniFileContent(path);

        if (dict.containsKey(section)) {
            val = dict.get(section).get(key);
        }

        return val;
    }

    /**
     * 根据 section 取所有 keyList
     *
     * @param section 节名
     * @return keyList
     */
    public List<IniKey> getSectionIniList(String section) {
        List<IniKey> listIniKey = new ArrayList<>();

        Map<String, Map<String, String>> dict = initIniFileContent(path);

        if (dict.containsKey(section)) {
            for (Map.Entry<String, String> entry : dict.get(section).entrySet()) {
                listIniKey.add(new IniKey(entry.getKey(), entry.getValue()));
            }
        }

        return listIniKey;
    }

    /**
     * 字符串键值对（INI 专用）
     */
    public static class IniKey extends KeyValue<String, String> {

        public IniKey() {
            super();
        }

        public IniKey(String key, String value) {
            super(key, value);
        }
    }
}
