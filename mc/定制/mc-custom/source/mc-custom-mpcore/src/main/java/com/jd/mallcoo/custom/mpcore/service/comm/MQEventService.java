package com.jd.mallcoo.custom.mpcore.service.comm;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mpcore.client.custom.CustomClient;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.EditEventConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.SearchAutoEventConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.SearchAutoEventConfigResponse;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

@Service
public class MQEventService extends ServiceBase {
    @Autowired
    private CustomClient customClient;

    public Boolean EditEventConfig(EditEventConfigRequest request) {
        var user= getCurrUser();
        if(request.getID()==null||request.getID()==0){
            request.setCreator(user.getName());
            request.setCreatorID(user.getId());
        }
        request.setUpdator(user.getName());
        request.setUpdatorID(user.getId());
        request.setEdit(true);
        var res = customClient.EditEventConfig(request);
        if (res.getCode() == 1) {
            return res.getData();
        } else {
            throw new BizException(res.getCode(), res.getMessage());
        }

    }
    public Boolean SubscribeOrCancel(EditEventConfigRequest request) {
        var user= getCurrUser();
        if(request.getID()==null||request.getID()==0){
            request.setCreator(user.getName());
            request.setCreatorID(user.getId());
        }
        request.setUpdator(user.getName());
        request.setUpdatorID(user.getId());
        request.setEdit(false);
        var res = customClient.EditEventConfig(request);
        if (res.getCode() == 1) {
            return res.getData();
        } else {
            throw new BizException(res.getCode(), res.getMessage());
        }

    }


    public Pager<SearchAutoEventConfigResponse.AutoEventConfig> SearchAutoEventConfig(SearchAutoEventConfigRequest request) {
        var res = customClient.SearchAutoEventConfig(request);
        if (res.getCode() == 1) {
            return new Pager<>(request.getPageInfo().getPageIndex(),request.getPageInfo().getPageSize(),res.getData().getCount(),res.getData().getData());
        } else {
            throw new BizException(res.getCode(), res.getMessage());
        }

    }
}
