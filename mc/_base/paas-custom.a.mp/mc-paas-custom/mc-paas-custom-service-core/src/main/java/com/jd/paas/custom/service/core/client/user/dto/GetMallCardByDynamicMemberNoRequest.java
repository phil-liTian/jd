package com.jd.paas.custom.service.core.client.user.dto;


import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

@Data
@AllArgsConstructor
@NoArgsConstructor
public class GetMallCardByDynamicMemberNoRequest {
    /// <summary>
    /// 项目ID
    /// </summary>
    private long MallID;
    /// <summary>
    /// 动态会员码
    /// </summary>
    private String DynamicMemberNo;
}
