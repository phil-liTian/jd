package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.code.api.ConsumeCodeEnum;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.contract.response.dto.ReturnConsumeDTO;
import com.jd.mallcoo.crm.enums.*;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.business.MemberBizService;
import com.jd.mallcoo.crm.mp.client.CrmServiceApi;
import com.jd.mallcoo.crm.mp.contract.request.ReturnConsumeRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.ConsBonusHistoryDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.contract.response.dto.ReturnBonusProcessDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.ReturnConsumeStatusDTO;
import com.jd.mallcoo.crm.mp.desensitize.DesensitizeCheckUtils;
import com.jd.mallcoo.crm.mp.domain.MemberSimple;
import com.jd.mallcoo.crm.mp.domain.ReturnBonusHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.ReturnBonusHistoryWrapper;
import com.jd.mallcoo.crm.mp.objmapping.ConsBonusHistoryMapping;
import com.jd.mallcoo.crm.mp.objmapping.MemberMapping;
import com.jd.mallcoo.crm.mp.objmapping.ReturnBonusHistoryMapping;
import com.jd.mallcoo.crm.mp.repository.*;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.Optional;
import java.util.stream.Collectors;
import java.util.stream.Stream;

/**
 * 退货退积分服务
 *
 * @author YUANCHENGMAN
 * @date 2020-09-18
 */
@Service
public class ReturnBonusHistoryService {

    @Resource
    private ReturnBonusHistoryRepository returnBonusHistoryRepository;

    @Resource
    private ConsBonusHistoryRepository consBonusHistoryRepository;

    @Resource
    private MemberBizService memberBizService;

    @Resource
    private MemberCardConfigRepository memberCardConfigRepository;

    @Resource
    private CrmServiceApi crmServiceApi;
    @Resource
    private OrganizeRepository organizeRepository;
    @Resource
    private ProjectRepository projectRepository;
    @Resource
    private ExportTaskMpRepository exportTaskMpRepository;

    /**
     * 分页查询退货退积分记录
     *
     * @param param 查询参数
     * @return
     */
    public Page<ReturnBonusHistoryWrapper> getPage(ReturnBonusHistoryPageQueryParam param) {
        long totalCount = returnBonusHistoryRepository.selectCountByGroupIdProjectId(param);
        List<ReturnBonusHistoryWrapper> list = new ArrayList<>();
        if (totalCount > 0) {
            list = returnBonusHistoryRepository.selectPageByGroupIdProjectId(param);
            if (!CollectionUtils.isEmpty(list)) {
                List<Long> cardTypeIds = list.stream().filter(f -> f.getCardTypeId().longValue() > 0).map(m -> m.getCardTypeId()).distinct().collect(Collectors.toList());
                if (!CollectionUtils.isEmpty(cardTypeIds)) {
                    List<MemberCardConfig> memberCardConfigs = memberCardConfigRepository.selectListByIds(cardTypeIds);
                    Map<Long, String> memberCardConfigMap = memberCardConfigs.stream().collect(Collectors.toMap(MemberCardConfig::getId, MemberCardConfig::getTitle));

                    list.stream().forEach(t -> {
                        if (memberCardConfigMap.containsKey(t.getCardTypeId())) {
                            t.setCardTypeTitle(memberCardConfigMap.get(t.getCardTypeId()));
                        }
                    });
                }
            }
        }

        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }

    /**
     * 退货退积分
     *
     * @param request 参数
     * @return
     */
    public BizResult<ReturnConsumeStatusDTO> returnConsume(ReturnConsumeRequest request) {
        ConsBonusHistory consBonusHistory = consBonusHistoryRepository.selectById(request.getConsBonusHistoryId());
        if (consBonusHistory == null || !consBonusHistory.getBizStatus().equals(BizStatusEnum.NORMAL.getCode())) {
            throw new BizException(MpBizCodeEnum.CONS_BONUS_HISTORY_NOT_EXISTS);
        }

        // 调用api完成退货退积分
        com.jd.mallcoo.crm.contract.request.ReturnConsumeRequest apiRequest = new com.jd.mallcoo.crm.contract.request.ReturnConsumeRequest();
        apiRequest.userId = consBonusHistory.getUserId();
        apiRequest.projectId = consBonusHistory.getProjectId();
        apiRequest.consumeBonusHistoryId = request.getConsBonusHistoryId();
        apiRequest.returnAmount = request.getReturnAmount();
        apiRequest.bonusAmountDifference = request.getReturnAmountDifference();
        apiRequest.isAmountDifference = request.getIsAmountDifference().equals(1);
        apiRequest.currentReturnId = consBonusHistory.getCurrentReturnId();
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        apiRequest.updator = currentUser.getName();
        apiRequest.updatorId = currentUser.getId();
        apiRequest.remark = request.getRemark();

        ResultVO<BizResult<ReturnConsumeDTO>> bizResultResult = crmServiceApi.returnConsume(apiRequest);
        if (bizResultResult.code != 1) {
            throw new BizException(bizResultResult.code, bizResultResult.msg);
        }

        BizResult<ReturnConsumeDTO> result = bizResultResult.data;
        if (result.getData() == null) {
            return new BizResult<>(result.getBizCode(), result.getMsg());
        }

        ReturnConsumeStatusDTO dto = ReturnBonusHistoryMapping.INSTANCE.toReturnConsumeStatusDTO(result.getData());
        dto.setCode(result.getBizCode());

        if (result.getBizCode() != 1) {
            // 补差价
            if (result.getBizCode() == ConsumeCodeEnum.NEED_DIFFERENCE.getCode()) {
                return new BizResult<>(dto);
            }

            return new BizResult<>(result.getBizCode(), result.getMsg());
        }

        if (dto.getBonusSyncState() == 3) {
            return new BizResult<>(CodeEnum.Fail.getCode(), dto.getBonusErrMsg());
        }

        return new BizResult(dto);
    }

