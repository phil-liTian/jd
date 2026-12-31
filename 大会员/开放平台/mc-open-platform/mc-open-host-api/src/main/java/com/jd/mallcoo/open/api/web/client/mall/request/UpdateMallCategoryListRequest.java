package com.jd.mallcoo.open.api.web.client.mall.request;

import lombok.Data;

import java.util.List;

/**
 * 更新商场业态列表请求
 */
@Data
public class UpdateMallCategoryListRequest {
    private Long mallID;
    private List<UpdateMallCategoryModel> mallCaregoryModelList;
}
