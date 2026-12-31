package com.jd.mallcoo.open.api.web.service.customization;

import com.jd.mallcoo.open.api.web.client.custom.CustomApi;
import com.jd.mallcoo.open.api.web.client.custom.CustomApiClient;
import com.jd.mallcoo.open.api.web.client.custom.request.GateDataRequest;
import com.jd.mallcoo.open.api.web.client.custom.request.BodyDataRequest;
import com.jd.mallcoo.open.api.web.client.custom.request.RunningStoreDataRequest;
import com.jd.mallcoo.open.api.web.client.user.UserApiClient;
import com.jd.mallcoo.open.api.web.client.user.request.GetUserBatchRequest;
import com.jd.mallcoo.open.api.web.client.user.request.GetUserBatchModel;
import com.jd.mallcoo.open.api.web.client.user.request.GetUserForOpenRequest;
import com.jd.mallcoo.open.api.web.client.user.response.SyncState;
import com.jd.mallcoo.open.api.web.client.user.response.UserBatchCModel;
import com.jd.mallcoo.open.api.web.client.user.response.UserCModelForOpen;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.customization.ydyun.AddBodyDataParam;
import com.jd.mallcoo.open.api.web.model.customization.ydyun.AddGateDataParam;
import com.jd.mallcoo.open.api.web.model.customization.ydyun.AddRunningStoreDataParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.user.UserService;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.Collections;

/**
 * 益达云服务 (YDYun - 闸机、魔镜、跑步仓)
 */
@Slf4j
@Service
public class YDYunService {

    @Autowired
    private UserService userService;

    @Autowired
    private UserApiClient userApiClient;

    @Autowired
    private CustomApi customApiClient;

    @Autowired
    private CustomApiClient customClient;

    /**
     * 添加闸机数据
     */
    public APIResponse<Boolean> addGateData(Long mallID, AddGateDataParam param) {
        GetUserBatchRequest batchRequest = new GetUserBatchRequest();
        GetUserBatchModel batchModel = new GetUserBatchModel();
        batchModel.setMallID(mallID);
        batchModel.setParaType(3);
        batchModel.setParaValue(param.getMallCardNo());
        batchRequest.setGetList(Collections.singletonList(batchModel));

        UserBatchCModel user = userService.getUser(mallID, 3, param.getMallCardNo());
        if (user == null) {
            return ResponseBuilder.create(ClientCode.USER_IS_NULL);
        }

        GetUserForOpenRequest request = new GetUserForOpenRequest();
        request.setMallID(mallID);
        request.setUid(user.getUserID());

        UserCModelForOpen userData = userApiClient.getUserForOpen(request);
        if (userData == null) {
            return ResponseBuilder.create(ClientCode.FAIL, false);
        }

        SyncState syncState = SyncState.fromValue(userData.getSyncState());
        if (syncState != null) {
            switch (syncState) {
                case FAIL:
                    return ResponseBuilder.create(ClientCode.USER_UPGRADE_FAIL, false);
                case NOT_EXIS:
                    return ResponseBuilder.create(ClientCode.NOT_MEMBER, false);
                case PROCESSING:
                    return ResponseBuilder.create(ClientCode.USER_IN_THE_UPGRADE, false);
            }
        }

        GateDataRequest gateRequest = new GateDataRequest();
        gateRequest.setMallID(mallID);
        gateRequest.setUid(user.getUserID());
        gateRequest.setMobile(userData.getMobile());
        gateRequest.setCardID(userData.getThirdCardID());
        gateRequest.setCardNo(userData.getCardNo());
        gateRequest.setMallCardNo(param.getMallCardNo());
        gateRequest.setEnterTime(param.getEnterTime());
        gateRequest.setPassTime(param.getPassTime());
        gateRequest.setPassGate(param.getPassGate());
        gateRequest.setPassInOurOutFlag(param.getPassInOurOutFlag());
        gateRequest.setPassDirect(param.getPassDirect());
        gateRequest.setPassType(param.getPassType());
        gateRequest.setPassDescribe(param.getPassDescribe());

        customClient.addGateData(gateRequest);

        return ResponseBuilder.create(ClientCode.SUCCESS, true);
    }

    /**
     * 添加身体数据
     */
    public APIResponse<Boolean> addBodyData(Long mallID, AddBodyDataParam param) {
        BodyDataRequest request = new BodyDataRequest();
        request.setMallID(mallID);
        request.setMirrorID(param.getMirrorID());
        request.setWeight(param.getWeight());
        request.setHeight(param.getHeight());
        request.setBmi(param.getBmi());
        request.setBodyFat(param.getBodyFat());
        request.setMuscle(param.getMuscle());
        request.setVisceralFat(param.getVisceralFat());
        request.setBasalMetabolism(param.getBasalMetabolism());
        request.setBodyAge(param.getBodyAge());
        request.setTestTime(param.getTestTime());

        customClient.addBodyData(request);

        return ResponseBuilder.create(ClientCode.SUCCESS, true);
    }

    /**
     * 添加跑步仓数据
     */
    public APIResponse<Boolean> addRunningStoreData(Long mallID, AddRunningStoreDataParam param) {
        GetUserBatchRequest batchRequest = new GetUserBatchRequest();
        GetUserBatchModel batchModel = new GetUserBatchModel();
        batchModel.setMallID(mallID);
        batchModel.setParaType(3);
        batchModel.setParaValue(param.getMallCardNo());
        batchRequest.setGetList(Collections.singletonList(batchModel));

        UserBatchCModel user = userService.getUser(mallID, 3, param.getMallCardNo());
        if (user == null) {
            return ResponseBuilder.create(ClientCode.USER_IS_NULL);
        }

        GetUserForOpenRequest request = new GetUserForOpenRequest();
        request.setMallID(mallID);
        request.setUid(user.getUserID());

        UserCModelForOpen userData = userApiClient.getUserForOpen(request);
        if (userData == null) {
            return ResponseBuilder.create(ClientCode.FAIL, false);
        }

        SyncState syncState = SyncState.fromValue(userData.getSyncState());
        if (syncState != null) {
            switch (syncState) {
                case FAIL:
                    return ResponseBuilder.create(ClientCode.USER_UPGRADE_FAIL, false);
                case NOT_EXIS:
                    return ResponseBuilder.create(ClientCode.NOT_MEMBER, false);
                case PROCESSING:
                    return ResponseBuilder.create(ClientCode.USER_IN_THE_UPGRADE, false);
            }
        }

        RunningStoreDataRequest storeRequest = new RunningStoreDataRequest();
        storeRequest.setMallID(mallID);
        storeRequest.setUid(user.getUserID());
        storeRequest.setMobile(userData.getMobile());
        storeRequest.setCardID(userData.getThirdCardID());
        storeRequest.setCardNo(userData.getCardNo());
        storeRequest.setMallCardNo(param.getMallCardNo());
        storeRequest.setStartTime(param.getStartTime());
        storeRequest.setEndTime(param.getEndTime());
        storeRequest.setDuration(param.getDuration());
        storeRequest.setDistance(param.getDistance());
        storeRequest.setCalories(param.getCalories());
        storeRequest.setSteps(param.getSteps());
        storeRequest.setSpeed(param.getSpeed());
        storeRequest.setDeviceID(param.getDeviceID());

        customClient.addRunningStoreData(storeRequest);

        return ResponseBuilder.create(ClientCode.SUCCESS, true);
    }
}