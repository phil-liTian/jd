package com.jd.mallcoo.tuan.mp.core.service;

import com.jd.mallcoo.tuan.mp.core.client.PayCenterApiClient;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import com.jd.mallcoo.tuan.mp.core.client.dto.SupportPayChannelEntity;
import com.jd.mallcoo.tuan.mp.core.client.request.GetPayChannelSupportListRequest;
import com.jd.mallcoo.tuan.mp.core.client.request.NewRefundRequest;
import com.jd.mallcoo.tuan.mp.core.client.request.RefundRequest;
import com.jd.mallcoo.tuan.mp.core.client.response.GetPayChannelSupportListResponse;
import com.jd.mallcoo.tuan.mp.core.client.response.RefundResponse;
import com.jd.mallcoo.tuan.mp.core.client.response.SupportPayChannelModel;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;

@Service
public class PayService {

    @Autowired
    private PayCenterApiClient payCenterApiClient;

    /**
     * 查询支付渠道
     */
    public List<SupportPayChannelModel> getPayChannelSupportList() {
        List<SupportPayChannelModel> result = new ArrayList<>();

        GetPayChannelSupportListRequest payRequest = new GetPayChannelSupportListRequest();
        ResponseModel<GetPayChannelSupportListResponse> channelRes = payCenterApiClient.getPayChannelSupportList(payRequest);

        if (channelRes != null && channelRes.getCode() == 1 && channelRes.getData() != null && channelRes.getData().getPayChannelList() != null) {
            for (SupportPayChannelEntity itemChannel : channelRes.getData().getPayChannelList()) {
                SupportPayChannelModel channelModel = new SupportPayChannelModel();
                channelModel.setChannel(itemChannel.getChannel());
                channelModel.setChannelName(itemChannel.getChannelName());
                result.add(channelModel);
            }
        }
        return result;
    }

    /**
     * 退款请求接口
     */
    public ResponseModel<RefundResponse> refund(NewRefundRequest request) {
        return payCenterApiClient.refund(request);
    }

    /**
     * 退款请求接口
     */
    public ResponseModel<RefundResponse> refund(RefundRequest request) {
        return payCenterApiClient.refund(request);
    }
}