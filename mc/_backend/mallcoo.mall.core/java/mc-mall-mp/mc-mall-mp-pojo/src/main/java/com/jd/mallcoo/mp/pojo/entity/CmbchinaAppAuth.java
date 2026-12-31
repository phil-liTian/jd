package com.jd.mallcoo.mp.pojo.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.BaseCommonEntity;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 招商银行app授权
 * 对应 .NET: Mc.Mall.Entity.CmbchinaAppAuth
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "CmbchinaAppAuth")
public class CmbchinaAppAuth extends BaseCommonEntity {

    /**
     * 授权账号
     */
    @Field("AppID")
    @JsonProperty("AppID")
    private String appID;

    /**
     * 秘钥
     */
    @Field("AppSecrect")
    @JsonProperty("AppSecrect")
    private String appSecrect;
}
