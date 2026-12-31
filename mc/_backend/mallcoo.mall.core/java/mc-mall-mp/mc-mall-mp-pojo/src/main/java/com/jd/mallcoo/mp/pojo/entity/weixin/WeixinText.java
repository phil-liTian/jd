package com.jd.mallcoo.mp.pojo.entity.weixin;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 微信文本
 */
@Data
@Document(collection = "WeixinText")
public class WeixinText {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 转发内容
     */
    @Field("Content")
    private String content;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录创建人ID
     */
    @Field("CreatorID")
    private Long creatorID;

    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;

    /**
     * 最后一次修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;

    /**
     * 状态
     * <p>枚举类型: Status</p>
     */
    @Field("Status")
    private Integer status;

    public WeixinText() {
        this.status = 1; // Status.Normal
        this.createTime = LocalDateTime.now();
    }
}
