package com.jd.mallcoo.custom.mp.contract.request.receipt;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;

/**
 * 获取全局配置请求
 */
@ApiModel(value = "获取全局配置请求")
public class GetGlobalConfigRequest extends BaseMallIDRequest {
    // 只需要商场ID，继承自BaseMallIDRequest即可
}