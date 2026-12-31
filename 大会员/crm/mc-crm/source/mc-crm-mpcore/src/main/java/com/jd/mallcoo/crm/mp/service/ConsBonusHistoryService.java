package com.jd.mallcoo.crm.mp.service;

import cn.hutool.core.collection.CollUtil;
import com.google.common.base.Joiner;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.common.utils.ResultVOUtil;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.ExportStatusEnum;
import com.jd.mallcoo.crm.enums.ExportTaskTypeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.client.CrmServiceApi;
import com.jd.mallcoo.crm.mp.contract.request.DiscardConsBonusHistoryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.contract.response.dto.ReturnConsumePayDTO;
import com.jd.mallcoo.crm.mp.desensitize.DesensitizeCheckUtils;
import com.jd.mallcoo.crm.mp.domain.ConsBonusHistoryDetail;
import com.jd.mallcoo.crm.mp.domain.ConsBonusHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.ConsBonusHistoryWrapper;
import com.jd.mallcoo.crm.mp.es.context.ConsBonusHistoryRepoContext;
import com.jd.mallcoo.crm.mp.objmapping.ConsBonusHistoryMapping;
import com.jd.mallcoo.crm.mp.querylimit.QueryLimitCheckUtils;
import com.jd.mallcoo.crm.mp.querylimit.QueryTimeLimit;
import com.jd.mallcoo.crm.mp.querylimit.QueryTimeLimitCategoryEnum;
import com.jd.mallcoo.crm.mp.querylimit.QueryTimeLimitTypeEnum;
import com.jd.mallcoo.crm.mp.repository.*;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-16
 */
@Service
public class ConsBonusHistoryService {

    @Autowired
    private ConsBonusHistoryService self;

    @Resource
    private ConsBonusHistoryRepository consBonusHistoryRepository;

    @Resource
    private BusinessPoolRepository businessPoolRepository;

    @Resource
    private UserRepository userRepository;

    @Resource
    private UserInfoRepository userInfoRepository;

    @Resource
    private MemberRepository memberRepository;

    @Resource
    private ConsumeSkuRepository consumeSkuRepository;

    @Resource
    private ConsumePromotionRepository consumePromotionRepository;

    @Resource
    private ConsumePayRepository consumePayRepository;

    @Resource
    private ReturnConsumePayRepository returnConsumePayRepository;

    @Resource
    private ConsumeRepository consumeRepository;

    @Resource
    private ReturnBonusHistoryRepository returnBonusHistoryRepository;

    @Resource
    private MemberCardConfigRepository memberCardConfigRepository;
    @Resource
    private OrganizeRepository organizeRepository;
    @Resource
    private ExportTaskMpRepository exportTaskMpRepository;
    @Resource
    private ProjectRepository projectRepository;
    @Autowired
    private BonusHistoryUserRepository bonusHistoryUserRepository;
    @Autowired
    private BonusRepository bonusRepository;
    @Autowired
    private CrmServiceApi crmServiceApi;
    @Autowired
    private ConsBonusHistoryRepoContext consBonusHistoryRepoContext;

    /**
     * 分页查询消费积分记录
     *
     * @param param 查询参数
     * @return
     */
    @QueryTimeLimit(type = QueryTimeLimitTypeEnum.CONSUME_RECORD, fieldNames = {"tradeTimeStart", "tradeTimeEnd"})
    public Page<ConsBonusHistoryWrapper> getWrapperPage(ConsBonusHistoryPageQueryParam param) {
        ConsBonusHistoryRepository consBonusHistoryRepo = consBonusHistoryRepoContext.getInstance(param);
        List<ConsBonusHistoryWrapper> list = new ArrayList<>();

        long totalCount = consBonusHistoryRepo.selectWrapperCount(param);
        if (totalCount > 0) {
            list = consBonusHistoryRepo.selectWrapperList(param);
            // 填充会员池名称、积分池名称
            List<Long> businessPoolIds = new ArrayList<>();
            List<Long> cardTypeIds = new ArrayList<>();
            list.stream().forEach(t -> {
                businessPoolIds.add(t.getMemberPoolId());
                businessPoolIds.add(t.getBonusPoolId());
                cardTypeIds.add(t.getCardTypeId());
            });
            List<Long> distinctIds = businessPoolIds.stream().distinct().collect(Collectors.toList());
            List<BusinessPool> businessPools = businessPoolRepository.selectByIds(distinctIds);
            Map<Long, String> map = businessPools.stream().collect(Collectors.toMap(BusinessPool::getId, BusinessPool::getName));

            //填充订单总金额
            for (ConsBonusHistoryWrapper consBonusHistoryWrapper : list) {
                Consume consume = consumeRepository.selectByProjectIdTradeId(consBonusHistoryWrapper.getProjectId(), consBonusHistoryWrapper.getTradeId());
                consBonusHistoryWrapper.setTotalAmount(consume.getTotalAmount());
            }

            List<MemberCardConfig> memberCardConfigs = memberCardConfigRepository.selectListByIds(cardTypeIds.stream().distinct().collect(Collectors.toList()));
            Map<Long, String> memberCardConfigMap = memberCardConfigs.stream().collect(Collectors.toMap(MemberCardConfig::getId, MemberCardConfig::getTitle));

            list.stream().forEach(t -> {
                t.setMemberPoolName(map.get(t.getMemberPoolId()));
                t.setBonusPoolName(map.get(t.getBonusPoolId()));
                t.setCardTypeTitle(memberCardConfigMap.get(t.getCardTypeId()));
            });
        }

        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }

