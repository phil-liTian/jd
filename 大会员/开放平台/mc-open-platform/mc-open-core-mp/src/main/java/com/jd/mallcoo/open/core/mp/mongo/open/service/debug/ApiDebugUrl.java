package com.jd.mallcoo.open.core.mp.mongo.open.service.debug;

import java.net.URI;

/**
 * 在线调试目标地址工具。
 */
public final class ApiDebugUrl {

    private static final String DEBUG_HOST = "http://openapi";

    private ApiDebugUrl() {
    }

    /**
     * 在线调试统一走内部 openapi 服务，保留接口路径和查询参数。
     */
    public static String buildDebugUrl(String apiUrl) {
        if (apiUrl == null || apiUrl.trim().isEmpty()) {
            throw new IllegalArgumentException("接口地址无效");
        }

        URI uri = URI.create(apiUrl);
        if (hasInvalidUserInfo(uri) || hasInvalidPort(uri)) {
            throw new IllegalArgumentException("接口地址无效");
        }
        if (uri.isAbsolute() && !isHttpUri(uri)) {
            throw new IllegalArgumentException("接口地址必须为 HTTP 地址或接口路径");
        }

        return DEBUG_HOST + buildPath(uri) + buildQuery(uri);
    }

    private static boolean isHttpUri(URI uri) {
        return ("http".equalsIgnoreCase(uri.getScheme()) || "https".equalsIgnoreCase(uri.getScheme()))
                && uri.getHost() != null;
    }

    private static boolean hasInvalidUserInfo(URI uri) {
        return uri.getUserInfo() != null || uri.getFragment() != null;
    }

    private static boolean hasInvalidPort(URI uri) {
        return uri.getPort() == 0 || uri.getPort() > 65535;
    }

    private static String buildPath(URI uri) {
        String path = uri.getRawPath();
        if (path == null || path.isEmpty()) {
            return "/";
        }
        return path.startsWith("/") ? path : "/" + path;
    }

    private static String buildQuery(URI uri) {
        return uri.getRawQuery() == null ? "" : "?" + uri.getRawQuery();
    }
}
