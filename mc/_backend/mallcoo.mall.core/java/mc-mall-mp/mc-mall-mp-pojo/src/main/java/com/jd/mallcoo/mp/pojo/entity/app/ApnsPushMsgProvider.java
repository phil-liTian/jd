package com.jd.mallcoo.mp.pojo.entity.app;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * IOS APNS 推送消息供应商信息
 */
@Data
public class ApnsPushMsgProvider {

    /**
     * App信息主键（用于保存推送证书相关信息）
     */
    @Field("AppInfoId")
    private Long appInfoId;

    /**
     * 测试环境证书文件名
     */
    @Field("SandboxCertFileName")
    private String sandboxCertFileName;

    /**
     * 测试环境证书秘钥
     */
    @Field("SandboxCertPwd")
    private String sandboxCertPwd;

    /**
     * 生产环境证书文件名
     */
    @Field("ProductionCertFileName")
    private String productionCertFileName;

    /**
     * 生产环境证书秘钥
     */
    @Field("ProductionCertPwd")
    private String productionCertPwd;

    /**
     * 推送证书的文件字节流
     */
    @Field("CertFileBytes")
    private byte[] certFileBytes;

    /**
     * 是否是测试证书
     */
    @Field("IsSanBox")
    private Boolean isSanBox;
}