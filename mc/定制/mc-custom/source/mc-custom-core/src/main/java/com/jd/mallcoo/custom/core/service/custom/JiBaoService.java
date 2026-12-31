package com.jd.mallcoo.custom.core.service.custom;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.contract.base.*;
import com.jd.mallcoo.custom.contract.base.mq.*;
import com.jd.mallcoo.custom.contract.dto.comm.ModuleRequest;
import com.jd.mallcoo.custom.contract.dto.jibao.*;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.MQConsumeBonus;
import com.jd.mallcoo.custom.core.annotation.Screening;
import com.jd.mallcoo.custom.core.client.liteapp.LiteAppClient;
import com.jd.mallcoo.custom.core.client.liteapp.dto.DecryptWeChatDataRequest;
import com.jd.mallcoo.custom.core.client.liteapp.dto.StepInfoListResponse;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.UserBaseResponse;
import com.jd.mallcoo.custom.core.client.user.dto.BonusPostRequest;
import com.jd.mallcoo.custom.core.client.user.dto.PostUserRequest;
import com.jd.mallcoo.custom.core.client.user.dto.UserPostCModel;
import com.jd.mallcoo.custom.core.repository.mongo.jibao.*;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.core.service.comm.CustomPageService;
import com.jd.mallcoo.custom.pojo.mongo.custom.jibao.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.*;
import java.util.stream.Collectors;

@Service
public class JiBaoService extends ServiceBase {
    @Autowired
    private JBContactUSRepository jbContactUSRepository;

    @Autowired
    private JBTaskGetRepository jbTaskGetRepository;

    @Autowired
    private JBCarbonBonusAwardRecordRepository jbCarbonBonusAwardRecordRepository;

    @Autowired
    private CustomPageService customPageService;
    @Autowired
    private JBUserWeChatStepRepository jbUserWeChatStepRepository;

    @Autowired
    private JBNewEnergyConsumptionRepository jbNewEnergyConsumptionRepository;

    @Autowired
    private JBBrowseReceiveRepository jbBrowseReceiveRepository;

    @Autowired
    private LiteAppClient liteAppClient;

    @Autowired
    private AsyncService asyncService;
    @Autowired
    private ClientUser clientUser;

    @Autowired
    private ThirdApi thirdApi;


    public Boolean submitQuestion(SubmitQuestionRequest request) {
        JBContactUS entity = JBContactUS.CreateEntity(JBContactUS.class);
        copyProperties(request, entity);
        entity.setComplaindate(LocalDateTime.now());
        var user = getCurrUser(request, false);
        if (user != null) {
            entity.setSex(user.getGender_New());
        }
        var mallcard = getCurrUserCard(request, false);
        if (mallcard != null) {
            entity.setCardNo(mallcard.getCardNo());
        }
        jbContactUSRepository.saveEntity(entity);
        return true;
    }


    public Boolean pickupTask(PickupTaskRequest request) {
        var where = createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("TaskType").is(request.getTaskType());
        if (jbTaskGetRepository.count(where) > 0) {
            throw new BizException(0, "您已领取该任务");
        }
        JBTaskGet entity = JBTaskGet.CreateEntity(JBTaskGet.class);
        entity.setMallid(request.getMallID());
        entity.setBegin(LocalDateTime.now());
        entity.setTaskType(request.getTaskType());
        entity.setUserId(request.getUserId());
        jbTaskGetRepository.saveEntity(entity);
        return true;
    }

