package com.jd.mallcoo.open.api.web.service.customization;

import com.jd.mallcoo.open.api.web.client.ApiResponse;
import com.jd.mallcoo.open.api.web.client.wuyue.WuYueBIApiClient;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.customization.park.*;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;

/**
 * 吾悦车场BI服务
 */
@Slf4j
@Service
public class ParkBIService {

    @Autowired
    private WuYueBIApiClient wuYueBIApiClient;

    /**
     * 推送车场空车位、当日车流量
     */
    public APIResponse<Void> traffic(Long mallID, TrafficParam param) {
        APIResponse<Void> result = new APIResponse<>();

        try {
            WuYueBIApiClient.TrafficRequest request = new WuYueBIApiClient.TrafficRequest();
            request.setMallID(mallID);
            request.setParkCode(param.getParkCode());
            request.setDate(param.getSendTime());
            request.setEmptyCount(param.getEmptyCount());
            request.setInCount(param.getInCount());
            request.setOutCount(param.getOutCount());

            ApiResponse<Void> apiResponse = wuYueBIApiClient.traffic(request);

            if (apiResponse == null || !apiResponse.isSuccess()) {
                result.setCode(ClientCode.FAIL.getCode());
                result.setMessage(apiResponse != null ? apiResponse.getMessage() : "调用BI服务失败");
                return result;
            }

            result.setCode(ClientCode.SUCCESS.getCode());
            result.setMessage(ClientCode.SUCCESS.getDescription());

        } catch (Exception e) {
            log.error("推送车场流量信息失败: mallID={}, error={}", mallID, e.getMessage(), e);
            result.setCode(ClientCode.ERROR.getCode());
            result.setMessage("推送失败: " + e.getMessage());
        }

        return result;
    }

    /**
     * 历史车辆进出场明细
     */
    public APIResponse<Void> entryAndExit(Long mallID, EntryAndExitParam param) {
        APIResponse<Void> result = new APIResponse<>();

        try {
            WuYueBIApiClient.EntryAndExitRequest request = new WuYueBIApiClient.EntryAndExitRequest();
            request.setMallID(mallID);
            request.setParkCode(param.getParkCode());

            // 转换进出场明细
            if (param.getEntryAndExits() != null) {
                List<WuYueBIApiClient.EntryAndExitModel> models = new ArrayList<>();
                for (EntryAndExitModel item : param.getEntryAndExits()) {
                    WuYueBIApiClient.EntryAndExitModel model = new WuYueBIApiClient.EntryAndExitModel();
                    model.setPlateNo(item.getPlateNo());
                    model.setEntryTime(item.getEntryTime());
                    model.setExitTime(item.getExitTime());
                    model.setStayMinutes(item.getStayMinutes());
                    model.setFee(item.getFee());
                    model.setPayType(item.getPayType());
                    models.add(model);
                }
                request.setEntryAndExits(models);
            }

            ApiResponse<Void> apiResponse = wuYueBIApiClient.entryAndExit(request);

            if (apiResponse == null || !apiResponse.isSuccess()) {
                result.setCode(ClientCode.FAIL.getCode());
                result.setMessage(apiResponse != null ? apiResponse.getMessage() : "调用BI服务失败");
                return result;
            }

            result.setCode(ClientCode.SUCCESS.getCode());
            result.setMessage(ClientCode.SUCCESS.getDescription());

        } catch (Exception e) {
            log.error("推送车辆进出场明细失败: mallID={}, error={}", mallID, e.getMessage(), e);
            result.setCode(ClientCode.ERROR.getCode());
            result.setMessage("推送失败: " + e.getMessage());
        }

        return result;
    }

