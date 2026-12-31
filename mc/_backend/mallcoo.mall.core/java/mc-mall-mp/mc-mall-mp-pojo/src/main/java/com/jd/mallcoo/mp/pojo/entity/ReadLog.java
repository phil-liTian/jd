package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * ReadLog
 */
@Data
@Document(collection = "ReadLog")
public class ReadLog implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 类型
     */
    @Field("Type")
    private Integer type;

    /**
     * UID
     */
    @Field("UID")
    private Long uid;

    /**
     * 商场id
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 最后阅读时间
     */
    @Field("LastReadTime")
    private LocalDateTime lastReadTime;
}