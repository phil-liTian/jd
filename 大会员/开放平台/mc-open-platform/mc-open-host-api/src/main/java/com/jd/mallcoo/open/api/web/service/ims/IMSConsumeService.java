package com.jd.mallcoo.open.api.web.service.ims;

import com.jd.mallcoo.open.api.web.client.ims.IMSClient;
import com.jd.mallcoo.open.api.web.client.ims.request.GetConsumeRecordsRequest;
import com.jd.mallcoo.open.api.web.client.ims.response.GetConsumeRecordsResponse;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.ims.GetConsumeRecordListParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * IMS消费服务
 * 满赠追溯 1年没访问量
 */
@Slf4j
@Service
public class IMSConsumeService {

    @Autowired
    private IMSClient imsClient;

    /**
     * 获取消费记录列表
     * 满赠追溯 1年没访问量
     *
     * @param mallID 商场ID
     * @param param 查询参数
     * @return 消费记录响应
     */
    public APIResponse<GetConsumeRecordsResponse> getConsumeRecords(Long mallID, GetConsumeRecordListParam param) {
        APIResponse<GetConsumeRecordsResponse> result = new APIResponse<>();

        try {
            GetConsumeRecordsRequest request = new GetConsumeRecordsRequest();
            request.setMallId(mallID);
            request.setMobile(param.getMobile());
            request.setMemberCard(param.getMallCardNo());
            request.setTradeID(param.getTradeID());
            request.setEventBeginTime(param.getEventBeginTime());
            request.setEventEndTime(param.getEventEndTime());
            request.setPageSize(param.getPageSize());
            request.setPageNum(param.getPageIndex());

            GetConsumeRecordsResponse response = imsClient.getConsumeRecords(request);

            if (response == null) {
                result.setCode(ClientCode.ERROR.getCode());
                result.setMessage("调用IMS服务失败");
                return result;
            }

            if (response.getCode() != ClientCode.SUCCESS.getCode()) {
                result.setCode(response.getCode());
                result.setMessage(response.getMessage());
                return result;
            }

            result.setCode(ClientCode.SUCCESS.getCode());
            result.setData(response);
            result.setMessage(response.getMessage());

            return result;
        } catch (Exception e) {
            log.error("IMSConsumeService.getConsumeRecords error", e);
            result.setCode(ClientCode.ERROR.getCode());
            result.setMessage(e.getMessage());
            return result;
        }
    }
}