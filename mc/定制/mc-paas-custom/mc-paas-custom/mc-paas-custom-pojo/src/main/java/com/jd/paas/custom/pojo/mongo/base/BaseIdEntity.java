package com.jd.paas.custom.pojo.mongo.base;

import com.jd.paas.custom.common.enums.BizStatusEnum;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author mallcoo
 */
@Data
public class BaseIdEntity extends AutoIncId {
    public BaseIdEntity() {
        createTime = LocalDateTime.now();
        updateTime = LocalDateTime.now();
        isDel = false;
    }

    @Field("MallID")
    public Long mallid;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 是否删除
     */
    @Field(value = "IsDel")
    private Boolean isDel;

}
