package com.jd.mallcoo.crm.mp.service;

import cn.hutool.core.collection.CollUtil;
import cn.hutool.core.util.RandomUtil;
import cn.hutool.core.util.ZipUtil;
import com.alibaba.excel.EasyExcel;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.common.utils.FileUtil;
import com.jd.mallcoo.crm.common.utils.ResultVOUtil;
import com.jd.mallcoo.crm.contract.request.AuditBonusRequest;
import com.jd.mallcoo.crm.enums.*;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.client.CrmServiceApi;
import com.jd.mallcoo.crm.mp.client.RiskControlApi;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusHistoryUserAuditDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.desensitize.DesensitizeCheckUtils;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.mp.es.context.BonusHistoryUserRepoContext;
import com.jd.mallcoo.crm.mp.export.BonusHistoryUserExport;
import com.jd.mallcoo.crm.mp.objmapping.BonusHistoryUserMapping;
import com.jd.mallcoo.crm.mp.querylimit.QueryLimitCheckUtils;
import com.jd.mallcoo.crm.mp.querylimit.QueryTimeLimit;
import com.jd.mallcoo.crm.mp.querylimit.QueryTimeLimitCategoryEnum;
import com.jd.mallcoo.crm.mp.querylimit.QueryTimeLimitTypeEnum;
import com.jd.mallcoo.crm.mp.repository.*;
import com.jd.mallcoo.crm.openapi.contract.MaxAuditBonusRequest;
import com.jd.mallcoo.crm.openapi.contract.RiskUserRecordInsertRequest;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.ResourceUtils;

import javax.annotation.Resource;
import java.io.File;
import java.io.FileNotFoundException;
import java.math.BigDecimal;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;

/**
 * 积分变更记录服务
 *
 * @author YUANCHENGMAN
 * @date 2020-09-15
 */
@Service
public class BonusHistoryUserService {

    @Resource
    private BonusHistoryUserRepository bonusHistoryUserRepository;

    @Resource
    private ConsBonusHistoryRepository consBonusHistoryRepository;

    @Resource
    private CrmServiceApi crmServiceApi;
    @Resource
    private RiskControlApi riskControlApi;
    @Resource
    private OrganizeRepository organizeRepository;
    @Resource
    private ProjectRepository projectRepository;
    @Resource
    private ExportTaskMpRepository exportTaskMpRepository;
    @Resource
    private BusinessPoolRepository businessPoolRepository;
    @Resource
    private BonusClearDetailsRepository bonusClearDetailsRepository;
    @Autowired
    private BonusHistoryUserRepoContext bonusHistoryUserRepoContext;

    /**
     * 分页查询积分变更记录
     *
     * @param param 查询参数
     * @return
     */
    @QueryTimeLimit(type = QueryTimeLimitTypeEnum.POINT_RECORD, fieldNames = {"bonusTimeStart", "bonusTimeEnd"})
    public Page<BonusHistoryUserWrapper> getPageWrapper(BonusHistoryUserPageQueryParam param) {
        List<BonusHistoryUserWrapper> list = new ArrayList<>();
        if (param.getProjectId() != null) {
            Project project = projectRepository.getById(param.getProjectId());
            if (project != null) {
                param.setBonusPoolId(project.getBonusPoolId());
            }
        }

        BonusHistoryUserRepository bonusHistoryUserRepo = bonusHistoryUserRepoContext.getInstance();
        long totalCount = bonusHistoryUserRepo.selectCountWrapper(param);
        if (totalCount > 0) {
            Map<Long, String> projectNameMap = new HashMap<>();
            Map<Long, String> poolNameMap = new HashMap<>();

            list = bonusHistoryUserRepo.selectPageWrapper(param);

            // 查询积分清零明细
            List<Long> bonusHistoryUserIds = list.stream()
                    .filter(t -> t.getBonusAction() == BonusActionEnum.BONUS_CLEAR_REDU.getCode() && t.getProjectId() == 0L)
                    .map(BonusHistoryUserWrapper::getId).collect(Collectors.toList());
            List<BonusClearDetailsSimple> bonusClearDetails = bonusClearDetailsRepository.getListByBonusHistoryUserIds(bonusHistoryUserIds);

            list.forEach(item -> {
                if (!projectNameMap.containsKey(item.getProjectId())) {
                    Project project = projectRepository.getById(item.getProjectId());
                    project = Optional.ofNullable(project).orElse(new Project());
                    projectNameMap.put(item.getProjectId(), project.getPjName());
                }
                item.setProjectName(projectNameMap.get(item.getProjectId()));

                if (!poolNameMap.containsKey(item.getBonusPoolId())) {
                    BusinessPool businessPool = businessPoolRepository.selectById(item.getBonusPoolId());
                    businessPool = Optional.ofNullable(businessPool).orElse(new BusinessPool());
                    poolNameMap.put(item.getBonusPoolId(), businessPool.getName());
                }
                item.setBonusPoolName(poolNameMap.get(item.getBonusPoolId()));

                List<BonusClearDetailsSimple> bonusClearDetailsSimpleList = bonusClearDetails.stream()
                        .filter(t -> t.getBonusHistoryUserId().equals(item.getId())).collect(Collectors.toList());
                item.setBonusClearDetailsList(bonusClearDetailsSimpleList);

                //如果是项目层的积分清零记录，则只显示当前项目的清零积分值
                if (param.getProjectId() != null && item.getBonusAction() == BonusActionEnum.BONUS_CLEAR_REDU.getCode()) {
                    Optional<BonusClearDetailsSimple> first = bonusClearDetailsSimpleList.stream()
                            .filter(t -> Objects.equals(t.getProjectId(), param.getProjectId()))
                            .findFirst();
                    first.ifPresent(p -> item.setBonus(p.getClearBonus()));
                    first.ifPresent(p -> item.setProjectId(p.getProjectId()));
                    first.ifPresent(p -> item.setProjectName(p.getProjectName()));
                }

                try {
                    item.setActionName(BonusActionEnum.getEnum(item.getBonusAction()).getDesc());
                } catch (Exception ignored) {
                }
            });

        }
        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }

