package com.jd.mallcoo.cardvoucher.taskservice.util;

import lombok.extern.slf4j.Slf4j;
import org.springframework.util.StringUtils;

import java.io.File;
import java.net.URL;
import java.nio.file.Paths;

/**
 * INI 文件帮助类
 * 对应 C#: Mc.CardVoucher.TaskService.Util.IniFileHelper
 */
@Slf4j
public class IniFileHelper {

    private static final String CONFIG_FILE_PATH = "D:\\appservice\\service.config\\Mc.CardVoucher.ExpireTask\\config.ini";
    private static String configPath;

    static {
        // 优先使用固定路径（与原 C# 代码保持一致）
        configPath = CONFIG_FILE_PATH;

        // 如果固定路径不存在，尝试从 JAR 位置推断
        try {
            File configFile = new File(configPath);
            if (!configFile.exists()) {
                URL location = IniFileHelper.class.getProtectionDomain().getCodeSource().getLocation();
                File jarDir = new File(location.toURI());
                String jarPath = jarDir.getParent();
                String alternativePath = Paths.get(jarPath, "config.ini").toString();

                if (new File(alternativePath).exists()) {
                    configPath = alternativePath;
                    log.info("使用替代配置文件路径: {}", configPath);
                } else {
                    log.warn("配置文件不存在，将使用默认路径: {}", configPath);
                }
            }
        } catch (Exception e) {
            log.warn("获取 JAR 路径失败，使用默认配置文件路径: {}", configPath);
        }
    }

    /**
     * 初始化配置文件路径
     *
     * @param path 配置文件路径
     */
    public static void init(String path) {
        configPath = path;
    }

    /**
     * 读取
     *
     * @param key 键名
     * @return 键值
     */
    public static String readFile(String key) {
        IniFile ini = new IniFile(configPath);
        return ini.iniReadValue("setting", key);
    }

    /**
     * 更改
     *
     * @param key   键名
     * @param value 键值
     */
    public static void updateFile(String key, String value) {
        IniFile ini = new IniFile(configPath);
        ini.iniWriteValue("setting", key, value);
    }

    /**
     * 读取配置文件中的值
     *
     * @param section 节名
     * @param key     键名
     * @return 键值，如果不存在返回 null
     */
    public static String readFile(String section, String key) {
        if (!StringUtils.hasText(key)) {
            return null;
        }
        IniFile ini = new IniFile(configPath);
        return ini.iniReadValue(section, key);
    }

    /**
     * 更新配置文件中的值
     *
     * @param section 节名
     * @param key     键名
     * @param value   键值
     */
    public static void updateFile(String section, String key, String value) {
        if (!StringUtils.hasText(key)) {
            return;
        }
        IniFile ini = new IniFile(configPath);
        ini.iniWriteValue(section, key, value != null ? value : "");
    }

    /**
     * 获取配置文件完整路径
     *
     * @return 配置文件路径
     */
    public static String getConfigPath() {
        return configPath;
    }

    /**
     * 设置配置文件路径（用于测试或自定义路径）
     *
     * @param path 配置文件路径
     */
    public static void setConfigPath(String path) {
        configPath = path;
        log.info("配置文件路径已设置为: {}", configPath);
    }
}
