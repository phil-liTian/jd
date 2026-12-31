package com.jd.mallcoo.open.api.web.controllers.bi.v1;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.bi.ImportDataModel;
import com.jd.mallcoo.open.api.web.model.bi.ShopDataImportParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.bi.BIShopService;
import com.jd.mallcoo.open.core.mongo.open.annotation.AddApiLogAspect;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.nio.charset.StandardCharsets;
import java.util.concurrent.ExecutionException;

/**
 * BI数据 - Shop
 * @author converted from C#
 */
@Api(tags = "BI数据 - Shop")
@RestController
@RequestMapping("BI/Shop/V1")
public class BIShopController extends BaseController {

    @Autowired
    private BIShopService biShopService;

    private static final String BASIC_INFO = "BasicInfo";


    /**
     * 商家数据导入 (单日3000)
     */
    @ApiOperation("商家数据导入")
    @PostMapping("/Data/Import")
    @OpenAuthCheck(clientName = "OpenApi")
    @AddApiLogAspect
    public APIResponse<ImportDataModel> dataImport(@RequestBody ShopDataImportParam param)
            throws ExecutionException, InterruptedException {
        if (param == null || StringUtils.isEmpty(param.getShopData())) {
            return new APIResponse<>(ClientCode.PARAMS_ERROR.getCode(), "参数异常,请正确传入参数ShopData", null);
        }

        if (param.getShopData().getBytes(StandardCharsets.UTF_8).length > 100 * 1000) {
            return new APIResponse<>(ClientCode.PARAMS_ERROR.getCode(), "参数异常,EventData超出最大100k字节限制", null);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return biShopService.dataImport(basicInfo.getMallID(), basicInfo.getAppID(), param.getShopData()).get();
    }
}
