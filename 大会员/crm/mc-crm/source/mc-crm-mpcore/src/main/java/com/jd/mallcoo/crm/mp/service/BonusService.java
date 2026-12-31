package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.code.api.BonusBizCodeEnum;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.common.sequence.AutoIncrementBiz;
import com.jd.mallcoo.crm.contract.request.ModifyMemberBonusRequest;
import com.jd.mallcoo.crm.contract.response.dto.ModifyMemberBonusDTO;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.BonusActionEnum;
import com.jd.mallcoo.crm.enums.ExportStatusEnum;
import com.jd.mallcoo.crm.enums.ExportTaskTypeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.client.CrmServiceApi;
import com.jd.mallcoo.crm.mp.contract.request.UserBonusUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusActionDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.BonusWrapper;
import com.jd.mallcoo.crm.mp.domain.BonusWrapperPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.UserExpiredBouns;
import com.jd.mallcoo.crm.mp.es.context.BonusRepoContext;
import com.jd.mallcoo.crm.mp.objmapping.EnumMapping;
import com.jd.mallcoo.crm.mp.repository.*;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.collections.map.HashedMap;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;

/**
 * 积分服务
 *
 * @author YUANCHENGMAN
 * @date 2020-09-10
 */
@Service
public class BonusService {

    private static final Logger LOGGER = LoggerFactory.getLogger(BonusService.class);

    @Resource
    private BonusRepository bonusRepository;

    @Resource
    private ProjectExpireBonusRepository projectExpireBonusRepository;

    @Resource
    private ActiveProduceBonusRepository activeProduceBonusRepository;

    @Resource
    private CrmServiceApi crmServiceApi;

    @Resource
    private AutoIncrementBiz autoIncrementBiz;

    @Resource
    private MemberRepository memberRepository;

    @Resource
    private ReturnBonusHistoryRepository returnBonusHistoryRepository;
    @Resource
    private OrganizeRepository organizeRepository;
    @Resource
    private ExportTaskMpRepository exportTaskMpRepository;
    @Autowired
    private BusinessPoolRepository businessPoolRepository;
    @Autowired
    private BonusRepoContext bonusRepoContext;

    /**
     * 分页查询用户可用积分
     *
     * @param param 查询参数
     * @return
     */
    public Page<BonusWrapper> getWrapperBonus(BonusWrapperPageQueryParam param) {
        long totalCount = bonusRepoContext.getInstance().selectCountWrapperBonus(param);
        List<BonusWrapper> list = new ArrayList<>();
        if (totalCount > 0) {
            Map<Long, String> poolNameMap = new HashedMap();
            list = bonusRepoContext.getInstance().selectPageWrapperBonus(param);
            list.forEach(t -> {
                UserExpiredBouns userExpiredBouns = this.getUserExpiredBouns(t.getBonusPoolId(), t.getUserId());
                t.setClearBonus(userExpiredBouns.getBonus());
                t.setClearTime(userExpiredBouns.getClearTime());
                if (poolNameMap.containsKey(t.getBonusPoolId())) {
                    t.setBonusPoolName(poolNameMap.get(t.getBonusPoolId()));
                } else {
                    BusinessPool businessPool = businessPoolRepository.selectById(t.getBonusPoolId());
                    String poolName = businessPool == null ? null : businessPool.getName();
                    t.setBonusPoolName(poolName);
                    poolNameMap.put(t.getBonusPoolId(), poolName);
                }
            });
        }
        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }

