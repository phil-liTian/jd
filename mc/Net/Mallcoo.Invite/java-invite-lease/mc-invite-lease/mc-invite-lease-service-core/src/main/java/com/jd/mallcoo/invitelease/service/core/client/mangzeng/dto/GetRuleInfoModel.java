package com.jd.mallcoo.invitelease.service.core.client.mangzeng.dto;

import java.util.Date;
import java.util.List;

/**
 * 获取满赠规则基本信息列表 基础规则信息Model
 * @author liuxiaoqing45
 * @date 2025-12-24
 */
public class GetRuleInfoModel {
    
    /**
     * 满赠基础规则ID
     */
    public long IBRID;
    
    /**
     * 满赠基础规则名称
     */
    public String IBRName;
    
    /**
     * 是否支持额外参与机会（默认false：不支持）
     */
    public boolean IsExtraChance;
    
    /**
     * 计算规则描述
     */
    public String CalcuRuleDesc;
    
    /**
     * 计算方式描述
     */
    public String CalcuWayDesc;
    
    /**
     * 启用时间【开始】
     */
    public String EnableBeginTime;
    
    /**
     * 启用时间【结束】
     */
    public String EnableEndTime;
    
    /**
     * 展示时间【开始】
     */
    public String ShowBeginTime;
    
    /**
     * 展示时间【结束】
     */
    public String ShowEndTime;
    
    /**
     * 状态
     */
    public StateType State;
    
    /**
     * 对应子规则集合
     */
    public List<GetRuleAdvancedModel> GetRuleAdvancedList;
}