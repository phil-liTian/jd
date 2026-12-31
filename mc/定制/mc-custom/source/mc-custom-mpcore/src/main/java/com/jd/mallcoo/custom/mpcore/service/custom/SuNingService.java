package com.jd.mallcoo.custom.mpcore.service.custom;
import cn.hutool.core.date.LocalDateTimeUtil;
import com.google.common.collect.Maps;

import com.jd.mallcoo.auto.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.base.ChangeStatusRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.suning.MemberTradeRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.suning.RecordOpLogDto;
import com.jd.mallcoo.custom.mp.contract.dto.suning.StackingCouponConfigDto;
import com.jd.mallcoo.custom.mp.contract.request.suning.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.IRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.suning.MemberTradeRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.suning.RecordOpLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.suning.StackingCouponConfig;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.temporal.ChronoUnit;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @author : penghaiqing3
 * @date : 2024/6/11 10:39
 * @desc : 苏宁
 */
@Service
public class SuNingService extends ServiceBase {

    @Autowired
    private IRepository<StackingCouponConfig> stackingCouponConfigRepository;
    @Autowired
    private IRepository<MemberTradeRecord> memberTradeRecordIRepository;
    @Autowired
    private IRepository<RecordOpLog> recordOpLogIRepository;

    /**
     * 叠加券列表
     * @param request
     * @return
     */
    public Pager<StackingCouponConfigDto> getStackingCouponConfigList(GetStackingCouponConfigListRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        if (StringUtils.isNotBlank(request.getCouponName())) {
            criteria.and("couponName").is(request.getCouponName());
        }
        if (StringUtils.isNotBlank(request.getRuleId())) {
            criteria.and("ruleID").is(request.getRuleId());
        }
        if (StringUtils.isNotBlank(request.getRuleNo())) {
            criteria.and("ruleNo").is(request.getRuleNo());
        }
        if (request.getStatus() != null) {
            criteria.and("canStack").is(request.getStatus()==1?true:false);
        }

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.UPDATE_TIME));
        return stackingCouponConfigRepository.getPage(request.getPageIndex(), request.getPageSize(), criteria, StackingCouponConfigDto.class, sortFunction, null);
    }

    /**
     * 保存券叠加配置
     * @param request
     * @return
     */
    public BizResult saveStackingCouponConfig(SaveStackingCouponConfigRequest request) {
        // 判断是否存在相同的模板
        if(request.getId() == 0)
            request.setId(0L);
        Criteria ex_criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                .and("ruleID").is(request.getRuleID()).and(DBConsts.ID).ne(request.getId())
                .and(DBConsts.BIZSTATUS).is(1);
        ex_criteria.orOperator(Criteria.where("periodType").is(true),
                Criteria.where("periodType").is(false)
                        .and("startTime").lt(LocalDateTime.now())
                        .and("endTime").gt(LocalDateTime.now()));
        Boolean rule_exist = stackingCouponConfigRepository.exist(ex_criteria);
        if(rule_exist)
            return BizResultUtil.fail(String.format("券模板规则'%s'已配置过,请勿重复配置",request.getCouponName()));

        StackingCouponConfig stackingCouponConfig = new StackingCouponConfig();
        if(request.getId()>0)
        {
            stackingCouponConfig = stackingCouponConfigRepository.queryOne(Criteria.where(DBConsts.ID).is(request.getId())
                    .and(DBConsts.MAll_ID).is(request.getMallID()));
            if(stackingCouponConfig == null)
                return BizResultUtil.fail("编辑的配置不存在");
            stackingCouponConfig = stackingCouponConfig.CreateEntity();
        }
        stackingCouponConfig.setRuleID(request.getRuleID());
        stackingCouponConfig.setRuleNo(request.getRuleNo());
        stackingCouponConfig.setType(request.getType());
        stackingCouponConfig.setTypeName(request.getTypeName());
        stackingCouponConfig.setCouponName(request.getCouponName());
        stackingCouponConfig.setSubName(request.getSubName());
        stackingCouponConfig.setMallOrShopName(request.getMallOrShopName());
        stackingCouponConfig.setStackableNum(request.getStackableNum());
        stackingCouponConfig.setPeriodType(request.getPeriodType());
        if(request.getPeriodType()){
            request.setStartTime(null);
            request.setEndTime(null);
        }
        stackingCouponConfig.setStartTime(request.getStartTime());
        stackingCouponConfig.setEndTime(request.getEndTime());
        stackingCouponConfig.setCanStack(request.getCanStack());
        stackingCouponConfig.setMallid(request.getMallID());
        defaualVal(stackingCouponConfig);
        stackingCouponConfigRepository.saveEntity(stackingCouponConfig);
        return BizResultUtil.success();
    }

    public StackingCouponConfigDto getStackingCouponConfig(IdRequest request) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                .and(DBConsts.ID).is(request.getId());
        StackingCouponConfig stackingCouponConfig = stackingCouponConfigRepository.queryOne(criteria);
        return ModelConverterUtil.toVo(stackingCouponConfig,StackingCouponConfigDto.class);
    }

    public BizResult changeStackingCouponConfigStatus(ChangeStatusRequest request) {
        var setting = stackingCouponConfigRepository.queryById(request.getId());
        if(setting == null)
            return BizResultUtil.fail("修改的配置无效");
        if(setting.getMallid().longValue()!=request.getMallID().longValue())
        {
            return BizResultUtil.fail("修改的配置无效");
        }
        if(request.getStatus() == 1)
        {
            Criteria ex_criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                    .and("ruleID").is(setting.getRuleID()).and(DBConsts.ID).ne(request.getId())
                    .and(DBConsts.BIZSTATUS).is(1);
            ex_criteria.orOperator(Criteria.where("periodType").is(true),
                    Criteria.where("periodType").is(false)
                            .and("startTime").lt(LocalDateTime.now())
                            .and("endTime").gt(LocalDateTime.now()));
            Boolean rule_exist = stackingCouponConfigRepository.exist(ex_criteria);
            if(rule_exist){
                return BizResultUtil.fail(String.format("存在券模板规则'%s'生效中,启用失败",setting.getCouponName()));
            }
        }


        setting = setting.CreateEntity();
        if(request.getStatus() == -1)
        {
            setting.setIsDel(true);
        }
        else if(request.getStatus() == 0||request.getStatus()==1){
            setting.setBizStatus(request.getStatus());
        }
        else{
            return BizResultUtil.fail("无效的操作");
        }
        defaualVal(setting);
        stackingCouponConfigRepository.updateById(setting);
        return BizResultUtil.success();
    }

    /**
     * 查询消费记录
     * @param request
     * @return
     */
    public Pager<MemberTradeRecordDto> getMemberTradeRecordList(GetMemberTradeRecordListRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        if (StringUtils.isNotBlank(request.getMobile())) {
            criteria.and("mobile").is(request.getMobile());
        }

        if (request.getStartTime() != null && request.getEndTime()!=null) {
            criteria.and("tradeTime").gte(request.getStartTime())
                    .lt(request.getEndTime());
        }
        else {
            criteria.and("tradeTime").gte(LocalDateTime.now().plusMonths(-1))
                    .lt(LocalDateTime.now());
        }

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.UPDATE_TIME));
        return memberTradeRecordIRepository.getPage(request.getPageIndex(), request.getPageSize(), criteria, MemberTradeRecordDto.class, sortFunction, null);
    }

    /**
     * 设置订单直接可退或不可退
     * @param request
     * @return
     */
    public BizResult setDirectRefund(SetDirectRefundRequest request) {
        MemberTradeRecord memberTradeRecord = memberTradeRecordIRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                .and(DBConsts.ID).is(request.getId()));
        if(memberTradeRecord == null)
            return BizResultUtil.fail("操作的单据无效");

        // 记录日志
        RecordOpLog recordOpLog = new RecordOpLog();
        recordOpLog.setRefId(memberTradeRecord.getRecordNo());
        recordOpLog.setRefTable("MemberTradeRecord");
        recordOpLog.setOpTime(LocalDateTime.now());
        String tips = String.format("%s 设置当前订单‘%s’", getCurrUser().getName(), (request.getDirect() ? "可直接退" : "不可直接退"));
        if(StringUtils.isNotBlank(request.getReason()))
        {
            tips = String.format("%s 设置当前订单‘%s’,原因：%s", getCurrUser().getName(), (request.getDirect() ? "可直接退" : "不可直接退"),request.getReason());
        }
        recordOpLog.setOpMsg(tips);
        recordOpLog.setMallid(memberTradeRecord.getMallid());
        recordOpLog.setDel(false);
        recordOpLog.setCreateTime(LocalDateTime.now());
        recordOpLog.setUpdateTime(LocalDateTime.now());
        recordOpLogIRepository.saveEntity(recordOpLog);
        memberTradeRecord = memberTradeRecord.CreateEntity();
        memberTradeRecord.setCanDirectRefund(request.getDirect());
        memberTradeRecord.setReason(request.getReason());
        memberTradeRecordIRepository.updateById(memberTradeRecord);
        return BizResultUtil.success();
    }

    public BizResult<List<RecordOpLogDto>> recordOpLogs(RecordOpLogRequest request) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                .and("refTable").is("MemberTradeRecord")
                .and("refId").is(request.getRefId());
        List<RecordOpLog> opLogs = recordOpLogIRepository.query(criteria);
        List<RecordOpLogDto> opLogDtos = new ArrayList<>();
        if(opLogs!=null)
            opLogDtos = opLogs.stream().map(e->new RecordOpLogDto(e.getOpMsg(),e.getOpTime()))
                    .collect(Collectors.toList());
        return BizResultUtil.success(opLogDtos);
    }
}
