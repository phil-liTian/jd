package com.jd.mallcoo.common.apidto.mall.response;

import java.util.List;

/**
 * 根据商场ID集合，商户ID集合获取其对应的商户基本信息 出参
 */
public class GetBatchShopsResponse {

    /**
     * 根据商场ID集合，商户ID集合获取其对应的商户基本信息
     */
    private List<GetBatchShopsResModel> GetBatchShopsResModelList;

    public List<GetBatchShopsResModel> getGetBatchShopsResModelList() {
        return GetBatchShopsResModelList;
    }

    public void setGetBatchShopsResModelList(List<GetBatchShopsResModel> GetBatchShopsResModelList) {
        this.GetBatchShopsResModelList = GetBatchShopsResModelList;
    }

    public GetBatchShopsResponse() {
    }
}