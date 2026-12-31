package com.jd.mallcoo.open.api.web.client.ims.response;

import lombok.Data;

import java.util.List;

/**
 * 获取消费记录响应
 */
@Data
public class GetConsumeRecordsResponse {
    private Integer code;
    private String message;
    private Integer totalCount;
    private List<ResourceRecordUnit> list;
}