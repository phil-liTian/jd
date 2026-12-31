package com.jd.mallcoo.custom.mpcore.service.comm;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.response.BasicDataResponse;
import com.jd.mallcoo.custom.mpcore.client.mpMallClient.MpServiceClient;
import com.jd.mallcoo.mall.contract.service.GetBasicDataByCodeRequest;
import com.jd.mallcoo.mall.contract.service.dto.BasicDataDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @Description 基础数据字典service
 * @Author qianbingshun.1
 * @Date 2026/1/5 19:45
 **/
@Service
public class BasicDataService {

    @Autowired
    private MpServiceClient mpServiceClient;

    public List<BasicDataResponse> getBasicDataByCode(String code) {
        GetBasicDataByCodeRequest getBasicDataByCodeRequest = new GetBasicDataByCodeRequest();
        getBasicDataByCodeRequest.setCode(code);
        ResultVO<BizResult<List<BasicDataDTO>>> response = mpServiceClient.getBasicDataByCode(getBasicDataByCodeRequest);
        if (response.code == 0 || response.data.bizCode == 0) {
            throw new BizException(0, response.data.getMsg());
        }
        if (null == response.data.getData()) {
            return new ArrayList<>();
        }
        return response.data.getData().stream().map(item -> {
            BasicDataResponse responseItem = new BasicDataResponse();
            responseItem.setCode(item.getName());
            responseItem.setName(item.getDesc());
            return responseItem;
        }).collect(Collectors.toList());
    }

}