    /**
     * 获取要导出的积分变更记录文件
     *
     * @param param
     * @return
     * @throws FileNotFoundException
     */
    public File getDownloadFile(BonusHistoryUserPageQueryParam param) throws FileNotFoundException {
        Page<BonusHistoryUserExport> pageData = selectDownloadBonusHistoryUsers(param);
        if (pageData.getTotalPage() == 0L) {
            return null;
        }

        List<BonusHistoryUserExport> data = pageData.getList();

        // 创建临时文件夹
        File path = new File(ResourceUtils.getURL("classpath:").getPath());
        String timeString = LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss"));
        int randomInt = RandomUtil.randomInt(100, 999);
        String childPath = "temp/bonushistoryuser/" + timeString + randomInt;

        File upload = new File(path.getAbsolutePath(), childPath);
        if (!upload.exists()) {
            upload.mkdirs();
        }

        long totalPage = pageData.getTotalPage();
        for (long i = 1; i <= totalPage; i++) {
            List<BonusHistoryUserExport> list;
            if (i == 1) {
                list = data;
            } else {
                param.setPageIndex((int) i);
                param.setLastId(data.get(data.size() - 1).getId());
                data = bonusHistoryUserRepository.selectDownloadList(param);
                if (CollectionUtils.isEmpty(data)) {
                    break;
                }
                list = data;
            }
            String fileName = upload.getAbsolutePath() + "/积分变更记录" + i + ".xlsx";
            EasyExcel.write(fileName, BonusHistoryUserExport.class).sheet("sheet1").doWrite(list);
        }

        ZipUtil.zip(upload.getAbsolutePath());
        File downloadZipFile = new File(upload.getAbsolutePath() + ".zip");

        //　删除临时excel文件
        FileUtil.deleteDir(upload);

        return downloadZipFile;
    }

    private Page<BonusHistoryUserExport> selectDownloadBonusHistoryUsers(BonusHistoryUserPageQueryParam param) {
        long totalCount = bonusHistoryUserRepository.selectDownloadCount(param);
        List<BonusHistoryUserExport> list = new ArrayList<>();
        if (totalCount > 0) {
            list = bonusHistoryUserRepository.selectDownloadList(param);
        }
        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }

    /**
     * 分页查询异常积分记录
     *
     * @param param 查询参数
     * @return
     */
    public Page<BonusHistoryUserAuditDTO> getAuditPage(BonusHistoryUserAuditPageQueryParam param) {
        BonusHistoryUserRepository bonusHistoryUserRepo = bonusHistoryUserRepoContext.getInstance();

        long totalCount = bonusHistoryUserRepo.selectAuditCount(param);
        List<BonusHistoryUser> list = new ArrayList<>();
        if (totalCount > 0) {
            list = bonusHistoryUserRepo.selectAuditList(param);
            //赋值最新项目名称
            setProjectName(list);
        }
        var data = new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);


