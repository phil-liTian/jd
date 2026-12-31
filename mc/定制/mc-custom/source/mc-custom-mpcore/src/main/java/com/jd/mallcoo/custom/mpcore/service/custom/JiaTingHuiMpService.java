package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.jiatinghui.*;
import com.jd.mallcoo.custom.mp.contract.request.jiatinghui.*;
import com.jd.mallcoo.custom.mp.contract.response.jiatinghui.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.jiatinghui.*;

import com.jd.mallcoo.custom.mp.contract.dto.xhj.IntegralDeductionCardRuleDto;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.IntegralDeductionRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.IntegralDeductionRuleDto;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.IntegralDeductionShopDto;
import com.jd.mallcoo.custom.mp.contract.dto.xinghe.point.IntegralDeductionGroupCardRuleDto;
import com.jd.mallcoo.custom.mp.contract.dto.xinghe.point.IntegralDeductionGroupRuleDto;
import com.jd.mallcoo.custom.mp.contract.request.xhj.IntegralDeductionRecordRequest;
import com.jd.mallcoo.custom.mp.contract.request.xhj.IntegralDeductionRuleRequest;
import com.jd.mallcoo.custom.mp.contract.request.xhj.RollbackIntegralByAdminRequest;
import com.jd.mallcoo.custom.mp.contract.request.xhj.SaveIntegralDeductionRuleRequest;
import com.jd.mallcoo.custom.mp.contract.request.xinghePoint.SaveIntegralDeductionGroupRuleRequest;
import com.jd.mallcoo.custom.mp.contract.request.xinghePoint.SaveIntegralDeductionMallRuleRequest;
import com.jd.mallcoo.custom.mp.contract.response.xhj.UpdateIntegralDeductionRuleResponse;
import com.jd.mallcoo.custom.mp.contract.response.xinghePoint.PointDeductionMallRuleDetail;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.mall.MallClient;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.ModifyVipBonusRevokeRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.OrderConciseOperateLogRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.xinghePoint.XHPointDeductionGroupRuleRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.xinghePoint.XHPointDeductionMallRuleRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.xinghePoint.XHPointDeductionRecordRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.JGHStoredValueCard;
import com.jd.mallcoo.custom.pojo.mongo.custom.xhj.IntegralDeductionCardRule;
import com.jd.mallcoo.custom.pojo.mongo.custom.xhj.IntegralDeductionShop;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghePoint.PointDeductionGroupCardRuleModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghePoint.XHPointDeductionGroupRule;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghePoint.XHPointDeductionMallRule;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghePoint.XHPointDeductionRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 */
@Service
public class JiaTingHuiMpService extends ServiceBase {

    @Autowired
    private JTHCouponRecordRepository couponRecordRepository;
    @Autowired
    private OrderConciseOperateLogRepository operateLogRepository;
    @Autowired
    private JTHCouponMappingConfigRepository couponMappingConfigRepository;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;


    /**
     * 获取配置列表
     */
    public Pager<GetCouponMappingInfoResponse> getCouponMappingList(GetCouponMappingInfoRequest request) {
        return couponMappingConfigRepository.qryCouponMappingConfigPage(request);
    }

    /**
     * 获取券映射配置详情
     */
    public GetCouponMappingInfoResponse getCouponMappingInfo(BaseIdRequest request) {
        //获取 商场会员卡级信息
        var result = new GetCouponMappingInfoResponse();
        if(request.getId() > 0){
            var rule = couponMappingConfigRepository.getConfigById(request.getId(), request.getMallID());
            if(rule == null){
                throw new BizException(0, "此配置信息不存在！");
            }
            result = ModelConverterUtil.toVo(rule, GetCouponMappingInfoResponse.class);
            return result;
        }
        return result;
    }

