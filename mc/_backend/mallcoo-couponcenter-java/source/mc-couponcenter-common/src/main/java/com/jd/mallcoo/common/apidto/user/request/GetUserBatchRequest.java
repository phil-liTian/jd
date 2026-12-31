package com.jd.mallcoo.common.apidto.user.request;

import java.util.List;

public class GetUserBatchRequest {
    private List<GetUserBatchModel> GetList;

    public GetUserBatchRequest() {
        // 默认构造函数
    }

    public List<GetUserBatchModel> getGetList() {
        return GetList;
    }

    public void setGetList(List<GetUserBatchModel> GetList) {
        this.GetList = GetList;
    }
}
