package com.jd.mallcoo.custom.mpcore.service.custom;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

import cn.hutool.core.date.DateTime;
import cn.hutool.core.date.LocalDateTimeUtil;
import com.google.common.collect.Maps;

import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.PageModel;
import com.jd.mallcoo.custom.mp.contract.dto.xgll.ExchangePointsRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.xgll.SLCUserBindDataDto;
import com.jd.mallcoo.custom.mp.contract.request.xgll.ExchangeRecordRequest;
import com.jd.mallcoo.custom.mp.contract.request.xgll.SLCBindCardListRequest;
import com.jd.mallcoo.custom.mp.contract.request.xgll.UpdateExchangeRuleRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.IRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.utils.CommonUploadUtil;
import com.jd.mallcoo.custom.mpcore.utils.ExcelUtil;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xgll.ExchangePointsRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xgll.ExchangePointsRule;
import com.jd.mallcoo.custom.pojo.mongo.custom.xgll.XGLLUserBindData;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

/**
 * @author : penghaiqing3
 * @date : 2023/6/12 16:07
 * @desc : 香格里拉
 */
@Service
public class XGLLService extends ServiceBase {
    @Autowired
    private IRepository<ExchangePointsRule> exchangePointsRuleIRepository;
    @Autowired
    private IRepository<ExchangePointsRecord> exchangePointsRecordIRepository;
    @Autowired
    private IRepository<XGLLUserBindData> xgllUserBindDataIRepository;
    @Autowired
    private CommonUploadUtil commonUploadUtil;

    public BizResult<ExchangePointsRule> exchangeRuleDetail(BaseMallIDRequest request) {
        var rule = exchangePointsRuleIRepository
                .queryOneByMallId(request.getMallID());
        return BizResultUtil.success(rule);
    }

    /**
     * 更新兑换规则信息
     * @param request
     * @return
     */
    public BizResult updateExchangeRule(UpdateExchangeRuleRequest request) {
        var rule = ModelConverterUtil.toVo(request, ExchangePointsRule.class);
        rule.setMallid(request.getMallID());
        rule.setOriginType("积分");
        var  exist_rule = exchangePointsRuleIRepository.queryOneByMallId(request.getMallID());
        if (exist_rule == null) {
            defaualVal(rule);
            exchangePointsRuleIRepository.saveEntity(rule);
        } else {
            ExchangePointsRule new_rule = exist_rule.CreateEntity();
            new_rule.setEffectiveTime(rule.getEffectiveTime());
            new_rule.setOriginPoints(rule.getOriginPoints());
            new_rule.setDestPoints(rule.getDestPoints());
            new_rule.setMinExUnit(rule.getMinExUnit());
            new_rule.setLimitType(rule.getLimitType());
            new_rule.setLimitNum(rule.getLimitNum());
            new_rule.setOriginType(rule.getOriginType());
            new_rule.setDestType(rule.getDestType());
            new_rule.setMaxPointsPre(rule.getMaxPointsPre());
            new_rule.setMinPointsPre(rule.getMinPointsPre());
            new_rule.setExchangeRules(rule.getExchangeRules());
            defaualVal(new_rule);
            exchangePointsRuleIRepository.updateById(new_rule);
        }
        return new BizResult();
    }

    public BizResult exchangeRecordList(ExchangeRecordRequest request) {
        Criteria criteria = getRecordCriteria(request);
        var result = exchangePointsRecordIRepository.getPage(request.getPageModel(),
                criteria,ExchangePointsRecord.class,"CreateTime");
        return new BizResult(result);
    }

    private Criteria getRecordCriteria(ExchangeRecordRequest request) {
        Criteria criteria = Criteria.where("MallID")
                .is(request.getMallID()).and("Status").is(1);

        if(StringUtils.isNotEmpty(request.getSlcCardNo())){
            criteria.and("DestUserId").is(request.getSlcCardNo());
        }
        if(StringUtils.isNotEmpty(request.getMobile())){
            criteria.and("Mobile").is(request.getMobile());
        }

        if(StringUtils.isNotEmpty(request.getCardNo())){
            criteria.and("CardNo").is(request.getCardNo());
        }

        Criteria cri=null;
        if (request.getCreateTimeStart() != null) {
            cri=Criteria.where(DBConsts.CREATE_TIME).gte(request.getCreateTimeStart());
        }
        if (request.getCreateTimeEnd() != null) {
            if(cri==null){
                cri= Criteria.where(DBConsts.CREATE_TIME).lt(request.getCreateTimeEnd());
            }else{
                cri.lt(request.getCreateTimeEnd());
            }
        }
        if(cri!=null){
            criteria.andOperator(cri);
        }
        return criteria;
    }

