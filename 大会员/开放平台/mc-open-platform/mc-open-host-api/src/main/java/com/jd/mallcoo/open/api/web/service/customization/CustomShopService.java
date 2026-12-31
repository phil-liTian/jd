package com.jd.mallcoo.open.api.web.service.customization;

import com.jd.mallcoo.open.api.web.client.custom.CustomApiClient;
import com.jd.mallcoo.open.api.web.client.custom.request.GetShopListRequest;
import com.jd.mallcoo.open.api.web.client.custom.response.ShopModel;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.customization.shop.GetShopListModel;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 自定义店铺服务
 */
@Slf4j
@Service
public class CustomShopService {

    @Autowired
    private CustomApiClient customApiClient;

    /**
     * 商户建议搜索
     *
     * @param mallID  商场ID
     * @param keyword 关键词
     * @return 商户列表
     */
    public APIResponse<List<GetShopListModel>> getShopList(Long mallID, String keyword) {
        if (mallID == null || mallID <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (List<GetShopListModel>) null);
        }

        try {
            GetShopListRequest request = new GetShopListRequest();
            request.setMallID(mallID);
            request.setKeyword(keyword);

            List<ShopModel> shopList = customApiClient.getShopList(request);
            if (shopList == null || shopList.isEmpty()) {
                return ResponseBuilder.create(ClientCode.SUCCESS, new ArrayList<>());
            }

            List<GetShopListModel> result = shopList.stream()
                .map(o -> {
                    GetShopListModel model = new GetShopListModel();
                    model.setId(o.getId());
                    model.setTitle(o.getTitle());
                    model.setSummary(o.getSummary());
                    model.setTag(o.getTag());
                    model.setLabel(o.getLabel());
                    model.setThumbnail(o.getThumbnail());
                    model.setAuchor(o.getAuchor());
                    model.setTestId(o.getTestId());
                    return model;
                })
                .collect(Collectors.toList());

            return ResponseBuilder.create(ClientCode.SUCCESS, result);

        } catch (Exception ex) {
            log.error("CustomShopService.getShopList error: mallID={}, keyword={}", mallID, keyword, ex);
            return ResponseBuilder.create(ClientCode.ERROR, (List<GetShopListModel>) null, "接口异常: " + ex.getMessage());
        }
    }
}

