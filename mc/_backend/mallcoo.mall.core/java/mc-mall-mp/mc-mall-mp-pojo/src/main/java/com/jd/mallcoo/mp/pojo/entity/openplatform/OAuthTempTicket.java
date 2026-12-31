package com.jd.mallcoo.mp.pojo.entity.openplatform;

import com.jd.mallcoo.mp.common.entity.IEntity;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 临时票据表
 */
@Data
@Document(collection = "OAuthTempTicket")
public class OAuthTempTicket implements IEntity<String> {

    /**
     * 临时票据ID
     */
    @Id
    private String id;

    /**
     * 临时票券
     */
    @Field("Ticket")
    private String ticket;

    /**
     * 用户ID
     */
    @Field("UserID")
    private Long userID;

    /**
     * 集团ID（项目ID）SP_Mall.ProjectConfig.ID
     */
    @Field("ProjectID")
    private Long projectID;

    /**
     * 用户类型
     */
    @Field("Type")
    private Integer type;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;
}