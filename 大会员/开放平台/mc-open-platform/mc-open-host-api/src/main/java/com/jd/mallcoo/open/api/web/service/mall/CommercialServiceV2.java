package com.jd.mallcoo.open.api.web.service.mall;

import com.jd.mallcoo.open.api.web.client.mall.MallClient;
import com.jd.mallcoo.open.api.web.client.mall.request.GetMallCateListV2Request;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.mall.GetMallCateListV2Param;
import com.jd.mallcoo.open.api.web.model.mall.MallCategoryV2Model;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.util.ImageUtil;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 商场业态服务V2
 */
@Slf4j
@Service
public class CommercialServiceV2 {

    @Autowired
    private MallClient mallClient;

    /**
     * 获取业态列表V2 单日2000
     */
    public APIResponse<List<MallCategoryV2Model>> getMallCategoryListV2(GetMallCateListV2Param param, Long mallID) {
        if (mallID == null || mallID <= 0) {
            return APIResponse.fail(ClientCode.PARAMS_ERROR.getCode(), ClientCode.PARAMS_ERROR.getDescription());
        }

        try {
            GetMallCateListV2Request request = new GetMallCateListV2Request();
            request.setMallID(mallID);
            request.setLevel(param.getLevel());
            request.setParentID(param.getParentID());
            request.setPageIndex(param.getPageIndex());
            request.setPageSize(param.getPageSize());

            List<MallCategoryV2Model> dataList = mallClient.getMallCategoryListV2(request);

            if (dataList == null) {
                return APIResponse.fail(-1, "服务调用失败");
            }

            List<MallCategoryV2Model> categoryList = dataList.stream()
                .map(t -> {
                    MallCategoryV2Model model = new MallCategoryV2Model();
                    model.setParentID(t.getParentID());
                    model.setParentName(t.getParentName());
                    model.setId(t.getId());
                    model.setName(t.getName());
                    model.setIcon(ImageUtil.getPhotoByUrl(t.getIcon()));
                    model.setOrder(t.getOrder());
                    model.setCategoryType(t.getCategoryType());
                    return model;
                })
                .collect(Collectors.toList());

            return APIResponse.success(categoryList);
        } catch (Exception ex) {
            log.error("CommercialServiceV2.getMallCategoryListV2 error: ", ex);
            return APIResponse.fail(ClientCode.ERROR.getCode(), ClientCode.ERROR.getDescription());
        }
    }
}
