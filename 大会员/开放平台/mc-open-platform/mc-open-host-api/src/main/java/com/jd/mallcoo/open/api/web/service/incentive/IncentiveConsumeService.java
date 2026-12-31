package com.jd.mallcoo.open.api.web.service.incentive;

import com.jd.mallcoo.open.api.web.client.incentive.IncentiveApiClient;
import com.jd.mallcoo.open.api.web.client.incentive.request.GetForRelationRequest;
import com.jd.mallcoo.open.api.web.client.incentive.request.SaveForRelationRequest;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.incentive.GetForJoinParam;
import com.jd.mallcoo.open.api.web.model.incentive.UploadConsumeParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.service.shop.ShopService;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

/**
 * 满赠-消费数据相关服务
 * 对应C#: Mc.OpenPlatform.ClientApp.Service.Incentive.ConsumeService
 */
@Slf4j
@Service
public class IncentiveConsumeService {

    @Autowired
    private IncentiveApiClient incentiveApiClient;

    @Autowired
    private ShopService shopService;

    /**
     * 上传不可参与线上满赠的消费数据
     * 1年没访问量
     *
     * @param request 请求参数
     * @param basicInfo 基础信息
     * @return 响应结果
     */
    public APIResponse<Void> uploadConsume(UploadConsumeParam request, BasicInfo basicInfo) {
        APIResponse<Void> response = new APIResponse<>();
        response.setCode(ClientCode.SUCCESS.getCode());

        try {
            // 获取商户ID
            Long shopID = getShopID(request.getMcShopID(), request.getCrmShopID(), request.getDevShopID(),
                    basicInfo.getMallID(), basicInfo.getDevID());

            if (shopID == null || shopID <= 0) {
                response.setCode(ClientCode.PARAMS_ERROR.getCode());
                response.setMessage(ClientCode.PARAMS_ERROR.getDescription());
                return response;
            }

            // 调用满赠服务保存数据
            SaveForRelationRequest incentiveRequest = new SaveForRelationRequest();
            incentiveRequest.setMallID(basicInfo.getMallID());
            incentiveRequest.setPosID(request.getPosID());
            incentiveRequest.setShopID(shopID);
            incentiveRequest.setTradeAmount(request.getTradeAmount());
            incentiveRequest.setTradeNo(request.getTransID());
            incentiveRequest.setTradeSerialNo(request.getTradeSerialNo());
            incentiveRequest.setTradeTime(request.getTradeTime());

            incentiveApiClient.saveForRelation(incentiveRequest);

            return response;
        } catch (Exception e) {
            log.error("IncentiveConsumeService.uploadConsume error", e);
            response.setCode(ClientCode.ERROR.getCode());
            response.setMessage(e.getMessage());
            return response;
        }
    }

    /**
     * 查询消费数据是否参与过满赠（线上+线下）
     * 1年没访问量
     *
     * @param request 请求参数
     * @param basicInfo 基础信息
     * @return 是否参与过满赠
     */
    public APIResponse<Boolean> getForJoin(GetForJoinParam request, BasicInfo basicInfo) {
        APIResponse<Boolean> response = new APIResponse<>();
        response.setCode(ClientCode.SUCCESS.getCode());

        try {
            // 获取商户ID
            Long shopID = getShopID(request.getMcShopID(), request.getCrmShopID(), request.getDevShopID(),
                    basicInfo.getMallID(), basicInfo.getDevID());

            if (shopID == null || shopID <= 0) {
                response.setCode(ClientCode.PARAMS_ERROR.getCode());
                response.setMessage(ClientCode.PARAMS_ERROR.getDescription());
                return response;
            }

            // 调用满赠服务查询数据
            GetForRelationRequest incentiveRequest = new GetForRelationRequest();
            incentiveRequest.setMallID(basicInfo.getMallID());
            incentiveRequest.setPosID(request.getPosID());
            incentiveRequest.setShopID(shopID);
            incentiveRequest.setTradeAmount(request.getTradeAmount());
            incentiveRequest.setTradeSerialNo(request.getTradeSerialNo());
            incentiveRequest.setTradeTime(request.getTradeTime());

            Boolean result = incentiveApiClient.getForRelation(incentiveRequest);
            response.setData(result);

            return response;
        } catch (Exception e) {
            log.error("IncentiveConsumeService.getForJoin error", e);
            response.setCode(ClientCode.ERROR.getCode());
            response.setMessage(e.getMessage());
            return response;
        }
    }

    /**
     * 获取商户ID
     * 根据多种方式获取商户ID: mcShopID, crmShopID, devShopID
     */
    private Long getShopID(Long mcShopID, String crmShopID, String devShopID, Long mallID, Long devID) {
        // 优先使用mcShopID
        if (mcShopID != null && mcShopID > 0) {
            // 验证商户ID是否存在
            return shopService.getShopID(mallID, mcShopID, null, null, null);
        }

        // 使用crmShopID
        if (StringUtils.hasText(crmShopID)) {
            return shopService.getShopID(mallID, null, crmShopID, null, null);
        }

        // 使用devShopID
        if (StringUtils.hasText(devShopID) && devID != null && devID > 0) {
            return shopService.getShopID(mallID, null, null, devShopID, devID);
        }

        return 0L;
    }
}