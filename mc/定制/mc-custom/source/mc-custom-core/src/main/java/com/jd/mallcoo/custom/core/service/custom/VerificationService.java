package com.jd.mallcoo.custom.core.service.custom;

import com.alibaba.fastjson.JSONObject;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.contract.dto.comm.AddPersonalAuthRequest;
import com.jd.mallcoo.custom.contract.dto.comm.AuthCheckResultDto;
import com.jd.mallcoo.custom.contract.dto.comm.PersonalAuthRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.repository.mongo.common.PersonalAuthQuotaRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.PersonalAuthQuota;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;

/**
 * @Author penghaiqing3
 * @Date 2024/12/26 20:15
 * @Desc 统一身份认证服务
 */
@Service
public class VerificationService
{
    @Autowired
    private ThirdApi thirdApi;

    @Autowired
    private PersonalAuthQuotaRepository personalAuthQuotaRepository;

    /**
     * 用户实名认证(京东云服务)
     * @param request
     * @return
     */
    public BizResult<String> personalCheck(PersonalAuthRequest request) {
        // 1.参数校验
        String validate = request.validate();
        if(StringUtils.isNotBlank(validate)){
            return BizResultUtil.fail(0,validate);
        }
        // 2.额度控制（预扣减，失败退还）
        boolean dec_flag = personalAuthQuotaRepository.decPersonalAuthQuota(request.getAppId());
        if(dec_flag){
            return BizResultUtil.fail(1003,"验证额度超上限");
        }
        // 失败，需要退还额度
        boolean need_return_quota = false;
        try {
            // 3.调用京东云服务
            var anyRequest = new AnyRequest("JDCloud_PersonalAuth",
                    new ArrayList<String>(){
                        { add(request.getUserName());}
                        { add(request.getIdCard());}
                        { add(String.valueOf(request.getIdType()));}
                    },
                    777
            );
            var anyResult=thirdApi.AnyMallCard(anyRequest);
            var checkResult = anyResult.getFormatData(AuthCheckResultDto.class);
            need_return_quota = checkResult.getChargeFlag() != 1;
            // 4.返回结果
            return new BizResult<>(checkResult.getCode(), checkResult.getMessage(),checkResult.getOrderNumber());
        } catch (Exception e) {
            need_return_quota = true;
            return BizResultUtil.fail(0,"校验异常："+ e.getMessage());
        }
        finally {
            // 5.额度回滚
            if(need_return_quota)
                personalAuthQuotaRepository.incPersonalAuthQuota(request.getAppId());
        }
    }

    /**
     * 额度初始化
     * @param request
     * @return
     */
    public BizResult addPersonalAuth(AddPersonalAuthRequest request) {
        PersonalAuthQuota personalAuthQuota = new PersonalAuthQuota();
        if(StringUtils.isBlank(request.getAppId()))
            return BizResultUtil.fail(0,"appId不能为空");
        if(request.getQuota() <=0)
            return BizResultUtil.fail(0,"额度不能小于0");
        // 已存在的不可初始化
        if(personalAuthQuotaRepository.getPersonalAuthQuota(request.getAppId())!=null)
            return BizResultUtil.fail(0,"应用已存在，不可修改");
        personalAuthQuota.setAppId(request.getAppId());
        personalAuthQuota.setTotalQuota(request.getQuota());
        personalAuthQuota.setUsedQuota(0);
        personalAuthQuota.setRemainQuota(request.getQuota());
        personalAuthQuota.setCreateTime(LocalDateTime.now());
        personalAuthQuota.setUpdateTime(LocalDateTime.now());
        personalAuthQuota.setIsDel(false);
        personalAuthQuotaRepository.initPersonalAuthQuota(personalAuthQuota);
        return BizResultUtil.success();
    }
}
