package com.jd.mallcoo.mp.pojo.entity.other;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * MPLog
 */
@Data
@Document(collection = "MPLog")
public class MPLog implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    @Field("Msg")
    private String msg;

    @Field("CreateTime")
    private LocalDateTime createTime;
}