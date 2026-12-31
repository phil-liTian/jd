package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.contract.IValidate;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.ICustomValidate;
import com.jd.mallcoo.custom.core.service.BaseServiceInterface;
import com.jd.mallcoo.custom.core.service.BaseServiceInterfaceV2;
import com.jd.mallcoo.custom.core.service.BaseServiceInterfaceV3;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;

public class BaseContoller {
    protected <T, RequestT extends ICustomValidate> BizResult<T> doResult(BaseServiceInterface<RequestT, T> fun,
                                                                           RequestT request) {
        try {
            if(request instanceof BaseUserIdRequest) {
                ((BaseUserIdRequest) request).setUserId(LoginUtil.getUserId());
            }
            if(request instanceof IValidate)
            {
                var validate = request.validate();
                if(StringUtils.isNotBlank(validate)){
                    throw new BizException(0,validate);
                }
            }
            var result = fun.result(request);
            return new BizResult<>(result);

        }catch (BizException ex){
            throw ex;
        }
        catch (Exception e) {
            throw new BizException(0, e.getMessage());
        }

    }

    protected <T, RequestT extends ICustomValidate> BizResult<T> getResult(BaseServiceInterface<RequestT, T> fun,
                                                                           RequestT request) {
        try {
//            if(request instanceof BaseUserIdRequest) {
//                ((BaseUserIdRequest) request).setUserId(LoginUtil.getUserId());
//            }
            var result = fun.result(request);
            return new BizResult<>(result);

        }catch (BizException ex){
            throw ex;
        }
        catch (Exception e) {
            throw new BizException(0, e.getMessage());
        }

    }

    protected <T> BizResult<T> getResult(BaseServiceInterfaceV2<T> fun){

        try {
            var result = fun.result();
            return new BizResult<>(result);

        }catch (BizException ex){
            throw ex;
        } catch (Exception e) {
            throw new BizException(0, e.getMessage());
        }
    }

    protected <TP,TR> BizResult<TR> getResultV2(BaseServiceInterfaceV3<TP,TR> fun,TP p){
        try {
            var result = fun.result(p);
            return new BizResult<>(result);

        }catch (BizException ex){
            throw ex;
        } catch (Exception e) {
            throw new BizException(0, e.getMessage());
        }
    }
}
