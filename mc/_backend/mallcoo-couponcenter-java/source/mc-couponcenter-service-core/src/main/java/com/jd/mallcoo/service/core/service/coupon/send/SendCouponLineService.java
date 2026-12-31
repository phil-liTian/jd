package com.jd.mallcoo.service.core.service.coupon.send;

import com.jd.mallcoo.enums.taskz.SendCouponState;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.taskz.SendCouponTask;
import com.jd.mallcoo.pojo.taskz.SendCouponTaskDetail;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.GetSendResultDetail;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.SendCoupon_UserInfo;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model.GetSendLineResultModel;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.GetSendLineResultParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.SendCouponLineParam;
import com.jd.mallcoo.service.core.objmapping.CouponMapping;
import com.jd.mallcoo.service.core.repository.coupon.CardVoucherInfoRepository;
import com.jd.mallcoo.service.core.repository.taskz.SendCouponTaskDetailRepository;
import com.jd.mallcoo.service.core.repository.taskz.SendCouponTaskRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.mapstruct.Mapper;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;
import java.time.LocalDateTime;
import java.util.concurrent.CompletableFuture;

@Service
public class SendCouponLineService {


    @Autowired
    private SendCouponTaskRepository sendCouponTaskRepo;

    @Autowired
    private SendCouponTaskDetailRepository sendCouponTaskDetailRepo;

    @Autowired
    private CardVoucherInfoRepository couponRepo;

    @Autowired
    private SendCouponPub sendCouponPub;

    public APIResponse sendCouponLine(SendCouponLineParam request, int sendMax) {
        APIResponse response = new APIResponse();

        APIResponse checkSendResponse = sendCouponPub.checkSendRequest(request, sendMax);
        if (checkSendResponse.getCode() != APIClientCode.Success.getCode()) {
            return response.setResponse(checkSendResponse);
        }

        List<SendCouponTaskDetail> sendCouponDetailList = getSendCouponDetailList(request);
        if (sendRequestEqual(request, sendCouponDetailList)) {
            return response;
        }

        addTaskEntity(request);

        return response;
    }

    private void addTaskEntity(SendCouponLineParam request) {
        SendCouponTask task = CouponMapping.INSTANCE.mapSendCouponLineParamToSendCouponTask(request);
        List<SendCouponTaskDetail> taskDetailList = request.getUserList().stream().map(t->{
            return  CouponMapping.INSTANCE.mapSendCouponUserInfoToSendCouponTaskDetail(t);
        }).collect(Collectors.toList());

        sendCouponTaskRepo.insert(task);

        for (SendCouponTaskDetail detail : taskDetailList) {
            detail.setSCTID(task.getId());
        }
        sendCouponTaskDetailRepo.insertBatch(taskDetailList);
    }

    private List<SendCouponTaskDetail> getSendCouponDetailList(SendCouponLineParam request) {
        List<Long> userIDs = request.getUserList().stream().map(SendCoupon_UserInfo::getUserID).collect(Collectors.toList());
        List<String> traceIDs = request.getUserList().stream().map(SendCoupon_UserInfo::getTraceID).collect(Collectors.toList());
        return sendCouponTaskDetailRepo.getByUniqueList(userIDs, traceIDs);
    }

    private boolean sendRequestEqual(SendCouponLineParam request, List<SendCouponTaskDetail> sendCouponDetailList) {
        if (sendCouponDetailList == null || sendCouponDetailList.isEmpty()) {
            return false;
        }

        if (request.getUserList().size() != sendCouponDetailList.size()) {
            return false;
        }

        if (sendCouponDetailList.stream().map(SendCouponTaskDetail::getSCTID).distinct().count() > 1) {
            return false;
        }

        for (SendCoupon_UserInfo couponInfo : request.getUserList()) {
            boolean isExists = sendCouponDetailList.stream()
                    .anyMatch(x -> x.getUserID() == couponInfo.getUserID() && x.getTraceID().equals(couponInfo.getTraceID()));
            if (!isExists) {
                return false;
            }
        }

        return true;
    }


    /**
     * 处理发放结果实体
     *
     * @param request              接口入参
     * @param sendCouponList       异步发券任务实体集合
     * @param sendCouponDetailList 异步发券任务明细集合
     * @return 发放结果实体列表
     */
    private List<GetSendLineResultModel> handleSendResult(GetSendLineResultParam request,
                                                          List<SendCouponTask> sendCouponList,
                                                          List<SendCouponTaskDetail> sendCouponDetailList) {
        List<GetSendLineResultModel> sendResultList = new ArrayList<>();

        // 获取对应的券集合
        List<CardVoucherInfo> couponList = getCouponResultList(sendCouponDetailList);

        for (GetSendResultDetail send : request.getSendDetails()) {
            // 获取其对应的异步发券任务实体
            SendCouponTaskDetail sendCouponDetail = sendCouponDetailList.stream()
                    .filter(x -> x.getUserID() == send.getUserID() && x.getTraceID().equals(send.getTraceID()))
                    .findFirst()
                    .orElse(null);

            SendCouponTask sendCoupon = sendCouponList.stream()
                    .filter(x -> x.getId().equals(sendCouponDetail.getSCTID()))
                    .findFirst()
                    .orElse(null);

            // 获取其对应的券实体
            CardVoucherInfo coupon = getCouponByID(sendCouponDetail, couponList);

            GetSendLineResultModel sendResult = handSendResultModel(request.getMallID(), send.getTraceID(), sendCoupon, sendCouponDetail, coupon);
            sendResultList.add(sendResult);
        }

        return sendResultList;
    }

