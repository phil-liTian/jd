package com.jd.mallcoo.open.api.web.service.consume;

import com.jd.mallcoo.open.api.web.client.consume.ConsumeApiClient;
import com.jd.mallcoo.open.api.web.client.consume.request.ConsumeRequestV2;
import com.jd.mallcoo.open.api.web.client.consume.response.ConsumeResultModel;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.consume.param.v2.DataInformParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.concurrent.CompletableFuture;

/**
 * 消费服务 V2
 */
@Slf4j
@Service
public class ConsumeServiceV2 {

    @Autowired
    private ConsumeApiClient consumeClient;

    /**
     * 消费数据通知 V2
     * 单日12895次
     * @param basicInfo 基础信息
     * @param param 消费参数
     * @return 响应结果
     */
    public CompletableFuture<APIResponse<Void>> dataInform(BasicInfo basicInfo, DataInformParam param) {
        return CompletableFuture.supplyAsync(() -> {
            try {
                log.info("消费数据通知V2: mallID={}, transID={}, totalAmount={}, payAmount={}, promotionAmount={}",
                    basicInfo.getMallID(), param.getTransID(), param.getTotalAmount(),
                    param.getPayAmount(), param.getPromotionAmount());

                ConsumeRequestV2 request = new ConsumeRequestV2();
                request.setMallID(basicInfo.getMallID());
                request.setShopID(param.getMcShopID());
                request.setShopCode(param.getMcShopID() == null || param.getMcShopID() == 0 ? param.getCrmShopID() : "");
                // V2版本注释掉了TradeNO的设置，参考C#源码第50行
                // request.setTradeNO(param.getTransID());
                request.setPayAmount(param.getPayAmount());
                request.setTradeTime(param.getTradeTime());
                request.setDeviceID(param.getPosID());
                request.setTradeSerialNo(param.getTradeSerialNo());
                request.setChannel(2); // Pos
                request.setAppChannelID(basicInfo.getAppID());
                request.setAppChannelName(basicInfo.getAppName());
                request.setTotalAmount(param.getTotalAmount());
                request.setPromotionAmount(param.getPromotionAmount());
                request.setConsumePromotionList(param.getConsumePromotionList());
                request.setConsumePayList(param.getConsumePayList());

                ConsumeResultModel response = consumeClient.consumeV2(request);

                if (response == null) {
                    log.warn("消费数据通知V2 failed: response is null");
                    return ResponseBuilder.create(ClientCode.FAIL, "response is null");
                }

                log.info("消费数据通知V2成功: transID={}", param.getTransID());
                return ResponseBuilder.success();
            } catch (Exception ex) {
                log.error("消费数据通知V2异常", ex);
                return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
            }
        });
    }
}