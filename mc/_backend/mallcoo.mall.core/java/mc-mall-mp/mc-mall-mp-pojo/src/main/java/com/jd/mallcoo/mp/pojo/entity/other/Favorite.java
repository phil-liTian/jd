package com.jd.mallcoo.mp.pojo.entity.other;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 收藏
 */
@Data
@Document(collection = "Favorite")
public class Favorite implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 用户ID
     */
    @Field("UID")
    private Long uid;

    /**
     * 类型
     */
    @Field("Type")
    private Integer type;

    /**
     * 关联id
     */
    @Field("RID")
    private Long rid;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;
}