    /**
     * 获取异步发券任务中指定一张券的实体
     * @param sendCouponDetail
     * @param couponList
     * @return
     */
    private CardVoucherInfo getCouponByID(SendCouponTaskDetail sendCouponDetail, List<CardVoucherInfo> couponList) {
        if (sendCouponDetail != null) {
            return couponList.stream()
                    .filter(x -> x.getId() == sendCouponDetail.getCouponID())
                    .findFirst().orElse(null);
        }
        return null;
    }

    /**
     * 组装发券结果实体
     * @param mallID
     * @param traceID
     * @param sendCouponTask
     * @param sendCouponDetail
     * @param coupon
     * @return
     */
    private GetSendLineResultModel handSendResultModel(long mallID, String traceID, SendCouponTask sendCouponTask,
                                                       SendCouponTaskDetail sendCouponDetail, CardVoucherInfo coupon) {
        GetSendLineResultModel sendResult;
        if (coupon != null) {
            sendResult = CouponMapping.INSTANCE.mapCardVoucherInfoToGetSendLineResultModel(coupon);
            sendResult.setCode(sendCouponDetail.getCode());
            sendResult.setCodeMsg(sendCouponDetail.getCodeMsg());
        } else {
            sendResult = CouponMapping.INSTANCE.mapSendCouponTaskDetailToGetSendLineResultModel(sendCouponDetail);
        }

        if (sendResult != null) {
            sendResult.setMallID(sendCouponTask != null ? sendCouponTask.getMallID() : 0);
            sendResult.setSendState(sendCouponTask != null ? sendCouponTask.getSendState() : SendCouponState.None.getCode());
        } else {
            sendResult = new GetSendLineResultModel();
            sendResult.setMallID(mallID);
            sendResult.setTraceID(traceID);
            sendResult.setSendState(SendCouponState.None.getCode());
        }

        return sendResult;
    }

    /**
     * 获取对应的券实体集合
     * @param sendCouponDetailList
     * @return
     */
    private List<CardVoucherInfo> getCouponResultList(List<SendCouponTaskDetail> sendCouponDetailList) {
        SendCouponTaskDetail sendSuccess = sendCouponDetailList.stream()
                .filter(x -> x.getCouponID() > 0)
                .findFirst().orElse(null);

        if (sendSuccess == null) {
            return new ArrayList<>();
        }

        List<Long> couponIDList = sendCouponDetailList.stream()
                .map(SendCouponTaskDetail::getCouponID)
                .distinct()
                .collect(Collectors.toList());

        return couponRepo.getBatchSend(couponIDList);
    }

    /**
     * 异步发券结果查询
     * @param request 接口入参
     * @return APIResponse<List<GetSendLineResultModel>>
     */
    public APIResponse<List<GetSendLineResultModel>> getSendLineResult(GetSendLineResultParam request) {
        APIResponse<List<GetSendLineResultModel>> response = new APIResponse<>();

        // 基础入参校验
        if (request == null || request.getMallID() <= 0 || request.getSendDetails() == null || request.getSendDetails().isEmpty()) {
            return response.setResponse(APIClientCode.ParamError);
        }

        // 获取对应券的发放情况
        List<Long> userIDs = request.getSendDetails().stream().map(GetSendResultDetail::getUserID).collect(Collectors.toList());
        List<String> traceIDs = request.getSendDetails().stream().map(GetSendResultDetail::getTraceID).collect(Collectors.toList());

        List<SendCouponTaskDetail> sendCouponDetailList = sendCouponTaskDetailRepo.getByUniqueList(userIDs, traceIDs);
        if (sendCouponDetailList.isEmpty()) {
            return response.setResponse(APIClientCode.DataError);
        }

        List<String> sctIDs = sendCouponDetailList.stream().map(SendCouponTaskDetail::getSCTID).distinct().collect(Collectors.toList());
        List<SendCouponTask> sendCouponList = sendCouponTaskRepo.getByUniqueList(sctIDs);
        if (sendCouponList.isEmpty()) {
            return response.setResponse(APIClientCode.DataError);
        }

        // 结果集处理
        response.setData(handleSendResult(request, sendCouponList, sendCouponDetailList));
        return response;
    }

}
