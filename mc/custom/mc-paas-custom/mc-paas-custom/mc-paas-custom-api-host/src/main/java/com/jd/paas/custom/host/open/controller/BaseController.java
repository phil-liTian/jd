package com.jd.paas.custom.host.open.controller;

import com.google.common.base.Splitter;
import com.google.common.base.Strings;
import com.google.common.primitives.Longs;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.api.core.service.BaseServiceInterface;
import com.jd.paas.custom.common.utils.ICustomValidate;
import com.jdd.mallcoo.user.login.BaseRequest;
import com.jdd.mallcoo.user.login.LoginCore;
import com.jdd.mallcoo.user.login.LoginUtil;
import com.jdd.mallcoo.user.login.UserTokenEntity;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;


@RestController
@RequestMapping("Base")
public class BaseController {

    @Autowired
    private LoginCore loginCore;

    private void initUserId(BaseRequest request) {
        if (request.Header != null && !Strings.isNullOrEmpty(request.Header.Token)) {
            List<String> list = Splitter.on(",").omitEmptyStrings().trimResults().splitToList(request.Header.Token);
            if (list.size() >= 2) {
                String userToken = list.get(0);
                Long projectType = Longs.tryParse(list.get(1));
                UserTokenEntity entity = loginCore.getUserToken(userToken);
                if (entity != null && projectType != null && entity.ProjectType == projectType.longValue()) {
                    LoginUtil.setUserId(entity.UID);
                }
            }
        }
    }


    protected <T, RequestT extends ICustomValidate> BizResult<T> getResult(BaseServiceInterface<RequestT, T> fun,
                                                                           RequestT request) {

        if(request instanceof  BaseRequest){
            initUserId((BaseRequest)request);
        }
//        if(request instanceof BaseUserIdRequest) {
//            ((BaseUserIdRequest) request).setUserId(LoginUtil.getUserId());
//        }
        var result = fun.result(request);
        return new BizResult<>(result);
    }

//    protected <T> BizResult<T> getResult(BaseServiceInterfaceV2<T> fun){
//        var result = fun.result();
//        return new BizResult<>(result);
//    }


}
