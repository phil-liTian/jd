package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IEntity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 活动商场限制记录
 */
@Data
@Document(collection = "MallActivityLimitRecord")
public class MallActivityLimitRecord implements IEntity<String> {

    /**
     * 自增主键
     */
    @Id
    private String id;
    


    /**
     * 商场ID集合
     */
    @Field("MallIDList")
    private List<Long> mallIDList;

    /**
     * 创建人ID
     */
    @Field("CreateID")
    private Long createID;

    /**
     * 创建人
     */
    @Field("Creater")
    private String creater;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    public MallActivityLimitRecord() {
        this.createTime = LocalDateTime.now();
    }
}
