package com.jd.mallcoo.open.api.web.service.consume;

import com.jd.mallcoo.open.api.web.client.consume.ConsumeApi;
import com.jd.mallcoo.open.api.web.client.consume.ConsumeApiClient;
import com.jd.mallcoo.open.api.web.client.consume.request.ConsumeRequest;
import com.jd.mallcoo.open.api.web.client.consume.response.ConsumeResultModel;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.consume.param.v1.DataInformParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.concurrent.CompletableFuture;

/**
 * 消费服务 V1
 */
@Slf4j
@Service
public class ConsumeService {

    @Autowired
    private ConsumeApiClient consumeApiClient;

    /**
     * 消费数据通知
     * 单日3791次
     * @param basicInfo 基础信息
     * @param param 消费参数
     * @return 响应结果
     */
    public CompletableFuture<APIResponse<Void>> dataInform(BasicInfo basicInfo, DataInformParam param) {
        return CompletableFuture.supplyAsync(() -> {
            try {
                log.info("消费数据通知: mallID={}, transID={}", basicInfo.getMallID(), param.getTransID());

                ConsumeRequest request = new ConsumeRequest();
                request.setMallID(basicInfo.getMallID());
                request.setShopID(param.getMcShopID());
                request.setShopCode(param.getMcShopID() == null || param.getMcShopID() == 0 ? param.getCrmShopID() : "");
                request.setTradeNO(param.getTransID());
                request.setAmount(param.getAmount());
                request.setTradeTime(param.getTradeTime());
                request.setDeviceID(param.getPosID());
                request.setTradeSerialNo(param.getTradeSerialNo());
                request.setChannel(2); // Pos
                request.setAppChannelID(basicInfo.getAppID());
                request.setAppChannelName(basicInfo.getAppName());
                request.setPayType(param.getPayType() != null ? param.getPayType().getCode() : 0);

                ConsumeResultModel response = consumeApiClient.consume(request);

                if (response == null) {
                    log.warn("消费数据通知失败: response is null");
                    return ResponseBuilder.create(ClientCode.FAIL, "response is null");
                }

                log.info("消费数据通知成功: transID={}", param.getTransID());
                return ResponseBuilder.success();
            } catch (Exception ex) {
                log.error("消费数据通知异常", ex);
                return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
            }
        });
    }
}