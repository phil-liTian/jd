package com.jd.mallcoo.tuan.service.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.service.core.client.dto.UserBatchCModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.Map;

@Data
public class UserBatchDicCModel {

    @JsonProperty("UserBatchDic")
    @Schema(description = "用户批量字典")
    private Map<String, UserBatchCModel> userBatchDic;
}
