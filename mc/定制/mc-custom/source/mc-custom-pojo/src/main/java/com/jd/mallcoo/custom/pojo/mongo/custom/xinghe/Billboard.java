package com.jd.mallcoo.custom.pojo.mongo.custom.xinghe;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2023-10-31
 * 商场榜单
 */
@Document(collection = "XingHeBillboard")
public class Billboard extends BaseMallIdEntity {
    /**
     * 榜单名称
     */
    @Field(value = "Name")
    private String name;
    /**
     * 1：商品榜单
     * 2：商户榜单
     * 3：礼品榜单
     */
    @Field(value = "Type")
    private int type;

    /**
     * 数据类型
     */
    @Field(value = "DataType")
    private  int dataType;
    /**
     * 状态
     * 1:正常
     * 2：冻结
     */
    @Field(value = "Status")
    private int status;
    /**
     * 时间类型
     * 1:三个月内
     * 2：1个月内
     * 3:一周内
     */
    @Field(value = "TimeType")
    private Integer  timeType;
    /**
     * 开始时间
     */
    @Field(value = "StartTime")
    private LocalDateTime startTime;

    /**
     * 结束时间
     */
    @Field(value = "EndTime")
    private LocalDateTime endTime;
    /**
     * 权重
     */
    @Field(value = "Rank")
    private Long rank;

    public Long getRank() {
        return rank;
    }

    public void setRank(Long rank) {
        this.rank = rank;
    }

    public Integer getTimeType() {
        return timeType;
    }

    public void setTimeType(Integer timeType) {
        this.timeType = timeType;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }


    public int getDataType() {
        return dataType;
    }

    public void setDataType(int dataType) {
        this.dataType = dataType;
    }
}
