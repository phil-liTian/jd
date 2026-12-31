package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

@Data
public class BonusHistoryRequest {
    private Long mallID;
    private Long userID;
    private Integer pageIndex;
    private Integer pageSize;
}