package com.jd.paas.custom.service.core.client.promotion.dto;

import java.util.List;

public class GetActivityBatchByIDRequest {

    public GetActivityBatchByIDRequest() {
    }

    public GetActivityBatchByIDRequest(List<Long> idList) {
        ActivityIDList = idList;
    }

    public GetActivityBatchByIDRequest(Long groupID, List<Long> idList) {
        GroupID = groupID;
        ActivityIDList = idList;
    }

    //
    // 摘要:
    //     活动ID列表
    public List<Long> ActivityIDList;
    //
    // 摘要:
    //     集团项目ID
    public Long GroupID;

}
