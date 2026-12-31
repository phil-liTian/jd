package com.jd.mallcoo.invitelease.service.core.client.mangzeng.dto;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;
import java.util.Date;

/**
 * 发放额外参与机会Entity
 * @author liuxiaoqing45
 * @date 2025-12-24
 */
public class SendChanceEntity {
    
    /**
     * 集团ID【与MallID必传有且仅有一个】
     */
    public long GroupID;
    
    /**
     * 商场ID【与GroupID必传有且仅有一个】
     */
    public long MallID;
    
    /**
     * 渠道追踪ID（渠道内唯一）【必填】
     */
    public String ChannelTraceID;
    
    /**
     * 用户ID【必填】
     */
    public long UserID;
    
    /**
     * 手机号【选填，有则传入】
     */
    public String Mobile;
    
    /**
     * 满赠基础规则ID(IncentiveBaseRule._id)【必填】
     */
    public long IBRID;
    
    /**
     * 满赠高级规则ID(IncentiveAdvancedRule._id)【选填】
     */
    public Long IARID;
    
    /**
     * 参与机会次数【必填，大于0】
     */
    public int JoinLimitCount;
    
    /**
     * 名额可用时间【开始】【必填】【若不限制，可给个大的时间范围】
     */
//    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    public String EnableBeginTime;
    
    /**
     * 名额可用时间【结束】【必填】【若不限制，可给个大的时间范围】
     */
//    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    public String EnableEndTime;

    /**
     * 是否仅为商场
     */
    public boolean IsMall() {
        return GroupID <= 0 && MallID > 0;
    }

    /**
     * 是否仅为集团
     */
    public boolean IsGroup() {
        return GroupID > 0 && MallID <= 0;
    }

    /**
     * 是否非商场或者集团
     */
    public boolean IsNonGroupAndMall() {
        return !IsGroup() && !IsMall();
    }
}