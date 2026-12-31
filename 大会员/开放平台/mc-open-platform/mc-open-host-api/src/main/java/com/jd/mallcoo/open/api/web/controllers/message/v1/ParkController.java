package com.jd.mallcoo.open.api.web.controllers.message.v1;

import com.jd.mallcoo.open.api.web.client.message.MessageApiClient;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.client.message.request.ParkEnterRequest;
import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.message.EnterParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.net.URLDecoder;
import java.nio.charset.StandardCharsets;

/**
 * 车场消息推送控制器
 */
@Api(tags = "车场消息推送接口")
@RestController
@RequestMapping("Message/Park/V1")
public class ParkController extends BaseController {

    @Autowired
    private MessageApiClient messageApiClient;

    /**
     * 入场发消息 单日50000
     *
     * @param param 入场参数
     * @return 响应结果
     */
    @ApiOperation("车辆入场消息推送")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Enter")
    public APIResponse<Void> enter(@RequestBody EnterParam param) {
        var basicInfo = getBasicInfo();

        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (StringUtils.isBlank(param.getParkCode())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常：车场编号");
        }

        if (StringUtils.isBlank(param.getPlateNo())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常：车牌号");
        }

        if (param.getEntryTimes() == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常：入场时间");
        }

        try {
            Long mallID = param.getMallID() != null && param.getMallID() > 0 ? param.getMallID() : basicInfo.getMallID();

            String plateNo = param.getPlateNo();
            try {
                plateNo = URLDecoder.decode(param.getPlateNo(), StandardCharsets.UTF_8.name());
            } catch (Exception e) {
                logger.warn("车牌号URL解码失败", e);
            }

            ParkEnterRequest request = new ParkEnterRequest();
            request.setMallId(mallID);
            request.setParkCode(param.getParkCode());
            request.setPlateNo(plateNo);
            request.setEntryTimes(param.getEntryTimes());

            messageApiClient.parkEnter(request);

            return ResponseBuilder.success();
        } catch (Exception ex) {
            logger.error("车辆入场消息推送异常", ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }
}
