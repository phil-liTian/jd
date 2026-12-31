package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.enums.SHJLEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.jsonDto.shjl.OnlineRetailersConfig;
import com.jd.mallcoo.custom.common.jsonDto.shjl.RegCardOrBonusPointsConfig;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.shjl.BatchExamineTaskReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.QryBaseConfigReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.QryTaskConfigPageReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.QryTaskConfigReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.QryTaskInfoDetailPageReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.QryTaskInfoPageReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.QryTaskInfoToPeoplePageReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.QryTaskStatisticsPageReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.QryUserManagerReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.QryUserMangerPageReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.SaveTaskConfigReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.UpdateAwardInfoReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.UpdateBaseConfigReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.UpdateTaskConfigReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.UpdateTaskInfoByIdReq;
import com.jd.mallcoo.custom.mp.contract.request.shjl.UpdateUserManagerReq;
import com.jd.mallcoo.custom.mp.contract.request.yidigang.QryConfigRequest;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryAwardInfoRes;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryAwardToPeopleRes;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryBaseConfigRes;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryTaskConfigPageRes;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryTaskInfoDetailRes;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryTaskInfoRes;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryTaskInfoToPeopleRes;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryTaskStatisticsRes;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryUserManagerRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.shjl.BaseConfigRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.shjl.TaskConfigRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.shjl.TaskInfoDetailRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.shjl.TaskInfoRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.shjl.TaskInfoToPeopleRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.shjl.TaskStatisticsRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.shjl.UserManagerRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.shjl.SHJLBaseConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.shjl.SHJLTaskConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.shjl.SHJLTaskInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.shjl.SHJLTaskInfoDetail;
import com.jd.mallcoo.custom.pojo.mongo.custom.shjl.SHJLTaskInfoToPeople;
import com.jd.mallcoo.custom.pojo.mongo.custom.shjl.SHJLTaskStatistics;
import com.jd.mallcoo.custom.pojo.mongo.custom.shjl.SHJLUserManager;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.stream.Collectors;


@Service
public class SHJLService extends ServiceBase {

    private static final Logger log = LoggerFactory.getLogger(SHJLService.class);

    @Autowired
    private BaseConfigRepository baseConfigRepository;

    @Autowired
    private TaskConfigRepository taskConfigRepository;

    @Autowired
    private TaskInfoDetailRepository taskInfoDetailRepository;

    @Autowired
    private TaskInfoRepository taskInfoRepository;

    @Autowired
    private TaskInfoToPeopleRepository taskInfoToPeopleRepository;

    @Autowired
    private TaskStatisticsRepository taskStatisticsRepository;

    @Autowired
    private UserManagerRepository userManagerRepository;

    /**
     * 基本配置查询
     */
    public BizResult<QryBaseConfigRes> qryBaseConfig(QryBaseConfigReq req) {
        List<QryBaseConfigRes> qryBaseConfigResList = baseConfigRepository.qryBaseConfig(req);
        if (qryBaseConfigResList.size() > 1) {
            throw new BizException(-1, "存在多条基本配置信息！");
        }
        if (CollectionUtils.isEmpty(qryBaseConfigResList)) {
            QryBaseConfigRes qryBaseConfigRes = new QryBaseConfigRes();
            return new BizResult<>(qryBaseConfigRes);
        }
        return new BizResult<>(qryBaseConfigResList.get(0));
    }

