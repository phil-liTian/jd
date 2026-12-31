package com.jd.mallcoo.common.apidto.mall.request;

import java.util.List;

/**
 * 根据Mall IDs，Shop IDs获取其对应的商户基本信息 入参
 * @author gelian
 * @date 2026/2/26
 *
 */
public class GetBatchShopsRequest {
    private List<GetBatchShopsReqModel> getBatchShopsReqModel;

    public GetBatchShopsRequest() {
    }

    public List<GetBatchShopsReqModel> getGetBatchShopsReqModel() {
        return this.getBatchShopsReqModel;
    }

    public void setGetBatchShopsReqModel(List<GetBatchShopsReqModel> getBatchShopsReqModel) {
        this.getBatchShopsReqModel = getBatchShopsReqModel;
    }
}
