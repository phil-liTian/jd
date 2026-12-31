package com.jd.mallcoo.custom.core.service.custom;

import com.alibaba.fastjson.JSONObject;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.KeytopSignUtils;
import com.jd.mallcoo.custom.contract.request.park.GetNodeCarInfoRequest;
import com.jd.mallcoo.custom.contract.response.park.GetNodeCarInfoResponse;
import com.jd.mallcoo.custom.contract.response.park.KeytopNodeCarInfoRes;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.TrdHttpClient;
import com.jd.mallcoo.custom.core.client.thirdapi.model.AnyInvokeBaseModel;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyHttpRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.response.ApiResult;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.Arrays;
import java.util.UUID;

/**
 * 车场接口服务（keytop）
 */
@Service
public class ParkService extends ServiceBase {

    private static final String DEFAULT_APP_ID = "10031";
    private static final String DEFAULT_APP_SECRET = "9d682649d9f64faeb5e4477a8e27858e";
    private static final String DEFAULT_PARK_ID = "592011253";
    private static final String CONFIG_KEY = "Keytop_Park";
    private static final String METHOD = "Keytop_GetNodeCarInfo";

    @Autowired
    private TrdHttpClient trdHttpClient;

    /**
     * 根据通道获取当前车辆信息
     */
    public GetNodeCarInfoResponse getNodeCarInfo(GetNodeCarInfoRequest request) {
        Long mallId = request.getMallID();

        String appId = DEFAULT_APP_ID;
        String appSecret = DEFAULT_APP_SECRET;
        String parkId = DEFAULT_PARK_ID;

        var extConfig = customExtConfigClient.GetMallExtentionConfig(
                new GetMallExtentionConfigRequest(CONFIG_KEY, mallId));
        if (extConfig.getCode() == 1 && extConfig.getData() != null
                && StringUtils.isNotEmpty(extConfig.getData().getConfigValue())) {
            String[] parts = extConfig.getData().getConfigValue().split("\\|");
            if (parts.length >= 2) {
                appId = parts[0];
                appSecret = parts[1];
                if (parts.length >= 3 && StringUtils.isNotEmpty(parts[2])) {
                    parkId = parts[2];
                }
            }
        }

        if (StringUtils.isNotEmpty(request.getPid())) {
            parkId = request.getPid();
        }

        JSONObject body = new JSONObject();
        body.put("appId", appId);
        body.put("parkId", parkId);
        body.put("serviceCode", "getNodeCarInfo");
        body.put("ts", System.currentTimeMillis());
        body.put("reqId", UUID.randomUUID().toString().replace("-", ""));
        body.put("nodeId", request.getChannelId());

        String key = KeytopSignUtils.sign(body, appSecret);
        body.put("key", key);

        var apiResult = trdHttpClient.Any(new AnyHttpRequest() {{
            setMallID(mallId);
            setMethod(METHOD);
            setRequestObjs(Arrays.asList(JsonUtil.obj2String(body)));
        }});

        if (apiResult.getCode() == null || apiResult.getCode() != 1 || apiResult.getData() == null) {
            throw new BizException(0, apiResult.getMessage());
        }

        AnyInvokeBaseModel baseModel = apiResult.getFormatData(AnyInvokeBaseModel.class);
        logger.info("调用车场接口完成，响应：{}", JsonUtil.obj2String(baseModel));
        if (baseModel == null) {
            throw new BizException("调用车场接口失败");
        }

        KeytopNodeCarInfoRes.KeytopBaseRes baseRes = null;
        if (StringUtils.isNotEmpty(baseModel.getResponse())) {
            baseRes = JsonUtil.string2Obj(baseModel.getResponse(), KeytopNodeCarInfoRes.KeytopBaseRes.class);
        }

        if (baseRes != null) {
            if (!"0".equals(baseRes.getResCode())) {
                throw new BizException(StringUtils.isNotEmpty(baseRes.getResMsg()) ? baseRes.getResMsg() : "车场接口返回错误");
            }
            KeytopNodeCarInfoRes.KeytopNodeCarInfoData data = JsonUtil.string2Obj(baseRes.getData(), KeytopNodeCarInfoRes.KeytopNodeCarInfoData.class);
            return new GetNodeCarInfoResponse(data != null ? data.getCarPlateNum() : null);
        }

        throw new BizException(StringUtils.isNotEmpty(baseModel.getExceptionMessage()) ? baseModel.getExceptionMessage() : "调用车场接口失败");
    }
}
