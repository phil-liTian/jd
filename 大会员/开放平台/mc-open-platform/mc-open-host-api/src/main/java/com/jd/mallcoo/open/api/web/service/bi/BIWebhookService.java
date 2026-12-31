package com.jd.mallcoo.open.api.web.service.bi;

import com.jd.mallcoo.open.api.web.client.ApiResponse;
import com.jd.mallcoo.open.api.web.client.bi.BIApiClient;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.bi.CallbackRequest;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.concurrent.CompletableFuture;

/**
 * BI Webhook 服务
 */
@Slf4j
@Service
public class BIWebhookService {

    @Autowired
    private BIApiClient biApiClient;

    /**
     * 回调 (单日30)
     */
    public CompletableFuture<APIResponse<Void>> callbackAsync(CallbackRequest param) {
        return CompletableFuture.supplyAsync(() -> {
            try {
                BIApiClient.CallbackRequest request = new BIApiClient.CallbackRequest();
                request.setUrl(param.getUrl());
                request.setMethod(param.getMethod());
                request.setData(param.getData());

                ApiResponse<Void> response = biApiClient.callbackBIOpenApi(request);

                return new APIResponse<>(response.getCode(), response.getMessage(), null);
            } catch (Exception ex) {
                log.error("callbackAsync error", ex);
                return new APIResponse<>(ClientCode.ERROR.getCode(), ClientCode.ERROR.getDescription(), null);
            }
        });
    }
}
