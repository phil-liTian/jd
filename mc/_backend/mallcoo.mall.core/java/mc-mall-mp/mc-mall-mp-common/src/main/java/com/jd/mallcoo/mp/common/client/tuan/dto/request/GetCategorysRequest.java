package com.jd.mallcoo.mp.common.client.tuan.dto.request;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;
import lombok.experimental.Accessors;

/**
 * 获取分类列表请求
 * 对应 C#: TuanList.GetCategoryList
 */
@Data
@Accessors(chain = true)
@NoArgsConstructor
@AllArgsConstructor
public class GetCategorysRequest {
    
    /** 商场ID */
    private Long mallID;
}