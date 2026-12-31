package com.jd.mallcoo.open.api.web.client.user.response;

import lombok.Data;

import java.util.Map;

@Data
public class UserBatchModel {
    private Map<String, UserBatchCModel> userBatchDic;
}