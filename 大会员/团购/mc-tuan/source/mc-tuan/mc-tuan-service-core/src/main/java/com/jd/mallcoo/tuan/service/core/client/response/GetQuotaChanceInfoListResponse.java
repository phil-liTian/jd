package com.jd.mallcoo.tuan.service.core.client.response;

import com.jd.mallcoo.tuan.service.core.client.dto.GetQuotaChanceInfoListModel;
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