        Page<BonusHistoryUserAuditDTO> dto = BonusHistoryUserMapping.INSTANCE.toAuditPageDTO(data);

        var consumeTradeId = list.stream().filter(f -> f.getBonusAction() == BonusActionEnum.COST.getCode()).map(m -> m.getRefid()).collect(Collectors.toList());
        List<ConsBonusHistory> consBonusList = consBonusHistoryRepository.getProjectIdTradeIds(param.getProjectId(), consumeTradeId);
        if (!CollectionUtils.isEmpty(consBonusList)) {
            dto.getList().forEach(item -> {
                item.setShopName("--");
                item.setCommericalTypeName("--");
                item.setAmount(null);
                item.setTradeSerialNo("--");
                item.setTradeTime(null);
                if (item.getBonusAction() == BonusActionEnum.COST.getCode()) {
                    Optional<ConsBonusHistory> first = consBonusList.stream().filter(t -> Objects.equals(t.getProjectId(), item.getProjectId())&& Objects.equals(t.getUserId(), item.getUserId()) && Objects.equals(t.getTradeId(), item.getRefid())).findFirst();
                    first.ifPresent(consBonusHistory -> {
                        item.setShopName(consBonusHistory.getShopName());
                        item.setTradeTime(consBonusHistory.getTradeTime());
                        item.setCommericalTypeName(consBonusHistory.getCommericalTypeName());
                        item.setAmount(consBonusHistory.getAmount());
                        item.setTradeSerialNo(consBonusHistory.getTradeSerialNo());
                    });
                }
            });
        }
        return dto;
    }

    private void setProjectName(List<BonusHistoryUser> list) {

        List<Long> projectIds = list.stream().map(BonusHistoryUser::getProjectId).distinct().collect(Collectors.toList());
        List<ProjectBase> projectBases = projectRepository.selectProjectNamesById(projectIds);
        if (CollUtil.isNotEmpty(projectBases)) {
            list.forEach(item -> {
                Optional<ProjectBase> first = projectBases.stream().filter(t -> Objects.equals(t.getId(), item.getProjectId())).findFirst();
                first.ifPresent(projectBase -> {
                    item.setPjName(projectBase.getName());
                });
            });
        }
    }

    /**
     * 异常积分审核
     *
     * @param id              会员积分变更历史id
     * @param auditStatus     审核状态
     * @param remark          备注
     * @param isHandle        是否自定义积分值
     * @param bonus           自定义积分值
     * @param userProcessType 用户处理 0：不处理，1：移入黑名单，2：移入白名单
     * @return
     */
    public BizResult auditBonus(Long id, Integer auditStatus, String remark, Boolean isHandle, BigDecimal bonus, Integer userProcessType) {
        BonusHistoryUser bonusHistoryUser = bonusHistoryUserRepository.selectById(id);
        if (bonusHistoryUser == null || !bonusHistoryUser.getBizStatus().equals(BizStatusEnum.NORMAL.getCode())) {
            throw new BizException(MpBizCodeEnum.BONUS_HISTORY_USER_NOT_EXISTS);
        }

        if (isEndAuditStatus(bonusHistoryUser)) {
            throw new BizException(MpBizCodeEnum.BONUS_HISTORY_USER_IS_FINISHED);
        }

        // 调整的积分值不能大于应得积分值
        if (bonusHistoryUser.getBonus().compareTo(bonus) == -1) {
            throw new BizException(MpBizCodeEnum.BONUS_HISTORY_USER_HANDLE_BONUS_MUST_LESS_THAN_ORIGIN_BONUS);
        }

        // 调用 openapi 接口
        AuditBonusRequest apiRequest = new AuditBonusRequest();
        apiRequest.setBonusHistoryUserId(id);
        apiRequest.setAuditStatus(auditStatus);
        apiRequest.setRemark(remark);
        apiRequest.setHandle(isHandle);
        apiRequest.setBonus(bonus);
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        apiRequest.setOperatorId(currentUser.getId());
        apiRequest.setOperatorName(currentUser.getName());
        ResultVO<BizResult> bizResultResult = crmServiceApi.auditBonus(apiRequest);

        ResultVOUtil.checkResultVO(bizResultResult);

        // 用户处理
        if (userProcessType == null || userProcessType.equals(0)) {
            return new BizResult();
        }

        RiskUserRecordInsertRequest riskUserRequest = new RiskUserRecordInsertRequest();
        riskUserRequest.setGroupId(bonusHistoryUser.getGroupId());
        riskUserRequest.setProjectId(bonusHistoryUser.getProjectId());
        riskUserRequest.setUserId(bonusHistoryUser.getUserId());
        riskUserRequest.setMobile(bonusHistoryUser.getMobile());
        riskUserRequest.setOperateType(userProcessType);
        riskUserRequest.setRemark(remark);
        riskUserRequest.setOperatorId(currentUser.getId());
        riskUserRequest.setOperatorName(currentUser.getName());

        ResultVO<BizResult> resultVO = riskControlApi.insertRiskUser(riskUserRequest);

        ResultVOUtil.checkResultVO(resultVO);

        return new BizResult();
    }

    /**
     * 获取异常消费积分可得到的最大积分
     *
     * @param bonusHistoryUserId 异常积分记录id
     * @return
     */
    public BigDecimal getMaxAuditBonus(Long bonusHistoryUserId) {
        BonusHistoryUser bonusHistoryUser = bonusHistoryUserRepository.selectById(bonusHistoryUserId);
        if (bonusHistoryUser == null || !bonusHistoryUser.getBizStatus().equals(BizStatusEnum.NORMAL.getCode())) {
            throw new BizException(MpBizCodeEnum.BONUS_HISTORY_USER_NOT_EXISTS);
        }

        MaxAuditBonusRequest request = new MaxAuditBonusRequest();
        request.setBonusHistoryUserId(bonusHistoryUserId);
        request.setGroupId(bonusHistoryUser.getGroupId());
        request.setProjectId(bonusHistoryUser.getProjectId());
        request.setUserId(bonusHistoryUser.getUserId());
        request.setShopId(bonusHistoryUser.getShopId());
        request.setBonus(bonusHistoryUser.getBonus());
        request.setTradeTime(bonusHistoryUser.getBonusTime());
        request.setBonusAction(bonusHistoryUser.getBonusAction());

        ResultVO<BizResult<BigDecimal>> resultVO = crmServiceApi.getMaxAuditBonus(request);
        if (resultVO.code != 1) {
            throw new BizException(resultVO.code, resultVO.msg);
        }
        if (resultVO.data.bizCode != 1) {
            throw new BizException(resultVO.data.bizCode, resultVO.data.msg);
        }

        return resultVO.data.data;
    }

    private boolean isEndAuditStatus(BonusHistoryUser bonusHistoryUser) {
        return bonusHistoryUser.getAuditStatus().equals(AuditStatusEnum.CLOSED.getCode()) || bonusHistoryUser.getAuditStatus().equals(AuditStatusEnum.VERIFIED.getCode());
    }

    public boolean ExportBonusHistoryUserList(BonusHistoryUserPageQueryParam param) {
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
            sqlBuilder.append(MessageFormat.format(" and bu.bonus_pool_id = {0} and (bu.project_id={1} or (bu.project_id = 0 and bu.bonus_action = 1023))",
                    project.getBonusPoolId().toString(), param.getProjectId().toString()));
        }
        if (param.getUserId() != null) {
            sqlBuilder.append(MessageFormat.format(" and bu.user_id={0}", param.getUserId().toString()));
        }
        if (param.getMemberId() != null) {
            sqlBuilder.append(MessageFormat.format(" and bu.member_id={0}", param.getMemberId().toString()));
        }
        if (param.getBonusPoolId() != null) {
            sqlBuilder.append(MessageFormat.format(" and bu.bonus_pool_id={0}", param.getBonusPoolId().toString()));
        }
        if (param.getBonusAction() != null) {
            sqlBuilder.append(MessageFormat.format(" and bu.bonus_action={0}", param.getBonusAction().toString()));
        }
        if (StringUtils.isNotEmpty(param.getMobile())) {
            sqlBuilder.append(MessageFormat.format(" and bu.mobile=''{0}''", param.getMobile()));
        }
        if (StringUtils.isNotEmpty(param.getCardNo())) {
            sqlBuilder.append(MessageFormat.format(" and bu.card_no=''{0}''", param.getCardNo()));
        }
        if (param.getAuditStatus() != null) {
            sqlBuilder.append(MessageFormat.format(" and bu.audit_status={0}", param.getAuditStatus()));
        }
        if (param.getDiscardStatus() != null) {
            sqlBuilder.append(MessageFormat.format(" and bu.discard_status={0}", param.getDiscardStatus()));
        }

        if (QueryLimitCheckUtils.isQueryLimit(null, QueryTimeLimitTypeEnum.POINT_RECORD)) {
            LocalDateTime queryTimeStart=QueryLimitCheckUtils.getQueryTime(null, QueryTimeLimitCategoryEnum.EXPORT, 0);
            LocalDateTime queryTimeEnd =QueryLimitCheckUtils.getQueryTime(null, QueryTimeLimitCategoryEnum.EXPORT, 1);
            if(queryTimeStart!=null) {
                //表示有导出数据控制
                if (param.getBonusTimeStart() != null) {
                    if(queryTimeStart.isAfter(param.getBonusTimeStart())) {
                        sqlBuilder.append(MessageFormat.format(" and bu.bonus_time>=''{0}''", queryTimeStart));
                    }else {
                        sqlBuilder.append(MessageFormat.format(" and bu.bonus_time>=''{0}''", param.getBonusTimeStart()));
                    }
                }

                if (param.getBonusTimeEnd() != null) {
                    if(queryTimeEnd.isBefore(param.getBonusTimeEnd())) {
                        sqlBuilder.append(MessageFormat.format(" and bu.bonus_time<''{0}''", queryTimeEnd));
                    }
                    else {
                        sqlBuilder.append(MessageFormat.format(" and bu.bonus_time<''{0}''", param.getBonusTimeEnd()));
                    }
                }
            }
            else{
                //表示获取到的queryTimeStart是null，则走入参的时间筛选
                if (param.getBonusTimeStart() != null) {
                    sqlBuilder.append(MessageFormat.format(" and bu.bonus_time>=''{0}''", param.getBonusTimeStart()));
                }
                if (param.getBonusTimeEnd() != null) {
                    sqlBuilder.append(MessageFormat.format(" and bu.bonus_time<''{0}''", param.getBonusTimeEnd()));
                }
            }

        } else {
            //表示没有限制，则走入参的时间筛选
            if (param.getBonusTimeStart() != null) {
                sqlBuilder.append(MessageFormat.format(" and bu.bonus_time>=''{0}''", param.getBonusTimeStart()));
            }
            if (param.getBonusTimeEnd() != null) {
                sqlBuilder.append(MessageFormat.format(" and bu.bonus_time<''{0}''", param.getBonusTimeEnd()));
            }
        }
        ExportTask task = new ExportTask();
        task.setExportStatus(ExportStatusEnum.WAIT.getCode());
        task.setSqlWhere(sqlBuilder.toString());
        task.setGroupId(param.getGroupId());
        task.setProjectId(param.getProjectId());
        if (param.getProjectId() != null && param.getProjectId() != 0L) {
            task.setTaskType(ExportTaskTypeEnum.BONUSHISTORYLISTUSERPROJECT.getCode());
            task.setTaskName(ExportTaskTypeEnum.BONUSHISTORYLISTUSERPROJECT.getDesc());
            task.setExportDataSource(MessageFormat.format("{0}-{1}", organize.getName(), project.getPjName()));
        } else {
            task.setTaskType(ExportTaskTypeEnum.BONUSHISTORYLISTUSERGROUP.getCode());
            task.setTaskName(ExportTaskTypeEnum.BONUSHISTORYLISTUSERGROUP.getDesc());
            task.setExportDataSource(organize.getName());
        }
        task.setPageSize(2000);
        task.setExportCount(param.getPageSize());
        task.setBizStatus(BizStatusEnum.NORMAL.getCode());
        task.setTaskCreateTime(LocalDateTime.now());
        task.setDataControl(DesensitizeCheckUtils.getDataControl());
        return exportTaskMpRepository.insert(task);
    }

    public boolean ExportBonusHistoryAuditList(BonusHistoryUserAuditPageQueryParam param) {
        Organize organize = organizeRepository.selectById(param.getGroupId());
        if (organize == null) {
            throw new BizException(MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getCode(), MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getDesc());
        }
        Project project = projectRepository.selectById(param.getProjectId());
        if (project == null) {
            throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS.getCode(), MpBizCodeEnum.PROJECT_NOT_EXISTS.getDesc());
        }
        StringBuilder sqlBuilder = new StringBuilder();
        if (param.getAuditStatus() != null) {
            sqlBuilder.append(MessageFormat.format(" and bu.audit_status={0}", param.getAuditStatus().toString()));
        }
        if (param.getAuditStatus() == null) {
            sqlBuilder.append(" and bu.audit_status!=0");
        }
        if (StringUtils.isNotEmpty(param.getCardNo())) {
            sqlBuilder.append(MessageFormat.format(" and bu.card_no=''{0}''", param.getCardNo()));
        }
        if (StringUtils.isNotEmpty(param.getMobile())) {
            sqlBuilder.append(MessageFormat.format(" and bu.mobile=''{0}''", param.getMobile()));
        }
        if (param.getBonusAction() != null) {
            sqlBuilder.append(MessageFormat.format(" and bu.bonus_action={0}", param.getBonusAction().toString()));
        }
        if (QueryLimitCheckUtils.isQueryLimit(null, QueryTimeLimitTypeEnum.POINT_RECORD)) {
            LocalDateTime queryTimeStart = QueryLimitCheckUtils.getQueryTime(null, QueryTimeLimitCategoryEnum.EXPORT, 0);
            LocalDateTime queryTimeEnd = QueryLimitCheckUtils.getQueryTime(null, QueryTimeLimitCategoryEnum.EXPORT, 1);

            sqlBuilder.append(MessageFormat.format(" and bu.bonus_time>=''{0}''",
                    QueryLimitCheckUtils.getQueryTime(null, QueryTimeLimitCategoryEnum.EXPORT, 0).format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"))));
            sqlBuilder.append(MessageFormat.format(" and bu.bonus_time<''{0}''",
                    QueryLimitCheckUtils.getQueryTime(null, QueryTimeLimitCategoryEnum.EXPORT, 1).format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"))));

            if(queryTimeStart!=null) {
                //表示有导出数据控制
                if (param.getBonusTimeStart() != null) {
                    if(queryTimeStart.isAfter(param.getBonusTimeStart())) {
                        sqlBuilder.append(MessageFormat.format(" and bu.bonus_time>=''{0}''", queryTimeStart));
                    }else {
                        sqlBuilder.append(MessageFormat.format(" and bu.bonus_time>=''{0}''", param.getBonusTimeStart()));
                    }
                }

                if (param.getBonusTimeEnd() != null) {
                    if(queryTimeEnd.isBefore(param.getBonusTimeEnd())) {
                        sqlBuilder.append(MessageFormat.format(" and bu.bonus_time<''{0}''", queryTimeEnd));
                    }
                    else {
                        sqlBuilder.append(MessageFormat.format(" and bu.bonus_time<''{0}''", param.getBonusTimeEnd()));
                    }
                }
            }
            else{
                //表示获取到的queryTimeStart是null，则走入参的时间筛选
                if (param.getBonusTimeStart() != null) {
                    sqlBuilder.append(MessageFormat.format(" and bu.bonus_time>=''{0}''", param.getBonusTimeStart()));
                }
                if (param.getBonusTimeEnd() != null) {
                    sqlBuilder.append(MessageFormat.format(" and bu.bonus_time<''{0}''", param.getBonusTimeEnd()));
                }
            }

        } else {
            if (param.getBonusTimeStart() != null) {
                sqlBuilder.append(MessageFormat.format(" and bu.bonus_time>=''{0}''", param.getBonusTimeStart()));
            }
            if (param.getBonusTimeEnd() != null) {
                sqlBuilder.append(MessageFormat.format(" and bu.bonus_time<''{0}''", param.getBonusTimeEnd()));
            }
        }
        ExportTask task = new ExportTask();
        task.setExportStatus(ExportStatusEnum.WAIT.getCode());
        task.setSqlWhere(sqlBuilder.toString());
        task.setGroupId(param.getGroupId());
        task.setProjectId(param.getProjectId());
        task.setTaskType(ExportTaskTypeEnum.BONUSHISTORYAUDITLIST.getCode());
        task.setTaskName(ExportTaskTypeEnum.BONUSHISTORYAUDITLIST.getDesc());
        task.setExportDataSource(MessageFormat.format("{0}-{1}", organize.getName(), project.getPjName()));
        task.setPageSize(2000);
        task.setExportCount(param.getPageSize());
        task.setBizStatus(BizStatusEnum.NORMAL.getCode());
        task.setTaskCreateTime(LocalDateTime.now());
        task.setDataControl(DesensitizeCheckUtils.getDataControl());
        return exportTaskMpRepository.insert(task);
    }
}
