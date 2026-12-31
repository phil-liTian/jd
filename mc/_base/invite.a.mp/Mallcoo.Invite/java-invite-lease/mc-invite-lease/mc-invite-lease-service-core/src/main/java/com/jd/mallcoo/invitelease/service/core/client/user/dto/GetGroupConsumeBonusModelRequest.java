package com.jd.mallcoo.invitelease.service.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-03-30
 */
public class GetGroupConsumeBonusModelRequest {
    //
    // 摘要:
    //     商场ID
    public List<Long> MallIDList;

    //
    // 摘要:
    //     用户ID
    public long UserID ;

    //
    // 摘要:
    //     用户手机
    public String Mobile ;

    //
    // 摘要:
    //     消费开始时间
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    public LocalDateTime ConsumeStartTime;

    //
    // 摘要:
    //     消费结束时间
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    public LocalDateTime ConsumeEndTime ;

    //
    // 摘要:
    //     创建开始时间
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    public LocalDateTime CreateStartTime;

    //
    // 摘要:
    //     创建结束时间
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    public LocalDateTime CreateEndTime;

    //
    // 摘要:
    //     每页数据条数
    public int PageSize;

    //
    // 摘要:
    //     分页标识ID
    public long PagingID;
}
