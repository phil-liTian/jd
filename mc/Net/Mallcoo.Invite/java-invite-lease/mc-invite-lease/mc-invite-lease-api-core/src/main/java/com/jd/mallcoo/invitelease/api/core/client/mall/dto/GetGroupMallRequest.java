package com.jd.mallcoo.invitelease.api.core.client.mall.dto;

/**
 * @author liuxiaoqing45
 * @date 2023-03-31
 */
public class GetGroupMallRequest {
    //
    // 摘要:
    //     根据商场ID，查询所有同集团商场
    public long MallID;

    //
    // 摘要:
    //     根据集团ID，查询所有同集团商场
    public long GroupID;

    public GetGroupMallRequest(long mallId){
        this.MallID=mallId;
    }
    public GetGroupMallRequest(){

    }
}