    /**
     * 基本配置新增、修改
     */
    public BizResult<Boolean> updateBaseConfig(UpdateBaseConfigReq req) {
        QryBaseConfigReq qryBaseConfigReq = new QryBaseConfigReq();
        qryBaseConfigReq.setMallID(req.getMallID());
        List<QryBaseConfigRes> qryBaseConfigResList = baseConfigRepository.qryBaseConfig(qryBaseConfigReq);
        if (qryBaseConfigResList.size() > 1) {
            throw new BizException(-1, "存在多条基本配置信息！");
        }
        SHJLBaseConfig shjlBaseConfig = SHJLBaseConfig.CreateEntity(SHJLBaseConfig.class);
        BeanUtils.copyProperties(req, shjlBaseConfig);
        shjlBaseConfig.setMallid(req.getMallID());
        if (!CollectionUtils.isEmpty(qryBaseConfigResList)) {
            shjlBaseConfig.setId(qryBaseConfigResList.get(0).getId());
        }
        defaualVal(shjlBaseConfig);
        SHJLBaseConfig baseConfig = baseConfigRepository.saveEntity(shjlBaseConfig);
        if (!CollectionUtils.isEmpty(qryBaseConfigResList) && baseConfig == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return new BizResult<>(true);
    }

    /**
     * 任务配置新增
     */
    public BizResult<Boolean> saveTaskConfig(SaveTaskConfigReq req) {
        SHJLTaskConfig entity = SHJLTaskConfig.CreateEntity(SHJLTaskConfig.class);
        BeanUtils.copyProperties(req, entity);
        if (entity.getId() == 0) {
            entity.setCompletedNum(0L);
        }
        entity.setMallid(req.getMallID());
        entity.setTaskName(SHJLEnum.SHJLTaskNameEnum.getValue(req.getTaskNameType()));
        entity.setTaskEnableStatus(SHJLEnum.SHJLTaskEnableStatusEnum.NORMAL.getType());
        entity.setTaskStartTime(DateTimeUtil.rfc3339ToLocalDateTime(req.getTaskStartTime(), DateTimeUtil.DATETIME_FORMAT));
        entity.setTaskEndTime(DateTimeUtil.rfc3339ToLocalDateTime(req.getTaskEndTime(), DateTimeUtil.DATETIME_FORMAT));
        defaualVal(entity);
        if (SHJLEnum.SHJLTaskNameEnum.REGISTER_OPENCARD.getType() == req.getTaskNameType()
                || SHJLEnum.SHJLTaskNameEnum.CONSUMPTION_POINTS.getType() == req.getTaskNameType()) {
            RegCardOrBonusPointsConfig taskBaseInfoReq = req.getRegCardOrBonusPointsConfigReq();
            taskBaseInfoReq.setTaskNameType(req.getTaskNameType());
            taskBaseInfoReq.setTaskName(SHJLEnum.SHJLTaskNameEnum.getValue(req.getTaskNameType()));
            entity.setTaskBaseInfo(JsonUtil.obj2String(taskBaseInfoReq));
        } else if (SHJLEnum.SHJLTaskNameEnum.ONLINE_RETAILERS.getType() == req.getTaskNameType()) {
            OnlineRetailersConfig taskBaseInfoReq = req.getOnlineRetailersConfigReq();
            taskBaseInfoReq.setTaskNameType(req.getTaskNameType());
            taskBaseInfoReq.setTaskName(SHJLEnum.SHJLTaskNameEnum.getValue(req.getTaskNameType()));
            taskBaseInfoReq.setRewardWayName(SHJLEnum.SHJLReWardWayEnum.getValue(taskBaseInfoReq.getRewardWay().get(0)));
            if (!CollectionUtils.isEmpty(taskBaseInfoReq.getTaskTotalPriceType())) {
                taskBaseInfoReq.setTaskTotalPriceTypeName(SHJLEnum.SHJLOnlineRetailersBudgetEnum.getValue(taskBaseInfoReq.getTaskTotalPriceType().get(0)));
            }
            entity.setTaskBaseInfo(JsonUtil.obj2String(taskBaseInfoReq));
        } else {
            throw new BizException(-1, "任务名称不存在！");
        }
        SHJLTaskConfig shjlTaskConfig = taskConfigRepository.saveEntity(entity);
        if (shjlTaskConfig == null) {
            return new BizResult<>(false);
        }
        return new BizResult<>(true);
    }

    /**
     * 任务配置列表
     */
    public BizResult<Pager<QryTaskConfigPageRes>> qryTaskConfigPage(QryTaskConfigPageReq req) {
        Pager<QryTaskConfigPageRes> pageInfo = taskConfigRepository.qryTaskConfigPage(req);
        for (QryTaskConfigPageRes datum : pageInfo.getData()) {
            datum.setTaskTime(DateTimeUtil.getLocalDateTimeToStr(datum.getTaskStartTime(), DateTimeUtil.DATE_FORMAT) + " ~ "
                    + DateTimeUtil.getLocalDateTimeToStr(datum.getTaskEndTime(), DateTimeUtil.DATE_FORMAT));
            datum.setTaskEnableStatusStr(SHJLEnum.SHJLTaskEnableStatusEnum.getValue(datum.getTaskEnableStatus()));
            datum.setLastUpdate(DateTimeUtil.getLocalDateTimeToStr(datum.getUpdateTime(), DateTimeUtil.DATETIME_FORMAT) + ","
                    + datum.getUpdator());
            if (SHJLEnum.SHJLTaskNameEnum.REGISTER_OPENCARD.getType() == datum.getTaskNameType()
                    || SHJLEnum.SHJLTaskNameEnum.CONSUMPTION_POINTS.getType() == datum.getTaskNameType()) {
                RegCardOrBonusPointsConfig regCardOrBonusPointsConfig = JsonUtil.string2Obj(datum.getTaskBaseInfo(), RegCardOrBonusPointsConfig.class);
                if (regCardOrBonusPointsConfig != null) {
                    if (regCardOrBonusPointsConfig.getTaskPrice() != null) {
                        datum.setTaskPriceStr(regCardOrBonusPointsConfig.getTaskPrice() + "金币");
                    }
                    if (regCardOrBonusPointsConfig.getTaskQuota() != null) {
                        datum.setTaskQuotaStr(regCardOrBonusPointsConfig.getTaskQuota() + "个");
                    }
                }
            }
            if (SHJLEnum.SHJLTaskNameEnum.ONLINE_RETAILERS.getType() == datum.getTaskNameType()) {
                OnlineRetailersConfig onlineRetailersConfig = JsonUtil.string2Obj(datum.getTaskBaseInfo(), OnlineRetailersConfig.class);
                if (onlineRetailersConfig != null) {
                    if (SHJLEnum.SHJLReWardWayEnum.FIXED_AMOUNT_REWARD.getType() == onlineRetailersConfig.getRewardWay().get(0)) {
                        if (onlineRetailersConfig.getTaskPrice() != null) {
                            datum.setTaskPriceStr(onlineRetailersConfig.getTaskPrice() + "金币");
                        }
                        if (onlineRetailersConfig.getTaskQuota() != null) {
                            datum.setTaskQuotaStr(onlineRetailersConfig.getTaskQuota() + "个");
                        }
                    }
                    if (SHJLEnum.SHJLReWardWayEnum.SALES_SHARE.getType() == onlineRetailersConfig.getRewardWay().get(0)) {
                        if (onlineRetailersConfig.getRewardDivide() != null) {
                            datum.setTaskPriceStr("分成" + onlineRetailersConfig.getRewardDivide() + "%");
                        }
                        if (SHJLEnum.SHJLOnlineRetailersBudgetEnum.NO_LIMIT.getType() == onlineRetailersConfig.getTaskTotalPriceType().get(0)) {
                            datum.setTaskQuotaStr(SHJLEnum.SHJLOnlineRetailersBudgetEnum.NO_LIMIT.getValue());
                        }
                        if (SHJLEnum.SHJLOnlineRetailersBudgetEnum.LIMITED.getType() == onlineRetailersConfig.getTaskTotalPriceType().get(0)) {
                            datum.setTaskQuotaStr(onlineRetailersConfig.getTaskTotalPrice().toString() + "金币");
                        }
                    }
                }
            }
        }
        return new BizResult<>(pageInfo);
    }

    /**
     * 商户激励任务配置详情
     */
    public BizResult<QryTaskConfigPageRes> qryTaskConfigDetail(QryTaskConfigReq req) {
        SHJLTaskConfig shjlTaskConfig = SHJLTaskConfig.CreateEntity(SHJLTaskConfig.class);
        shjlTaskConfig.setId(req.getId());
        SHJLTaskConfig shjlTaskConfigDetail = taskConfigRepository.queryById(shjlTaskConfig);
        if (shjlTaskConfigDetail == null) {
            throw new BizException(-1, "该信息不存在！");
        }
        QryTaskConfigPageRes qryTaskConfigPageRes = new QryTaskConfigPageRes();
        BeanUtils.copyProperties(shjlTaskConfigDetail, qryTaskConfigPageRes);
        qryTaskConfigPageRes.setTaskStartTimeStr(DateTimeUtil.getLocalDateTimeToStr(shjlTaskConfigDetail.getTaskStartTime(),
                DateTimeUtil.DATETIME_FORMAT));
        qryTaskConfigPageRes.setTaskEndTimeStr(DateTimeUtil.getLocalDateTimeToStr(shjlTaskConfigDetail.getTaskEndTime(),
                DateTimeUtil.DATETIME_FORMAT));
        if (SHJLEnum.SHJLTaskNameEnum.REGISTER_OPENCARD.getType() == shjlTaskConfigDetail.getTaskNameType()
                || SHJLEnum.SHJLTaskNameEnum.CONSUMPTION_POINTS.getType() == shjlTaskConfigDetail.getTaskNameType()) {
            RegCardOrBonusPointsConfig regCardOrBonusPoints = JsonUtil.string2Obj(shjlTaskConfigDetail.getTaskBaseInfo(), RegCardOrBonusPointsConfig.class);
            qryTaskConfigPageRes.setRegCardOrBonusPointsConfig(regCardOrBonusPoints);
        } else if (SHJLEnum.SHJLTaskNameEnum.ONLINE_RETAILERS.getType() == shjlTaskConfigDetail.getTaskNameType()) {
            OnlineRetailersConfig onlineRetailersConfig = JsonUtil.string2Obj(shjlTaskConfigDetail.getTaskBaseInfo(), OnlineRetailersConfig.class);
            qryTaskConfigPageRes.setOnlineRetailersConfig(onlineRetailersConfig);
        }
        List<Long> storeIds = new ArrayList<>();
        if (!CollectionUtils.isEmpty(shjlTaskConfigDetail.getStoreIds())) {
            storeIds = shjlTaskConfigDetail.getStoreIds();
        }
        qryTaskConfigPageRes.setStoreIds(storeIds);
        return new BizResult<>(qryTaskConfigPageRes);
    }

    /**
     * 商户激励任务配置修改
     */
    public BizResult<Boolean> updateTaskConfig(UpdateTaskConfigReq req) {
        SHJLTaskConfig shjlTaskConfig = SHJLTaskConfig.CreateEntity(SHJLTaskConfig.class);
        shjlTaskConfig.setId(req.getId());
        SHJLTaskConfig shjlTaskConfigDetail = taskConfigRepository.queryById(shjlTaskConfig);
        if (shjlTaskConfigDetail == null) {
            throw new BizException(-1, "该配置不存在");
        }
        defaualVal(shjlTaskConfig);
        if (req.getUpdateType() == 1) {//恢复
            shjlTaskConfig.setTaskEnableStatus(SHJLEnum.SHJLTaskEnableStatusEnum.NORMAL.getType());
        } else if (req.getUpdateType() == 2) {//冻结
            shjlTaskConfig.setTaskEnableStatus(SHJLEnum.SHJLTaskEnableStatusEnum.FROZEN.getType());
        } else if (req.getUpdateType() == 3) {//编辑
            BeanUtils.copyProperties(req, shjlTaskConfig);
            shjlTaskConfig.setTaskName(SHJLEnum.SHJLTaskNameEnum.getValue(req.getTaskNameType()));
            shjlTaskConfig.setTaskStartTime(DateTimeUtil.rfc3339ToLocalDateTime(req.getTaskStartTime(), DateTimeUtil.DATETIME_FORMAT));
            shjlTaskConfig.setTaskEndTime(DateTimeUtil.rfc3339ToLocalDateTime(req.getTaskEndTime(), DateTimeUtil.DATETIME_FORMAT));
            if (SHJLEnum.SHJLTaskNameEnum.REGISTER_OPENCARD.getType() == req.getTaskNameType()
                    || SHJLEnum.SHJLTaskNameEnum.CONSUMPTION_POINTS.getType() == req.getTaskNameType()) {
                RegCardOrBonusPointsConfig taskBaseInfoReq = req.getRegCardOrBonusPointsConfig();
                taskBaseInfoReq.setTaskNameType(req.getTaskNameType());
                taskBaseInfoReq.setTaskName(SHJLEnum.SHJLTaskNameEnum.getValue(req.getTaskNameType()));
                shjlTaskConfig.setTaskBaseInfo(JsonUtil.obj2String(taskBaseInfoReq));
            } else if (SHJLEnum.SHJLTaskNameEnum.ONLINE_RETAILERS.getType() == req.getTaskNameType()) {
                OnlineRetailersConfig taskBaseInfoReq = req.getOnlineRetailersConfig();
                taskBaseInfoReq.setTaskNameType(req.getTaskNameType());
                taskBaseInfoReq.setTaskName(SHJLEnum.SHJLTaskNameEnum.getValue(req.getTaskNameType()));
                taskBaseInfoReq.setRewardWayName(SHJLEnum.SHJLReWardWayEnum.getValue(taskBaseInfoReq.getRewardWay().get(0)));
                if (!CollectionUtils.isEmpty(taskBaseInfoReq.getTaskTotalPriceType())) {
                    taskBaseInfoReq.setTaskTotalPriceTypeName(SHJLEnum.SHJLOnlineRetailersBudgetEnum.getValue(taskBaseInfoReq.getTaskTotalPriceType().get(0)));
                }
                shjlTaskConfig.setTaskBaseInfo(JsonUtil.obj2String(taskBaseInfoReq));
            }
        } else {
            throw new BizException(-1, "更新类型不存在");
        }
        return new BizResult<>(taskConfigRepository.updateById(shjlTaskConfig));
    }

    /**
     * 商户激励账号管理列表
     */
    public BizResult<Pager<QryUserManagerRes>> qryUserManagerPage(QryUserMangerPageReq req) {
        Pager<QryUserManagerRes> pageInfo = userManagerRepository.qryUserManagerPage(req);
        for (QryUserManagerRes datum : pageInfo.getData()) {
            datum.setIdStr(datum.getId().toString());
            if (datum.getRoleType() != null) {
                datum.setRoleTypeStr(SHJLEnum.SHJLUserRoleEnum.getValue(datum.getRoleType()));
            }
            datum.setUserStatusStr(SHJLEnum.SHJLUserStatusEnum.getValue(datum.getUserStatus()));
            if (datum.getCreateTime() != null) {
                datum.setCreateTimeStr(DateTimeUtil.getLocalDateTimeToStr(datum.getCreateTime(), DateTimeUtil.DATETIME_FORMAT));
            }
        }
        return new BizResult<>(pageInfo);
    }

    /**
     * 商户激励账号管理修改
     */
    public BizResult<Boolean> updateUserManager(UpdateUserManagerReq req) {
        SHJLUserManager shjlUserManager = SHJLUserManager.CreateEntity(SHJLUserManager.class);
        shjlUserManager.setId(req.getId());
        SHJLUserManager shjlUserManagerDetail = userManagerRepository.queryById(shjlUserManager);
        if (shjlUserManagerDetail == null) {
            throw new BizException(-1, "该信息不存在！");
        }
        defaualVal(shjlUserManager);
        if (req.getUpdateType() == 1) {//恢复
            shjlUserManager.setUserStatus(SHJLEnum.SHJLUserStatusEnum.NORMAL.getType());
        } else if (req.getUpdateType() == 2) {//冻结
            shjlUserManager.setUserStatus(SHJLEnum.SHJLUserStatusEnum.FROZEN.getType());
        } else if (req.getUpdateType() == 3) {//编辑
            shjlUserManager.setRoleType(req.getRoleType());
            shjlUserManager.setPhone(req.getPhone());
        } else if (req.getUpdateType() == 4) {//删除
            shjlUserManager.setIsDel(true);
        } else {
            throw new BizException(-1, "更新类型不存在！");
        }
        return new BizResult<>(userManagerRepository.updateById(shjlUserManager));
    }

    /**
     * 商户激励账号管理详情
     */
    public BizResult<QryUserManagerRes> qryUserManagerDetail(QryUserManagerReq req) {
        SHJLUserManager shjlUserManager = SHJLUserManager.CreateEntity(SHJLUserManager.class);
        shjlUserManager.setId(req.getId());
        SHJLUserManager shjlUserManagerDetail = userManagerRepository.queryById(shjlUserManager);
        if (shjlUserManagerDetail == null) {
            throw new BizException(-1, "该信息不存在！");
        }
        QryUserManagerRes qryUserManagerRes = new QryUserManagerRes();
        BeanUtils.copyProperties(shjlUserManagerDetail, qryUserManagerRes);
        return new BizResult<>(qryUserManagerRes);
    }

    /**
     * 商户激励任务审核（最外层）列表
     */
    public BizResult<Pager<QryTaskInfoRes>> qryTaskInfoPage(QryTaskInfoPageReq req) {
        Pager<QryTaskInfoRes> pageInfo = taskInfoRepository.qryTaskInfoPage(req);
        for (QryTaskInfoRes datum : pageInfo.getData()) {
            datum.setTaskImplementTime(DateTimeUtil.getLocalDateTimeToStr(datum.getTaskImplementStartTime(), DateTimeUtil.DATE_FORMAT) + " ~ "
                    + DateTimeUtil.getLocalDateTimeToStr(datum.getTaskImplementEndTime(), DateTimeUtil.DATE_FORMAT));
            datum.setExamineStatusStr(SHJLEnum.SHJLTaskExamineStatusEnum.getValue(datum.getExamineStatus()));
        }
        return new BizResult<>(pageInfo);
    }

    /**
     * 商户激励任务审核列表(人层面 第二层)
     */
    public BizResult<Pager<QryTaskInfoToPeopleRes>> qryTaskInfoToPeoplePage(QryTaskInfoToPeoplePageReq req) {
        Pager<QryTaskInfoToPeopleRes> pageInfo = taskInfoToPeopleRepository.qryTaskInfoToPeoplePage(req);
        for (QryTaskInfoToPeopleRes datum : pageInfo.getData()) {
            datum.setTaskImplementTime(DateTimeUtil.getLocalDateTimeToStr(datum.getTaskImplementStartTime(), DateTimeUtil.DATE_FORMAT) + " ~ "
                    + DateTimeUtil.getLocalDateTimeToStr(datum.getTaskImplementEndTime(), DateTimeUtil.DATE_FORMAT));
            datum.setExamineStatusStr(SHJLEnum.SHJLTaskExamineStatusEnum.getValue(datum.getExamineStatus()));
            if (datum.getExamineResult() != null) {
                datum.setExamineResultStr(SHJLEnum.SHJLTaskexamineResultEnum.getValue(datum.getExamineResult()));
            }
        }
        return new BizResult<>(pageInfo);
    }

    /**
     * 商户激励任务审核详情列表
     */
    public BizResult<Pager<QryTaskInfoDetailRes>> qryTaskInfoDetailPage(QryTaskInfoDetailPageReq req) {
        Pager<QryTaskInfoDetailRes> pageInfo = taskInfoDetailRepository.qryTaskInfoDetailPage(req);
        for (QryTaskInfoDetailRes datum : pageInfo.getData()) {
            datum.setTaskExamineTime(DateTimeUtil.getLocalDateTimeToStr(datum.getTaskExamineStartTime(), DateTimeUtil.DATE_FORMAT) + " ~ "
                    + DateTimeUtil.getLocalDateTimeToStr(datum.getTaskExamineEndTime(), DateTimeUtil.DATE_FORMAT));
        }
        return new BizResult<>(pageInfo);
    }

    /**
     * 商户激励奖励发放列表
     */
    public BizResult<Pager<QryAwardInfoRes>> qryAwardInfoPage(QryTaskInfoPageReq req) {
        Pager<QryTaskInfoRes> qryTaskInfoResPager = taskInfoRepository.qryTaskInfoPage(req);
        List<QryAwardInfoRes> qryAwardInfoResList = new ArrayList<>();
        if (!CollectionUtils.isEmpty(qryTaskInfoResPager.getData())) {
            for (QryTaskInfoRes datum : qryTaskInfoResPager.getData()) {
                QryAwardInfoRes qryAwardInfoRes = new QryAwardInfoRes();
                BeanUtils.copyProperties(datum, qryAwardInfoRes);
                qryAwardInfoRes.setTaskImplementTime(DateTimeUtil.getLocalDateTimeToStr(datum.getTaskImplementStartTime(), DateTimeUtil.DATE_FORMAT)
                        + " ~ "
                        + DateTimeUtil.getLocalDateTimeToStr(datum.getTaskImplementEndTime(), DateTimeUtil.DATE_FORMAT));
                qryAwardInfoRes.setExamineStatusStr(SHJLEnum.SHJLTaskExamineStatusEnum.getValue(datum.getExamineStatus()));
                qryAwardInfoRes.setSettlementStatusStr(SHJLEnum.SHJLTaskSettlementStatusEnum.getValue(datum.getSettlementStatus()));
                qryAwardInfoResList.add(qryAwardInfoRes);
            }
        }
        Pager<QryAwardInfoRes> pageInfo = new Pager<>(req.getPageIndex(), req.getPageSize(), qryTaskInfoResPager.getTotalCount(), qryAwardInfoResList);
        return new BizResult<>(pageInfo);
    }

    /**
     * 商户激励结算明细列表
     */
    public BizResult<Pager<QryAwardToPeopleRes>> qryAwardToPeoplePage(QryTaskInfoToPeoplePageReq req) {
        Pager<QryTaskInfoToPeopleRes> resPager = taskInfoToPeopleRepository.qryTaskInfoToPeoplePage(req);
        List<QryAwardToPeopleRes> qryAwardToPeopleList = new ArrayList<>();
        if (!CollectionUtils.isEmpty(resPager.getData())) {
            for (QryTaskInfoToPeopleRes datum : resPager.getData()) {
                QryAwardToPeopleRes qryAwardToPeopleRes = new QryAwardToPeopleRes();
                BeanUtils.copyProperties(datum, qryAwardToPeopleRes);
                qryAwardToPeopleRes.setTaskImplementTime(DateTimeUtil.getLocalDateTimeToStr(datum.getTaskImplementStartTime(), DateTimeUtil.DATE_FORMAT)
                        + " ~ "
                        + DateTimeUtil.getLocalDateTimeToStr(datum.getTaskImplementEndTime(), DateTimeUtil.DATE_FORMAT));
                if (qryAwardToPeopleRes.getExamineStatus() != null) {
                    qryAwardToPeopleRes.setExamineStatusStr(SHJLEnum.SHJLTaskExamineStatusEnum.getValue(datum.getExamineStatus()));
                }
                if (qryAwardToPeopleRes.getSettlementStatus() != null) {
                    qryAwardToPeopleRes.setSettlementStatusStr(SHJLEnum.SHJLTaskSettlementStatusEnum.getValue(datum.getSettlementStatus()));
                }
                if (datum.getExamineResult() != null) {
                    qryAwardToPeopleRes.setExamineResultStr(SHJLEnum.SHJLTaskexamineResultEnum.getValue(datum.getExamineResult()));
                }
                qryAwardToPeopleList.add(qryAwardToPeopleRes);
            }
        }
        Pager<QryAwardToPeopleRes> pageInfo = new Pager<>(req.getPageIndex(), req.getPageSize(), resPager.getTotalCount(), qryAwardToPeopleList);
        return new BizResult<>(pageInfo);
    }

    /**
     * 商户激励任务统计列表
     */
    public BizResult<Pager<QryTaskStatisticsRes>> qryTaskStatisticsPage(QryTaskStatisticsPageReq req) {
        Pager<QryTaskStatisticsRes> pageInfo = taskStatisticsRepository.qryTaskStatisticsPage(req);
        for (QryTaskStatisticsRes datum : pageInfo.getData()) {
            datum.setTaskTime(DateTimeUtil.getLocalDateTimeToStr(datum.getTaskStartTime(), DateTimeUtil.DATE_FORMAT) + " ~ "
                    + DateTimeUtil.getLocalDateTimeToStr(datum.getTaskEndTime(), DateTimeUtil.DATE_FORMAT));
            datum.setTaskStatusStr(SHJLEnum.SHJLTaskStatusEnum.getValue(datum.getTaskStatus()));
        }
        return new BizResult<>(pageInfo);
    }

    /**
     * 商户激励奖励发放修改
     */
    public BizResult<Boolean> updateAwardInfo(UpdateAwardInfoReq req) {
        SHJLTaskInfo shjlTaskInfoById = SHJLTaskInfo.CreateEntity(SHJLTaskInfo.class);
        shjlTaskInfoById.setId(req.getId());
        SHJLTaskInfo shjlTaskInfoDetail = taskInfoRepository.queryById(shjlTaskInfoById);
        if (shjlTaskInfoDetail == null) {
            throw new BizException(-1, "该奖励信息不存在！");
        }
        if (shjlTaskInfoDetail.getExamineStatus() != SHJLEnum.SHJLTaskExamineStatusEnum.EXAMINED.getType()) {
            throw new BizException(-1, "任务为审核通过！");
        }
        if (req.getUpdateType() == 1) {//结算
            //更新第二层表信息
            QryTaskInfoToPeoplePageReq infoToPeoplePageReq = new QryTaskInfoToPeoplePageReq();
            infoToPeoplePageReq.setMallID(req.getMallID());
            infoToPeoplePageReq.setPageIndex(0);
            infoToPeoplePageReq.setTaskId(shjlTaskInfoDetail.getTaskId());
            infoToPeoplePageReq.setTaskImplement(shjlTaskInfoDetail.getTaskImplement());
            Pager<QryTaskInfoToPeopleRes> pageInfo = taskInfoToPeopleRepository.qryTaskInfoToPeoplePage(infoToPeoplePageReq);
            if (CollectionUtils.isEmpty(pageInfo.getData())) {
                throw new BizException(-1, "结算明细内容不存在！");
            }
            List<Long> ids = new ArrayList<>();
            for (QryTaskInfoToPeopleRes datum : pageInfo.getData()) {
                ids.add(datum.getId());
            }
            SHJLTaskInfoToPeople shjlTaskInfoToPeopleUp = SHJLTaskInfoToPeople.CreateEntity(SHJLTaskInfoToPeople.class);
            shjlTaskInfoToPeopleUp.setSettlementStatus(SHJLEnum.SHJLTaskSettlementStatusEnum.SETTLEMENTED.getType());
            shjlTaskInfoToPeopleUp.setSettlementTime(LocalDateTime.now());
            shjlTaskInfoToPeopleUp.setSettlementName(AuthContextUtil.getCurrentUser().getName());
            taskInfoToPeopleRepository.updateList(ids, shjlTaskInfoToPeopleUp);
            //更新最外层表信息
            SHJLTaskInfo shjlTaskInfoUpById = SHJLTaskInfo.CreateEntity(SHJLTaskInfo.class);
            shjlTaskInfoUpById.setId(req.getId());
            shjlTaskInfoUpById.setSettlementStatus(SHJLEnum.SHJLTaskSettlementStatusEnum.SETTLEMENTED.getType());
            shjlTaskInfoUpById.setSettlementTime(LocalDateTime.now());
            shjlTaskInfoUpById.setSettlementName(AuthContextUtil.getCurrentUser().getName());
            defaualVal(shjlTaskInfoUpById);
            taskInfoRepository.updateById(shjlTaskInfoUpById);
        } else {
            throw new BizException(-1, "更新类型不存在！");
        }
        return new BizResult<>(true);
    }

    /**
     * 商户激励任务审核列表(人层面 第二层)批量审核
     */
    public BizResult<Boolean> batchExamineTask(BatchExamineTaskReq req) throws InterruptedException {
        //中间层ids
        List<Long> ids = req.getIds().stream().distinct().collect(Collectors.toList());
        //查询中间层ids的信息
        QryTaskInfoToPeoplePageReq qryTaskInfoToPeoplePageReq = new QryTaskInfoToPeoplePageReq();
        qryTaskInfoToPeoplePageReq.setPageIndex(0);
        qryTaskInfoToPeoplePageReq.setIds(req.getIds());
        qryTaskInfoToPeoplePageReq.setMallID(req.getMallID());
        List<QryTaskInfoToPeopleRes> data = taskInfoToPeopleRepository.qryTaskInfoToPeoplePage(qryTaskInfoToPeoplePageReq).getData();
        if (CollectionUtils.isEmpty(data)) {
            throw new BizException(-1, "任务审核列表信息不存在！");
        }
        //查询最底层信息
        QryTaskInfoDetailPageReq qryTaskInfoDetailPageReq = new QryTaskInfoDetailPageReq();
        qryTaskInfoDetailPageReq.setMallID(req.getMallID());
        qryTaskInfoDetailPageReq.setPageIndex(0);
        qryTaskInfoDetailPageReq.setTaskId(data.get(0).getTaskId());
        qryTaskInfoDetailPageReq.setTaskImplement(data.get(0).getTaskImplement());
        List<Long> userIds = data.stream().map(QryTaskInfoToPeopleRes :: getUserId).collect(Collectors.toList());
        qryTaskInfoDetailPageReq.setUserIds(userIds);
        qryTaskInfoDetailPageReq.setExamineStatus(SHJLEnum.SHJLTaskExamineStatusEnum.TO_BE_EXAMINE.getType());
        qryTaskInfoDetailPageReq.setMallID(req.getMallID());
        List<QryTaskInfoDetailRes> detailRes = taskInfoDetailRepository.qryTaskInfoDetailPage(qryTaskInfoDetailPageReq).getData();
        if (CollectionUtils.isEmpty(detailRes)) {
            throw new BizException(-1, "审核详情信息不存在");
        }
        List<Long> detailIds = detailRes.stream().map(BaseDto::getId).collect(Collectors.toList());
        //查询最外层信息
        QryTaskInfoPageReq qryTaskInfoPageReq = new QryTaskInfoPageReq();
        qryTaskInfoPageReq.setPageIndex(0);
        qryTaskInfoPageReq.setTaskId(data.get(0).getTaskId());
        qryTaskInfoPageReq.setTaskImplement(data.get(0).getTaskImplement());
        qryTaskInfoPageReq.setMallID(req.getMallID());
        List<QryTaskInfoRes> qryTaskInfoRes = taskInfoRepository.qryTaskInfoPage(qryTaskInfoPageReq).getData();
        if (qryTaskInfoRes.size() != 1) {
            throw new BizException(-1, "查询任务审核信息异常！");
        }
        //查询任务配置信息
        SHJLTaskConfig shjlTaskConfig = SHJLTaskConfig.CreateEntity(SHJLTaskConfig.class);
        shjlTaskConfig.setId(qryTaskInfoRes.get(0).getTaskId());
        SHJLTaskConfig taskConfigDetail = taskConfigRepository.queryById(shjlTaskConfig);
        if (taskConfigDetail == null) {
            throw new BizException(-1, "任务配置信息不存在！");
        }
        //更新任务详情最底层
        SHJLTaskInfoDetail shjlTaskInfoDetail = SHJLTaskInfoDetail.CreateEntity(SHJLTaskInfoDetail.class);
        shjlTaskInfoDetail.setExamineStatus(SHJLEnum.SHJLTaskExamineStatusEnum.EXAMINED.getType());
        if (req.getUpdateType() == 1) {//通过
            shjlTaskInfoDetail.setExamineResult(SHJLEnum.SHJLTaskexamineResultEnum.PASSED.getType());
        } else if (req.getUpdateType() == 2) {//驳回
            shjlTaskInfoDetail.setExamineResult(SHJLEnum.SHJLTaskexamineResultEnum.REJECT.getType());
        } else {
            throw new BizException(-1, "更新类型不存在");
        }
        shjlTaskInfoDetail.setExamineReason(req.getContent());
        Boolean detailFlag = taskInfoDetailRepository.updateList(detailIds, shjlTaskInfoDetail);
        log.info("更新最底层信息入参IDS：" + detailIds);
        if (!detailFlag) {
            throw new BizException(-1, "更新任务基础信息失败");
        }
        //更新任务审核列表(人层面 第二层)
        SHJLTaskInfoToPeople shjlTaskInfoToPeople = SHJLTaskInfoToPeople.CreateEntity(SHJLTaskInfoToPeople.class);
        shjlTaskInfoToPeople.setExamineStatus(SHJLEnum.SHJLTaskExamineStatusEnum.EXAMINED.getType());
        shjlTaskInfoToPeople.setExamineTime(LocalDateTime.now());
        shjlTaskInfoToPeople.setExamineName(AuthContextUtil.getCurrentUser().getName());
        shjlTaskInfoToPeople.setExamineReason(req.getContent());
        if (req.getUpdateType() == 1) {//通过
            shjlTaskInfoToPeople.setExamineResult(SHJLEnum.SHJLTaskexamineResultEnum.PASSED.getType());
        } else if (req.getUpdateType() == 2) {//驳回
            shjlTaskInfoToPeople.setExamineResult(SHJLEnum.SHJLTaskexamineResultEnum.REJECT.getType());
        } else {
            throw new BizException(-1, "更新类型不存在");
        }
        Boolean toPeopleFlag = taskInfoToPeopleRepository.updateList(ids, shjlTaskInfoToPeople);
        Thread.sleep(500);
        log.info("更新任务审核列表信息入参IDS：" + ids);
        if (!toPeopleFlag) {
            throw new BizException(-1, "更新任务审核列表信息失败");
        }
        //更新最外层信息
        SHJLTaskInfo shjlTaskInfo = SHJLTaskInfo.CreateEntity(SHJLTaskInfo.class);
        shjlTaskInfo.setId(qryTaskInfoRes.get(0).getId());
        //设置审批人信息
        String examineName = qryTaskInfoRes.get(0).getExamineName();
        if (StringUtils.isBlank(examineName)) {
            examineName = AuthContextUtil.getCurrentUser().getName();
        } else {
            List<String> names = new ArrayList<>(Arrays.asList(examineName.split(";")));
            String authName = AuthContextUtil.getCurrentUser().getName();
            if (!names.contains(authName)) {
                examineName = examineName + ";" + authName;
            }
        }
        shjlTaskInfo.setExamineName(examineName);
        //当为驳回时  更新最外层完成数 奖励金币
        if (req.getUpdateType() == 2) {//驳回
            Long nowFinishCount = qryTaskInfoRes.get(0).getFinishCount();
            Long nowCoins = qryTaskInfoRes.get(0).getRewardGoldCoins();
            Long delFinishCount = data.stream().mapToLong(QryTaskInfoToPeopleRes :: getFinishCount).sum();
            Long delCoins = data.stream().mapToLong(QryTaskInfoToPeopleRes :: getRewardGoldCoins).sum();
            shjlTaskInfo.setFinishCount(nowFinishCount - delFinishCount);
            shjlTaskInfo.setRewardGoldCoins(nowCoins - delCoins);
            //更新任务配置信息
            //当为注册开卡 积分消费时  更新额度和总预算
            if (SHJLEnum.SHJLTaskNameEnum.REGISTER_OPENCARD.getType() == taskConfigDetail.getTaskNameType() ||
                    SHJLEnum.SHJLTaskNameEnum.CONSUMPTION_POINTS.getType() == taskConfigDetail.getTaskNameType()) {
                RegCardOrBonusPointsConfig regCardOrBonusPoints = JsonUtil.string2Obj(taskConfigDetail.getTaskBaseInfo(), RegCardOrBonusPointsConfig.class);
                Long nowTaskQuota = regCardOrBonusPoints.getTaskQuota();
                regCardOrBonusPoints.setTaskQuota(nowTaskQuota + delFinishCount);
                regCardOrBonusPoints.setTaskTotalPrice(regCardOrBonusPoints.getTaskPrice() * regCardOrBonusPoints.getTaskQuota());
                shjlTaskConfig.setTaskBaseInfo(JsonUtil.obj2String(regCardOrBonusPoints));
                //如果状态为已结束  判断时间  是否改为正常
                if (SHJLEnum.SHJLTaskEnableStatusEnum.FINISHED.getType() == taskConfigDetail.getTaskEnableStatus()) {
                    //判断时间
                    if (taskConfigDetail.getTaskEndTime().isAfter(LocalDateTime.now())) {
                        shjlTaskConfig.setTaskEnableStatus(SHJLEnum.SHJLTaskEnableStatusEnum.NORMAL.getType());
                        //更新统计表状态
                        SHJLTaskStatistics shjlTaskStatistics = new SHJLTaskStatistics();
                        shjlTaskStatistics.setTaskStatus(SHJLEnum.SHJLTaskStatusEnum.BEING.getType());
                        List<Long> taskIds = new ArrayList<>();
                        taskIds.add(taskConfigDetail.getId());
                        taskStatisticsRepository.updateByTaskIds(taskIds, shjlTaskStatistics);
                    }
                }
                shjlTaskConfig.setCompletedNum(taskConfigDetail.getCompletedNum() - delFinishCount);
                defaualVal(shjlTaskConfig);
                taskConfigRepository.updateById(shjlTaskConfig);
            }
            //当为电商时  更新额度和总预算
            if (SHJLEnum.SHJLTaskNameEnum.ONLINE_RETAILERS.getType() == taskConfigDetail.getTaskNameType()) {
                OnlineRetailersConfig onlineRetailersConfig = JsonUtil.string2Obj(taskConfigDetail.getTaskBaseInfo(), OnlineRetailersConfig.class);
                //当为奖励方式为销售分成 且 任务预算条件为预算上限时 更新总预算
                if (SHJLEnum.SHJLReWardWayEnum.SALES_SHARE.getType() == onlineRetailersConfig.getRewardWay().get(0)
                        && SHJLEnum.SHJLOnlineRetailersBudgetEnum.LIMITED.getType() == onlineRetailersConfig.getTaskTotalPriceType().get(0)) {
                    onlineRetailersConfig.setTaskTotalPrice(onlineRetailersConfig.getTaskTotalPrice() + delCoins);
                    shjlTaskConfig.setTaskBaseInfo(JsonUtil.obj2String(onlineRetailersConfig));
                    //如果状态为已结束  判断时间  是否改为正常
                    if (SHJLEnum.SHJLTaskEnableStatusEnum.FINISHED.getType() == taskConfigDetail.getTaskEnableStatus()) {
                        //判断时间
                        if (taskConfigDetail.getTaskEndTime().isAfter(LocalDateTime.now())) {
                            shjlTaskConfig.setTaskEnableStatus(SHJLEnum.SHJLTaskEnableStatusEnum.NORMAL.getType());
                            //更新统计表状态
                            SHJLTaskStatistics shjlTaskStatistics = new SHJLTaskStatistics();
                            shjlTaskStatistics.setTaskStatus(SHJLEnum.SHJLTaskStatusEnum.BEING.getType());
                            List<Long> taskIds = new ArrayList<>();
                            taskIds.add(taskConfigDetail.getId());
                            taskStatisticsRepository.updateByTaskIds(taskIds, shjlTaskStatistics);
                        }
                    }
                    shjlTaskConfig.setCompletedNum(taskConfigDetail.getCompletedNum() - delCoins);
                    defaualVal(shjlTaskConfig);
                    taskConfigRepository.updateById(shjlTaskConfig);
                }
                //当奖励方式为固定金额 更新额度和总预算
                if (SHJLEnum.SHJLReWardWayEnum.FIXED_AMOUNT_REWARD.getType() == onlineRetailersConfig.getRewardWay().get(0)) {
                    Long nowTaskQuota = onlineRetailersConfig.getTaskQuota();
                    onlineRetailersConfig.setTaskQuota(nowTaskQuota + delFinishCount);
                    onlineRetailersConfig.setTaskTotalPrice(onlineRetailersConfig.getTaskPrice() * onlineRetailersConfig.getTaskQuota());
                    shjlTaskConfig.setTaskBaseInfo(JsonUtil.obj2String(onlineRetailersConfig));
                    //如果状态为已结束  判断时间  是否改为正常
                    if (SHJLEnum.SHJLTaskEnableStatusEnum.FINISHED.getType() == taskConfigDetail.getTaskEnableStatus()) {
                        //判断时间
                        if (taskConfigDetail.getTaskEndTime().isAfter(LocalDateTime.now())) {
                            shjlTaskConfig.setTaskEnableStatus(SHJLEnum.SHJLTaskEnableStatusEnum.NORMAL.getType());
                            //更新统计表状态
                            SHJLTaskStatistics shjlTaskStatistics = new SHJLTaskStatistics();
                            shjlTaskStatistics.setTaskStatus(SHJLEnum.SHJLTaskStatusEnum.BEING.getType());
                            List<Long> taskIds = new ArrayList<>();
                            taskIds.add(taskConfigDetail.getId());
                            taskStatisticsRepository.updateByTaskIds(taskIds, shjlTaskStatistics);
                        }
                    }
                    shjlTaskConfig.setCompletedNum(taskConfigDetail.getCompletedNum() - delFinishCount);
                    defaualVal(shjlTaskConfig);
                    taskConfigRepository.updateById(shjlTaskConfig);
                }
            }
        }
        //查询第二层剩余审核数量
        QryTaskInfoToPeoplePageReq qryCount = new QryTaskInfoToPeoplePageReq();
        qryCount.setPageIndex(0);
        qryCount.setTaskId(qryTaskInfoRes.get(0).getTaskId());
        qryCount.setTaskImplement(qryTaskInfoRes.get(0).getTaskImplement());
        qryCount.setExamineStatus(SHJLEnum.SHJLTaskExamineStatusEnum.TO_BE_EXAMINE.getType());
        qryCount.setMallID(req.getMallID());
        log.info("qryCount信息" + JsonUtil.obj2String(qryCount));
        int count = taskInfoToPeopleRepository.qryTaskInfoToPeoplePage(qryCount).getData().size();
        log.info("count数量" + count);
        if (count == 0) {
            //更新最外层为已审核
            shjlTaskInfo.setExamineStatus(SHJLEnum.SHJLTaskExamineStatusEnum.EXAMINED.getType());
            shjlTaskInfo.setExamineTime(LocalDateTime.now());
        } else {
            //再次查询
            int countTwo = taskInfoToPeopleRepository.qryTaskInfoToPeoplePage(qryCount).getData().size();
            if (countTwo == 0) {
                //更新最外层为已审核
                shjlTaskInfo.setExamineStatus(SHJLEnum.SHJLTaskExamineStatusEnum.EXAMINED.getType());
                shjlTaskInfo.setExamineTime(LocalDateTime.now());
            } else {
                //更新最外层为审核中
                shjlTaskInfo.setExamineStatus(SHJLEnum.SHJLTaskExamineStatusEnum.EXAMINING.getType());
            }
        }
        defaualVal(shjlTaskInfo);
        taskInfoRepository.updateById(shjlTaskInfo);
        return new BizResult<>(true);
    }

    public BizResult<Boolean> updateTaskInfoById(UpdateTaskInfoByIdReq req) {
        SHJLTaskInfo shjlTaskInfo = SHJLTaskInfo.CreateEntity(SHJLTaskInfo.class);
        shjlTaskInfo.setId(req.getId());
        SHJLTaskInfo taskInfoDetail = taskInfoRepository.queryById(shjlTaskInfo);
        if (taskInfoDetail == null) {
            throw new BizException(-1, "该数据不存在！");
        }
        if (req.getExamineStatus() != null) {
            shjlTaskInfo.setExamineStatus(req.getExamineStatus());
        }
        if (req.getSettlementStatus() != null) {
            shjlTaskInfo.setSettlementStatus(req.getSettlementStatus());
        }
        taskInfoRepository.updateById(shjlTaskInfo);
        return new BizResult<>(true);
    }
}
