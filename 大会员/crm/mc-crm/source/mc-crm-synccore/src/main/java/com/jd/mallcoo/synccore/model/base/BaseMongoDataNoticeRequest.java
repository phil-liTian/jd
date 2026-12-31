package com.jd.mallcoo.synccore.model.base;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;

/**
 * mongodb数据变更通知实体基类
 * @author wangchongfei
 * @date 2021/7/20 16:15
 */
public class BaseMongoDataNoticeRequest {

    /**
     * 接入Kafka的时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss.SSS")
    private LocalDateTime __ingestion__time;

    /**
     * 记录创建时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss.SSS")
    private LocalDateTime __create__time;

    /**
     * 操作类型，全量同步时 __create__time、__update__time 为同步时间，其他情况下__create__time、__update__time、__delete__time 为oplog记录的时间
     * r 全量同步、u 更新、c 创建、d 删除
     */
    private String __op;

    /**
     * 记录更新时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss.SSS")
    private LocalDateTime __update__time;

    /**
     * 是否删除
     */
    private Boolean __deleted;

    /**
     * 记录删除时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss.SSS")
    private LocalDateTime __delete__time;

    /**
     * 数据处理时间戳
     */
    private Long __ts_ms;

    /**
     * 库名
     */
    private String __db;

    /**
     * 副本集名称
     */
    private String __rs;

    /**
     * 表名
     */
    private String __collection;

    public LocalDateTime get__ingestion__time() {
        return __ingestion__time;
    }

    public void set__ingestion__time(LocalDateTime __ingestion__time) {
        this.__ingestion__time = __ingestion__time;
    }

    public LocalDateTime get__create__time() {
        return __create__time;
    }

    public void set__create__time(LocalDateTime __create__time) {
        this.__create__time = __create__time;
    }

    public String get__op() {
        return __op;
    }

    public void set__op(String __op) {
        this.__op = __op;
    }

    public LocalDateTime get__update__time() {
        return __update__time;
    }

    public void set__update__time(LocalDateTime __update__time) {
        this.__update__time = __update__time;
    }

    public Boolean get__deleted() {
        return __deleted;
    }

    public void set__deleted(Boolean __deleted) {
        this.__deleted = __deleted;
    }

    public LocalDateTime get__delete__time() {
        return __delete__time;
    }

    public void set__delete__time(LocalDateTime __delete__time) {
        this.__delete__time = __delete__time;
    }

    public Long get__ts_ms() {
        return __ts_ms;
    }

    public void set__ts_ms(Long __ts_ms) {
        this.__ts_ms = __ts_ms;
    }

    public String get__db() {
        return __db;
    }

    public void set__db(String __db) {
        this.__db = __db;
    }

    public String get__rs() {
        return __rs;
    }

    public void set__rs(String __rs) {
        this.__rs = __rs;
    }

    public String get__collection() {
        return __collection;
    }

    public void set__collection(String __collection) {
        this.__collection = __collection;
    }
}
