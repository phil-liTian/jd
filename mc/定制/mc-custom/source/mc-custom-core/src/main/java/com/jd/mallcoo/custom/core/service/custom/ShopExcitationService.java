package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.jsonDto.shjl.OnlineRetailersConfig;
import com.jd.mallcoo.custom.common.jsonDto.shjl.RegCardOrBonusPointsConfig;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.*;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.GetUserRequest;
import com.jd.mallcoo.custom.core.client.wechar.dto.PhoneRequest;
import com.jd.mallcoo.custom.core.client.wechar.dto.wecharCodeJs;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedRepository;
import com.jd.mallcoo.custom.core.repository.mongo.shopexcitation.*;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.core.service.WeCharService;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.shjl.*;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.DigestUtils;
import com.jd.mallcoo.custom.common.enums.SHJLEnum;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

@Service
public class ShopExcitationService extends ServiceBase {
    @Autowired
    private SHJLUserManagerRepository shjlUserManagerRepository;
    @Autowired
    private SHJLTaskConfigRepository shjlTaskConfigRepository;
    @Autowired
    private SHJLTaskInfoDetailRepository shjlTaskInfoDetailRepository;
    @Autowired
    private SHJLTaskInfoRepository shjlTaskInfoRepository;
    @Autowired
    private SHJLTaskInfoToPeopleRepository shjlTaskInfoToPeopleRepository;
    @Autowired
    private SHJLTaskStatisticsRepository shjlTaskStatisticsRepository;
    @Autowired
    private WeCharService weCharService;
    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;
    @Autowired
    private SHJLBaseConfigRepository shjlBaseConfigRepository;
    @Autowired
    private RedisUtils redisTemplate;


    @Autowired
    private ClientUser clientUser;

    @Value("${mallcoo.ShopExcitation.Appid}")
    private String Appid;

    @Value("${mallcoo.ShopExcitation.Secret}")
    private String Secret;


    /**
     * 用户登录
     *
     * @param request
     * @return
     */
    public GetWeCharCodeResponse getWeCharCode(GetWeCharCodeRequest request) {
        var wecharCodeRespons = weCharService.getWeCharCode(new wecharCodeJs(Appid, Secret, request.getCode()));
        if (wecharCodeRespons.getErrcode().equals(0)) {
            var user = shjlUserManagerRepository.queryOne(Criteria.where("OpenId").is(wecharCodeRespons.getOpenid()));
            if (user == null) {
                user = SHJLUserManager.CreateEntity(SHJLUserManager.class);
                user.setOpenid(wecharCodeRespons.getOpenid());
                user.setUnionid(wecharCodeRespons.getUnionid());
                user.setUserStatus(SHJLEnum.SHJLUserStatusEnum.NOINFO.getType());
                user.setUserId(autoIncrementedRepository.getNextId(10000L, "SHJLUserManager", "UserId"));
            } else {
                user = user.CreateEntity();
            }
            user.setLastLoginTime(LocalDateTime.now());
            user = shjlUserManagerRepository.saveEntity(user);
            UserCache cache = new UserCache();
            BeanUtils.copyProperties(user, cache);

            var token = DigestUtils.md5DigestAsHex((user.getUserId()).toString().getBytes());
            redisTemplate.set(String.format("ShopExcitation:%s", token), cache, 24 * 60 * 60L);
            return new GetWeCharCodeResponse(token);
        } else {
            throw new BizException(0, wecharCodeRespons.getErrmsg());
        }
    }

