package com.jd.mallcoo.sms.center.mp.core.service;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.sms.center.common.Pager;
import com.jd.mallcoo.sms.center.common.enums.SmsSendTypeEnum;
import com.jd.mallcoo.sms.center.common.utils.SmsMaskUtil;
import com.jd.mallcoo.sms.center.mp.contract.request.SmsSendThirdLogRequest;
import com.jd.mallcoo.sms.center.mp.contract.response.SmsSendThirdLogDto;
import com.jd.mallcoo.sms.center.mp.core.repository.mongo.SmsSendThirdLogRepo;
import com.jd.mallcoo.sms.center.pojo.mongo.base.DBConst;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @author lxq
 * @date 2023-05-26
 */
@Service
public class SmsSendThirdLogService extends BaseService{
    @Autowired
    private SmsSendThirdLogRepo smsSendThirdLogRepo;
    @Autowired
    private  CommonService commonService;

    /**
     * 分页获取短信配置
     * @param request
     * @return
     */
    public BizResult<Pager<SmsSendThirdLogDto>> getSmsSendThirdLogPage(SmsSendThirdLogRequest request){
        var user= AuthContextUtil.getCurrentUser();
        List<Criteria> criteriaList=new ArrayList<>();
        if(request.getMallId()>0){
            criteriaList.add(Criteria.where(DBConst.MAll_ID).is(request.getMallId())) ;
        }else if(!user.isSupperAdmin() && !user.getUserType().equals(1)){
            criteriaList.add(Criteria.where(DBConst.MAll_ID).in(commonService.getAllMallList().stream().map(x->x.getMallId()).collect(Collectors.toList()))) ;
        }
        if(request.getHasSuccess()!=null){
            criteriaList.add(Criteria.where("IsSuccess").is(request.getHasSuccess())) ;
        }
        if(!StringUtils.isEmpty(request.getMobile())){
            criteriaList.add(Criteria.where("Mobile").is(request.getMobile()));
        }
        if(!StringUtils.isEmpty(request.getSmsSendType())){
            criteriaList.add(Criteria.where("SmsSendType").is(request.getSmsSendType()));
        }
        Criteria cri=null;
        if (request.getStartTime() != null) {
            cri=Criteria.where("Timestamp").gte(request.getStartTime());
        }
        if (request.getEndTime() != null) {
            if(cri==null){
                cri=Criteria.where("Timestamp").gte(request.getStartTime());
            }else{
                cri.lt(request.getEndTime());
            }
        }
        if(cri!=null){
            criteriaList.add(cri);
        }
        Query query=new Query();
        if(!CollectionUtils.isEmpty(criteriaList)){
            Criteria criteria=new Criteria().andOperator(criteriaList);
            query.addCriteria(criteria);
        }
        query.with(Sort.by(Sort.Direction.DESC, DBConst.UPDATE_TIME));
        var result= smsSendThirdLogRepo.getPage(query,request.getPageIndex(),request.getPageSize(), SmsSendThirdLogDto.class);
        maskVerifyCode(result);
        return  new BizResult<>(result);
    }

    /**
     * 验证短信的消息内容、请求体中的验证码脱敏
     * @param result
     */
    private void maskVerifyCode(Pager<SmsSendThirdLogDto> result){
        if(result==null||CollectionUtils.isEmpty(result.getData())){
            return;
        }
        for (SmsSendThirdLogDto item : result.getData()) {
            if(!SmsSendTypeEnum.VERIFY_SMS.getDesc().equals(item.getSmsSendType())){
                continue;
            }
            item.setContent(SmsMaskUtil.maskVerifyCode(item.getContent()));
            item.setRequest(SmsMaskUtil.maskVerifyCode(item.getRequest()));
        }
    }
}
