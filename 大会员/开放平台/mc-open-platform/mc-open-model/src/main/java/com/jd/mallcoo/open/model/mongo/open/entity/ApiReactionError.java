package com.jd.mallcoo.open.model.mongo.open.entity;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 回调/通知失败记录
 * @author zhangzhiheng19
 */
@Document(collection = "ApiReactionError")
public class ApiReactionError {

    /**
     * 主键
     */
    @Id
    @Field("_id")
    @AutoIncKey(db = DBConsts.Open, sequenceTable = "_Sequence")
    private long id;

    /**
     * 关联id
     */
    @Field("RefId")
    private long refId;

    /**
     * 请求类型 0-回调 1-通知
     */
    @Field("Type")
    private int type;

    /**
     * 错误描述
     */
    @Field("ErrorDesc")
    private String errorDesc;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    public long getId() {
        return this.id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getRefId() {
        return this.refId;
    }

    public void setRefId(long refId) {
        this.refId = refId;
    }

    public int getType() {
        return this.type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public String getErrorDesc() {
        return this.errorDesc;
    }

    public void setErrorDesc(String errorDesc) {
        this.errorDesc = errorDesc;
    }

    public LocalDateTime getCreateTime() {
        return this.createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}
