package com.jd.mallcoo.invitelease.service.core.client.mangzeng.dto;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;
import java.util.List;
import java.util.Date;

/**
 * 获取满赠规则基本信息列表入参查询DTO
 * @author liuxiaoqing45
 * @date 2025-12-24
 */
public class GetRuleInfoListRequest {
    
    /**
     * 集团ID
     */
    public long GroupID;

    public long MallID;

    /**
     * 满赠基础规则ID集合【选填】 注：此列有值时
     */
    public List<Long> IBRIDList;
    
    /**
     * 查询类别，说明如下【选填，不填默认为0】： 0. 全部查询 1. 当前可用（当前查询下可以参与的满赠规则）
     */
    public int SearchType;
    
    /**
     * 是否支持额外参与机会【选填】
     */
    public Boolean IsExtraChance;
    
    /**
     * 活动名称
     */
    public String Name;
    
    /**
     * 活动开始时间
     */
//    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    public String StartTime;
    
    /**
     * 活动结束时间
     */
//    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    public String EndTime;
    
    /**
     * 当前页码【选填，不填默认为1】
     */
    public int PageIndex;
    
    /**
     * 每页展示条数【选填，不填默认为10】
     */
    public int PageSize;

    public GetRuleInfoListRequest() {
        PageIndex = 1;
        PageSize = 10;
    }

    /**
     * 仅是商场
     */
    public boolean IsMall() {
        return MallID > 0 && GroupID <= 0;
    }

    /**
     * 仅是集团
     */
    public boolean IsGroup() {
        return GroupID > 0 && MallID <= 0;
    }

    /**
     * 是否非仅为商场或集团
     */
    public boolean IsNonOnlyMallAndGroup() {
        return !IsMall() && !IsGroup();
    }
}