package com.jd.mallcoo.open.api.web.service.user;

/**
 * 敏感字段过滤工具（对应 C# Mc.OpenPlatform.ClientApp.Business.SensitiveInfoTools）
 */
public final class SensitiveInfoTools {

    private SensitiveInfoTools() {
    }

    /**
     * 过滤数据
     *
     * @param isCheckSensitiveInfo 是否启用敏感信息检查
     * @param disableOutput        禁止输出
     * @param data                 待过滤数据
     * @return 过滤后的数据
     */
    public static String filterData(Boolean isCheckSensitiveInfo, Boolean disableOutput, String data) {
        if (Boolean.TRUE.equals(isCheckSensitiveInfo) && Boolean.TRUE.equals(disableOutput)) {
            return null;
        }
        return data;
    }
}