    public BizResult exchangeRecordExport(ExchangeRecordRequest request)
    {
        Criteria criteria = getRecordCriteria(request);
        List<ExchangePointsRecord> recordList = exchangePointsRecordIRepository.query(criteria);
        var retRecords = new ArrayList<ExchangePointsRecordDto>();
        if(recordList.size()>0)
        {
            for (var record:recordList) {
                ExchangePointsRecordDto recordDto = new ExchangePointsRecordDto();
                recordDto.setExchangeNo(record.getExchangeNo());
                recordDto.setMobile(record.getMobile());
                recordDto.setCardNo(record.getCardNo());
                recordDto.setDestUserId(record.getDestUserId());
                recordDto.setOriginPoints(record.getOriginPoints());
                recordDto.setDestPoints(record.getDestPoints());
                recordDto.setStatus("");
                if(record.getStatus() == 0)
                    recordDto.setStatus("兑换中");
                else if(record.getStatus() == 1)
                    recordDto.setStatus("兑换成功");
                else
                    recordDto.setStatus("兑换失败");
                if(record.getCreateTime()!=null)
                    recordDto.setCreateTime(LocalDateTimeUtil.formatNormal(record.getCreateTime()));
                retRecords.add(recordDto);
            }
        }
        AddExportRequest addExportRequest = new AddExportRequest();
        addExportRequest.setUserID(getCurrUser().getId());
        addExportRequest.setUserName(getCurrUser().getName());
        addExportRequest.setMallID(request.getMallID());
        addExportRequest.setExportType(20076);
        addExportRequest.setFilterExp(JsonUtil.obj2String(request));
        addExportRequest.setGroupID(0L);
        commonUploadUtil.exportExcel(retRecords,addExportRequest,
                "积分兑换记录"+
                        DateTimeUtil.formatDateyyyyMMddHHmmss(DateTime.now()) + ".xlsx", ExcelUtil.XLSX,ExchangePointsRecordDto.class);
        return BizResultUtil.success();
    }



    public BizResult slcBindCardList(SLCBindCardListRequest request) {
        Criteria criteria = getCriteria(request);
        var result = xgllUserBindDataIRepository.getPage(request.getPageModel(),
                criteria,XGLLUserBindData.class,"CreateTime");
        return new BizResult(result);
    }

    private Criteria getCriteria(SLCBindCardListRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());

        if(StringUtils.isNotEmpty(request.getMobile())){
            criteria.and("Mobile").is(request.getMobile());
        }
        if(StringUtils.isNotEmpty(request.getCardNo())){
            criteria.and("CardNo").is(request.getCardNo());
        }
        if(StringUtils.isNotEmpty(request.getSlcCardNo())){
            criteria.and("XgllmemberNo").is(request.getSlcCardNo());
        }
        if(request.getStatus()!=null)
        {
            criteria.and("Status").is(request.getStatus().intValue());
        }
        if(request.getActiviteStatus()!=null)
        {
            criteria.and("ActivateStatus").is(request.getActiviteStatus().intValue());
        }
        Criteria cri=null;
        if (request.getBindTimeStart() != null) {
            cri=Criteria.where(DBConsts.CREATE_TIME).gte(request.getBindTimeStart());
        }
        if (request.getBindTimeEnd() != null) {
            if(cri==null){
                cri= Criteria.where(DBConsts.CREATE_TIME).lt(request.getBindTimeEnd());
            }else{
                cri.lt(request.getBindTimeEnd());
            }
        }
        if(cri!=null){
            criteria.andOperator(cri);
        }
        return criteria;
    }

    /**
     * 绑定数据导出
     * @param request
     * @return
     */
    public BizResult slcBindCardListExport(SLCBindCardListRequest request) {
        Criteria criteria = getCriteria(request);
        List<XGLLUserBindData> bindList = xgllUserBindDataIRepository.query(criteria);
        var retBinds = new ArrayList<SLCUserBindDataDto>();
        if(bindList.size()>0)
        {
            for (var bind:bindList) {
                SLCUserBindDataDto slcUserBindDataDto = new SLCUserBindDataDto();
                slcUserBindDataDto.setUserName(bind.getUserName());
                slcUserBindDataDto.setMobile(bind.getMobile());
                slcUserBindDataDto.setCardNo(bind.getCardNo());
                if(bind.getStatus() == null || bind.getStatus() == 0)
                    slcUserBindDataDto.setStatus("未绑定");
                else if(bind.getStatus() == 1)
                    slcUserBindDataDto.setStatus("已绑定");
                else
                    slcUserBindDataDto.setStatus("已解绑");
                if(bind.getActivateStatus() == null || bind.getActivateStatus() == 0)
                    slcUserBindDataDto.setActivateStatus("未激活");
                else if(bind.getActivateStatus() == 1)
                    slcUserBindDataDto.setActivateStatus("已激活");
                else
                    slcUserBindDataDto.setActivateStatus("已失效");

                slcUserBindDataDto.setRegisterSLC((bind.getRegisterSLC()!=null&&bind.getRegisterSLC())?"是":"否");
                slcUserBindDataDto.setXgllMemberNo(bind.getXgllMemberNo());
                slcUserBindDataDto.setXgllMemberTier(bind.getXgllMemberTier());
                slcUserBindDataDto.setIsGradeChange((bind.getGradeChange()!=null&&bind.getGradeChange())?"是":"否");
                slcUserBindDataDto.setFirstName(bind.getFirstName());
                slcUserBindDataDto.setLastName(bind.getLastName());
                if(bind.getCreateTime()!=null)
                    slcUserBindDataDto.setCreateTime(LocalDateTimeUtil.formatNormal(bind.getCreateTime()));
                retBinds.add(slcUserBindDataDto);
            }
        }
        AddExportRequest addExportRequest = new AddExportRequest();
        addExportRequest.setUserID(getCurrUser().getId());
        addExportRequest.setUserName(getCurrUser().getName());
        addExportRequest.setMallID(request.getMallID());
        addExportRequest.setExportType(20078);
        addExportRequest.setFilterExp(JsonUtil.obj2String(request));
        addExportRequest.setGroupID(0L);
        commonUploadUtil.exportExcel(retBinds,addExportRequest,
                "SLC会员卡绑定明细"+
                        DateTimeUtil.formatDateyyyyMMddHHmmss(DateTime.now()) + ".xlsx", ExcelUtil.XLSX,SLCUserBindDataDto.class);
        return BizResultUtil.success();
    }
}
