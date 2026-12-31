package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 商场申请审核记录
 */
@Data
@Document(collection = "AuditHistory")
public class AuditHistory {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 商场申请ID
     */
    @Field("MallApplyID")
    private Long mallApplyID;

    /**
     * 审核状态
     * <p>枚举类型: ApplyState</p>
     */
    @Field("ApplyState")
    private Integer applyState;

    /**
     * 审核意见
     */
    @Field("AuditAdvice")
    private String auditAdvice;

    /**
     * 审核人
     */
    @Field("Auditer")
    private String auditer;

    /**
     * 审核人ID
     */
    @Field("AuditerID")
    private Long auditerID;

    /**
     * 审核时间
     */
    @Field("AuditTime")
    private LocalDateTime auditTime;
}