    public UserExpiredBouns getUserExpiredBouns(Long bonusPoolId, Long userId) {
        UserExpiredBouns result = new UserExpiredBouns();

        List<ProjectExpireBonus> projectExpireBonusList = null;
        ProjectExpireBonus projectExpireBonus = projectExpireBonusRepository.getOneByPoolIdAndUserIdOrderByExpirTime(bonusPoolId, userId);
        LocalDateTime myExpireTime = null;
        if (projectExpireBonus != null) {
            myExpireTime = projectExpireBonus.getExpireTime();
            projectExpireBonusList = projectExpireBonusRepository.getListByPoolIdAndUserIdOrderByExpirTime(bonusPoolId, userId, myExpireTime);
        }
        List<ActiveProduceBonus> activeProduceBonusList = null;
        ActiveProduceBonus activeProduceBonus = activeProduceBonusRepository.getOneByPoolIdAndUserIdOrderByExpirTime(bonusPoolId, userId);
        LocalDateTime myActiveExpireTime = null;
        if (activeProduceBonus != null) {
            myActiveExpireTime = activeProduceBonus.getExpireTime();
            activeProduceBonusList = activeProduceBonusRepository.getListByPoolIdAndUserIdOrderByExpirTime(bonusPoolId, userId, myActiveExpireTime);
        }
        if (myExpireTime != null && myActiveExpireTime != null) {
            if (myExpireTime.isEqual(myActiveExpireTime)) {
                BigDecimal projectExpireBonusSum = projectExpireBonusList.stream().map(t -> t.getSurplusBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
                BigDecimal activeProduceBonusSum = activeProduceBonusList.stream().map(t -> t.getSurplusBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
                result.setBonus(projectExpireBonusSum.add(activeProduceBonusSum));
                result.setClearTime(myExpireTime);

            } else if (myExpireTime.isBefore(myActiveExpireTime)) {
                BigDecimal projectExpireBonusSum = projectExpireBonusList.stream().map(t -> t.getSurplusBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
                result.setBonus(projectExpireBonusSum);
                result.setClearTime(myExpireTime);
            } else {
                BigDecimal activeProduceBonusSum = activeProduceBonusList.stream().map(t -> t.getSurplusBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
                result.setBonus(activeProduceBonusSum);
                result.setClearTime(myActiveExpireTime);
            }
        } else if (myExpireTime != null) {
            BigDecimal projectExpireBonusSum = projectExpireBonusList.stream().map(t -> t.getSurplusBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
            result.setBonus(projectExpireBonusSum);
            result.setClearTime(myExpireTime);
        } else if (myActiveExpireTime != null) {
            BigDecimal activeProduceBonusSum = activeProduceBonusList.stream().map(t -> t.getSurplusBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
            result.setBonus(activeProduceBonusSum);
            result.setClearTime(myActiveExpireTime);
        }
        return result;
    }

    /**
     * 手动调整用户积分
     *
     * @param request 参数
     * @return
     */
    public BizResult updateUserBonus(UserBonusUpdateRequest request) {
        LocalDateTime now = LocalDateTime.now();
        if (request.getBonusTime().isAfter(now)) {
            DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss.SSS");
            LOGGER.error(MessageFormat.format("手动调整用户积分积分时间不能大于当前时间，消费时间：{0}，当前时间：{1}",
                    request.getBonusTime().format(formatter), now.format(formatter)));
            throw new BizException(MpBizCodeEnum.BONUS_TIME_MUST_BE_LESS_THAN_NOW);
        }

        Member member = memberRepository.selectById(request.getMemberId());
        if (member == null || member.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(MpBizCodeEnum.MEMBER_NOT_EXISTS);
        }

        // 调用 openapi 接口修改用户积分

        Long refId = autoIncrementBiz.getRefId(request.getProjectId());

        ModifyMemberBonusRequest apiRequest = new ModifyMemberBonusRequest();
        apiRequest.setProjectId(request.getProjectId());
        apiRequest.setBonus(request.getBonus());
        apiRequest.setBonusAction(BonusActionEnum.MANUAL.getCode());
        apiRequest.setReason(request.getRemark());
        apiRequest.setUserId(member.getUserId());
        apiRequest.setRefID("crm_" + refId);
        apiRequest.setBonusTime(request.getBonusTime());
        apiRequest.setBusinessSourceID("204"); //后台录入，固定传204
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        apiRequest.setCreatorID(currentUser.getId());
        apiRequest.setCreator(currentUser.getName());
        ResultVO<BizResult<ModifyMemberBonusDTO>> bizResultResult = crmServiceApi.modifyMemberBonus(apiRequest);

        if (!bizResultResult.code.equals(1)) {
            LOGGER.error("modifyMemberBonusError", bizResultResult);
            return new BizResult(bizResultResult.code, bizResultResult.msg);
        }
        // 兼容超上限的错误码，视为操作成功 2020-12-16
        if (bizResultResult.data.getBizCode() != 1 && bizResultResult.data.getBizCode() != BonusBizCodeEnum.ABOVE_LIMIT.getCode()) {
            LOGGER.error("modifyMemberBonusError", bizResultResult);
            return new BizResult(bizResultResult.data.getBizCode(), bizResultResult.data.getMsg());
        }
        return new BizResult();
    }

    /**
     * 查询积分变更记录、超上限积分记录 筛选荐积分类型数据源
     *
     * @return
     */
    public List<BonusActionDTO> buildBonusHistoryUserBonusActions() {
        List<BonusActionEnum> bonusActionEnums = BonusActionEnum.buildBonusActionEnums();
        return EnumMapping.INSTANCE.toBonusActionDTO(bonusActionEnums);
    }

    /**
     * 退货退积分ALIPAY补差价
     *
     * @param returnBonusHistoryId   退货退积分记录id
     * @param returnAmountDifference 差价
     * @return
     */
    public boolean returnBonusDifference(Long returnBonusHistoryId, BigDecimal returnAmountDifference) {
        ReturnBonusHistory returnBonusHistory = returnBonusHistoryRepository.selectById(returnBonusHistoryId);
        if (returnBonusHistory.getIsBonusNeedDifference() == 1 && returnBonusHistory.getIsAmountDifference() == 0) {
            returnBonusHistory.setBonusAmountDifference(returnAmountDifference);
            return returnBonusHistoryRepository.updateById(returnBonusHistory);
        }
        return true;
    }

    /**
     * 导出会员可用积分列表
     *
     * @param param 查询参数
     * @return
     */
    public Boolean ExportListByGroup(BonusWrapperPageQueryParam param) {
        Organize organize = organizeRepository.selectById(param.getGroupId());
        if (organize == null) {
            throw new BizException(MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getCode(), MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getDesc());
        }
        StringBuilder sqlBuilder = new StringBuilder();
        //fix:用户可用积分导出excel,需要过滤注销用户问题
        sqlBuilder.append(MessageFormat.format(" and u.is_delete=''{0}''", 0));
        if (StringUtils.isNotEmpty(param.getMobile())) {
            sqlBuilder.append(MessageFormat.format(" and u.mobile=''{0}''", param.getMobile()));
        }
        if (param.getUserId() != null) {
            sqlBuilder.append(MessageFormat.format(" and u.user_id={0}", param.getUserId().toString()));
        }
        if (param.getBonusPoolId() != null) {
            sqlBuilder.append(MessageFormat.format(" and b.bonus_pool_id={0}", param.getBonusPoolId().toString()));
        }
        if (param.getBonusStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and b.bonus>={0}", param.getBonusStart().toString()));
        }
        if (param.getBonusEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and b.bonus<={0}", param.getBonusEnd().toString()));
        }
        if (param.getCreateTimeStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and b.create_time>=''{0}''", param.getCreateTimeStart()));
        }
        if (param.getCreateTimeEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and b.create_time<''{0}''", param.getCreateTimeEnd()));
        }
        ExportTask task = new ExportTask();
        task.setExportStatus(ExportStatusEnum.WAIT.getCode());
        task.setSqlWhere(sqlBuilder.toString());
        task.setGroupId(param.getGroupId());
        task.setProjectId(0L);
        task.setExportDataSource(organize.getName());
        task.setTaskType(ExportTaskTypeEnum.USERBONUSLIST.getCode());
        task.setTaskName(ExportTaskTypeEnum.USERBONUSLIST.getDesc());
        task.setPageSize(2000);
        task.setExportCount(param.getPageSize());
        task.setBizStatus(BizStatusEnum.NORMAL.getCode());
        task.setTaskCreateTime(LocalDateTime.now());
        return exportTaskMpRepository.insert(task);
    }


}