    /**
     * 查询退货退积分步骤
     *
     * @param consBonusHistoryId 消费积分记录id
     * @param currentReturnId    当前退单id
     * @return
     */
    public BizResult<ReturnBonusProcessDTO> getReturnBonusProcess(Long consBonusHistoryId, Long currentReturnId) {
        ConsBonusHistory consBonusHistory = consBonusHistoryRepository.selectById(consBonusHistoryId);
        if (consBonusHistory == null || !consBonusHistory.getBizStatus().equals(BizStatusEnum.NORMAL.getCode())) {
            return new BizResult(MpBizCodeEnum.CONS_BONUS_HISTORY_NOT_EXISTS.getCode(), MpBizCodeEnum.CONS_BONUS_HISTORY_NOT_EXISTS.getDesc());
        }

        MemberCardConfig memberCardConfig = memberCardConfigRepository.selectById(consBonusHistory.getCardTypeId());
        memberCardConfig = Optional.ofNullable(memberCardConfig).orElse(new MemberCardConfig());

        ReturnBonusProcessDTO dto = new ReturnBonusProcessDTO();
        ConsBonusHistoryDTO consBonusHistoryDTO = ConsBonusHistoryMapping.INSTANCE.toDTO(consBonusHistory);
        consBonusHistoryDTO.setCardTitle(memberCardConfig.getTitle());
        dto.setConsBonusHistory(consBonusHistoryDTO);

        if (currentReturnId != null) {
            ReturnBonusHistory returnBonusHistory = returnBonusHistoryRepository.selectByCurrentReturnId(consBonusHistory.getGroupId(), currentReturnId);
            dto.setReturnBonusHistory(ReturnBonusHistoryMapping.INSTANCE.toDTO(returnBonusHistory));
        }

        MemberSimple simple = memberBizService.getSimple(consBonusHistory.getMemberId(), consBonusHistory.getProjectId());
        dto.setMember(MemberMapping.INSTANCE.toSimpleDTO(simple));

        int step = 1;
        boolean isComplete = false;
        boolean isBonusDifference = false;

        List<ReturnBonusHistory> returnBonusHistories = returnBonusHistoryRepository.selectListByConsBonusHistoryId(consBonusHistory.getGroupId(), consBonusHistoryId);
        Optional<ReturnBonusHistory> process = returnBonusHistories.stream().filter(t -> t.getSyncState().equals(SyncStateEnum.PROCESSING.getCode())).findFirst();
        BigDecimal amount = consBonusHistory.getAmount().subtract(consBonusHistory.getReturnAmount());

//        if (amount.compareTo(new BigDecimal(0)) == 1 && process.isPresent()) {
        if (process.isPresent()) {
            if (process.get().getBonusErrCode().equals(ConsumeCodeEnum.HAS_NO_END_RETURN_ORDER.getCode())) {
                step = 1;
            }
            // 积分补差价步骤
            else if (process.get().getBonusErrCode().equals(ConsumeCodeEnum.NEED_DIFFERENCE.getCode())) {
                step = 2;
                isBonusDifference = true;
            }
        }
        // 处理成功
        else if (amount.compareTo(BigDecimal.ZERO) < 1) {
            step = 3;
            isComplete = true;
        }

        if (currentReturnId != null && currentReturnId > 0) {
            Optional<ReturnBonusHistory> currentReturnBonusHistory = returnBonusHistories.stream().filter(t -> t.getCurrentReturnId().equals(currentReturnId)).findFirst();
            boolean success = currentReturnBonusHistory.isPresent() && currentReturnBonusHistory.get().getSyncState().equals(SyncStateEnum.SUCCESS.getCode());
            // 如果currentReturnId和正在处理中的单是同一个时，不需要补差才到步骤3
            if (success && !isBonusDifference) {
                step = 3;
            }
            Optional<ReturnBonusHistory> currentHistory = returnBonusHistories.stream().filter(t -> t.getCurrentReturnId().equals(currentReturnId)).findFirst();
            if (currentHistory.isEmpty()) {
                throw new BizException(MpBizCodeEnum.RETURN_BONUS_HISTORY_NOT_EXISTS);
            }
            dto.setReturnBonusHistory(ReturnBonusHistoryMapping.INSTANCE.toDTO(currentHistory.get()));

            Integer state = currentHistory.get().getSyncState();
            isComplete = state == null || state.equals(SyncStateEnum.SUCCESS.getCode()) || state.equals(SyncStateEnum.FAIL.getCode());
        }

        // 若当前消费积分记录正在退单，且退单中的操作人与当前操作人不是同一人，则当作正常退间流程走，在退单提交时，会提示正在被其他人退单。
        //long currentUserId = AuthContextUtil.getCurrentUser().getId();
        //if (consBonusHistory.getReturnLock().equals(1) && consBonusHistory.getUpdaterId() != currentUserId) {
        //    step = 3;
        //}

        dto.setStep(step);
        dto.setBonusDifference(isBonusDifference);
        dto.setComplete(isComplete);

        return new BizResult<>(dto);
    }

