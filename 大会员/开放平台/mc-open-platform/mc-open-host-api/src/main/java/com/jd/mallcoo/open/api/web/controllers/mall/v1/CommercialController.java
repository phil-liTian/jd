package com.jd.mallcoo.open.api.web.controllers.mall.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.mall.CommercialModel;
import com.jd.mallcoo.open.api.web.model.mall.MallCategoryV2Model;
import com.jd.mallcoo.open.api.web.model.mall.InsertMallCateParam;
import com.jd.mallcoo.open.api.web.model.mall.UpdateCommercialListParam;
import com.jd.mallcoo.open.api.web.model.mall.UpdateMallCateParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.mall.CommercialService;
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
 * 商场业态接口
 */
@Api(tags = "商场业态接口")
@RestController
@RequestMapping("Mall/Commercial/V1")
public class CommercialController extends BaseController {

    @Autowired
    private CommercialService commercialService;

    /**
     * 获取业态列表 单日800
     * @return 业态列表
     */
    @ApiOperation("获取业态列表")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/GetList")
    public APIResponse<List<CommercialModel>> getList() {
        var basicInfo = getBasicInfo();
        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (List<CommercialModel>) null);
        }

        try {
            return commercialService.getList(basicInfo.getMallID());
        } catch (Exception ex) {
            logger.error("获取业态列表异常", ex);
            return ResponseBuilder.create(ClientCode.ERROR, (List<CommercialModel>) null);
        }
    }

    /**
     * 更新商场业态(同步)
     * @param param 参数
     * @return 更新结果
     */
    @ApiOperation("更新商场业态")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Update")
    public APIResponse<Void> update(@RequestBody @Validated UpdateCommercialListParam param) {
        if (param == null || param.getCommercialList() == null || param.getCommercialList().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        var basicInfo = getBasicInfo();
        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        try {
            return commercialService.update(basicInfo.getMallID(), param);
        } catch (Exception ex) {
            logger.error("更新商场业态异常", ex);
            return ResponseBuilder.create(ClientCode.ERROR);
        }
    }

    /**
     * 新增业态
     * @param param 参数
     * @return 业态信息
     */
    @ApiOperation("新增业态")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Add")
    public APIResponse<MallCategoryV2Model> add(@RequestBody @Validated InsertMallCateParam param) {
        if (param == null || param.getName() == null || param.getName().trim().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (MallCategoryV2Model) null);
        }

        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL, (MallCategoryV2Model) null);
        }

        try {
            return commercialService.insertMallCategory(param, basicInfo.getMallID());
        } catch (Exception ex) {
            logger.error("新增业态异常", ex);
            return ResponseBuilder.create(ClientCode.ERROR, (MallCategoryV2Model) null);
        }
    }

    /**
     * 更新业态
     * @param param 参数
     * @return 业态信息
     */
    @ApiOperation("更新业态")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/UpdateOne")
    public APIResponse<MallCategoryV2Model> updateOne(@RequestBody @Validated UpdateMallCateParam param) {
        if (param == null || param.getName() == null || param.getName().trim().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (MallCategoryV2Model) null);
        }

        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL, (MallCategoryV2Model) null);
        }

        try {
            return commercialService.updateMallCategory(param, basicInfo.getMallID());
        } catch (Exception ex) {
            logger.error("更新业态异常", ex);
            return ResponseBuilder.create(ClientCode.ERROR, (MallCategoryV2Model) null);
        }
    }
}