    public List<UserPickupTasksResponse> getUserPickupTasks(BaseUserIdRequest request) {
        var moduleConfig = customPageService.getModule(new ModuleRequest() {{
            setMallID(request.getMallID());
            setModuleId("module1");
            setTemplateName("吉宝季景天地-绿色低碳");
        }});
        var Alltasktypes = moduleConfig.getElementList().stream().map(x -> Integer.valueOf(x.getProperty().get("isWeRun").getValue())).collect(Collectors.toList());
        var where = createMallIdCriteria(request).and("UserId").is(request.getUserId());
        var list = jbTaskGetRepository.query(where);
        var taskTypes = list.stream().map(JBTaskGet::getTaskType).collect(Collectors.toList());
        var now = LocalDateTime.now();
        var reswher = createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("TaskType").in(taskTypes).and("CreateTime").gt(LocalDateTime.of(now.getYear(), now.getMonth(), now.getDayOfMonth(), 0, 0, 0)).lt(LocalDateTime.of(now.getYear(), now.getMonth(), now.getDayOfMonth(), 23, 59, 59));
        var Awardresult = jbCarbonBonusAwardRecordRepository.query(reswher);
        var strDate = DateTimeUtil.formatDate(new Date());
//        var whereWhatstep = createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("Date").is(strDate);
//        var wechatStep_entity = jbUserWeChatStepRepository.queryOne(whereWhatstep);
        var whereNewEnergyConsum = createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("Date").is(strDate);
        var NewEnergyConsumEntity = jbNewEnergyConsumptionRepository.queryOne(whereNewEnergyConsum);
        return Alltasktypes.stream().map(x -> {
            int status = 0;
            double point = 0D;
            if (taskTypes.contains(x)) {
                status = 1;
                switch (x) {
                    case 1:
                        var wxConfigwechatSte = moduleConfig.getElementList().stream().filter(k -> k.getProperty().get("isWeRun").getValue().equals("1")).findFirst();
//                        if (wxConfig.isPresent()) {
//                            if (wechatStep_entity != null && wechatStep_entity.getSteps() >= Long.parseLong(wxConfig.get().getProperty().get("value").getValue())) {
//                                status = 3;
//                            }
//                        }
                        if (wxConfigwechatSte.isPresent()) {
                            var BonusAwardEntity = jbCarbonBonusAwardRecordRepository.queryOne(createMallIdCriteria(request).and("UserId").is(request.getUserId()));
                            LocalDateTime jisuanDate = LocalDateTime.of(LocalDateTime.now().plusDays(-7).toLocalDate(), LocalTime.MIN);
                            var taskget = jbTaskGetRepository.queryOne(createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("TaskType").is(1));
                            if (taskget != null && jisuanDate.isBefore(taskget.getBegin())) {
                                jisuanDate = taskget.getBegin();
                            }
                            if (BonusAwardEntity != null) {
                                jisuanDate = LocalDateTime.of(BonusAwardEntity.getCreateTime().plusDays(1).toLocalDate(), LocalTime.MIN);
                            }
                            var w = createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("Steps").gte(Long.parseLong(wxConfigwechatSte.get().getProperty().get("value").getValue())).andOperator(
                                    Criteria.where("Date").gte(DateTimeUtil.getLocalDateTimeToStr(jisuanDate, "yyyy-MM-dd")),
                                    Criteria.where("Date").lt(DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), "yyyy-MM-dd"))
                            );
                            var CompletionDay = jbUserWeChatStepRepository.count(w);
                            if (CompletionDay > 0) {
                                status = 3;
                            }
                            point = CompletionDay * Double.parseDouble(wxConfigwechatSte.get().getProperty().get("bonus").getValue());
                        }

                        break;
                    case 2:
                        if (NewEnergyConsumEntity != null && NewEnergyConsumEntity.IsCompleted()) {
                            status = 3;
                            var wxConfigNewEnergy = moduleConfig.getElementList().stream().filter(k -> !k.getProperty().get("isWeRun").getValue().equals("2")).findFirst();
                            if (wxConfigNewEnergy.isPresent()) {
                                point = Double.parseDouble(wxConfigNewEnergy.get().getProperty().get("bonus").getValue());
                            }
                        }
                        break;
                }
                var award = Awardresult.stream().filter(k -> k.getTaskType().equals(x)).findFirst();
                if (award.isPresent()) {
                    status = 2;
                    point = award.get().getBouns();
                }
            }

            int finalStatus = status;
            Double finalPoint = point;
            return new UserPickupTasksResponse() {{
                setTaskType(x);
                setStatus(finalStatus);
                setPoint(finalPoint);
            }};
        }).collect(Collectors.toList());
    }


    public Boolean receivePoints(ReceivePointsRequest request) {
        var moduleConfig = customPageService.getModule(new ModuleRequest() {{
            setMallID(request.getMallID());
            setModuleId("module1");
            setTemplateName("吉宝季景天地-绿色低碳");
        }});
        var taskConfig = moduleConfig.getElementList().stream().filter(x -> x.getProperty().get("isWeRun").getValue().equals(request.getTaskType() + "")).findFirst();
        if (taskConfig.isEmpty()) {
            throw new BizException(0, "未找到任务配置");
        }
        double bonus = Double.parseDouble(taskConfig.get().getProperty().get("bonus").getValue());
        if (!taskConfig.get().getProperty().get("isOpen").getValue().equals("1")) {
            throw new BizException(0, "当前任务未开启");
        }
        var now = LocalDateTime.now();
        var reswher = createMallIdCriteria(request)
                .and("UserId").is(request.getUserId())
                .and("TaskType").is(request.getTaskType())
                .and("CreateTime").gt(LocalDateTime.of(now.getYear(), now.getMonth(), now.getDayOfMonth(), 0, 0, 0))
                .lt(LocalDateTime.of(now.getYear(), now.getMonth(), now.getDayOfMonth(), 23, 59, 59));
        var Awardresult = jbCarbonBonusAwardRecordRepository.queryOne(reswher);
        if (Awardresult != null) {
            throw new BizException(0, "您今日已领取过奖励");
        }
        String Description = "";
        var strDate = DateTimeUtil.formatDate(new Date());
        var taskget = jbTaskGetRepository.queryOne(createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("TaskType").is(request.getTaskType()));
        if (taskget == null) {
            throw new BizException(0, "未领取该任务");
        }

        switch (request.getTaskType()) {
            case 1:
                var BonusAwardEntity = jbCarbonBonusAwardRecordRepository.query(createMallIdCriteria(request).and("UserId").is(request.getUserId()));
                LocalDateTime jisuanDate = LocalDateTime.of(LocalDateTime.now().plusDays(-7).toLocalDate(), LocalTime.MIN);
                if (jisuanDate.isBefore(taskget.getBegin())) {
                    jisuanDate = taskget.getBegin();
                }
                if (BonusAwardEntity != null && !BonusAwardEntity.isEmpty()) {
                    var tempDate = LocalDateTime.of(BonusAwardEntity.get(0).getCreateTime().toLocalDate(), LocalTime.MIN);
                    if (tempDate.isAfter(jisuanDate)) {
                        jisuanDate = tempDate;
                    }
                }
                var w = createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("Steps").gte(Long.parseLong(taskConfig.get().getProperty().get("value").getValue())).andOperator(
                        Criteria.where("Date").gte(DateTimeUtil.getLocalDateTimeToStr(jisuanDate, "yyyy-MM-dd")),
                        Criteria.where("Date").lt(DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), "yyyy-MM-dd"))
                );
                var CompletionDay = jbUserWeChatStepRepository.count(w);
                if (CompletionDay > 0) {
                    bonus = CompletionDay * bonus;
                } else {
                    throw new BizException(0, "未完成任务目标");
                }
                Description = "低碳积分-微信步数满" + taskConfig.get().getProperty().get("value").getValue();
                break;
            case 2:
                var whereNewEnergyConsum = createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("Date").is(strDate);
                var NewEnergyConsumEntity = jbNewEnergyConsumptionRepository.queryOne(whereNewEnergyConsum);
                if (NewEnergyConsumEntity == null || !NewEnergyConsumEntity.IsCompleted()) {
                    throw new BizException(0, "未完成任务目标");
                }
                Description = "低碳积分-开新能源车到季景天地消费";
                break;
        }
        var user = getCurrUser(request);
        BonusPostRequest bonusPost = new BonusPostRequest();
        bonusPost.setBonus(bonus);
        bonusPost.setBonusAction(8);
        bonusPost.setBonusTime(now);
        bonusPost.setCreatorID(request.getUserId());
        bonusPost.setCreator(user.getUserName());
        bonusPost.setMallID(request.getMallID());
        bonusPost.setReason(Description);
        bonusPost.setUserID(LoginUtil.getUserId());
        bonusPost.setCost(0);
        bonusPost.setPwd("");
        bonusPost.setRefID(request.getMallID() + "_" + request.getUserId() + "_" + request.getTaskType() + "_" + strDate);

        var modifBonusResult = clientUser.ModifyVipBonus(bonusPost);
        if (modifBonusResult.getCode() != 1) {
            throw new BizException(modifBonusResult.getCode(), modifBonusResult.getMessage());
        }
        var card = getCurrUserCard(request);
        JBCarbonBonusAwardRecord entity = JBCarbonBonusAwardRecord.CreateEntity(JBCarbonBonusAwardRecord.class);
        entity.setBouns(bonus);
        entity.setDate(strDate);
        entity.setMallid(request.getMallID());
        entity.setUserId(user.getID());
        entity.setCardNo(card.getCardNo());
        entity.setTaskType(request.getTaskType());
        entity.setDescription(Description);
        entity.setMobile(card.getMobile());
        entity.setLevel(card.getCardLevel());
        entity.setTxtLevel(card.getCardTitle());
        entity.setTaskName(taskConfig.get().getName());
        jbCarbonBonusAwardRecordRepository.saveEntity(entity);
        return true;
    }


    public Pager<AwardRecordResponse> AwardRecord(AwardRecordRequest request) {
        var where = createMallIdCriteria(request).and("UserId").is(request.getUserId());
        return jbCarbonBonusAwardRecordRepository.getPage(request.getPageModel(), where, AwardRecordResponse.class);
    }

    public Double totalAwardRecord(BaseUserIdRequest request) {
        Double result = 0D;
        var where = createMallIdCriteria(request).and("UserId").is(request.getUserId());
//        var tem = jbTaskGetRepository.sum(createMallIdCriteria(request).and("UserId").ne(request.getUserId()), "UserId", JBTaskGet::getUserId,"taskType");
        var Dataresult = jbCarbonBonusAwardRecordRepository.sum(where, "Bouns", JBCarbonBonusAwardRecord::getBouns, "UserId");
        if (Dataresult != null) {
            result = Dataresult;
        }
        return result;
    }


    public Long weChatStep(WeChatStepRequest request) {

        var whereget = createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("TaskType").is(1);
        var entityget = jbTaskGetRepository.queryOne(whereget);
        if (entityget == null) {
            throw new BizException(0, "未领取任务");
        }
        var result = 0L;
        var resp = liteAppClient.DecryptWeChatData(new DecryptWeChatDataRequest() {{
            setMallId(request.getMallID());
            setAppId(request.getAppId());
            setCode(request.getCode());
            setEncryptedData(request.getEncryptedData());
            setIv(request.getIv());

        }});
        if (resp.getCode() != 1) {
            throw new BizException(resp.getCode(), resp.getMessage());
        }
        var data = resp.getData().convert(StepInfoListResponse.class);
        asyncService.asyncDo(() -> {
            for (StepInfoListResponse.StepInfoList stepInfo : data.getStepInfoList().stream().skip(data.getStepInfoList().size() - 8).collect(Collectors.toList())) {
                var where = createMallIdCriteria(request).and("UserId").is(request.getUserId()).and("Date").is(stepInfo.DateStr());
                var entity = jbUserWeChatStepRepository.queryOne(where);
                if (entity == null) {
                    entity = JBUserWeChatStep.CreateEntity(JBUserWeChatStep.class);
                } else {
                    entity = entity.CreateEntity();
                }
                entity.setSteps(stepInfo.getStep());
                entity.setMallid(request.getMallID());
                entity.setUserId(request.getUserId());
                entity.setDate(stepInfo.DateStr());
                jbUserWeChatStepRepository.saveEntity(entity);
            }
        });
        if (data.getStepInfoList().size() > 0) {
            var stepInfo = data.getStepInfoList().get(data.getStepInfoList().size() - 1);
            if (stepInfo.DateStr().equals(data.getWatermark().Date())) {
                result = stepInfo.getStep();
            }
        }
        return result;
    }


    public Boolean ConsumeBonus(MQConsumeBonus request) {
        if (getExtConfig(request.MallID, "JB_NewEnergyConsum", x -> x != null && x.equals("1"))) {
            var useridRequest = new BaseUserIdRequest() {{
                setUserId(request.UserID);
                setMallID(request.MallID);
            }};
            var user = getCurrUser(useridRequest);
            var strDate = DateTimeUtil.getLocalDateTimeToStr(request.TimeTradeTime(), "yyyy-MM-dd");
            var whereNewEnergyConsum = Criteria.where("MallID").is(request.MallID).and("UserId").is(user.getID()).and("Date").is(strDate);
            var NewEnergyConsumEntity = jbNewEnergyConsumptionRepository.queryOne(whereNewEnergyConsum);
            if (NewEnergyConsumEntity == null) {
                NewEnergyConsumEntity = JBNewEnergyConsumption.CreateEntity(JBNewEnergyConsumption.class);
            } else {
                if (NewEnergyConsumEntity.getConsumerAmount() != null && NewEnergyConsumEntity.getConsumerAmount() > 0) {
                    throw new BizException(0, "当日消费已完成");
                }
                NewEnergyConsumEntity = NewEnergyConsumEntity.CreateEntity();
            }
            NewEnergyConsumEntity.setConsumerNo(request.TradeSerialNo);
            NewEnergyConsumEntity.setConsumerAmount(request.Amount);
            NewEnergyConsumEntity.setConsumerTime(request.TimeTradeTime());
            NewEnergyConsumEntity.setConsumerBouns(request.Bonus);
            NewEnergyConsumEntity.setDate(strDate);
            NewEnergyConsumEntity.setUserId(request.UserID);
            NewEnergyConsumEntity.setMallid(request.MallID);
            jbNewEnergyConsumptionRepository.saveEntity(NewEnergyConsumEntity);
        }
        return true;
    }


    public Boolean ConsumeBonusTojbzynps(MQConsumeBonus request) {
        var userRequest = new BaseUserIdRequest() {
            {
                setMallID(request.MallID);
                setUserId(request.UserID);
            }
        };
        var user = getCurrUser(userRequest);
        var mallcard = getCurrUserCard(userRequest, false);
        JbzynpsRequest thirdRequest = new JbzynpsRequest() {{
            setCode(request.MallID + "");
            setMobile(request.Mobile);
            setAge(user.getAge_New());
            setSex(user.txtGender_New("", ""));
            setSalary(user.txtIncome());
            setJob(user.getBusiness());
            setMember(mallcard == null ? "否" : "是");
            setMember_lever(mallcard == null ? "" : mallcard.getCardTitle());
        }};
        thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.MallID);
            setMethod("jbzynps");
            setArgs(new ArrayList<>() {{
                add(JsonUtil.obj2String(thirdRequest));
            }});
        }});
        return true;
    }


    public Boolean payParkFee(MQPayParkFeeRequest request) {
        if (request.isnewE() && getExtConfig(request.MallID, "JB_NewEnergyConsum", x -> x != null && x.equals("1"))) {
            var useridRequest = new BaseUserIdRequest() {{
                setUserId(request.UID);
                setMallID(request.MallID);
            }};
            var user = getCurrUser(useridRequest);
            var strDate = DateTimeUtil.getLocalDateTimeToStr(request.gettime(), "yyyy-MM-dd");
            var whereNewEnergyConsum = Criteria.where("MallID").is(request.MallID).and("UserId").is(user.getID()).and("Date").is(strDate);
            var NewEnergyConsumEntity = jbNewEnergyConsumptionRepository.queryOne(whereNewEnergyConsum);
            if (NewEnergyConsumEntity == null) {
                NewEnergyConsumEntity = JBNewEnergyConsumption.CreateEntity(JBNewEnergyConsumption.class);
            } else {
                if (NewEnergyConsumEntity.getParkAmount() != null && NewEnergyConsumEntity.getParkAmount() > 0) {
                    throw new BizException(0, "当日消费已完成");
                }
                NewEnergyConsumEntity = NewEnergyConsumEntity.CreateEntity();
            }
            NewEnergyConsumEntity.setParkAmount(request.OrderPrice);
            NewEnergyConsumEntity.setParkOrderNo(request.OrderTradeNo);
            NewEnergyConsumEntity.setParkOrderTime(request.gettime());
            NewEnergyConsumEntity.setCarNo(request.PlateNo);
            NewEnergyConsumEntity.setDate(strDate);
            NewEnergyConsumEntity.setUserId(request.UID);
            NewEnergyConsumEntity.setMallid(request.MallID);
            jbNewEnergyConsumptionRepository.saveEntity(NewEnergyConsumEntity);

        }
        return true;
    }


    public Boolean BrowseReceive(BaseUserIdRequest request) {
        var moduleConfig = customPageService.getModule(new ModuleRequest() {{
            setMallID(request.getMallID());
            setModuleId("module1");
            setTemplateName("吉宝季景天地-会员攻略");
        }});
        String[] timeLimt = moduleConfig.getElementList().get(0).getProperty().get("timeLimt").getValue().split("~");
        var begin = DateTimeUtil.getLocalDateTimeFromStr(timeLimt[0], "");
        var end = DateTimeUtil.getLocalDateTimeFromStr(timeLimt[1], "");
        if (!(LocalDateTime.now().isBefore(end) && LocalDateTime.now().isAfter(begin))) {
            return false;
        }
        var TotalPointLimt = Double.parseDouble(moduleConfig.getElementList().get(0).getProperty().get("TotalPointLimt").getValue());
        var list = jbBrowseReceiveRepository.query(createMallIdCriteria(request).and("UserId").is(request.getUserId()));
        var dbtotalbouns = list.stream().filter(x -> x.getCreateTime().isAfter(begin) && x.getCreateTime().isBefore(end)).
                mapToDouble(JBBrowseReceive::getBouns).sum();
        if (dbtotalbouns >= TotalPointLimt) {
            throw new BizException(0, "超过总积分上限值");
        }
        var SinglePoint = Double.parseDouble(moduleConfig.getElementList().get(0).getProperty().get("SinglePoint").getValue());
        var user = getCurrUser(request);
        var now = LocalDateTime.now();
        BonusPostRequest bonusPost = new BonusPostRequest();
        bonusPost.setBonus(SinglePoint);
        bonusPost.setBonusAction(8);
        bonusPost.setBonusTime(now);
        bonusPost.setCreatorID(request.getUserId());
        bonusPost.setCreator(user.getUserName());
        bonusPost.setMallID(request.getMallID());
        bonusPost.setReason(String.format("浏览会员攻略满%ss", moduleConfig.getElementList().get(0).getProperty().get("pageLookTime").getValue()));
        bonusPost.setUserID(LoginUtil.getUserId());
        bonusPost.setCost(0);
        bonusPost.setPwd("");
        bonusPost.setRefID(request.getMallID() + "_" + request.getUserId() + "_浏览获取积分_" + DateTimeUtil.getLocalDateTimeToStr(now, ""));
        var modifBonusResult = clientUser.ModifyVipBonus(bonusPost);
        if (modifBonusResult.getCode() != 1) {
            throw new BizException(modifBonusResult.getCode(), modifBonusResult.getMessage());
        }
        var mallcard = getCurrUserCard(request);
        JBBrowseReceive entity = JBBrowseReceive.CreateEntity(JBBrowseReceive.class);
        entity.setBouns(SinglePoint);
        entity.setCardNO(mallcard.getCardNo());
        entity.setUserId(user.getID());
        entity.setMallid(request.getMallID());
        jbBrowseReceiveRepository.saveEntity(entity);
        return true;
    }

    public Boolean jibaoConfigChange(IdRequestExtendsRequest request) {
        asyncService.asyncDo(() -> {
            if (request.getSource().getModuleId().equals("module1") && request.getNewModule().getModuleId().equals("module1")) {
                var sourceEle = request.getSource().getElementList().stream().filter(x -> x.getProperty().get("isWeRun").getValue().equals("1")).findFirst();
                var newEle = request.getNewModule().getElementList().stream().filter(x -> x.getProperty().get("isWeRun").getValue().equals("1")).findFirst();
                if (sourceEle.isPresent() && newEle.isPresent() && !sourceEle.get().getProperty().get("isOpen").getValue().equals(newEle.get().getProperty().get("isOpen").getValue())) {
                    var list = jbTaskGetRepository.query(createMallIdCriteria(request).and("TaskType").is(1));
                    for (JBTaskGet item : list) {
                        JBTaskGet entity = item.CreateEntity();
                        entity.setBegin(LocalDateTime.now());
                        jbTaskGetRepository.saveEntity(entity);
                    }
                }
            }
        });
        return true;
    }

    @Screening("JiBao_OneId")
    public Boolean MQOpenOrBindingMallCard(MQOpenOrBindingMallCardModel request) {
        String oneId = QueryOneID_ByPhone(request.getMallID(), request.getMobile());
        if (oneId == null) {
            var user = getCurrUser(new BaseUserIdRequest() {{
                setMallID(request.getMallID());
                setUserId(request.getUID());
            }});
            HashMap<String, String> RegistrParams = new HashMap<>() {{
                put("phone__c", request.getMobile());
                put("fullname__c", user.getUserName());
            }};
            HashMap<String, String> RegistrParamExtend = new HashMap<>() {{
                put("code__c", "token.corpId");
                put("appid__c", "appid__c");
                put("system__c", "system__c");
                put("formats__c", "formats__c");
            }};
            var User_RegistrationResp = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallID());
                setMethod("specialFunction");
                setArgs(new ArrayList<>() {{
                    add("User_Registration__c");
                    add(JSON.toJSONString(RegistrParams));
                    add(JSON.toJSONString(RegistrParamExtend));
                }});
            }});
            if (User_RegistrationResp.success()) {
                HashMap<String, String> RegistrationResp = User_RegistrationResp.getFormatData(HashMap.class);
                oneId = RegistrationResp.get("OneID");
            }
        }
        return saveOneid(request.getMallID(), request.getUID(), oneId);
    }

    public Boolean mobileChange(UserMobileChangeRequest request) {
        var user = getCurrUser(new BaseUserIdRequest() {{
            setUserId(request.UserID);
            setMallID(request.MallID);
        }});
        if (user.getRemark20() != null && !user.getRemark20().isEmpty()) {
            HashMap<String, String> Params = new HashMap<>() {{
                put("OneID", user.getRemark20());
                put("originalPhone", request.OldMobile);
                put("newPhone", request.NewMobile);
            }};
            HashMap<String, String> ParamExtend = new HashMap<>() {{
                put("appId", "appid__c");
            }};
            var Resp = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.MallID);
                setMethod("specialFunction");
                setArgs(new ArrayList<>() {{
                    add("Phone_Change__c");
                    add(JSON.toJSONString(Params));
                    add(JSON.toJSONString(ParamExtend));
                }});
            }});
            HashMap<String, String> RespData = Resp.getFormatData(HashMap.class);
            return saveOneid(request.getMallID(), request.UserID, RespData.get("OneID"));
        }
        return false;
    }

    public Boolean UserLoginOff(MQUserLoginOffRequest request) {
        var oneId = QueryOneID_ByPhone(request.MallID, request.Mobile);
        if (oneId != null && !oneId.isEmpty()) {
            HashMap<String, String> Params = new HashMap<>() {{
                put("OneID", oneId);
                put("mobilePhone", request.Mobile);
            }};
            HashMap<String, String> ParamExtend = new HashMap<>() {{
                put("appId", "appid__c");
            }};
            var Resp = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.MallID);
                setMethod("specialFunction");
                setArgs(new ArrayList<>() {{
                    add("User_LogOff__c");
                    add(JSON.toJSONString(Params));
                    add(JSON.toJSONString(ParamExtend));
                }});
            }});
            return Resp.success();
        }
        return false;
    }

    private String QueryOneID_ByPhone(long mallId, String mobile) {
        String oneId = null;
        HashMap<String, String> RegistrParams = new HashMap<>() {{
            put("mobilePhone", mobile);
        }};
        HashMap<String, String> RegistrParamExtend = new HashMap<>() {{
            put("appId", "appid__c");
        }};
        var User_RegistrationResp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(mallId);
            setMethod("specialFunction");
            setArgs(new ArrayList<>() {{
                add("QueryOneID_ByPhone__c");
                add(JSON.toJSONString(RegistrParams));
                add(JSON.toJSONString(RegistrParamExtend));
            }});
        }});
        if (User_RegistrationResp.success()) {
            HashMap<String, String> RegistrationResp = User_RegistrationResp.getFormatData(HashMap.class);
            oneId = RegistrationResp.get("OneID");
        }
        return oneId;
    }

    private boolean saveOneid(long mallId, long userId, String oneId) {
        if (oneId == null || oneId.isEmpty()) {
            return false;
        }
        Map<String, String> map = new HashMap<>();
        map.put("Remark20", oneId);
        PostUserRequest postUserRequest = new PostUserRequest() {{
            setUserInfo(JSON.toJSONString(map));
            setUserPostCModel(new UserPostCModel() {{
                setMallID(mallId);
                setID(userId);
            }});
        }};
        UserBaseResponse response = clientuser.postUser(postUserRequest);
        return response.success();
    }
}
