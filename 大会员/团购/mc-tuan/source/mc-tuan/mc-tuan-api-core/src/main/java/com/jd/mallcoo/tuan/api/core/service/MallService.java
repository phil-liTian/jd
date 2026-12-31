package com.jd.mallcoo.tuan.api.core.service;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.api.core.client.MallApiClient;
import com.jd.mallcoo.tuan.api.core.client.request.GetMallInfoRequest;
import com.jd.mallcoo.tuan.api.core.client.request.GetProjectConfigIDRequest;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

@Service
public class MallService {

    @Autowired
    private MallApiClient mallApiClient;

    /**
     * 获取ProjectId，展示在订单详情
     */
    public long getProjectId(long mallId) {
        long projectId = 0;
        GetProjectConfigIDRequest request = new GetProjectConfigIDRequest();
        request.setMallId(mallId);
        ResultVO<Long> projectIdResponse = mallApiClient.getProjectConfigID(request);
        if (projectIdResponse.code == 1) {
            projectId = projectIdResponse.data;
        }
        return projectId;
    }

    /**
     * 获取商场的手机号码,暂时在订单详情
     */
    public String getMallTelphone(long mallId) {
        String telphone = "";
        var mallInfo = mallApiClient.getMallInfo(new GetMallInfoRequest(mallId));
        if (mallInfo.code == 1 && mallInfo.data != null) {
            telphone = mallInfo.data.getTelphone();
        }
        return telphone;
    }
}
