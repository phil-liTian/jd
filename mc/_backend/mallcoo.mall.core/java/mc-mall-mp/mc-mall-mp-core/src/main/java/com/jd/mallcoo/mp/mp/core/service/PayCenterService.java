package com.jd.mallcoo.mp.mp.core.service;

import com.jd.mallcoo.mp.common.client.paycenter.PayCenterClient;
import com.jd.mallcoo.mp.common.client.paycenter.dto.request.RefundRequest;
import com.jd.mallcoo.mp.common.client.paycenter.dto.response.RefundResponse;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

@Service
public class PayCenterService {

    @Autowired
    private PayCenterClient payCenterClient;

    public RefundResponse refund(RefundRequest request) {
        try {
            ClientResponse<RefundResponse> result = payCenterClient.refund(request);
            if (result != null && result.getCode() == 1) {
                return result.getData();
            }
        } catch (Exception e) {
            RefundResponse response = new RefundResponse();
            response.setCode(-1);
            response.setMessage(e.getMessage());
            return response;
        }
        return null;
    }
}
