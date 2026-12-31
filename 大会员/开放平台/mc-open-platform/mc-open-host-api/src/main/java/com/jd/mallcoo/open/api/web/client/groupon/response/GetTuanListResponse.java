package com.jd.mallcoo.open.api.web.client.groupon.response;

import lombok.Data;

import java.util.List;

/**
 * 获取团购列表响应
 */
@Data
public class GetTuanListResponse {
    private List<TuanModel> tuans;
}