    /**
     * 补差价
     *
     * @param id                    退货退积分记录id
     * @param bonusAmountDifference 积分差价
     * @return
     */
    public boolean updateBonusAmountDifference(Long id, BigDecimal bonusAmountDifference) {
        ReturnBonusHistory returnBonusHistory = returnBonusHistoryRepository.selectById(id);
        if (bonusAmountDifference == null || !returnBonusHistory.getBizStatus().equals(BizStatusEnum.NORMAL.getCode())) {
            throw new BizException(MpBizCodeEnum.RETURN_BONUS_HISTORY_NOT_EXISTS);
        }
        if (returnBonusHistory.getIsBonusNeedDifference().equals(0)) {
            throw new BizException(MpBizCodeEnum.RETURN_BONUS_HISTORY_NOT_HAVE_DIFFERENCE);
        }

        ReturnBonusHistory update = new ReturnBonusHistory();
        update.setId(id);
        update.setBonusAmountDifference(bonusAmountDifference);
        update.setIsBonusNeedDifference(0);

        returnBonusHistoryRepository.updateById(update);

        return true;
    }

    public boolean ExportReturnBonusHistoryList(ReturnBonusHistoryPageQueryParam param) {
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
            sqlBuilder.append(MessageFormat.format(" and rh.project_id={0}", param.getProjectId().toString()));
        }
        if (param.getShopId() != null) {
            sqlBuilder.append(MessageFormat.format(" and rh.shop_id={0}", param.getShopId().toString()));
        }
        if (StringUtils.isNotEmpty(param.getCardNo())) {
            sqlBuilder.append(MessageFormat.format(" and rh.card_no=''{0}''", param.getCardNo()));
        }
        if (StringUtils.isNotEmpty(param.getMobile())) {
            sqlBuilder.append(MessageFormat.format(" and rh.mobile=''{0}''", param.getMobile()));
        }
        if (param.getChannel() != null) {
            sqlBuilder.append(MessageFormat.format(" and rh.channel={0}", param.getChannel().toString()));
        }
        if (param.getSyncState() != null) {
            sqlBuilder.append(MessageFormat.format(" and rh.sync_state={0}", param.getSyncState().toString()));
        }
        if (param.getTradeTimeStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and rh.trade_time>=''{0}''", param.getTradeTimeStart()));
        }
        if (param.getTradeTimeEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and rh.trade_time<''{0}''", param.getTradeTimeEnd()));
        }
        if (param.getCreateTimeStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and rh.create_time>=''{0}''", param.getCreateTimeStart()));
        }
        if (param.getCreateTimeEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and rh.create_time<''{0}''", param.getCreateTimeEnd()));
        }
        ExportTask task = new ExportTask();
        task.setExportStatus(ExportStatusEnum.WAIT.getCode());
        task.setSqlWhere(sqlBuilder.toString());
        task.setGroupId(param.getGroupId());
        task.setProjectId(param.getProjectId());
        if (param.getProjectId() != null && param.getProjectId() != 0L) {
            task.setTaskType(ExportTaskTypeEnum.RETURNBONUSHISTORYLISTPROJECT.getCode());
            task.setTaskName(ExportTaskTypeEnum.RETURNBONUSHISTORYLISTPROJECT.getDesc());
            task.setExportDataSource(MessageFormat.format("{0}-{1}", organize.getName(), project.getPjName()));
        } else {
            task.setTaskType(ExportTaskTypeEnum.RETURNBONUSHISTORYLISTGROUP.getCode());
            task.setTaskName(ExportTaskTypeEnum.RETURNBONUSHISTORYLISTGROUP.getDesc());
            task.setExportDataSource(organize.getName());
        }
        task.setPageSize(2000);
        task.setExportCount(param.getPageSize());
        task.setBizStatus(BizStatusEnum.NORMAL.getCode());
        task.setTaskCreateTime(LocalDateTime.now());
        task.setDataControl(DesensitizeCheckUtils.getDataControl());
        return exportTaskMpRepository.insert(task);
    }
}