    /**
     * 商场下拉
     *
     * @return
     */
    public List<DropDownMallResponse> dropDownMall() {
        var mallexconfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest("ShopExcitation.Malls", 10000L));
        if (mallexconfig.getCode() == 1) {
            return JsonUtil.json2List(mallexconfig.getData().getConfigValue(), DropDownMallResponse.class);
        } else {
            throw new BizException(0, "配置异常");
        }
    }

    /**
     * 获取用户信息
     *
     * @param request
     * @return
     */
    private SHJLUserManager getUser(ShopExcitationBase request) {
        SHJLUserManager user = new SHJLUserManager();
        var cache = redisTemplate.get(String.format("ShopExcitation:%s", request.getToken()));
        if (cache != null) {
            BeanUtils.copyProperties(cache, user);
            return user;
        } else {
            throw new BizException(401, "用户未登录");
        }
    }

    private SHJLUserManager getUser(ShopExcitationBase request, boolean indb) {
        if (indb) {
            var user = shjlUserManagerRepository.queryOne(Criteria.where("UserId").is(request.getUserId()).and("UserStatus").ne(SHJLEnum.SHJLUserStatusEnum.FROZEN.getType()));
            if (user == null) {
                throw new BizException(-2, "用户信息不存在");
            }
            return user;
        } else {
            return getUser(request);
        }
    }

    /**
     * 更新用户信息
     *
     * @param request
     * @return
     */
    public Boolean updateUserData(UpdateUserDataRequest request) {
        var user = getUser(request, true);
        user = user.CreateEntity(true);
        List<String> rk = new ArrayList<>();
        rk.add("roleType");
        user.delChange(rk);
        BeanUtils.copyProperties(request, user);
        user.setUserStatus(SHJLEnum.SHJLUserStatusEnum.NORMAL.getType());
        user.setStoreId(request.getShopId());
        user.setStoreName(request.getShopName());
        user.setMallid(request.getMallId());
        user = shjlUserManagerRepository.saveEntity(user);
        UserCache cache = new UserCache();
        BeanUtils.copyProperties(user, cache);
        var token = DigestUtils.md5DigestAsHex(user.getUserId().toString().getBytes());
        redisTemplate.set(String.format("ShopExcitation:%s", token), cache, 24 * 60 * 60L);
        return true;
    }

    /**
     * 用户是否有效
     *
     * @param request
     * @return
     */
    public Boolean userIsValid(ShopExcitationBase request) {
        var user = getUser(request, true);
        if (user.getUserStatus().equals(SHJLEnum.SHJLUserStatusEnum.NORMAL.getType())) {
            return true;
        } else {
            if (user.getUserStatus().equals(SHJLEnum.SHJLUserStatusEnum.FROZEN.getType())) {
                throw new BizException(0, "用户已冻结");
            }
            return false;
        }
    }

    /**
     * 获取用户手机号
     *
     * @param request
     * @return
     */
    public Boolean saveUserPhone(SaveUserMobile request) {
        var wecharPhoneData = weCharService.getuserphonenumber(Appid, Secret, new PhoneRequest(request.getCode()));
        if (wecharPhoneData.getErrcode() == 0) {
            var user = getUser(request, true);
            user = user.CreateEntity(true);
            List<String> rk = new ArrayList<>();
            rk.add("roleType");
            user.delChange(rk);
            user.setPhone(wecharPhoneData.getPhone_info().getPhoneNumber());
            user.setUserId(user.getUserId());
            shjlUserManagerRepository.saveEntity(user);
            UserCache cache = new UserCache();
            BeanUtils.copyProperties(user, cache);
            var token = DigestUtils.md5DigestAsHex(user.getUserId().toString().getBytes());
            redisTemplate.set(String.format("ShopExcitation:%s", token), cache, 24 * 60 * 60L);
            return true;
        }
        throw new BizException(0, wecharPhoneData.getErrmsg());
    }

    /**
     * 任务列表
     *
     * @param request
     * @return
     */
    public Pager<TaskListResponse> taskList(TaskListRequest request) {
        var user = getUser(request, true);
        Criteria taskTime;
        if (request.getType() == 0) {
            List<Integer> status = new ArrayList<>();
            status.add(SHJLEnum.SHJLTaskEnableStatusEnum.FINISHED.getType());
            status.add(SHJLEnum.SHJLTaskEnableStatusEnum.FROZEN.getType());
            taskTime = Criteria.where("TaskEnableStatus").in(status);
        } else {
            taskTime = Criteria.where("TaskEnableStatus").is(SHJLEnum.SHJLTaskEnableStatusEnum.NORMAL.getType());
            taskTime.and("TaskStartTime").lte(LocalDateTime.now()).and("TaskEndTime").gt(LocalDateTime.now());
        }
        var where = Criteria.where("StoreIds").is(user.getStoreId()).andOperator(taskTime);
        return shjlTaskConfigRepository.getPage(request.getPageModel(), where, TaskListResponse.class, "TaskEnableStatus");
    }

    /**
     * 任务详情
     *
     * @param request
     * @return
     */
    public TaskDetailResponse taskDetail(ShopexcitationIdRequest request) {
        var user = getUser(request, true);
        var entity = shjlTaskConfigRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "未找到任务信息");
        }
        if (entity.getStoreIds().stream().filter(x -> x.equals(user.getStoreId())).count() == 0) {
            throw new BizException(0, "当前用户无法查看该任务");
        }
        TaskDetailResponse result = new TaskDetailResponse();
        BeanUtils.copyProperties(entity, result);
        return result;
    }

    /**
     * 待审核收益
     *
     * @param request
     * @return
     */
    public List<RevenueListResponse> revenueList(RevenueListRequest request) {
        List<RevenueListResponse> result = new ArrayList<>();
        Criteria where = Criteria.where("ExamineStatus").is(SHJLEnum.SHJLTaskExamineStatusEnum.TO_BE_EXAMINE.getType());
        where = where.and("UserId").is(request.getUserId());
        where = where.and("TaskId").is(request.getTaskId());
        var data = shjlTaskInfoDetailRepository.query(where);
        var day_taskDetail = data.stream().collect(Collectors.groupingBy(SHJLTaskInfoDetail::getTaskFinishDate));
        for (var item : day_taskDetail.entrySet()) {
            List<RevenueListResponse.Revenue> tempdata = new ArrayList<>();
            for (var temp : item.getValue()) {
                tempdata.add(new RevenueListResponse.Revenue(temp.getTaskNameType(), temp.getTaskName(), temp.getTaskFinishTime()));
            }
            result.add(new RevenueListResponse(item.getKey().format(DateTimeFormatter.ofPattern("yyyy年MM月dd日")), (long) item.getValue().size(), tempdata));
        }
        return result;
    }

    /**
     * 已结算收益
     *
     * @param request
     * @return
     */
    public Pager<SettledListResponse> settledList(RevenueListRequest request) {
        Criteria where = Criteria.where("SettlementStatus").is(SHJLEnum.SHJLTaskSettlementStatusEnum.SETTLEMENTED.getType());
        where = where.and("UserId").is(request.getUserId());
        where = where.and("TaskId").is(request.getTaskId());
        var data = shjlTaskInfoToPeopleRepository.getPage(request.getPageModel(), where, SettledListResponse.class, "TaskImplement");
        return data;
    }

    public String getSettlEdexplain(ShopExcitationBase request) {
        var user = getUser(request, true);
        if (user != null) {
            var config = shjlBaseConfigRepository.queryOne(Criteria.where("MallID").is(user.getMallid()));
            return config.getWithdrawalDescription();

        } else {
            throw new BizException(0, "未找到用户信息");
        }

    }

    public List<RevenueListResponse> settledDetail(SettledDetailRequest request) {
        List<RevenueListResponse> result = new ArrayList<>();
        Criteria where = Criteria.where("TaskImplement").is(request.getTaskImplement()).and("UserId").is(request.getUserId()).and("TaskId").is(request.getTaskId());
        var data = shjlTaskInfoDetailRepository.query(where);
        var day_taskDetail = data.stream().collect(Collectors.groupingBy(SHJLTaskInfoDetail::getTaskFinishDate));
        for (var item : day_taskDetail.entrySet()) {
            List<RevenueListResponse.Revenue> tempdata = new ArrayList<>();
            for (var temp : item.getValue()) {
                tempdata.add(new RevenueListResponse.Revenue(temp.getTaskNameType(), temp.getTaskName(), temp.getTaskFinishTime()));
            }
            result.add(new RevenueListResponse(item.getKey().format(DateTimeFormatter.ofPattern("yyyy年MM月dd日")), (long) item.getValue().size(), tempdata));
        }
        return result;
    }

    /**
     * 待审核金币、已结算金币
     *
     * @param requset
     * @return
     */
    public RevenueTotalResponse revenueTotal(ShopExcitationBase requset) {
        var list = shjlTaskInfoDetailRepository.query(Criteria.where("UserId").is(requset.getUserId()).and("TaskId").is(requset.getTaskId()).and("ExamineStatus").is(SHJLEnum.SHJLTaskExamineStatusEnum.TO_BE_EXAMINE.getType()));
        var tobereviewed = list.stream().mapToLong(SHJLTaskInfoDetail::getRewardGoldCoins).sum();

        var list2 = shjlTaskInfoToPeopleRepository.query(
                Criteria.where("UserId").is(requset.getUserId()).
                        and("TaskId").is(requset.getTaskId()).
                        and("ExamineResult").is(SHJLEnum.SHJLTaskexamineResultEnum.PASSED.getType()).
                        and("SettlementStatus").is(SHJLEnum.SHJLTaskSettlementStatusEnum.SETTLEMENTED.getType()));
        var settled = list2.stream().mapToLong(SHJLTaskInfoToPeople::getRewardGoldCoins).sum();
        return new RevenueTotalResponse(tobereviewed, settled);
    }

    /**
     * 结算月份
     *
     * @return
     */
    public List<SettlementMonthResponse> settlementMonth(ShopExcitationBase requset) {
        List<SettlementMonthResponse> result = new ArrayList<>();
        var data = shjlTaskInfoToPeopleRepository.query(Criteria.where("UserId").is(requset.getUserId()).and("ExamineResult").is(SHJLEnum.SHJLTaskexamineResultEnum.PASSED.getType()));
        Map<String, List<SHJLTaskInfoToPeople>> cache = data.stream().collect(Collectors.groupingBy(SHJLTaskInfoToPeople::getTaskImplement));
        for (Map.Entry<String, List<SHJLTaskInfoToPeople>> entry : cache.entrySet()) {
            var totalgold = entry.getValue().stream().filter(x -> x.getSettlementStatus().equals(SHJLEnum.SHJLTaskSettlementStatusEnum.SETTLEMENTED.getType())).mapToDouble(SHJLTaskInfoToPeople::getRewardGoldCoins).sum();
            List<SettlementMonthResponse.SettlementTask> taskList = new ArrayList<>();
            for (var settlementTask : entry.getValue()) {
                taskList.add(new SettlementMonthResponse.SettlementTask(
                        settlementTask.getTaskId(),
                        settlementTask.getTaskNameType(),
                        settlementTask.getTaskName(),
                        settlementTask.getTaskImplementStartTime(),
                        settlementTask.getTaskImplementEndTime(),
                        settlementTask.getTaskImplement(),
                        settlementTask.getFinishCount(),
                        settlementTask.getRewardAmount(),
                        settlementTask.getRewardGoldCoins(),
                        settlementTask.getSettlementStatus(),
                        settlementTask.getSettlementTime()));

            }
            result.add(new SettlementMonthResponse(entry.getKey(), totalgold, taskList));
        }
        return result;
    }

    /**
     * 用户信息
     *
     * @param request
     * @return
     */
    public GetUserInfoResponse getUserInfo(ShopExcitationBase request) {
        var user = getUser(request, true);
        if (user == null) {
            throw new BizException(401, "用户未登录");
        }
        GetUserInfoResponse result = new GetUserInfoResponse();
        BeanUtils.copyProperties(user, result);
        return result;
    }

    /**
     * 退出登录
     *
     * @param request
     * @return
     */
    public Boolean logOut(ShopExcitationBase request) {
        var user = getUser(request);
        redisTemplate.remove(String.format("ShopExcitation:%s", request.getToken()));
        return true;
    }

    /**
     * 定时任务刷新数据
     *
     * @return
     */
    public Boolean initSHJL() {
        var taskConfigs = shjlTaskConfigRepository.query();
        var list = shjlTaskInfoDetailRepository.query(Criteria.where("dataIsImport").is(false));
        //更新SHJLTaskInfoToPeople、SHJLTaskInfo 数据
        //根据任务id、账期分组
        var temp = list.stream().collect(Collectors.groupingBy(SHJLTaskInfoDetail::getTaskId, Collectors.groupingBy(SHJLTaskInfoDetail::getTaskImplement)));
        for (Map.Entry<Long, Map<String, List<SHJLTaskInfoDetail>>> entry : temp.entrySet()) {
            var cacheTaskconfig = taskConfigs.stream().filter(x -> entry.getKey().equals(x.getId())).findFirst();
            if (cacheTaskconfig.isEmpty()) {
                continue;
            }
            var taskConfig = cacheTaskconfig.get();
            for (Map.Entry<String, List<SHJLTaskInfoDetail>> user_TaskImplement : entry.getValue().entrySet()) {
                //根据用户id分组
                var userEntry = user_TaskImplement.getValue().stream().collect(Collectors.groupingBy(SHJLTaskInfoDetail::getUserId));
                for (var user_entry : userEntry.entrySet()) {
                    var temp_user_task = user_entry.getValue().stream().findFirst().get();
                    var shjltaskinfopeo = shjlTaskInfoToPeopleRepository.queryOne(
                            Criteria.where("TaskImplement").is(user_TaskImplement.getKey())
                                    .and("UserId").is(user_entry.getKey())
                                    .and("TaskId").is(entry.getKey()));
                    if (shjltaskinfopeo == null) {
                        shjltaskinfopeo = SHJLTaskInfoToPeople.CreateEntity(SHJLTaskInfoToPeople.class);
                    }
                    if (shjltaskinfopeo.getId() == 0) {
                        shjltaskinfopeo.setDataIsShow(false);
                        shjltaskinfopeo.setCreator("服务");
                        shjltaskinfopeo.setCreatorId(0L);
                        shjltaskinfopeo.setUpdator("服务");
                        shjltaskinfopeo.setUpdatorId(0L);
                        shjltaskinfopeo.setMallid(temp_user_task.getMallid());
                        shjltaskinfopeo.setUserId(user_entry.getKey());
                        shjltaskinfopeo.setClerkName(temp_user_task.getUserName());
                        shjltaskinfopeo.setStoreName(temp_user_task.getStoreName());
                        shjltaskinfopeo.setStoreId(temp_user_task.getStoreId());
                        shjltaskinfopeo.setTaskId(entry.getKey());
                        shjltaskinfopeo.setTaskNameType(temp_user_task.getTaskNameType());
                        shjltaskinfopeo.setTaskName(temp_user_task.getTaskName());
                        var start_date = LocalDateTime.of(
                                temp_user_task.getCreateTime().getYear(),
                                temp_user_task.getCreateTime().getMonthValue(),
                                taskConfig.getExamineMonthDay(),
                                0,
                                0,
                                0);
                        if (temp_user_task.getCreateTime().getDayOfMonth() <= taskConfig.getExamineMonthDay()) {
                            start_date = start_date.plusMonths(-1);
                        }
                        shjltaskinfopeo.setTaskImplementStartTime(start_date);
                        shjltaskinfopeo.setTaskImplementEndTime(start_date.plusMonths(1).plusSeconds(-1));
                        shjltaskinfopeo.setTaskImplement(user_TaskImplement.getKey());
                        shjltaskinfopeo.setFinishCount(user_entry.getValue().stream().count());
                        shjltaskinfopeo.setRewardAmount(user_entry.getValue().stream().mapToDouble(SHJLTaskInfoDetail::getRewardAmount).sum());
                        shjltaskinfopeo.setRewardGoldCoins(user_entry.getValue().stream().mapToLong(SHJLTaskInfoDetail::getRewardGoldCoins).sum());
                        shjltaskinfopeo.setExamineStatus(SHJLEnum.SHJLTaskExamineStatusEnum.TO_BE_EXAMINE.getType());
                        shjltaskinfopeo.setSettlementStatus(SHJLEnum.SHJLTaskSettlementStatusEnum.TO_BE_SETTLEMENT.getType());
                    } else {
                        shjltaskinfopeo = shjltaskinfopeo.CreateEntity(true);
                        shjltaskinfopeo.setFinishCount(shjltaskinfopeo.getFinishCount() == null ? 0 : shjltaskinfopeo.getFinishCount() + user_entry.getValue().stream().count());
                        shjltaskinfopeo.setRewardAmount(shjltaskinfopeo.getRewardAmount() == null ? 0 : shjltaskinfopeo.getRewardAmount() + user_entry.getValue().stream().mapToDouble(SHJLTaskInfoDetail::getRewardAmount).sum());
                        shjltaskinfopeo.setRewardGoldCoins(shjltaskinfopeo.getRewardGoldCoins() == null ? 0 : shjltaskinfopeo.getRewardGoldCoins() + user_entry.getValue().stream().mapToLong(SHJLTaskInfoDetail::getRewardGoldCoins).sum());
                    }
                    shjlTaskInfoToPeopleRepository.saveEntity(shjltaskinfopeo);

                }

                var user_task_implement = user_TaskImplement.getValue().stream().findFirst().get();
                var shjl_taskInfo = shjlTaskInfoRepository.queryOne(Criteria.where("TaskId").is(entry.getKey()).and("TaskImplement").is(user_TaskImplement.getKey()));
                if (shjl_taskInfo == null) {
                    shjl_taskInfo = SHJLTaskInfo.CreateEntity(SHJLTaskInfo.class);
                }
                if (shjl_taskInfo.getId() == 0) {
                    shjl_taskInfo.setDataIsShow(false);
                    shjl_taskInfo.setSettlementStatus(SHJLEnum.SHJLTaskSettlementStatusEnum.TO_BE_SETTLEMENT.getType());
                    shjl_taskInfo.setCreator("服务");
                    shjl_taskInfo.setCreatorId(0L);
                    shjl_taskInfo.setUpdator("服务");
                    shjl_taskInfo.setUpdatorId(0L);
                    shjl_taskInfo.setMallid(user_task_implement.getMallid());
                    shjl_taskInfo.setTaskId(user_task_implement.getTaskId());
                    shjl_taskInfo.setTaskNameType(user_task_implement.getTaskNameType());
                    shjl_taskInfo.setTaskName(user_task_implement.getTaskName());
                    var start_date = LocalDateTime.of(
                            user_task_implement.getCreateTime().getYear(),
                            user_task_implement.getCreateTime().getMonthValue(),
                            taskConfig.getExamineMonthDay(),
                            0,
                            0,
                            0);
                    if (user_task_implement.getCreateTime().getDayOfMonth() <= taskConfig.getExamineMonthDay()) {
                        start_date = start_date.plusMonths(-1);
                    }
                    shjl_taskInfo.setTaskImplementStartTime(start_date);
                    shjl_taskInfo.setTaskImplementEndTime(start_date.plusMonths(1).plusSeconds(-1));
                    shjl_taskInfo.setTaskImplement(user_TaskImplement.getKey());
                    shjl_taskInfo.setFinishCount(user_TaskImplement.getValue().stream().count());
                    shjl_taskInfo.setRewardAmount(user_TaskImplement.getValue().stream().mapToDouble(SHJLTaskInfoDetail::getRewardAmount).sum());
                    shjl_taskInfo.setRewardGoldCoins(user_TaskImplement.getValue().stream().mapToLong(SHJLTaskInfoDetail::getRewardGoldCoins).sum());
                    shjl_taskInfo.setExamineStatus(SHJLEnum.SHJLTaskExamineStatusEnum.TO_BE_EXAMINE.getType());
                    shjl_taskInfo.setSettlementStatus(SHJLEnum.SHJLTaskSettlementStatusEnum.TO_BE_SETTLEMENT.getType());
                } else {
                    shjl_taskInfo = shjl_taskInfo.CreateEntity(true);
                    shjl_taskInfo.setFinishCount(shjl_taskInfo.getFinishCount() == null ? 0 : shjl_taskInfo.getFinishCount() + user_TaskImplement.getValue().stream().count());
                    shjl_taskInfo.setRewardAmount(shjl_taskInfo.getRewardAmount() == null ? 0 : shjl_taskInfo.getRewardAmount() + user_TaskImplement.getValue().stream().mapToDouble(SHJLTaskInfoDetail::getRewardAmount).sum());
                    shjl_taskInfo.setRewardGoldCoins(shjl_taskInfo.getRewardGoldCoins() == null ? 0 : shjl_taskInfo.getRewardGoldCoins() + user_TaskImplement.getValue().stream().mapToLong(SHJLTaskInfoDetail::getRewardGoldCoins).sum());
                }
                shjlTaskInfoRepository.saveEntity(shjl_taskInfo);

            }
        }

        var listprople = shjlTaskInfoToPeopleRepository.query(Criteria.where("DataIsShow").is(false));
        for (var item : listprople) {
            final var tempitem = item;
            var taskconfig = taskConfigs.stream().filter(x -> x.getId() == tempitem.getTaskId()).findFirst().get();
            if (taskconfig.getExamineMonthDay() <= LocalDateTime.now().getDayOfMonth()) {
                item = item.CreateEntity();
                item.setDataIsShow(true);
                shjlTaskInfoToPeopleRepository.saveEntity(item);
            }

        }
        var listtaskinfi = shjlTaskInfoRepository.query(Criteria.where("DataIsShow").is(false));
        for (var item : listtaskinfi) {
            final var tempitem = item;
            var taskconfig = taskConfigs.stream().filter(x -> x.getId() == tempitem.getTaskId()).findFirst().get();
            if (taskconfig.getExamineMonthDay() <= LocalDateTime.now().getDayOfMonth()) {
                item = item.CreateEntity();
                item.setDataIsShow(true);
                shjlTaskInfoRepository.saveEntity(item);
            }
        }

        //更新 SHJLTaskStatistics 数据
        var task_user = list.stream().collect(Collectors.groupingBy(SHJLTaskInfoDetail::getTaskId, Collectors.groupingBy(SHJLTaskInfoDetail::getUserId)));
        for (Map.Entry<Long, Map<Long, List<SHJLTaskInfoDetail>>> task_entry : task_user.entrySet()) {
            var taskconfig = taskConfigs.stream().filter(x -> x.getId() == task_entry.getKey()).findFirst();
            if (taskconfig.isEmpty()) {
                continue;
            }
            for (Map.Entry<Long, List<SHJLTaskInfoDetail>> user_task_entry : task_entry.getValue().entrySet()) {
                var first = user_task_entry.getValue().get(0);
                var shjl_task_statis = shjlTaskStatisticsRepository.queryOne(Criteria.where("TaskId").is(task_entry.getKey()).and("UserId").is(user_task_entry.getKey()));
                if (shjl_task_statis == null) {
                    shjl_task_statis = SHJLTaskStatistics.CreateEntity(SHJLTaskStatistics.class);
                    shjl_task_statis.setMallid(first.getMallid());
                    shjl_task_statis.setUserId(user_task_entry.getKey());
                    shjl_task_statis.setClerkName(first.getUserName());
                    shjl_task_statis.setStoreName(first.getStoreName());
                    shjl_task_statis.setStoreId(first.getStoreId());
                    shjl_task_statis.setTaskId(task_entry.getKey());
                    shjl_task_statis.setTaskNameType(first.getTaskNameType());
                    shjl_task_statis.setTaskName(first.getTaskName());
                    shjl_task_statis.setTaskStartTime(taskconfig.get().getTaskStartTime());
                    shjl_task_statis.setTaskEndTime(taskconfig.get().getTaskEndTime());
                    shjl_task_statis.setTaskFinishCount(user_task_entry.getValue().stream().count());
                    shjl_task_statis.setRewardAmount(user_task_entry.getValue().stream().mapToDouble(SHJLTaskInfoDetail::getRewardAmount).sum());
                    shjl_task_statis.setRewardGoldCoins(user_task_entry.getValue().stream().mapToLong(SHJLTaskInfoDetail::getRewardGoldCoins).sum());
                } else {
                    var TaskFinishCount = shjl_task_statis.getTaskFinishCount() == null ? 0 : shjl_task_statis.getTaskFinishCount();
                    var RewardAmount = shjl_task_statis.getRewardAmount() == null ? 0 : shjl_task_statis.getRewardAmount();
                    var RewardGoldCoins = shjl_task_statis.getRewardGoldCoins() == null ? 0 : shjl_task_statis.getRewardGoldCoins();
                    shjl_task_statis = shjl_task_statis.CreateEntity();
                    shjl_task_statis.setTaskFinishCount(TaskFinishCount + user_task_entry.getValue().stream().count());
                    shjl_task_statis.setRewardAmount(RewardAmount + user_task_entry.getValue().stream().mapToDouble(SHJLTaskInfoDetail::getRewardAmount).sum());
                    shjl_task_statis.setRewardGoldCoins(RewardGoldCoins + user_task_entry.getValue().stream().mapToLong(SHJLTaskInfoDetail::getRewardGoldCoins).sum());
                }
                shjl_task_statis.setTaskStatus(SHJLEnum.SHJLTaskStatusEnum.NO_START.getType());

                if (LocalDateTime.now().isAfter(taskconfig.get().getTaskStartTime()) && LocalDateTime.now().isBefore(taskconfig.get().getTaskEndTime())) {
                    shjl_task_statis.setTaskStatus(SHJLEnum.SHJLTaskStatusEnum.BEING.getType());
                }
                if (LocalDateTime.now().isAfter(taskconfig.get().getTaskEndTime())) {
                    shjl_task_statis.setTaskStatus(SHJLEnum.SHJLTaskStatusEnum.FINISH.getType());
                }
                shjlTaskStatisticsRepository.saveEntity(shjl_task_statis);
            }
        }


        //更新 SHJLTaskInfoDetail 状态
        var ids = list.stream().map(SHJLTaskInfoDetail::getId).collect(Collectors.toList());
        SHJLTaskInfoDetail infoDetail = SHJLTaskInfoDetail.CreateEntity(SHJLTaskInfoDetail.class);
        infoDetail.setDataIsImport(true);
        shjlTaskInfoDetailRepository.updateBath(Criteria.where(DBConsts.ID).in(ids), infoDetail);
        // 更新任务状态
        for (var task : taskConfigs) {
            if (task.getTaskEnableStatus().equals(SHJLEnum.SHJLTaskEnableStatusEnum.NORMAL.getType()) && task.getTaskEndTime().isBefore(LocalDateTime.now())) {
                task = task.CreateEntity(true);
                task.setTaskEnableStatus(SHJLEnum.SHJLTaskEnableStatusEnum.FINISHED.getType());
                shjlTaskConfigRepository.saveEntity(task);
            }
            if (task.getTaskEnableStatus().equals(SHJLEnum.SHJLTaskEnableStatusEnum.FINISHED.getType())) {
                SHJLTaskStatistics updatetaskStatis = SHJLTaskStatistics.CreateEntity(SHJLTaskStatistics.class);
                updatetaskStatis.setTaskStatus(SHJLEnum.SHJLTaskStatusEnum.FINISH.getType());
                shjlTaskStatisticsRepository.updateBath(Criteria.where("TaskId").is(task.getId()), updatetaskStatis);
            }
        }
        return true;
    }

    public Boolean changeShowData(ChangeShowDataRequest request){
        switch (request.getType()){
            case 1:
                SHJLTaskInfoToPeople shjlTaskInfoToPeople=SHJLTaskInfoToPeople.CreateEntity(SHJLTaskInfoToPeople.class);
                shjlTaskInfoToPeople.setDataIsShow(request.getVal());
                shjlTaskInfoToPeopleRepository.updateBath(Criteria.where(DBConsts.ID).in(request.getId()),shjlTaskInfoToPeople);
                break;
            case 2:
                SHJLTaskInfo shjl_taskInfo = SHJLTaskInfo.CreateEntity(SHJLTaskInfo.class);
                shjl_taskInfo.setDataIsShow(request.getVal());
                shjlTaskInfoRepository.updateBath(Criteria.where(DBConsts.ID).in(request.getId()),shjl_taskInfo);
                break;
        }
        return true;
    }

    private boolean validateTask(boolean validateStatus, SHJLTaskConfig task) {
        if (task == null) {
            throw new BizException(0, "未找到任务信息");
        }
        if (!validateStatus) {
            if (!task.getTaskEnableStatus().equals(SHJLEnum.SHJLTaskEnableStatusEnum.NORMAL.getType())) {
                throw new BizException(0, "任务状态为：" + task.getTaskEnableStatus());
            }
        }
        if (task.getTaskEndTime().isBefore(LocalDateTime.now())) {
            throw new BizException(0, "当前任务已过期");
        }
        if (task.getTaskStartTime().isAfter(LocalDateTime.now())) {
            throw new BizException(0, "当前任务未开始");
        }
        return true;
    }

    private boolean validateTask(boolean validateStatus, SHJLTaskConfig task, boolean throwE) {
        try {
            return validateTask(validateStatus, task);
        } catch (BizException ex) {
            if (!throwE) {
                return false;
            } else {
                throw ex;
            }
        }
    }

    public Boolean openAndBindMallCard(MQOpenOrBindingMallCardModel request) {
        if (request.BusinessSourceID == 30) {
            var baseConfig = shjlBaseConfigRepository.queryOneByMallId(request.MallID);
            var exdata = JsonUtil.parseObject(java.net.URLDecoder.decode(request.BusinessSourceData), MQOpenOrBindingMallCardModel.ShopExcitationExtData.class);
            var count = shjlTaskInfoDetailRepository.count(Criteria.where("MallID").is(request.MallID).and("UId").is(request.UID).and("TaskId").is(exdata.getTaskId()).and("UserId").is(exdata.getUserId()));
            if (count > 0) {
                return true;
            }
            var custom = clientUser.getUser(new GetUserRequest(request.MallID, request.Mobile, request.UID));
            if (custom.getCode() != 1) {
                throw new BizException(custom.getCode(), custom.getMessage());
            }
            var task = shjlTaskConfigRepository.queryById(exdata.getTaskId());
            validateTask(true, task);
            RegCardOrBonusPointsConfig regCardOrBonusPointsConfig = JsonUtil.parseObject(task.getTaskBaseInfo(), RegCardOrBonusPointsConfig.class);
            if (regCardOrBonusPointsConfig.getTaskQuota() <= 0) {
                throw new BizException(0, "任务额度不足");
            }
            var user = getUser(new ShopExcitationBase(exdata.getUserId()), true);
            if (user == null) {
                throw new BizException(0, "未找到用户信息");
            }
            SHJLTaskInfoDetail entity = SHJLTaskInfoDetail.CreateEntity(SHJLTaskInfoDetail.class);
            entity.setMallid(request.MallID);
            entity.setUserId(user.getUserId());
            entity.setUserName(user.getUserName());
            entity.setStoreId(user.getStoreId());
            entity.setStoreName(user.getStoreName());
            entity.setTaskNameType(task.getTaskNameType());
            entity.setTaskName(task.getTaskName());
            entity.setTaskId(task.getId());
            entity.setTaskExamineStartTime(task.getTaskStartTime());
            entity.setTaskExamineEndTime(task.getTaskEndTime());
            entity.setTaskImplement(LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM")));
            entity.setCustomerNickName(custom.getData().getNickName());
            entity.setuId(custom.getData().getID());
            entity.setPhone(custom.getData().getMobile());
            entity.setTaskFinishNode(SHJLEnum.SHJLReWardTermEnum.FINISH_OPENCARD.getType());
            entity.setTaskFinishNodeName(SHJLEnum.SHJLReWardTermEnum.FINISH_OPENCARD.getValue());
            entity.setTaskFinishTime(LocalDateTime.now());
            if (baseConfig != null) {
                entity.setRewardAmount(regCardOrBonusPointsConfig.getTaskPrice().longValue() / baseConfig.getGoldCoinsRatio().doubleValue());
            } else {
                entity.setRewardAmount(0d);
            }
            entity.setRewardGoldCoins(regCardOrBonusPointsConfig.getTaskPrice());
            entity.setDataIsImport(false);
            entity.setExamineStatus(SHJLEnum.SHJLTaskExamineStatusEnum.TO_BE_EXAMINE.getType());
            shjlTaskInfoDetailRepository.saveEntity(entity);
            regCardOrBonusPointsConfig.setTaskQuota(regCardOrBonusPointsConfig.getTaskQuota() - 1);
            task = task.CreateEntity(true);
            task.setTaskBaseInfo(JsonUtil.serialize(regCardOrBonusPointsConfig));
            if (regCardOrBonusPointsConfig.getTaskQuota() == 0) {
                task.setTaskEnableStatus(SHJLEnum.SHJLTaskEnableStatusEnum.FINISHED.getType());
                SHJLTaskStatistics updatetaskStatis = SHJLTaskStatistics.CreateEntity(SHJLTaskStatistics.class);
                updatetaskStatis.setTaskStatus(SHJLEnum.SHJLTaskStatusEnum.FINISH.getType());
                shjlTaskStatisticsRepository.updateBath(Criteria.where("TaskId").is(task.getId()), updatetaskStatis);
            }
            task.setCompletedNum(task.getCompletedNum() + 1);
            shjlTaskConfigRepository.saveEntity(task);
            return true;
        }
        return true;
    }

    public Boolean registeruser(RegisteruserRequest request) {
        if (request.BusinessSourceID == 30) {
            var baseConfig = shjlBaseConfigRepository.queryOneByMallId(request.MallID);
            var exdata = JsonUtil.parseObject(java.net.URLDecoder.decode(request.BusinessSourceData), MQOpenOrBindingMallCardModel.ShopExcitationExtData.class);
            var count = shjlTaskInfoDetailRepository.count(Criteria.where("MallID").is(request.MallID).and("UId").is(request.ID).and("TaskId").is(exdata.getTaskId()).and("UserId").is(exdata.getUserId()));
            if (count > 0) {
                return true;
            }
            var custom = clientUser.getUser(new GetUserRequest(request.MallID, request.Mobile, request.ID));
            if (custom.getCode() != 1) {
                throw new BizException(custom.getCode(), custom.getMessage());
            }
            var task = shjlTaskConfigRepository.queryById(exdata.getTaskId());
            validateTask(true, task);
            RegCardOrBonusPointsConfig regCardOrBonusPointsConfig = JsonUtil.parseObject(task.getTaskBaseInfo(), RegCardOrBonusPointsConfig.class);
            if (!regCardOrBonusPointsConfig.getRewardType().contains(SHJLEnum.SHJLReWardTermEnum.FINISH_REGI.getType())) {
                return false;
            }
            if (regCardOrBonusPointsConfig.getTaskQuota() <= 0) {
                throw new BizException(0, "任务额度不足");
            }
            var user = getUser(new ShopExcitationBase(exdata.getUserId()), true);
            if (user == null) {
                throw new BizException(0, "未找到用户信息");
            }
            SHJLTaskInfoDetail entity = SHJLTaskInfoDetail.CreateEntity(SHJLTaskInfoDetail.class);
            entity.setMallid(request.MallID);
            entity.setUserId(user.getUserId());
            entity.setUserName(user.getUserName());
            entity.setStoreId(user.getStoreId());
            entity.setStoreName(user.getStoreName());
            entity.setTaskNameType(task.getTaskNameType());
            entity.setTaskName(task.getTaskName());
            entity.setTaskId(task.getId());
            entity.setTaskExamineStartTime(task.getTaskStartTime());
            entity.setTaskExamineEndTime(task.getTaskEndTime());
            entity.setTaskImplement(LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM")));
            entity.setCustomerNickName(custom.getData().getNickName());
            entity.setuId(custom.getData().getID());
            entity.setPhone(custom.getData().getMobile());
            entity.setTaskFinishNode(SHJLEnum.SHJLReWardTermEnum.FINISH_REGI.getType());
            entity.setTaskFinishNodeName(SHJLEnum.SHJLReWardTermEnum.FINISH_REGI.getValue());
            entity.setTaskFinishTime(LocalDateTime.now());
            if (baseConfig != null) {
                entity.setRewardAmount(regCardOrBonusPointsConfig.getTaskPrice().longValue() / baseConfig.getGoldCoinsRatio().doubleValue());
            } else {
                entity.setRewardAmount(0d);
            }
            entity.setRewardGoldCoins(regCardOrBonusPointsConfig.getTaskPrice());
            entity.setDataIsImport(false);
            entity.setExamineStatus(SHJLEnum.SHJLTaskExamineStatusEnum.TO_BE_EXAMINE.getType());
            shjlTaskInfoDetailRepository.saveEntity(entity);
            regCardOrBonusPointsConfig.setTaskQuota(regCardOrBonusPointsConfig.getTaskQuota() - 1);
            task = task.CreateEntity(true);
            task.setTaskBaseInfo(JsonUtil.serialize(regCardOrBonusPointsConfig));
            if (regCardOrBonusPointsConfig.getTaskQuota() == 0) {
                task.setTaskEnableStatus(SHJLEnum.SHJLTaskEnableStatusEnum.FINISHED.getType());
                SHJLTaskStatistics updatetaskStatis = SHJLTaskStatistics.CreateEntity(SHJLTaskStatistics.class);
                updatetaskStatis.setTaskStatus(SHJLEnum.SHJLTaskStatusEnum.FINISH.getType());
                shjlTaskStatisticsRepository.updateBath(Criteria.where("TaskId").is(task.getId()), updatetaskStatis);
            }
            task.setCompletedNum(task.getCompletedNum() + 1);
            shjlTaskConfigRepository.saveEntity(task);
            return true;

        }
        return true;
    }

    public Boolean onlineRetailersBy(PostSaleToMQTaskModel request) {
        var custom = clientUser.getUser(new GetUserRequest(request.MallID, request.UserID));
        if (custom.getCode() != 1) {
            throw new BizException(custom.getCode(), custom.getMessage());
        }
        var baseConfig = shjlBaseConfigRepository.queryOneByMallId(request.MallID);
        if (request.ProductDTOList != null) {
            for (var product : request.ProductDTOList) {
                if (!StrUtil.isEmpty(product.DistributionNo) && product.DistributionNo.split("\\|").length == 2) {
                    var taskId = product.DistributionNo.split("\\|")[0];
                    var userId = product.DistributionNo.split("\\|")[1];
                    var user = getUser(new ShopExcitationBase(Long.parseLong(userId)), true);
                    if (user == null) {
                        throw new BizException(0, "未找到用户信息");
                    }
                    var task = shjlTaskConfigRepository.queryById(Long.parseLong(taskId));
                    if (validateTask(true, task, false)) {
                        OnlineRetailersConfig onlineRetailersConfig = JsonUtil.parseObject(task.getTaskBaseInfo(), OnlineRetailersConfig.class);
                        if (!product.ProductID.equals(onlineRetailersConfig.getOnlineProductInfo().getProductId())) {
                            continue;
                        }
                        SHJLTaskInfoDetail entity = SHJLTaskInfoDetail.CreateEntity(SHJLTaskInfoDetail.class);
                        entity.setMallid(request.MallID);
                        entity.setUserId(user.getUserId());
                        entity.setUserName(user.getUserName());
                        entity.setStoreId(user.getStoreId());
                        entity.setStoreName(user.getStoreName());
                        entity.setTaskNameType(task.getTaskNameType());
                        entity.setTaskName(task.getTaskName());
                        entity.setTaskId(task.getId());
                        entity.setTaskExamineStartTime(task.getTaskStartTime());
                        entity.setTaskExamineEndTime(task.getTaskEndTime());
                        entity.setTaskImplement(LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM")));
                        entity.setCustomerNickName(custom.getData().getNickName());
                        entity.setuId(custom.getData().getID());
                        entity.setPhone(custom.getData().getMobile());
                        entity.setTaskFinishNode(SHJLEnum.SHJLReWardTermEnum.FINISH_SELLED.getType());
                        entity.setTaskFinishNodeName(SHJLEnum.SHJLReWardTermEnum.FINISH_SELLED.getValue());
                        entity.setTaskFinishTime(LocalDateTime.now());
                        if (onlineRetailersConfig.getRewardWay().contains(SHJLEnum.SHJLReWardWayEnum.FIXED_AMOUNT_REWARD.getType())) {
                            //固定金额奖励
                            if (onlineRetailersConfig.getTaskQuota() == 0) {
                                throw new BizException(0, "任务额度不足");
                            }
                            entity.setRewardGoldCoins(onlineRetailersConfig.getTaskPrice());
                            onlineRetailersConfig.setTaskQuota(onlineRetailersConfig.getTaskQuota() - 1);
                            task = task.CreateEntity(true);
                            task.setCompletedNum(task.getCompletedNum() + 1);
                            task.setTaskBaseInfo(JsonUtil.serialize(onlineRetailersConfig));
                            if (onlineRetailersConfig.getTaskQuota() == 0) {
                                task.setTaskEnableStatus(SHJLEnum.SHJLTaskEnableStatusEnum.FINISHED.getType());
                                SHJLTaskStatistics updatetaskStatis = SHJLTaskStatistics.CreateEntity(SHJLTaskStatistics.class);
                                updatetaskStatis.setTaskStatus(SHJLEnum.SHJLTaskStatusEnum.FINISH.getType());
                                shjlTaskStatisticsRepository.updateBath(Criteria.where("TaskId").is(task.getId()), updatetaskStatis);
                            }
                        }
                        if (onlineRetailersConfig.getRewardWay().contains(SHJLEnum.SHJLReWardWayEnum.SALES_SHARE.getType())) {
                            //销售分成
                            if (onlineRetailersConfig.getTaskTotalPriceType().contains(SHJLEnum.SHJLOnlineRetailersBudgetEnum.LIMITED.getType()) && onlineRetailersConfig.getTaskTotalPrice() <= 0) {
                                throw new BizException(0, "已超过任务总预算");
                            }
                            entity.setRewardGoldCoins((long)(product.SubTotalPrice2*onlineRetailersConfig.getRewardDivide()/100));
                            task = task.CreateEntity(true);
                            task.setCompletedNum(task.getCompletedNum()+entity.getRewardGoldCoins());
                            if(onlineRetailersConfig.getTaskTotalPriceType().contains(SHJLEnum.SHJLOnlineRetailersBudgetEnum.LIMITED.getType())){
                                onlineRetailersConfig.setTaskTotalPrice(onlineRetailersConfig.getTaskTotalPrice()-entity.getRewardGoldCoins());
                            }
                            if (onlineRetailersConfig.getTaskTotalPriceType().contains(SHJLEnum.SHJLOnlineRetailersBudgetEnum.LIMITED.getType())&& onlineRetailersConfig.getTaskTotalPrice() <= 0) {
                                task.setTaskEnableStatus(SHJLEnum.SHJLTaskEnableStatusEnum.FINISHED.getType());
                                SHJLTaskStatistics updatetaskStatis = SHJLTaskStatistics.CreateEntity(SHJLTaskStatistics.class);
                                updatetaskStatis.setTaskStatus(SHJLEnum.SHJLTaskStatusEnum.FINISH.getType());
                                shjlTaskStatisticsRepository.updateBath(Criteria.where("TaskId").is(task.getId()), updatetaskStatis);
                            }
                        }
                        if (baseConfig != null) {
                            entity.setRewardAmount(entity.getRewardGoldCoins() / baseConfig.getGoldCoinsRatio().doubleValue());
                        } else {
                            entity.setRewardAmount(0d);
                        }
                        entity.setExtData(request.OrderID + "|" + product.ProductID);
                        entity.setDataIsImport(false);
                        entity.setExamineStatus(SHJLEnum.SHJLTaskExamineStatusEnum.TO_BE_EXAMINE.getType());
                        task.setTaskBaseInfo(JsonUtil.serialize(onlineRetailersConfig));
                        shjlTaskInfoDetailRepository.saveEntity(entity);
                        shjlTaskConfigRepository.saveEntity(task);

                    }

                }
            }
        }
        return true;

    }

    public Boolean onlineRetailersRet(PostReturnSaleToMQTaskModel request) {
        if (!StrUtil.isEmpty(request.DistributionNo) && request.DistributionNo.split("|").length == 2) {
            var taskId = request.DistributionNo.split("|")[0];
            var userId = request.DistributionNo.split("|")[1];
            var user = getUser(new ShopExcitationBase(Long.parseLong(userId)), true);
            if (user == null) {
                throw new BizException(0, "未找到用户信息");
            }
            var task = shjlTaskConfigRepository.queryById(Long.parseLong(taskId));
            OnlineRetailersConfig onlineRetailersConfig = JsonUtil.parseObject(task.getTaskBaseInfo(), OnlineRetailersConfig.class);
            if (validateTask(false, task)) {
                var entity = shjlTaskInfoDetailRepository.queryOne(Criteria.where("ExtData").is(request.OrderID + "|" + request.ProductID));
                if (entity == null) {
                    throw new BizException(0, "未找到奖励明细");
                }
                SHJLTaskConfig dbtask=task.CreateEntity();
                if(onlineRetailersConfig.getRewardWay().contains(SHJLEnum.SHJLReWardWayEnum.FIXED_AMOUNT_REWARD.getType())){
                    onlineRetailersConfig.setTaskQuota(onlineRetailersConfig.getTaskQuota()+1);
                    dbtask.setCompletedNum(task.getCompletedNum()-1);
                }
                if(onlineRetailersConfig.getRewardWay().contains(SHJLEnum.SHJLReWardWayEnum.SALES_SHARE.getType())){
                    dbtask.setCompletedNum(task.getCompletedNum()-entity.getRewardGoldCoins());
                    if(onlineRetailersConfig.getTaskTotalPriceType().contains(SHJLEnum.SHJLOnlineRetailersBudgetEnum.LIMITED.getType())){
                        onlineRetailersConfig.setTaskTotalPrice(onlineRetailersConfig.getTaskTotalPrice()+entity.getRewardGoldCoins());
                    }
                }

                if(task.getTaskEnableStatus().equals(SHJLEnum.SHJLTaskEnableStatusEnum.FINISHED.getType())){
                    dbtask.setTaskEnableStatus(SHJLEnum.SHJLTaskEnableStatusEnum.NORMAL.getType());
                }
                dbtask.setTaskBaseInfo(JsonUtil.serialize(onlineRetailersConfig));
                shjlTaskConfigRepository.saveEntity(dbtask);

                if (entity.getDataIsImport()) {
                    var taskpeople = shjlTaskInfoToPeopleRepository.queryOne(Criteria.where("TaskImplement").is(entity.getTaskImplement()).and("UserId").is(entity.getUserId()).and("TaskId").is(entity.getTaskId()));
                    if (taskpeople.getExamineStatus() != SHJLEnum.SHJLTaskExamineStatusEnum.TO_BE_EXAMINE.getType()) {
                        throw new BizException(0, "任务已审核");
                    }
                    SHJLTaskInfoToPeople dbtaskpeople = taskpeople.CreateEntity();
                    dbtaskpeople.setRewardAmount(taskpeople.getRewardAmount() - entity.getRewardAmount());
                    dbtaskpeople.setFinishCount(taskpeople.getFinishCount() - 1);
                    dbtaskpeople.setRewardGoldCoins(taskpeople.getRewardGoldCoins() - entity.getRewardGoldCoins());
                    shjlTaskInfoToPeopleRepository.saveEntity(dbtaskpeople);

                    var taskinfo = shjlTaskInfoRepository.queryOne(Criteria.where("TaskImplement").is(entity.getTaskImplement()).and("UserId").is(entity.getUserId()).and("TaskId").is(entity.getTaskId()));
                    SHJLTaskInfo dbtaskinfo = taskinfo.CreateEntity();
                    dbtaskinfo.setFinishCount(taskinfo.getFinishCount() - 1);
                    dbtaskinfo.setRewardAmount(taskinfo.getRewardAmount() - entity.getRewardAmount());
                    dbtaskinfo.setRewardGoldCoins(taskinfo.getRewardGoldCoins() - entity.getRewardGoldCoins());
                    shjlTaskInfoRepository.saveEntity(dbtaskinfo);

                    var taskstatis = shjlTaskStatisticsRepository.queryOne(Criteria.where("UserId").is(entity.getUserId()).and("TaskId").is(entity.getTaskId()));
                    SHJLTaskStatistics dbtaskstatis = taskstatis.CreateEntity();
                    dbtaskstatis.setTaskFinishCount(taskstatis.getTaskFinishCount() - 1);
                    dbtaskstatis.setRewardGoldCoins(taskstatis.getRewardGoldCoins() - entity.getRewardGoldCoins());
                    dbtaskstatis.setRewardAmount(taskstatis.getRewardAmount() - entity.getRewardAmount());
                    dbtaskstatis.setTaskFinishCount(taskstatis.getTaskFinishCount() - 1);
                    shjlTaskStatisticsRepository.saveEntity(dbtaskstatis);
                } else {
                    shjlTaskInfoDetailRepository.delById(entity.getId());
                }
            }
        }
        return true;
    }

    public Boolean consumeBonus(MQConsumeBonus request) {
        if (request.BusinessSourceID == 30) {
            var baseConfig = shjlBaseConfigRepository.queryOneByMallId(request.MallID);
            var exdata = JsonUtil.parseObject(java.net.URLDecoder.decode(request.BusinessSourceData), MQOpenOrBindingMallCardModel.ShopExcitationExtData.class);
            var custom = clientUser.getUser(new GetUserRequest(request.MallID, request.Mobile, request.UserID));
            if (custom.getCode() != 1) {
                throw new BizException(custom.getCode(), custom.getMessage());
            }
            var task = shjlTaskConfigRepository.queryById(exdata.getTaskId());
            validateTask(true,task);
            RegCardOrBonusPointsConfig regCardOrBonusPointsConfig = JsonUtil.parseObject(task.getTaskBaseInfo(), RegCardOrBonusPointsConfig.class);
            if (!regCardOrBonusPointsConfig.getRewardType().contains(SHJLEnum.SHJLReWardTermEnum.FINISH_CONSUMPTION_POINTS.getType())) {
                return false;
            }
            if (regCardOrBonusPointsConfig.getTaskQuota() <= 0) {
                throw new BizException(0, "任务额度不足");
            }
            var user = getUser(new ShopExcitationBase(exdata.getUserId()), true);
            if (user == null) {
                throw new BizException(0, "未找到用户信息");
            }
            SHJLTaskInfoDetail entity = SHJLTaskInfoDetail.CreateEntity(SHJLTaskInfoDetail.class);
            entity.setMallid(request.MallID);
            entity.setUserId(user.getUserId());
            entity.setUserName(user.getUserName());
            entity.setStoreId(user.getStoreId());
            entity.setStoreName(user.getStoreName());
            entity.setTaskNameType(task.getTaskNameType());
            entity.setTaskName(task.getTaskName());
            entity.setTaskId(task.getId());
            entity.setTaskExamineStartTime(task.getTaskStartTime());
            entity.setTaskExamineEndTime(task.getTaskEndTime());
            entity.setTaskImplement(LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM")));
            entity.setCustomerNickName(custom.getData().getNickName());
            entity.setuId(custom.getData().getID());
            entity.setPhone(custom.getData().getMobile());
            entity.setTaskFinishNode(SHJLEnum.SHJLReWardTermEnum.FINISH_REGI.getType());
            entity.setTaskFinishNodeName(SHJLEnum.SHJLReWardTermEnum.FINISH_REGI.getValue());
            entity.setTaskFinishTime(LocalDateTime.now());
            if (baseConfig != null) {
                entity.setRewardAmount(regCardOrBonusPointsConfig.getTaskPrice().longValue() / baseConfig.getGoldCoinsRatio().doubleValue());
            } else {
                entity.setRewardAmount(0d);
            }
            entity.setRewardGoldCoins(regCardOrBonusPointsConfig.getTaskPrice());
            entity.setDataIsImport(false);
            entity.setExamineStatus(SHJLEnum.SHJLTaskExamineStatusEnum.TO_BE_EXAMINE.getType());
            shjlTaskInfoDetailRepository.saveEntity(entity);
            regCardOrBonusPointsConfig.setTaskQuota(regCardOrBonusPointsConfig.getTaskQuota() - 1);
            task = task.CreateEntity(true);
            task.setTaskBaseInfo(JsonUtil.serialize(regCardOrBonusPointsConfig));
            if (regCardOrBonusPointsConfig.getTaskQuota() == 0) {
                task.setTaskEnableStatus(SHJLEnum.SHJLTaskEnableStatusEnum.FINISHED.getType());
                SHJLTaskStatistics updatetaskStatis = SHJLTaskStatistics.CreateEntity(SHJLTaskStatistics.class);
                updatetaskStatis.setTaskStatus(SHJLEnum.SHJLTaskStatusEnum.FINISH.getType());
                shjlTaskStatisticsRepository.updateBath(Criteria.where("TaskId").is(task.getId()), updatetaskStatis);
            }
            task.setCompletedNum(task.getCompletedNum() + 1);
            shjlTaskConfigRepository.saveEntity(task);
            return true;

        }
        return true;
    }
}
