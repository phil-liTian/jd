package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.ICustomValidate;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.ShopExcitationBase;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.UserCache;
import com.jd.mallcoo.custom.core.service.BaseServiceInterface;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;

public class BaseControllerV2 extends BaseController {

    @Autowired
    private RedisUtils redisTemplate;

    @Override
    protected <T, RequestT extends ICustomValidate> BizResult<T> getResult(BaseServiceInterface<RequestT, T> fun, RequestT request) {
        if(request instanceof ShopExcitationBase) {
            var cache = redisTemplate.get(String.format("ShopExcitation:%s", ((ShopExcitationBase) request).getToken()));
            if(cache!=null){
                var user=(UserCache)cache;
                ((ShopExcitationBase) request).setUserId(user.getUserId());
            }else {
                throw new BizException(401,"用户未登录");
            }
        }
        return super.getResult(fun, request);
    }
}