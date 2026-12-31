package com.jd.mallcoo.mp.user.common.utils;

/**
 * @author xingyuyang
 */
public class OptionSystemUtils {

    public static boolean isLinux() {
        return System.getProperty("os.name").toLowerCase().contains("linux");
    }

    public static boolean isWindows() {
        return System.getProperty("os.name").toLowerCase().contains("windows");
    }
}
