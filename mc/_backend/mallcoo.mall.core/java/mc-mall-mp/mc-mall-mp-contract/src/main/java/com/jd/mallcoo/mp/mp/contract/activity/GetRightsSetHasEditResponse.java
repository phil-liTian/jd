package com.jd.mallcoo.mp.mp.contract.activity;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.model.RightsSetParamModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 获取权益设置是否有编辑响应
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "获取权益设置是否有编辑响应")
public class GetRightsSetHasEditResponse extends GetRightsSetResponse<RightsSetParamModel> {
}
