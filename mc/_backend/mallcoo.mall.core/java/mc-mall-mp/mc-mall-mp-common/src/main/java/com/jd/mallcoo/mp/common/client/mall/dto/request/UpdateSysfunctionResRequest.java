package com.jd.mallcoo.mp.common.client.mall.dto.request;

import com.jd.mallcoo.mp.common.client.mall.dto.response.SysfunctionResModel;
import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;

/**
 * 更新系统功能资源请求
 * 对应 C#: UpdateSysfunctionResRequest
 */
@Data
@Accessors(chain = true)
public class UpdateSysfunctionResRequest {
    
    /** 更新列表 */
    private List<SysfunctionResModel> updateList;
}