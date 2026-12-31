package com.jd.mallcoo.custom.pojo.mongo.custom.zhuoyue;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2025-02-13
 */
@Document(collection = "ZhuoYueSearchFound")
public class SearchFound extends BaseMallIdEntity {

    /**
     * 显示内容
     */
    @Field(value = "Content")
    private String content;

    /**
     * 备注
     */
    @Field(value = "Remarks")
    private String remarks;

    /**
     * 权重
     */
    @Field(value = "Rank")
    private long rank;

    /**
     * 状态
     */
    @Field(value = "Status")
    private int status;
    /**
     * 系统组件ID
     */
    @Field(value = "SystemId")
    private String systemId;
    /**
     * 系统功能展示内容
     */
    @Field(value = "SystemDesc")
    private String systemDesc;
    /**
     * 跳转地址
     */
    @Field(value = "Url")
    private String url;

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public long getRank() {
        return rank;
    }

    public void setRank(long rank) {
        this.rank = rank;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getSystemId() {
        return systemId;
    }

    public void setSystemId(String systemId) {
        this.systemId = systemId;
    }

    public String getSystemDesc() {
        return systemDesc;
    }

    public void setSystemDesc(String systemDesc) {
        this.systemDesc = systemDesc;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }
}
