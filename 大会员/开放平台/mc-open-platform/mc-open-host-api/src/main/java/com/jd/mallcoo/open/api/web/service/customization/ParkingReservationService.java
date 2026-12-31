package com.jd.mallcoo.open.api.web.service.customization;

import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.customization.park.EnterExitNotifyParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import lombok.extern.slf4j.Slf4j;
import org.springframework.stereotype.Service;

/**
 * 车场预约服务
 */
@Slf4j
@Service
public class ParkingReservationService {

    /**
     * 车辆进出通知
     *
     * @param mallID 商场ID
     * @param param  进出通知参数
     * @return 处理结果
     */
    public APIResponse<Void> enterExitNotify(Long mallID, EnterExitNotifyParam param) {
        APIResponse<Void> result = new APIResponse<>();

        try {
            // TODO: 调用停车服务API
            // ParkingApiClient.EnterExitNotifyRequest request = new ParkingApiClient.EnterExitNotifyRequest();
            // request.setMallID(mallID);
            // request.setParkAreaCode(param.getParkAreaCode());
            // request.setPlateNo(param.getPlateNo());
            // request.setTime(param.getTime());
            // request.setType(param.getType());
            //
            // ApiResponse<Void> apiResponse = parkingApiClient.enterExitNotify(request);
            //
            // if (apiResponse == null || !apiResponse.isSuccess()) {
            //     result.setCode(ClientCode.FAIL.getCode());
            //     result.setMessage(apiResponse != null ? apiResponse.getMessage() : "调用停车服务失败");
            //     return result;
            // }

            log.info("车辆进出通知: mallID={}, parkAreaCode={}, plateNo={}", mallID, param.getParkAreaCode(), param.getPlateNo());

            result.setCode(ClientCode.SUCCESS.getCode());
            result.setMessage(ClientCode.SUCCESS.getDescription());

        } catch (Exception e) {
            log.error("车辆进出通知失败: mallID={}, error={}", mallID, e.getMessage(), e);
            result.setCode(ClientCode.ERROR.getCode());
            result.setMessage("通知失败: " + e.getMessage());
        }

        return result;
    }
}
