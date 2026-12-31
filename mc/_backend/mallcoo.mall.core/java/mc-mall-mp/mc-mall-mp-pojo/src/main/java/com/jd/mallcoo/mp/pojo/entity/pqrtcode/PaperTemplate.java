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
@Document(collection = "PaperTemplate")
public class PaperTemplate implements IAutoIncr<Long> {

    /**
     * 纸张模板ID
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
     * 模板类型
     */
    @Field("Type")
    private Integer type;

    /**
     * 模板名称
     */
    @Field("Name")
    private String name;

    /**
     * 模板最终的宽度
     */
    @Field("TicketWidth")
    private Integer ticketWidth;

    /**
     * 模板最终的高度
     */
    @Field("TicketHeight")
    private Integer ticketHeight;

    /**
     * 模板图片
     */
    @Field("Img")
    private String img;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 状态
     */
    @Field("State")
    private Integer state;
}