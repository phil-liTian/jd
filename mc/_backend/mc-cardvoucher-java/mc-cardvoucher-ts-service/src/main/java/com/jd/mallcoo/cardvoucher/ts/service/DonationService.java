package com.jd.mallcoo.cardvoucher.ts.service;

import com.jd.mallcoo.cardvoucher.client.hangfire.request.JobRequestString;
import com.jd.mallcoo.cardvoucher.client.user.ClientUserProxyClient;
import com.jd.mallcoo.cardvoucher.client.user.dto.request.NodeGetUserBatchModel;
import com.jd.mallcoo.cardvoucher.client.user.dto.request.NodeGetUserBatchRequest;
import com.jd.mallcoo.cardvoucher.client.user.dto.response.NodeUserBatchCModel;
import com.jd.mallcoo.cardvoucher.client.user.dto.response.NodeUserBatchDicCModel;
import com.jd.mallcoo.cardvoucher.contract.dto.taskz.donation.DonationNotifyModel;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponDonationInfo;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.ts.repository.coupon.CardVoucherInfoV2Repository;
import com.jd.mallcoo.cardvoucher.ts.repository.coupon.CouponDonationInfoRepository;
import com.jd.mallcoo.cardvoucher.ts.service.core.MQClient;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.Arrays;

/**
 * 券转赠service
 * 对应 C#: DonationService
 */
@Slf4j
@Service
public class DonationService {

    @Autowired
    private CouponDonationInfoRepository donationRepository;

    @Autowired
    private CardVoucherInfoV2Repository cardVoucherInfoRepository;

    @Autowired
    private ClientUserProxyClient clientUserClient;

    @Value("${rabbitmq.donation.routekey:}")
    private String rabbitMqDonationRouteKey;

    @Value("${rabbitmq.use.exchange:}")
    private String rabbitMqUseExchange;

    /**
     * 领取转赠接口后续流程处理任务
     *
     * @param request 转赠记录ID
     * @return 处理结果
     */
    public JobResponse<String> receiveDonationFollowUp(JobRequestString request) {
        Long donationId;
        try {
            donationId = Long.parseLong(request.getData());
        } catch (Exception e) {
            return JobResponse.bad(request.getData(), "转赠记录ID非法");
        }
        CouponDonationInfo donation = donationRepository.getById(donationId);
        if (donation == null) {
            return JobResponse.bad(String.valueOf(donationId), "未获取到对应券转赠记录");
        }

        // 获取接收用户信息
        NodeGetUserBatchRequest userRequest = new NodeGetUserBatchRequest();
        userRequest.setGetList(new ArrayList<>());
        NodeGetUserBatchModel model = new NodeGetUserBatchModel();
        model.setRefID(String.valueOf(donation.getAcceptUserID()));
        model.setParaValue(String.valueOf(donation.getAcceptUserID()));
        model.setNodeID(donation.getNodeId());
        model.setParaType(1);

        userRequest.setGetList(Arrays.asList(model));

        ResultVO<NodeUserBatchDicCModel> userResult = clientUserClient.getUserBatch(userRequest);
        String userName = "";
        String mobile = "";
        String cardNo = "";
        
        if (userResult != null && userResult.code== Code.Success.getCode() && userResult.data != null && userResult.data.getUserBatchDic().size()>0) {
            NodeUserBatchCModel userInfo = userResult.data.getUserBatchDic().values().stream().findFirst().orElse(null);
            if(userInfo==null){
                return JobResponse.bad(request.getData(), "用户信息获取失败");

            }
            userName = userInfo.getUserName();
            mobile = userInfo.getMobile();
            cardNo = userInfo.getCardNo() != null ? String.valueOf(userInfo.getCardNo()) : "";
        } else {
            log.warn("获取用户信息失败，userId: {}, nodeId: {}", donation.getAcceptUserID(), donation.getNodeId());
            return JobResponse.bad(request.getData(), "用户信息获取失败");
        }

        // 转赠记录中的用户信息补全
        donationRepository.userInfoCompletion(donation.getId(), userName, mobile);

        // 券上的用户信息补全
        cardVoucherInfoRepository.userInfoCompletion(donation.getCviid(), userName, mobile, cardNo);

        // 查询券信息获取发放节点ID
        CardVoucherInfoV2 coupon = cardVoucherInfoRepository.getById(donation.getCviid());

        // 发送转赠成功的消息通知
        DonationNotifyModel donationNotify = convertToDonationNotifyModel(donation, coupon);
        MQClient.getClient().publish(donationNotify, rabbitMqDonationRouteKey, rabbitMqUseExchange);

        return JobResponse.ok("处理成功");
    }

    /**
     * 将 CouponDonationInfo 转换为 DonationNotifyModel
     */
    private DonationNotifyModel convertToDonationNotifyModel(CouponDonationInfo donation, CardVoucherInfoV2 coupon) {
        DonationNotifyModel model = new DonationNotifyModel();
        model.setSendNodeID(coupon != null ? coupon.getSendNodeId() : null);
        model.setDonationNo(donation.getDonationNo());
        model.setCviID(donation.getCviid());
        model.setBestowUserID(donation.getBestowUserID());
        model.setAcceptUserID(donation.getAcceptUserID());
        model.setAcceptTime(donation.getAcceptTime());
        return model;
    }
}
