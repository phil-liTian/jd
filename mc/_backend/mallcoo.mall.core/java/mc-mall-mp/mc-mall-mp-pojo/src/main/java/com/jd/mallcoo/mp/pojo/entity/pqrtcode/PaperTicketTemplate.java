package com.jd.mallcoo.mp.pojo.entity.pqrtcode;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 纸张模板
 */
@Data
@Document(collection = "PaperTicketTemplate")
public class PaperTicketTemplate implements IAutoIncr<Long> {

    /**
     * 主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 存储的字符串
     */
    @Field("JsonObj")
    private Object jsonObj;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 最后一次修改时间
     */
    @Field("LastUpdateTime")
    private LocalDateTime lastUpdateTime;

    /**
     * 最后一次修改人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 最后一次修改人
     */
    @Field("Updator")
    private String updator;
}