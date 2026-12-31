package com.jd.mallcoo.invitelease.service.core.client.mangzeng.dto;

import java.util.List;

/**
 * 获取满赠规则基本信息列表DTO
 * @author liuxiaoqing45
 * @date 2025-12-24
 */
public class GetRuleInfoListResponse {

    /**
     * 满赠规则信息集合
     */
    public List<GetRuleInfoModel> GetRuleInfoList;

    /**
     * 满足查询条件的数据总条数
     */
    public long Count;
}