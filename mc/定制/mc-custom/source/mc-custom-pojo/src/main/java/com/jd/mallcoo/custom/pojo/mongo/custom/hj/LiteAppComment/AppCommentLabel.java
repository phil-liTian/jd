package com.jd.mallcoo.custom.pojo.mongo.custom.hj.LiteAppComment;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 小程序评论标签
 * @author liuxiaoqing45
 * @date 2022-07-26
 */
@Document(collection = "HJAppCommentLabel")
public class AppCommentLabel extends BaseMallIdEntity {
    /**
     * 标签名称
     */
    @Field(value = "Name")
    private String name;
    /**
     * 状态
     * 1:启用
     * 0:禁用
     */
    @Field(value = "Status")
    private  int status;
    /**
     * 权重
     */
    @Field(value = "Rank")
    private  long rank;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public long getRank() {
        return rank;
    }

    public void setRank(long rank) {
        this.rank = rank;
    }
}
