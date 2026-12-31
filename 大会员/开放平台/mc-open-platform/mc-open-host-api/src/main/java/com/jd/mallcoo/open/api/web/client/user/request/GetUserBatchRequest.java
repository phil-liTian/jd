package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

import java.util.List;

@Data
public class GetUserBatchRequest {
    private List<GetUserBatchModel> getList;
}