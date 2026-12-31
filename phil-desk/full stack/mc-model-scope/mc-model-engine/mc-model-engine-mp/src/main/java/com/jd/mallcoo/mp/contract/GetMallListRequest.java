package com.jd.mallcoo.mp.contract;

import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 获取项目列表（用于搜索框）
 *
 * @author mallcoo
 */
public class GetMallListRequest {

    /** 搜索关键字，支持名称和ID，优先项目ID查询，名称支持模糊查询 */
    @Schema(description = "搜索关键字，支持名称和ID，优先项目ID查询，名称支持模糊查询")
    private String searchKey;

    public String getSearchKey() {
        return searchKey;
    }

    public void setSearchKey(String searchKey) {
        this.searchKey = searchKey;
    }
}
