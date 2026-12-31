package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.contract.dto.wxminiapp.GenerateSchemeRequest;
import com.jd.mallcoo.custom.core.client.liteapp.LiteAppClient;
import com.jd.mallcoo.custom.core.client.liteapp.dto.AcquireWxMiniAppListRequest;
import com.jd.mallcoo.custom.core.client.liteapp.dto.GenerateSchemeDto;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-01-10
 */
@Service
public class WxMiniAppService {
    @Autowired
    private LiteAppClient liteAppClient;

    /**
     * 获取短码链接  用于第三方
     * @param request
     * @return
     */
    public BizResult<GenerateSchemeDto> GenerateScheme(GenerateSchemeRequest request)
    {
        if(StringUtils.isEmpty(request.getAppId())){
            return new BizResult<>(0, "AppId不能为空");
        }
        if(StringUtils.isEmpty(request.getUrl())){
            return new BizResult<>(0, "跳转链接不能为空");
        }
        //region 验证AppID和当前商场是否匹配
        var liteAppListRes=liteAppClient.acquireWxMiniAppList(new AcquireWxMiniAppListRequest(request.getMallID(),false));
        if(liteAppListRes.getCode()==1) {//表示成功
            if (CollectionUtils.isEmpty(liteAppListRes.getData())) {
                return new BizResult<>(0, "该商场没有绑定的小程序");
            }
            var selectListApp = liteAppListRes.getData().stream().filter(item -> item.getAppId().equals(request.getAppId())).count();
            if (selectListApp <= 0) {
                return new BizResult<>(0, "AppID和商场不匹配");
            }
            var generateSchemeRequest = new com.jd.mallcoo.custom.core.client.liteapp.dto.GenerateSchemeRequest();
            generateSchemeRequest.setMallId(request.getMallID());
            generateSchemeRequest.setAppId(request.getAppId());
            generateSchemeRequest.setExpireTime(LocalDateTime.now().plusHours(1));
            generateSchemeRequest.setUrl(request.getUrl());
            generateSchemeRequest.setExpire(true);
            var generateSchemeResult = liteAppClient.generateScheme(generateSchemeRequest);
            if(generateSchemeResult.getCode()!=1){
               return new BizResult<>(generateSchemeResult.getCode(),generateSchemeResult.getMessage());
            }
            return  new BizResult<>(generateSchemeResult.getData());
        }
        return  new BizResult<>(liteAppListRes.getCode(),liteAppListRes.getMessage());
    }
}

