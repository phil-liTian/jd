package com.jd.mallcoo.tuan.pojo.mongo;

import com.jd.mallcoo.tuan.pojo.mongo.base.NoIncBaseEntity;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 发送团购提醒消息任务
 */
@Data
@Document(collection = "SendGroupMsgTask")
public class SendGroupMsgTask extends NoIncBaseEntity {

    @Field("MallId")
    private long mallId;

    @Field("UserId")
    private long userId;

    @Field("TuanId")
    private long tuanId;

    @Field("UserName")
    private String userName;

    @Field("TuanName")
    private String tuanName;

    @Field("ErrMsg")
    private String errMsg;

    @Field("BeginTime")
    private LocalDateTime beginTime;

    @Field("RetryCount")
    private int retryCount;

    @Field("NextExeTime")
    private LocalDateTime nextExeTime;

    @Field("Interval")
    private int interval;

    @Field("Enabled")
    private boolean enabled;

    @Field("State")
    private Integer state;
}
