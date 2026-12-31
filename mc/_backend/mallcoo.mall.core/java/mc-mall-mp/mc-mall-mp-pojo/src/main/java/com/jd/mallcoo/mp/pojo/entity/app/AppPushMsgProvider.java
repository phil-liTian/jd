package com.jd.mallcoo.mp.pojo.entity.app;

import com.jd.mallcoo.mp.common.entity.IEntity;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * APP 消息推送供应商信息
 */
@Data
@Document(collection = "AppPushMsgProvider")
public class AppPushMsgProvider implements IEntity<String> {

    @Id
    private String id;

    @Field("AppId")
    private Integer appId;

    @Field("MallId")
    private Integer mallId;

    @Field("ApnsProvider")
    private ApnsPushMsgProvider apnsProvider;

    @Field("UmengProvider")
    private UmengPushMsgProvider umengProvider;
}