    /**
     * 识别车牌修改
     */
    public APIResponse<Void> carNoCorrect(Long mallID, CarNoCorrectParam param) {
        APIResponse<Void> result = new APIResponse<>();

        try {
            WuYueBIApiClient.CarNoCorrectRequest request = new WuYueBIApiClient.CarNoCorrectRequest();
            request.setMallID(mallID);
            request.setParkCode(param.getParkCode());

            // 转换车牌修正记录
            if (param.getCarNoCorrects() != null) {
                List<WuYueBIApiClient.CarNoCorrectModel> models = new ArrayList<>();
                for (CarNoCorrectModel item : param.getCarNoCorrects()) {
                    WuYueBIApiClient.CarNoCorrectModel model = new WuYueBIApiClient.CarNoCorrectModel();
                    model.setOldPlateNo(item.getOldPlateNo());
                    model.setNewPlateNo(item.getNewPlateNo());
                    model.setCorrectTime(item.getCorrectTime());
                    model.setOperator(item.getOperator());
                    models.add(model);
                }
                request.setCarNoCorrects(models);
            }

            ApiResponse<Void> apiResponse = wuYueBIApiClient.carNoCorrect(request);

            if (apiResponse == null || !apiResponse.isSuccess()) {
                result.setCode(ClientCode.FAIL.getCode());
                result.setMessage(apiResponse != null ? apiResponse.getMessage() : "调用BI服务失败");
                return result;
            }

            result.setCode(ClientCode.SUCCESS.getCode());
            result.setMessage(ClientCode.SUCCESS.getDescription());

        } catch (Exception e) {
            log.error("推送车牌修正记录失败: mallID={}, error={}", mallID, e.getMessage(), e);
            result.setCode(ClientCode.ERROR.getCode());
            result.setMessage("推送失败: " + e.getMessage());
        }

        return result;
    }

    /**
     * 车辆异常放行记录
     */
    public APIResponse<Void> abnormalRelease(Long mallID, AbnormalReleaseParam param) {
        APIResponse<Void> result = new APIResponse<>();

        try {
            WuYueBIApiClient.AbnormalReleaseRequest request = new WuYueBIApiClient.AbnormalReleaseRequest();
            request.setMallID(mallID);
            request.setParkCode(param.getParkCode());

            // 转换异常放行记录
            if (param.getAbnormalReleases() != null) {
                List<WuYueBIApiClient.AbnormalReleaseModel> models = new ArrayList<>();
                for (AbnormalReleaseModel item : param.getAbnormalReleases()) {
                    WuYueBIApiClient.AbnormalReleaseModel model = new WuYueBIApiClient.AbnormalReleaseModel();
                    model.setPlateNo(item.getPlateNo());
                    model.setReleaseTime(item.getReleaseTime());
                    model.setReason(item.getReason());
                    model.setOperator(item.getOperator());
                    models.add(model);
                }
                request.setAbnormalReleases(models);
            }

            ApiResponse<Void> apiResponse = wuYueBIApiClient.abnormalRelease(request);

            if (apiResponse == null || !apiResponse.isSuccess()) {
                result.setCode(ClientCode.FAIL.getCode());
                result.setMessage(apiResponse != null ? apiResponse.getMessage() : "调用BI服务失败");
                return result;
            }

            result.setCode(ClientCode.SUCCESS.getCode());
            result.setMessage(ClientCode.SUCCESS.getDescription());

        } catch (Exception e) {
            log.error("推送异常放行记录失败: mallID={}, error={}", mallID, e.getMessage(), e);
            result.setCode(ClientCode.ERROR.getCode());
            result.setMessage("推送失败: " + e.getMessage());
        }

        return result;
    }

    /**
     * 获取车位信息
     */
    public APIResponse<TrafficModel> getTraffic(Long mallID) {
        APIResponse<TrafficModel> result = new APIResponse<>();

        try {
            WuYueBIApiClient.GetTrafficRequest request = new WuYueBIApiClient.GetTrafficRequest();
            request.setMallID(mallID);

            ApiResponse<WuYueBIApiClient.TrafficResult> apiResponse = wuYueBIApiClient.getTraffic(request);

            if (apiResponse == null || !apiResponse.isSuccess()) {
                result.setCode(ClientCode.FAIL.getCode());
                result.setMessage(apiResponse != null ? apiResponse.getMessage() : "调用BI服务失败");
                return result;
            }

            if (apiResponse.getData() == null) {
                result.setCode(0);
                result.setMessage("无数据");
                return result;
            }

            TrafficModel data = new TrafficModel();
            data.setSupplier(apiResponse.getData().getSupplier());
            data.setEmptyCount(apiResponse.getData().getEmptyCount());
            data.setTotalCount(apiResponse.getData().getTotalCount());
            data.setInCount(apiResponse.getData().getInCount());
            data.setOutCount(apiResponse.getData().getOutCount());

            result.setCode(ClientCode.SUCCESS.getCode());
            result.setMessage(ClientCode.SUCCESS.getDescription());
            result.setData(data);

        } catch (Exception e) {
            log.error("获取车位信息失败: mallID={}, error={}", mallID, e.getMessage(), e);
            result.setCode(ClientCode.ERROR.getCode());
            result.setMessage("获取失败: " + e.getMessage());
        }

        return result;
    }
}
