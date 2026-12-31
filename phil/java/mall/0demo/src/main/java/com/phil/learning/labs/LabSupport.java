package com.phil.learning.labs;

import java.util.Objects;

/** 独立实验共用的环境变量读取与验收工具。 */
public final class LabSupport {
    private LabSupport() { }
    public static String env(String name, String fallback) {
        return System.getenv().getOrDefault(name, fallback);
    }
    public static boolean live(String[] args) { return args.length > 0 && args[0].equals("live"); }
    public static void check(boolean passed, String message) {
        if (!passed) throw new IllegalStateException(message);
    }
    public static void equal(Object expected, Object actual) {
        check(Objects.equals(expected, actual), "期望=" + expected + "，实际=" + actual);
    }
    public static void configureLogs() {
        if(System.getProperty("csp.sentinel.log.dir")==null)
            System.setProperty("csp.sentinel.log.dir",java.nio.file.Path.of("target","sentinel-logs").toAbsolutePath().toString());
    }
    public static void title(int day, String title) { configureLogs(); System.out.println("\n=== Day" + day + " " + title + " ==="); }
}
