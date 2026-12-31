package com.jd.mallcoo.custom.mp.contract.dto.xinghe;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-11-02
 */
public class ShoppingMallListDto {

    @JsonProperty(value = "Id")
    private int id;
    /**
     * 榜单名称
     */
    @JsonProperty(value = "Name")
    private String name;
    /**
     * 1：商品榜单
     * 2：商户榜单
     * 3：礼品榜单
     */
    @JsonProperty(value = "Type")
    private int type;

    /**
     * 数据类型
     * 0:手动
     */
    @JsonProperty(value = "DataType")
    private  int dataType;
    /**
     * 状态
     * 1:正常
     * 2：冻结
     */
    @JsonProperty(value = "Status")
    private int status;
    /**
     * 时间类型
     * 1:三个月内
     * 2：1个月内
     * 3:一周内
     */
    @JsonProperty(value = "TimeType")
    private Integer  timeType;

    /**
     * 权重
     */
    @JsonProperty(value = "Rank")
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

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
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

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
