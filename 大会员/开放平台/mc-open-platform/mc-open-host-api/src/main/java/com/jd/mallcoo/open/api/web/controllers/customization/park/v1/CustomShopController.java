package com.jd.mallcoo.open.api.web.controllers.customization.park.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.customization.shop.GetShopListModel;
import com.jd.mallcoo.open.api.web.model.customization.shop.GetShopListParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.customization.CustomShopService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 商户信息
 */
@Api(tags = "商户信息")
@RestController
@RequestMapping("Customization/Shop/V1")
public class CustomShopController extends BaseController {

    @Autowired
    private CustomShopService customShopService;

    /**
     * 商户建议搜索
     *
     * @param param 参数
     * @return 商户列表
     */
    @ApiOperation("商户建议搜索")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Suggest")
    public APIResponse<List<GetShopListModel>> getShopList(
            @RequestBody @Validated GetShopListParam param) {
        try {
            if (param == null || StringUtils.isBlank(param.getKeyword())) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (List<GetShopListModel>) null);
            }

            // 获取基础信息
            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL, (List<GetShopListModel>) null);
            }

            return customShopService.getShopList(basicInfo.getMallID(), param.getKeyword());

        } catch (Exception ex) {
            logger.error("获取商户列表异常", ex);
            return ResponseBuilder.create(ClientCode.ERROR, (List<GetShopListModel>) null, "接口异常:" + ex.getMessage());
        }
    }
}
