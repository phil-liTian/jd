package com.jd.mallcoo.mp.pojo.entity.app;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * Umeng 推送消息供应商信息
 */
@Data
public class UmengPushMsgProvider {

    /**
     * App信息主键（用于保存推送证书相关信息）
     */
    @Field("AppInfoId")
    private Long appInfoId;

    /**
     * Android App秘钥
     */
    @Field("AndroidAppKey")
    private String androidAppKey;

    /**
     * Android 消息加密秘钥
     */
    @Field("AndroidMessageSecret")
    private String androidMessageSecret;

    /**
     * Android 消息服务秘钥
     */
    @Field("AndroidAppMasterSecret")
    private String androidAppMasterSecret;

    /**
     * 是否是测试证书
     * 暂时用不上的字段
     */
    @Field("IsSanBox")
    private String isSanBox;
}