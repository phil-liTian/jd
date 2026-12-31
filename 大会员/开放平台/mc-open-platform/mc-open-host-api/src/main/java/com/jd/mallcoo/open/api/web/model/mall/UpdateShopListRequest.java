package com.jd.mallcoo.open.api.web.model.mall;

import lombok.Data;
import java.util.List;

/**
 * 更新商户列表请求
 */
@Data
public class UpdateShopListRequest {
    private Long mallID;
    private List<UpdateShopModel> updateShopModelList;
}
