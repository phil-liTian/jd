package com.jd.mallcoo.mp.common.enums;

/**
 * 通用缓存枚举
 * 对应 .NET: Mc.Common.Cache.CommonCache.CommonCacheEnum
 */
public enum CommonCacheEnum implements CommonEnum {
    ProjectID(1, "项目ID"),
    IsRegVerifiCode(2, "是否注册验证码"),
    GetProductPackage(3, "获取产品包"),
    GetMidListByProjectConfig(4, "根据项目配置获取MID列表");

    private final int code;
    private final String desc;

    CommonCacheEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}
