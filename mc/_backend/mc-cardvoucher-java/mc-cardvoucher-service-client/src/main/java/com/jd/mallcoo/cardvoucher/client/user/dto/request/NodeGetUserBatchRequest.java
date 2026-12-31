package com.jd.mallcoo.cardvoucher.client.user.dto.request;

import java.util.List;

/**
 * 批量用户查询请求（NodeID 形态），对应 user-service 的 GetUserBatchRequest。
 * 封装一批查询项，用于经出向代理服务一次批量查询多个用户。
 */
public class NodeGetUserBatchRequest {
    /** 批量查询项列表 */
    private List<NodeGetUserBatchModel> GetList;

    public NodeGetUserBatchRequest() {
    }

    public List<NodeGetUserBatchModel> getGetList() {
        return GetList;
    }

    public void setGetList(List<NodeGetUserBatchModel> GetList) {
        this.GetList = GetList;
    }
}