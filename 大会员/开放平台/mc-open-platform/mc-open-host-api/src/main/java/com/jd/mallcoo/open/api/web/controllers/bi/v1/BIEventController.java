package com.jd.mallcoo.open.api.web.controllers.bi.v1;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.bi.EventDataImportParam;
import com.jd.mallcoo.open.api.web.model.bi.ImportDataModel;
import com.jd.mallcoo.open.api.web.model.bi.LocalEventDataImportParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.bi.BIEventService;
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
 * BI数据 - Event
 * @author converted from C#
 */
@Api(tags = "BI数据 - Event")
@RestController
@RequestMapping("BI/Event/V1")
public class BIEventController extends BaseController {

    @Autowired
    private BIEventService biEventService;

    private static final String BASIC_INFO = "BasicInfo";


    /**
     * 事件数据导入
     */
    @ApiOperation("事件数据导入")
    @PostMapping("/Data/Import")
    @OpenAuthCheck(clientName = "OpenApi")
    @AddApiLogAspect
    public APIResponse<ImportDataModel> dataImport(@RequestBody EventDataImportParam param)
            throws ExecutionException, InterruptedException {
        if (param == null || param.getEventType() == null || param.getEventType() <= 0 || StringUtils.isEmpty(param.getEventData())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常,请正确传入参数EventType和EventData");
        }

        if (param.getEventData().getBytes(StandardCharsets.UTF_8).length > 100 * 1000) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常,EventData超出最大100k字节限制");
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return biEventService.dataImport(basicInfo.getMallID(), param.getEventType(), param.getEventData(), basicInfo.getAppID()).get();
    }

    /**
     * 本地事件数据导入
     */
    @ApiOperation("本地事件数据导入")
    @PostMapping("/Local/Data/Import")
    @OpenAuthCheck(clientName = "OpenApi")
    @AddApiLogAspect
    public APIResponse<ImportDataModel> localDataImport(@RequestBody LocalEventDataImportParam param)
            throws ExecutionException, InterruptedException {
        if (param == null || param.getEventType() == null || param.getEventType() <= 0 || StringUtils.isEmpty(param.getEventData())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常,请正确传入参数EventType和EventData");
        }

        if (param.getEventData().getBytes(StandardCharsets.UTF_8).length > 100 * 1000) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常,EventData超出最大100k字节限制");
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        return biEventService.dataImport(param.getMallID(), param.getEventType(), param.getEventData(), basicInfo.getAppID()).get();
    }
}
