package com.jd.mallcoo.mp.pojo.entity.activity;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 会员卡配置
 */
@Data
@Document(collection = "MemberCardConfig")
public class MemberCardConfig implements IAutoIncr<Long> {

    /**
     * 主键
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
     * 会员卡名称
     */
    @Field("Title")
    private String title;

    /**
     * 集团商场ID
     */
    @Field("MallGroupID")
    private Long mallGroupID;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;
}
