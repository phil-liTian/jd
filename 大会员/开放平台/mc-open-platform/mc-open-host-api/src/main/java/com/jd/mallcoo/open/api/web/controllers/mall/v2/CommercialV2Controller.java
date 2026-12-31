package com.jd.mallcoo.open.api.web.controllers.mall.v2;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.mall.GetMallCateListV2Param;
import com.jd.mallcoo.open.api.web.model.mall.MallCategoryV2Model;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.mall.CommercialServiceV2;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 商场-业态V2
 */
@Api(tags = "商场-业态V2")
@RestController
@RequestMapping("Mall/Commercial/V2")
public class CommercialV2Controller extends BaseController {

    @Autowired
    private CommercialServiceV2 commercialServiceV2;

    /**
     * 获取业态列表 单日2000
     * @param param 参数
     * @return 业态列表
     */
    @ApiOperation("获取业态列表")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetList")
    public APIResponse<List<MallCategoryV2Model>> getList(
            @RequestBody @Validated GetMallCateListV2Param param) {
        if (param == null || param.getLevel() == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (List<MallCategoryV2Model>) null);
        }

        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL, (List<MallCategoryV2Model>) null);
        }

        try {
            return commercialServiceV2.getMallCategoryListV2(param, basicInfo.getMallID());
        } catch (Exception ex) {
            logger.error("获取业态列表异常", ex);
            return ResponseBuilder.create(ClientCode.ERROR, (List<MallCategoryV2Model>) null);
        }
    }
}
