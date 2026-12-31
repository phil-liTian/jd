package com.jd.mallcoo.custom.pojo.mongo.custom.suning;


import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 苏宁第三方接口调用超时日志
 * <p>
 * 记录调用第三方(SAP/MallCard)接口时提示"第三方接口超时"的请求，
 * 便于后续排查与重试
 */
@Document(collection = "SNThirdApiTimeoutLog")
public class SNThirdApiTimeoutLog extends BaseIDEntity {

    /**
     * 接口url
     */
    @Field("url")
    private String url;

    /**
     * 入参对应的json字符串
     */
    @Field("args")
    private String args;

    /**
     * 重试次数
     */
    @Field("retryCount")
    private Integer retryCount;

    /**
     * 最后一次重试时间
     */
    @Field("lastRetryTime")
    private LocalDateTime lastRetryTime;

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getArgs() {
        return args;
    }

    public void setArgs(String args) {
        this.args = args;
    }

    public Integer getRetryCount() {
        return retryCount;
    }

    public void setRetryCount(Integer retryCount) {
        this.retryCount = retryCount;
    }

    public LocalDateTime getLastRetryTime() {
        return lastRetryTime;
    }

    public void setLastRetryTime(LocalDateTime lastRetryTime) {
        this.lastRetryTime = lastRetryTime;
    }
}