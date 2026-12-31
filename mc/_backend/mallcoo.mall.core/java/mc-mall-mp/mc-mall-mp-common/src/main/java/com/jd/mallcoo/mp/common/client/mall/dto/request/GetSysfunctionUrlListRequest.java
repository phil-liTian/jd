package com.jd.mallcoo.mp.common.client.mall.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;

/**
 * 获取系统功能URL列表请求
 * 对应 C#: GetSysfunctionUrlListRequest
 */
@Data
@Accessors(chain = true)
public class GetSysfunctionUrlListRequest {

    private Long mallID;

    private List<Long> sysfunctionResIDList;

    private Boolean IsUseAfferentMallID = Boolean.FALSE;
}