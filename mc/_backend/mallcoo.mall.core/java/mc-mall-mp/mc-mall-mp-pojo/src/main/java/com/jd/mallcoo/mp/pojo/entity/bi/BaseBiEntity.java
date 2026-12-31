package com.jd.mallcoo.mp.pojo.entity.bi;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * BI统计基础实体
 *
 * @author mallcoo
 */
@Data
public class BaseBiEntity {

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

    /**
     * 构造函数
     */
    public BaseBiEntity() {
        this.createTime = LocalDateTime.now();
    }
}
