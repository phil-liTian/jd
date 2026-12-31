package com.jd.mallcoo.mp.pojo.entity.bi;

import com.jd.mallcoo.mp.common.entity.IEntity;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * BI基础实体
 */
@Data
@Document(collection = "BaseEntity")
public class BaseEntity implements IEntity<String> {

    /**
     * ID
     */
    @Id
    private String id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 商场名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 统计的数据日期时间
     */
    @Field("Date")
    private LocalDateTime date;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;
}