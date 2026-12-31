package com.jd.mallcoo.invitelease.api.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取用户信息及卡数据响应
 */
@Data
@Schema(description = "获取用户信息及卡数据响应")
public class GetUserAndMallCardResponse extends ResponseModel<GetUserAndMallCardModel> {
}