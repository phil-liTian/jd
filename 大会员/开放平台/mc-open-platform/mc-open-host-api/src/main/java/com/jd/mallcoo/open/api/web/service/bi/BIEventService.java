package com.jd.mallcoo.open.api.web.service.bi;

import com.jd.mallcoo.open.api.web.client.ApiResponse;
import com.jd.mallcoo.open.api.web.client.bi.BIApiClient;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.bi.ImportDataModel;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.io.UnsupportedEncodingException;
import java.net.URLDecoder;
import java.util.concurrent.CompletableFuture;

/**
 * BI Event 服务
 * BI数据-事件 访问量非常高
 */
@Slf4j
@Service
public class BIEventService {

    @Autowired
    private BIApiClient biApiClient;

    /**
     * 数据导入
     * 事件数据导入
     */
    public CompletableFuture<APIResponse<ImportDataModel>> dataImport(Long mallID, Integer eventType, String eventData, String appID) {
        return CompletableFuture.supplyAsync(() -> {
            try {
                BIApiClient.WhaleRequest request = new BIApiClient.WhaleRequest();
                request.setMallId(mallID);
                request.setEventType(eventType);

                // URL decode the event data
                String decodedData = eventData;
                try {
                    decodedData = URLDecoder.decode(eventData, "UTF-8");
                } catch (UnsupportedEncodingException e) {
                    log.warn("Failed to decode eventData, using original value", e);
                }

                request.setBody(decodedData);
                request.setAppId(appID);

                ApiResponse<BIApiClient.WhaleResponse> response = biApiClient.importEvent(request);

                ImportDataModel data = new ImportDataModel();
                data.setTraceID(response.getData() != null ? response.getData().getTraceID() : null);

                if (response.getCode() != ClientCode.SUCCESS.getCode()) {
                    return new APIResponse<>(response.getCode(), response.getMessage(), data);
                }

                return ResponseBuilder.create(ClientCode.SUCCESS, data);
            } catch (Exception ex) {
                log.error("dataImport error", ex);
                return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
            }
        });
    }
}