    /**
     * 查询消费积分记录详情
     *
     * @param id 消费积分记录id
     * @return
     */
    public ConsBonusHistoryDetail getDetail(Long id) {
        ConsBonusHistory consBonusHistory = consBonusHistoryRepository.selectById(id);
        if (consBonusHistory == null || !consBonusHistory.getBizStatus().equals(BizStatusEnum.NORMAL.getCode())) {
            throw new BizException(MpBizCodeEnum.CONS_BONUS_HISTORY_NOT_EXISTS);
        }

        User user = userRepository.selectById(consBonusHistory.getUserId());
        if (user == null || user.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.USER_NOT_EXISTS);
        }
        Member member = memberRepository.selectById(consBonusHistory.getMemberId());
        if (member == null || member.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.MEMBER_NOT_EXISTS);
        }
        UserInfo userInfo = userInfoRepository.getUserInfoByUserId(consBonusHistory.getUserId());
        if (userInfo == null) {
            throw new BizException(MpBizCodeEnum.USER_INFO_NOT_EXISTS);
        }
        MemberCardConfig memberCardConfig = memberCardConfigRepository.selectById(consBonusHistory.getCardTypeId());

        List<ConsumeSku> consumeSkus = consumeSkuRepository.selectByProjectIdTradeId(consBonusHistory.getGroupId(), consBonusHistory.getProjectId(), consBonusHistory.getTradeId());
        List<ConsumePromotion> consumePromotions = consumePromotionRepository.selectByProjectIdTradeId(consBonusHistory.getGroupId(), consBonusHistory.getProjectId(), consBonusHistory.getTradeId());
        List<ConsumePay> consumePays = consumePayRepository.selectByProjectIdTradeId(consBonusHistory.getGroupId(), consBonusHistory.getProjectId(), consBonusHistory.getTradeId());
        Consume consume = consumeRepository.selectByProjectIdTradeId(consBonusHistory.getProjectId(), consBonusHistory.getTradeId());
        List<ReturnBonusHistory> returnBonusHistories = returnBonusHistoryRepository.selectListByConsBonusHistoryId(consBonusHistory.getGroupId(), consBonusHistory.getId());

        //获取退货推积分支付方式集合
        List<ReturnConsumePay> returnConsumePays = new ArrayList<>();
        if(returnBonusHistories!=null && returnBonusHistories.size()>0) {
            List<Long> returnBonustHistoryIds = returnBonusHistories.stream().map(x -> x.getId()).distinct().collect(Collectors.toList());
            if (returnBonustHistoryIds.size() > 0) {
                returnConsumePays = returnConsumePayRepository.selectByHistoryIds(consBonusHistory.getGroupId(), consBonusHistory.getProjectId(), returnBonustHistoryIds);
            }
        }

        ConsBonusHistoryDetail detail = ConsBonusHistoryMapping.INSTANCE.toDetail(consBonusHistory);
        detail.setCurrentCardTypeId(member.getMemberCardConfigId());
        detail.setCurrentCardTitle(member.getTitle());
        detail.setCardTitle(memberCardConfig == null ? null : memberCardConfig.getTitle());
        detail.setNickName(user.getNickName());
        detail.setUserName(userInfo.getUserName());
        detail.setConsumeSkus(consumeSkus);
        detail.setConsumePromotions(consumePromotions);
        detail.setConsumePays(consumePays);
        detail.setConsumePhotoList(consume == null ? new ArrayList<>() : consume.getConsumePhotoList());
        detail.setReturnBonusHistories(returnBonusHistories);
        detail.setReturnConsumePays(returnConsumePays);

        return detail;
    }

    public boolean ExportConsBonusHistoryList(ConsBonusHistoryPageQueryParam param) {
        Organize organize = organizeRepository.selectById(param.getGroupId());
        if (organize == null) {
            throw new BizException(MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getCode(), MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getDesc());
        }
        Project project = new Project();
        if (param.getProjectId() != null && param.getProjectId() != 0L) {
            project = projectRepository.selectById(param.getProjectId());
            if (project == null) {
                throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS.getCode(), MpBizCodeEnum.PROJECT_NOT_EXISTS.getDesc());
            }
        }
        StringBuilder sqlBuilder = new StringBuilder();
        if (param.getProjectId() != null && param.getProjectId() != 0L) {
            sqlBuilder.append(MessageFormat.format(" and ch.project_id={0}", param.getProjectId().toString()));
        }
        if (StringUtils.isNotEmpty(param.getMobile())) {
            sqlBuilder.append(MessageFormat.format(" and ch.mobile=''{0}''", param.getMobile()));
        }
        if (param.getMemberPoolId() != null) {
            sqlBuilder.append(MessageFormat.format(" and ch.member_pool_id={0}", param.getMemberPoolId().toString()));
        }
        if (param.getBonusPoolId() != null) {
            sqlBuilder.append(MessageFormat.format(" and ch.bonus_pool_id={0}", param.getBonusPoolId().toString()));
        }
        if (param.getUserId() != null) {
            sqlBuilder.append(MessageFormat.format(" and ch.user_id={0}", param.getUserId().toString()));
        }
        if (param.getMemberId() != null) {
            sqlBuilder.append(MessageFormat.format(" and ch.member_id={0}", param.getMemberId().toString()));
        }
        if (param.getCardTypeId() != null) {
            sqlBuilder.append(MessageFormat.format(" and ch.card_type_id={0}", param.getCardTypeId().toString()));
        }
        if (CollUtil.isNotEmpty(param.getShopIds())) {
            sqlBuilder.append(MessageFormat.format(" and ch.shop_id in ({0})", Joiner.on(",").join(param.getShopIds())));
        }
        if (param.getConsBonusOrigin() != null) {
            sqlBuilder.append(MessageFormat.format(" and ch.cons_bonus_origin={0}", param.getConsBonusOrigin().toString()));
        }
        if (StringUtils.isNotEmpty(param.getCardNo())) {
            sqlBuilder.append(MessageFormat.format(" and ch.card_no=''{0}''", param.getCardNo()));
        }
        if (QueryLimitCheckUtils.isQueryLimit(null, QueryTimeLimitTypeEnum.CONSUME_RECORD)) {
            LocalDateTime queryTimeStart = QueryLimitCheckUtils.getQueryTime(null, QueryTimeLimitCategoryEnum.EXPORT, 0);
            LocalDateTime queryTimeEnd = QueryLimitCheckUtils.getQueryTime(null, QueryTimeLimitCategoryEnum.EXPORT, 1);
            if(queryTimeStart!=null) {
                //表示有导出数据控制
                if (param.getTradeTimeStart() != null) {
                    if(queryTimeStart.isAfter(param.getTradeTimeStart())) {
                        sqlBuilder.append(MessageFormat.format(" and ch.trade_time>=''{0}''", queryTimeStart));
                    }else {
                        sqlBuilder.append(MessageFormat.format(" and ch.trade_time>=''{0}''", param.getTradeTimeStart()));
                    }
                }

                if (param.getTradeTimeEnd() != null) {
                    if(queryTimeEnd.isBefore(param.getTradeTimeEnd())) {
                        sqlBuilder.append(MessageFormat.format(" and ch.trade_time<''{0}''", queryTimeEnd));
                    }
                    else {
                        sqlBuilder.append(MessageFormat.format(" and ch.trade_time<''{0}''", param.getTradeTimeEnd()));
                    }
                }
            }
            else{
                //表示获取到的queryTimeStart是null，则走入参的时间筛选
                if (param.getTradeTimeStart() != null) {
                    sqlBuilder.append(MessageFormat.format(" and ch.trade_time>=''{0}''", param.getTradeTimeStart()));
                }
                if (param.getTradeTimeEnd() != null) {
                    sqlBuilder.append(MessageFormat.format(" and ch.trade_time<''{0}''", param.getTradeTimeEnd()));
                }
            }
        } else {
            //表示没有限制，则走入参的时间筛选
            if (param.getTradeTimeStart() != null) {
                sqlBuilder.append(MessageFormat.format(" and ch.trade_time>=''{0}''", param.getTradeTimeStart()));
            }
            if (param.getTradeTimeEnd() != null) {
                sqlBuilder.append(MessageFormat.format(" and ch.trade_time<''{0}''", param.getTradeTimeEnd()));
            }
        }
        if (param.getCreateTimeStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and ch.create_time>=''{0}''", param.getCreateTimeStart()));
        }
        if (param.getCreateTimeEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and ch.create_time<''{0}''", param.getCreateTimeEnd()));
        }
        if (param.getAmountStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and ch.amount>={0}", param.getAmountStart().toString()));
        }
        if (param.getAmountEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and ch.amount<={0}", param.getAmountEnd().toString()));
        }
        //if (param.getPayType() != null && param.getPayType() > 0) {
        //    sqlBuilder.append(MessageFormat.format(" and cp.pay_type={0}", param.getPayType()));
        //}
        if (param.getDiscardStatus() != null) {
            sqlBuilder.append(MessageFormat.format(" and ch.discard_status={0}", param.getDiscardStatus()));
        }
        if (param.getAuditStatus() != null) {
            sqlBuilder.append(MessageFormat.format(" and ch.audit_status={0}", param.getAuditStatus()));
        }
        if (StringUtils.isNotEmpty(param.getTradeSerialNo())) {
            sqlBuilder.append(MessageFormat.format(" and ch.trade_serial_no=''{0}''", param.getTradeSerialNo()));
        }

        ExportTask task = new ExportTask();
        task.setExportStatus(ExportStatusEnum.WAIT.getCode());
        task.setSqlWhere(sqlBuilder.toString());
        task.setGroupId(param.getGroupId());
        task.setProjectId(param.getProjectId());
        if (param.getProjectId() != null && param.getProjectId() != 0L) {
            task.setTaskType(ExportTaskTypeEnum.CONSBONUSHISTORYLISTPROJECT.getCode());
            task.setTaskName(ExportTaskTypeEnum.CONSBONUSHISTORYLISTPROJECT.getDesc());
            task.setExportDataSource(MessageFormat.format("{0}-{1}", organize.getName(), project.getPjName()));
        } else {
            task.setTaskType(ExportTaskTypeEnum.CONSBONUSHISTORYLISTGROUP.getCode());
            task.setTaskName(ExportTaskTypeEnum.CONSBONUSHISTORYLISTGROUP.getDesc());
            task.setExportDataSource(organize.getName());
        }
        task.setPageSize(2000);
        task.setExportCount(param.getPageSize());
        task.setBizStatus(BizStatusEnum.NORMAL.getCode());
        task.setTaskCreateTime(LocalDateTime.now());
        task.setDataControl(DesensitizeCheckUtils.getDataControl());
        return exportTaskMpRepository.insert(task);
    }

    /**
     * 消费积分作废
     *
     * @param request
     * @return
     */
    public boolean discard(DiscardConsBonusHistoryRequest request) {
        com.jd.mallcoo.crm.contract.request.DiscardConsBonusHistoryRequest serviceRequest =
                new com.jd.mallcoo.crm.contract.request.DiscardConsBonusHistoryRequest();
        serviceRequest.setId(request.getId());
        serviceRequest.setMemberCardConfigId(request.getMemberCardConfigId());
        serviceRequest.setDiscardRemark(request.getDiscardRemark());

        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        serviceRequest.setOperatorId(currentUser.getId());
        serviceRequest.setOperatorName(currentUser.getName());

        ResultVO<BizResult> resultVO = crmServiceApi.consumeDiscard(serviceRequest);
        ResultVOUtil.checkResultVO(resultVO);
        return true;
    }

    /**
     * 通过消费积分记录Id查询消费
     *
     * @param consBonusHistoryId
     * @return
     */
    public Consume getConsumeById(Long consBonusHistoryId) {
        ConsBonusHistory consBonusHistory = consBonusHistoryRepository.selectById(consBonusHistoryId);
        if (consBonusHistory == null || consBonusHistory.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
            throw new BizException(MpBizCodeEnum.CONS_BONUS_HISTORY_NOT_EXISTS);
        }

        return consumeRepository.selectByProjectIdTradeId(consBonusHistory.getProjectId(), consBonusHistory.getTradeId());
    }
}
