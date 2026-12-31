package com.jd.mallcoo.mp.host.mp.model;

import com.jd.mallcoo.mp.mp.contract.model.RightsSetParamModel;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 获取规则集是否有编辑权限响应
 *
 * <p>继承自 APIResponse&lt;RightsSetParamModel&gt;</p>
 */
@Data
@Schema(description = "获取规则集是否有编辑权限响应")
public class GetRightsSetHasEditResponse extends ApiResponse<RightsSetParamModel> {
}
