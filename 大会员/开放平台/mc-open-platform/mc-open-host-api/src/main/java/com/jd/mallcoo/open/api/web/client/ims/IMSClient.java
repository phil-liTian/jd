package com.jd.mallcoo.open.api.web.client.ims;

import com.jd.mallcoo.open.api.web.client.ims.request.GetConsumeRecordsRequest;
import com.jd.mallcoo.open.api.web.client.ims.response.GetConsumeRecordsResponse;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;
import java.util.function.Supplier;

/**
 * IMS服务API客户端封装
 */
@Component
public class IMSClient {

    private static final Logger logger = LoggerFactory.getLogger(IMSClient.class);

    @Resource
    private IMSApi imsApiClient;


    public GetConsumeRecordsResponse getConsumeRecords(GetConsumeRecordsRequest request) {
        return imsApiClient.getConsumeRecords(request);
    }
}