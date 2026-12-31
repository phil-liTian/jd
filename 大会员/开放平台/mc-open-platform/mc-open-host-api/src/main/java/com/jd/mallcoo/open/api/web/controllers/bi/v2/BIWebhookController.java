package com.jd.mallcoo.open.api.web.controllers.bi.v2;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.bi.CallbackRequest;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.bi.BIWebhookService;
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

import java.util.concurrent.ExecutionException;

/**
 * BI数据 - Webhook V2
 * @author converted from C#
 */
@Api(tags = "BI数据 - Webhook V2")
@RestController
@RequestMapping("BI/Webhook/V2")
public class BIWebhookController extends BaseController {

    @Autowired
    private BIWebhookService webhookService;

    private static final String BASIC_INFO = "BasicInfo";


    /**
     * 回调 (单日30)
     */
    @ApiOperation("回调")
    @PostMapping("/Callback")
    @OpenAuthCheck(clientName = "OpenApi")
    @AddApiLogAspect
    public APIResponse<Void> callback(@RequestBody CallbackRequest param)
            throws ExecutionException, InterruptedException {
        if (param == null || StringUtils.isBlank(param.getMode())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (getBasicInfo() == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return webhookService.callbackAsync(param).get();
    }
}
