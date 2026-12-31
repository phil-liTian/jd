package com.jd.mallcoo.open.api.web.controllers.customization.bi.v1;

import com.jd.mallcoo.open.api.web.client.ApiResponse;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.client.bi.BIApiClient;
import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.customization.bi.EventDataImportParam;
import com.jd.mallcoo.open.api.web.model.customization.bi.ZSHYCEventDataImportModel;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.customization.CustomService;
import com.fasterxml.jackson.databind.ObjectMapper;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.net.URLDecoder;
import java.net.URLEncoder;
import java.nio.charset.StandardCharsets;
import java.util.List;

/**
 * 招商豪悦城BI接口
 */
@Api(tags = "招商豪悦城BI接口")
@RestController
@RequestMapping("Customization/BI/V1/ZSHYC")
public class ZSHYCController extends BaseController {

    @Autowired
    private CustomService customService;

    @Autowired
    private BIApiClient biApiClient;

    @Autowired
    private ObjectMapper objectMapper;

    /**
     * 事件数据导入
     * 每天900次
     *
     * @param param 导入参数
     * @return 导入结果
     */
    @ApiOperation("事件数据导入")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Event/Data/Import")
    public APIResponse<Void> dataImport(@RequestBody EventDataImportParam param) {
        if (param == null || param.getEventType() == null || param.getEventType() <= 0
                || param.getEventData() == null || param.getEventData().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常,请正确传入参数EventType和EventData");
        }

        if (param.getEventData().getBytes(StandardCharsets.UTF_8).length > 100 * 1000) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常,EventData超出最大100k字节限制");
        }

        if (param.getEventType() != 103001) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常,此接口只接收视频客流数据");
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        try {
            // 格式化
            String decodedData = URLDecoder.decode(param.getEventData(), StandardCharsets.UTF_8);
            List<ZSHYCEventDataImportModel> requestList = objectMapper.readValue(
                    decodedData,
                    objectMapper.getTypeFactory().constructCollectionType(List.class, ZSHYCEventDataImportModel.class)
            );

            // 获取客流BI字典
            Long mallId = basicInfo.getMallID();
            List<CustomService.PassengerFlowBIItemModel> convertList = customService.getPassengerFlowBIDic(mallId);

            for (ZSHYCEventDataImportModel requestModel : requestList) {
                if (requestModel == null || requestModel.getMall_area() == null
                        || requestModel.getMall_area().isEmpty()) {
                    return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常,EventData格式不正确");
                }

                // 转换逻辑
                if (convertList == null || convertList.isEmpty()) {
                    return ResponseBuilder.create(ClientCode.CONFIG_IS_ERROR, "接口配置错误");
                }
                for (CustomService.PassengerFlowBIItemModel item : convertList) {
                    if (item.getName().equals(requestModel.getMall_area())) {
                        requestModel.setPosition_type(item.getValue());
                        break;
                    }
                }
            }

            // 调用BI服务
            String biJson = objectMapper.writeValueAsString(requestList);
            String encodedJson = URLEncoder.encode(biJson, StandardCharsets.UTF_8);

            BIApiClient.WhaleRequest whaleRequest = new BIApiClient.WhaleRequest();
            whaleRequest.setMallId(basicInfo.getMallID());
            whaleRequest.setEventType(param.getEventType());
            whaleRequest.setBody(encodedJson);
            whaleRequest.setAppId(basicInfo.getAppID());

            ApiResponse<BIApiClient.WhaleResponse> res = biApiClient.importEvent(whaleRequest);
            if (res != null && res.getCode() == 1) {
                return ResponseBuilder.create(ClientCode.SUCCESS);
            } else {
                return ResponseBuilder.create(ClientCode.FAIL,
                        res != null ? res.getMessage() : "调用BI服务失败");
            }

        } catch (Exception e) {
            logger.error("数据导入失败", e);
            return ResponseBuilder.create(ClientCode.FAIL, "数据导入失败:" + e.getMessage());
        }
    }
}
