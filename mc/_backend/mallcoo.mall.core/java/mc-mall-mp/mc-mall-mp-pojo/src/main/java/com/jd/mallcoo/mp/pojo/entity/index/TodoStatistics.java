package com.jd.mallcoo.mp.pojo.entity.index;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 待处理事项统计
 */
@Data
@Document(collection = "TodoStatistics")
public class TodoStatistics implements IAutoIncr<Long> {

    /**
     * 主键ID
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
     * 代办事项ID
     */
    @Field("TodoID")
    private Long todoID;

    /**
     * 代办事项名称
     */
    @Field("TodoName")
    private String todoName;

    /**
     * 跳转链接
     */
    @Field("Url")
    private String url;

    /**
     * 代办事项数量
     */
    @Field("Count")
    private Long count;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;
}