    /**
     * 修改配置状态
     */
    public Boolean updateCouponMappingStatus(StatusRequest request) {

        JTHCouponMappingConfig entity = JTHCouponMappingConfig.CreateEntity(JTHCouponMappingConfig.class);

        if (request.getStatus() == 1 || request.getStatus() == 2 || request.getStatus() == -1) {
            String msg = "上架";
            if(request.getStatus() == 2){
                msg = "下架";
            }
            entity.setStatus(request.getStatus());//上、下架
            if(request.getStatus() == -1){
                //删除
                msg = "删除";
                entity.setIsDel(true);
            }
            entity.setId(request.getId());
            JTHCouponMappingConfig dbEntity = couponMappingConfigRepository.queryById(request.getId());
            if (dbEntity == null) {
                throw new BizException(0, "此配置信息不存在！");
            }
            if(request.getStatus() == 1){
                //上架操作，需要验证是否有券ID 、 畅泊券ID 冲突
                var ruleList = couponMappingConfigRepository.checkCouponConfig(dbEntity);
                if(!CollectionUtils.isEmpty(ruleList)){
                    throw new BizException(0, "当前配置中券ID已存在！");
                }
            }
            defaualVal(entity);
            if (couponMappingConfigRepository.updateById(entity)) {

                var log1 = new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),"管理员操作状态: " + msg );
                operateLogRepository.save(request.getMallID(), dbEntity.getConfigNo(), JTHCouponMappingConfig.class.getName(), log1);

                return true;
            }
            throw new BizException(0, "操作失败！");
        }
        throw new BizException(0, "此操作不存在！");
    }


    /**
     * 新增，编辑券映射
     */
    public Boolean saveCouponMappingInfo(SaveCouponMappingInfoRequest request) {
        //检查商户规则是否冲突
        if(StringUtils.isEmpty(request.getRefRuleID())){
            throw new BizException(0, "配置第三方券不能为空");
        }
        try
        {
            JTHCouponMappingConfig entity = JTHCouponMappingConfig.CreateEntity(JTHCouponMappingConfig.class);
            BeanUtils.copyProperties(request, entity);
            entity.setMallid(request.getMallID());
            defaualVal(entity);

            if(request.getId() > 0){
                var dbEntity = couponMappingConfigRepository.queryById(request.getId());
                if(dbEntity == null){
                    throw new BizException(0, "未找到当前券配置信息");
                }
            }else{
                var configNo = autoIncrementedStringRepository.getNextCode("No"+request.getMallID(), request.getMallID(), JTHCouponMappingConfig.class.getName(),
                        "ConfigNo", "00000");
               entity.setConfigNo(configNo);
            }
            var log1 = new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),
                    String.format("管理员保存第三方券信息: %s_%s", request.getRefRuleID(), request.getRefName()));
            operateLogRepository.save(request.getMallID(), entity.getConfigNo(), JTHCouponMappingConfig.class.getName(), log1);

            var nEntity  = couponMappingConfigRepository.saveEntity(entity);
            //修改操作
            if (nEntity == null ) {
                throw new BizException(0, "操作失败，请稍后重试！");
            }
            return true;
        }
        catch (Exception ex)
        {
            throw new BizException(0, ex.getMessage());
        }
    }

    /**
     * 查询配置操作日志
     */
    public List<OperateLogDto> getCouponMappingLogs(IdRequest request) {

        var orderByID = couponMappingConfigRepository.queryById(request.getId());
        if (orderByID == null) {
            throw new BizException(0, "配置不存在");
        }
        Criteria logWhere = Criteria.where(DBConsts.MAll_ID).is(orderByID.getMallid()).and("SourceTable").is(JTHCouponMappingConfig.class.getName()).and("SourceNo").is(orderByID.getConfigNo());
        var logList = operateLogRepository.query(new Query(logWhere), q->q.with(Sort.by(Sort.Direction.ASC, DBConsts.ID)));
        return ModelConverterUtil.toVos(logList, OperateLogDto.class);

    }

    /**
     * 获取券记录列表
     */
    public Pager<GetCouponRecordResponse> getCouponRecordList(GetCouponRecordRequest request) {
        Pager<GetCouponRecordResponse> pageInfo = couponRecordRepository.qryCouponRecordPage(request);
        return pageInfo;
    }

    /**
     * 查询券记录操作日志
     */
    public List<OperateLogDto> getCouponRecordLogs(IdRequest request) {
        var orderByID = couponRecordRepository.queryById(request.getId());
        if (orderByID == null) {
            throw new BizException(0, "券记录不存在");
        }
        Criteria logWhere = Criteria.where(DBConsts.MAll_ID).is(orderByID.getMallid()).and("SourceTable").is(JTHSendCouponRecord.class.getName()).and("SourceNo").is(orderByID.getRecordNo());
        var logList = operateLogRepository.query(new Query(logWhere), q->q.with(Sort.by(Sort.Direction.ASC, DBConsts.ID)));
        return ModelConverterUtil.toVos(logList, OperateLogDto.class);

    }

}
