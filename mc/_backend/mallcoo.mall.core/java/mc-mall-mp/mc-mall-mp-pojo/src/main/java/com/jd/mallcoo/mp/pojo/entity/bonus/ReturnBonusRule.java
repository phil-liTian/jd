package com.jd.mallcoo.mp.pojo.entity.bonus;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 退货退积分规则
 */
@Data
@Document(collection = "ReturnBonusRule")
public class ReturnBonusRule {

    @Id
    @AutoIncKey
    private Long id;

    @Field("MallID")
    private Long mallID;

    @Field("CreatorID")
    private Long creatorID;

    @Field("Creator")
    private String creator;

    @Field("UpdatorID")
    private Long updatorID;

    @Field("Updator")
    private String updator;

    @Field("CreateTime")
    private LocalDateTime createTime;

    @Field("UpdateTime")
    private LocalDateTime updateTime;

    public ReturnBonusRule() {
        this.createTime = LocalDateTime.now();
        this.updateTime = LocalDateTime.now();
    }
}