package com.jd.mallcoo.mp.pojo.entity.app;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * IOS证书配置
 */
@Data
public class ApnsProviderConfig {

    /**
     * 证书ID= certType
     * 1个人版，开发环境
     * 2个人版，发布环境
     * 3企业版，开发环境
     * 4企业版，发布环境
     */
    @Field("ID")
    private Integer id;

    /**
     * 证书字节流
     */
    @Field("CertBytes")
    private byte[] certBytes;

    /**
     * 是否开发者证书
     */
    @Field("IsSanBox")
    private Boolean isSanBox;

    /**
     * 证书密码
     */
    @Field("CertPwd")
    private String certPwd;

    /**
     * 最后修改时间，如果和缓存不一致，则需更新
     */
    @Field("UpdateTime")
    private Long updateTime;
}