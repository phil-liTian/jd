package com.jd.mallcoo.open.api.web.service.customization;

import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.open.api.web.client.custom.CustomApi;
import com.jd.mallcoo.open.api.web.client.custom.CustomApiClient;
import com.jd.mallcoo.open.api.web.client.custom.request.FXBIRequest;
import com.jd.mallcoo.open.api.web.client.custom.request.MallExtensionConfigRequest;
import com.jd.mallcoo.open.api.web.client.custom.response.MallExtensionConfigResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.customization.bi.FXBIRequestParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import lombok.Data;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.Iterator;
import java.util.List;
import java.util.Map;

/**
 * 定制接口相关服务
 */
@Slf4j
@Service
public class CustomService {

    @Autowired
    private ObjectMapper objectMapper;

    @Autowired
    private CustomApi customApiClient;

    @Autowired
    private CustomApiClient customClient;

    /**
     * 【招商花园城（燕子矶店）】- 客流流水数据整合呈现
     * 获取客流BI字典
     *
     * @param mallId 商场ID
     * @return 客流BI字典列表
     */
    public List<PassengerFlowBIItemModel> getPassengerFlowBIDic(Long mallId) {
        List<PassengerFlowBIItemModel> result = new ArrayList<>();

        try {
            // 调用Custom服务API获取商场扩展配置
            MallExtensionConfigRequest request = new MallExtensionConfigRequest();
            request.setMallID(mallId);
            request.setConfigKey("PassengerFlowBIDic");

            MallExtensionConfigResult response = customClient.getMallExtensionConfig(request);
            if (response != null && response.getConfigValue() != null) {
                String configValue = response.getConfigValue();
                if (configValue != null && !configValue.isEmpty()) {
                    JsonNode json = objectMapper.readTree(configValue);
                    Iterator<Map.Entry<String, JsonNode>> fields = json.fields();
                    while (fields.hasNext()) {
                        Map.Entry<String, JsonNode> entry = fields.next();
                        PassengerFlowBIItemModel item = new PassengerFlowBIItemModel();
                        item.setName(entry.getKey());
                        item.setValue(entry.getValue().asText());
                        result.add(item);
                    }
                }
            }

        } catch (Exception ex) {
            log.error("CustomService.getPassengerFlowBIDic error: mallId={}", mallId, ex);
        }

        return result;
    }

    /**
     * 客流BI字典项模型
     */
    @Data
    public static class PassengerFlowBIItemModel {
        /**
         * 名称
         */
        private String name;

        /**
         * 值
         */
        private String value;
    }

    /**
     * 复星BI接口
     *
     * @param request 请求参数
     * @param action  操作名称
     * @return 响应结果
     */
    public APIResponse<Object> fxBIAPI(FXBIRequestParam request, String action) {
        try {
            FXBIRequest apiRequest = new FXBIRequest();
            apiRequest.setStartDate(request.getStartDate());
            apiRequest.setEndDate(request.getEndDate());
            apiRequest.setDateType(request.getDateType());
            apiRequest.setAction(action);

            ResultVO<Object> response = customApiClient.fxBIAPI("/api/custom/bi/fx/" + action, apiRequest);
            if (response == null || response.code != 1 || response.data == null) {
                return ResponseBuilder.create(ClientCode.FAIL, (Object) null,
                        response != null ? response.msg : "接口调用失败");
            }

            return ResponseBuilder.create(ClientCode.SUCCESS, response.data);

        } catch (Exception ex) {
            log.error("CustomService.fxBIAPI error: action={}", action, ex);
            return ResponseBuilder.create(ClientCode.ERROR, (Object) null, "接口异常: " + ex.getMessage());
        }
    }
}
