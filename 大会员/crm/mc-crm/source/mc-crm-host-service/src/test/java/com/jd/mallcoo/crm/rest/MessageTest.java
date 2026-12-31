package com.jd.mallcoo.crm.rest;

import cn.hutool.core.collection.ListUtil;
import com.google.common.collect.Lists;
import com.jd.mallcoo.common.core.config.AppConfig;
import com.jd.mallcoo.common.core.message.MessageBuilder;
import com.jd.mallcoo.common.core.message.MessageKeeperContext;
import com.jd.mallcoo.common.core.message.MessageRunnerContext;
import com.jd.mallcoo.common.core.objmapping.EventMapping;
import com.jd.mallcoo.common.core.repository.ApiInvokeTaskRepository;
import com.jd.mallcoo.crm.contract.request.RegisterRequest;
import com.jd.mallcoo.crm.contract.request.UpdateUserInfoRequest;
import com.jd.mallcoo.crm.enums.*;
import com.jd.mallcoo.crm.message.api.BonusChangeApiMsg;
import com.jd.mallcoo.crm.message.model.*;
import com.jd.mallcoo.crm.pojo.ApiInvokeTask;
import com.jd.mallcoo.crm.service.MemberService;
import org.junit.Assert;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringRunner;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 消息测试（同步、异步、消息队列）
 *
 * @author yuanchengman
 * @date 2021-07-23
 */
@RunWith(SpringRunner.class)
@SpringBootTest(classes = ServiceInitializer.class)
public class MessageTest {
    @Autowired
    private MessageKeeperContext keeperContext;

    @Autowired
    private MessageRunnerContext runnerContext;

    @Autowired
    private ApiInvokeTaskRepository apiInvokeTaskRepository;

    @Autowired
    private MemberService memberService;

    @Autowired
    private AppConfig appConfig;

    private Long groupId = 83L;

    private Long projectId = 63L;

    /**
     * 会员等级变更消息
     */
    @Test
    public void send() {
        GradeChangeEvent msg = new GradeChangeEvent();
        msg.setGroupId(groupId);
        msg.setProjectId(projectId);
        msg.setUserId(886843264L);
        msg.setBeforeCardTypeId(79L);
        msg.setAfterCardTypeId(80L);
        msg.setChangeType(1);
        msg.setChangeTime(LocalDateTime.now());
        msg.setRemark("我是中文");
        msg.setGradeChangeRuleId(null);
        msg.setGradeChangeType(GradeChangeTypeEnum.MANUAL_ADJUST.getCode());

        keeperContext.getKeeper(MessageTypeEnum.MEMBER_GRADE_CHANGE_EVENT).save(msg);
    }

    /**
     * 会员注册
     */
    @Test
    public void memberRegisterTest() {
        RegisterRequest request = new RegisterRequest();
        request.setProjectId(projectId);
        request.setPassword(null);
        request.setMobile("13111090011");
        request.setUserInfo("");
        request.setOpenId("");
        request.setSnsType(0);
        request.setDeviceType(OSTypeEnum.Web.getCode());
        request.setDataSource((long) DataSourceEnum.MANAGEMENT_BACKSTAGE.getCode());
        request.setTagIdList(Lists.newArrayList());
        request.setMemberCardConfigId(0L);
        request.setBusinessSourceId("");
        request.setBusinessSourceData("");
        request.setCardNo(null);
        request.setOriginSystem(OriginSystemEnum.MALLCOO.getCode());
        request.setOperateId(0L);
        request.setOperator("");
        request.setUserInfo("{\"userName\":\"test\", \"age\":22}");

        memberService.register(request);
        Assert.assertTrue(true);
    }

    /**
     * 更新用户资料
     */
    @Test
    public void userInfoUpdateTest() {
        UpdateUserInfoRequest request = new UpdateUserInfoRequest();
        request.setGroupId(groupId);
        request.setProjectId(projectId);
        request.setUserId(886843609L);
        request.setUserInfo("{\"userName\": \"杰克\",\"age\": 89,\"idNum\": \"632323190605264886\",\"remark1\": \"九八五\"}");
        request.setOperateId(0L);
        request.setOperator("test invoke");

        memberService.updateUserInfo(request);
    }

    @Test
    public void smsTest() {
        keeperContext.getKeeper(MessageTypeEnum.SMS_BIZ_MSG)
                .save(MessageBuilder.buildSmsMsg(groupId, projectId, "13100000000", "尊敬的用户，您的验证码是6135，30分钟内有效。为保障账户安全，请勿泄露。"));
    }

    @Test
    public void runApi() {
        Long taskId = 378L;
        ApiInvokeTask task = apiInvokeTaskRepository.getById(taskId);
        runnerContext.run(task);
    }

    @Test
    public void runMq() {
        Long taskId = 425L;
        ApiInvokeTask task = apiInvokeTaskRepository.getById(taskId);
        runnerContext.run(task);
    }

    @Test
    public void enumValueConvertTest() {
        UserInfoInnerMsg userInfo = new UserInfoInnerMsg();
        userInfo.setEducation(EducationEnum.MIDDLE_SCHOOL.getCode());
        userInfo.setHobbyList(ListUtil.of(1, 2, 3));

        UserInfoUpdateEvent msg = new UserInfoUpdateEvent();
        msg.setUserId(51L);
        msg.setMobile("13100000012");
        msg.setUserInfo(userInfo);
        msg.setGroupId(5L);
        msg.setProjectId(10122L);

        keeperContext.getKeeper(MessageTypeEnum.USERINFO_CHANGE_EVENT).save(msg);
    }

    @Test
    public void changeMemberStatusTest() {
        MemberStateChangeEvent event = new MemberStateChangeEvent();
        event.setBizStatus(BizStatusEnum.FREEZED.getCode());

        keeperContext.getKeeper(MessageTypeEnum.MEMBER_STATE_CHANGE_EVENT).save(event);
    }

    @Test
    public void bonusChangeTest() {
        BonusChangeEvent event = new BonusChangeEvent();
        event.setUserId(886843436L);
        event.setRefId("4f841fe084864e2a85b72c2d099b80b7");
        event.setBonusAction(2000);
        event.setUpdatedBonus(BigDecimal.valueOf(23));
        event.setUsableBonus(BigDecimal.valueOf(220));
        event.setChangeTime(LocalDateTime.now());
        event.setRemark("会员卡级变更  等于 升级（5434）");
        event.setBusinessSourceId("");
        event.setBusinessSourceData("");
        event.setCardTypeId(118L);
        event.setGroupId(83L);
        event.setProjectId(63L);

        keeperContext.getKeeper(MessageTypeEnum.BONUS_CHANGE_EVENT).save(event);
    }

    @Test
    public void testBonusChangeModelConvert() {
        BonusChangeMsg event = new BonusChangeMsg();
        event.setUserId(886843436L);
        event.setCurrentBonus(BigDecimal.valueOf(11.0));
        event.setChangeBonus(BigDecimal.valueOf(21.1));
        event.setChangeTime(LocalDateTime.now());
        event.setRemark("会员卡级变更  等于 升级（5434）");
        event.setGroupId(83L);
        event.setProjectId(63L);

        BonusChangeApiMsg bonusChangeApiMsg = EventMapping.INSTANCE.toBonusChangeApiMsg(event);
        Assert.assertEquals(11, (int) bonusChangeApiMsg.getCurrentBonus());
        Assert.assertEquals(21, (int) bonusChangeApiMsg.getChangeBonus());
    }
}
