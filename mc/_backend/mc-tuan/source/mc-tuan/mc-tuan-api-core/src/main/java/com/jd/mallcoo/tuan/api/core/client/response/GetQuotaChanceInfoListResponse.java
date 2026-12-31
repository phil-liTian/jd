package com.jd.mallcoo.tuan.api.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.core.client.dto.GetQuotaChanceInfoListModel;
import lombok.Data;

import java.util.List;

/**
 * 获取全局限量购机会型活动返回结果
 */
@Data
public class GetQuotaChanceInfoListResponse {

    private List<GetQuotaChanceInfoListModel> activityList;

    private long totalSize;
}
