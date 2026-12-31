package com.jd.mallcoo.cardvoucher.mp.service.couponcodeexport;

import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.baomidou.dynamic.datasource.annotation.DSTransactional;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.couponcodeexport.CouponCodeExportCreateRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.couponcodeexport.CouponCodeExportCreateResponse;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleOrg;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportTask;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.OrgType;
import com.jd.mallcoo.cardvoucher.enums.Basic.RuleStatus;
import com.jd.mallcoo.cardvoucher.enums.Task.CouponCodeExportSendResult;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskStatus;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import com.jd.mallcoo.cardvoucher.enums.Task.TaskStatusEnum;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleOrgRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleV2Repository;
import com.jd.mallcoo.cardvoucher.mp.repository.task.CouponCodeExportTaskRepository;
import com.jd.mallcoo.cardvoucher.mp.service.basic.UserExportTaskService;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.junit.Before;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.mockito.ArgumentCaptor;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.junit.MockitoJUnitRunner;

import java.time.LocalDateTime;
import java.util.List;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertNotNull;
import static org.junit.Assert.assertTrue;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.ArgumentMatchers.anyLong;
import static org.mockito.Mockito.doAnswer;
import static org.mockito.Mockito.never;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

@RunWith(MockitoJUnitRunner.class)
public class CouponCodeExportServiceTest {

    @Mock
    private CardVoucherRuleV2Repository ruleV2Repository;
    @Mock
    private CardVoucherRuleOrgRepository orgRepository;
    @Mock
    private CouponCodeExportTaskRepository taskRepository;
    @Mock
    private UserExportTaskService userExportTaskService;
    @InjectMocks
    private CouponCodeExportService service;

    private CMSUserDTO user;

    @Before
    public void setUp() {
        user = buildUser(100L);
    }

    // ---------- 校验失败用例：均断言未落库 ----------

    @Test
    public void create_rejectsOverLimit() {
        CardVoucherRuleV2 rule = happyRule();
        stubHappyPath(rule);
        BizResult<CouponCodeExportCreateResponse> result = service.create(request(1L, 1_000_001), user);
        assertFailAndNoPersist(result);
    }

    @Test
    public void create_rejectsUnderLimit() {
        BizResult<CouponCodeExportCreateResponse> result = service.create(request(1L, 0), user);
        assertFailAndNoPersist(result);
    }

    @Test
    public void create_rejectsMissingRule() {
        when(ruleV2Repository.getById(1L)).thenReturn(null);
        BizResult<CouponCodeExportCreateResponse> result = service.create(request(1L, 10), user);
        assertFailAndNoPersist(result);
    }

    @Test
    public void create_rejectsNotActivated() {
        CardVoucherRuleV2 rule = happyRule();
        rule.setRuleStatus(1); // 非 Active(2)
        when(ruleV2Repository.getById(1L)).thenReturn(rule);
        BizResult<CouponCodeExportCreateResponse> result = service.create(request(1L, 10), user);
        assertFailAndNoPersist(result);
    }

    @Test
    public void create_rejectsExpired() {
        CardVoucherRuleV2 rule = happyRule();
        rule.setValidStartTime(LocalDateTime.now().minusDays(10));
        rule.setValidEndTime(LocalDateTime.now().minusDays(1)); // 已过期
        when(ruleV2Repository.getById(1L)).thenReturn(rule);
        BizResult<CouponCodeExportCreateResponse> result = service.create(request(1L, 10), user);
        assertFailAndNoPersist(result);
    }

    @Test
    public void create_rejectsInsufficientStock() {
        CardVoucherRuleV2 rule = happyRule();
        rule.setStoreOverCount(5);
        when(ruleV2Repository.getById(1L)).thenReturn(rule);
        BizResult<CouponCodeExportCreateResponse> result = service.create(request(1L, 10), user);
        assertFailAndNoPersist(result);
    }

    @Test
    public void create_rejectsUnsupportedChannel() {
        CardVoucherRuleV2 rule = happyRule();
        rule.setIsAllSendChannel(false);
        rule.setSendChannelList(List.of(1, 2, 3)); // 不含 79
        when(ruleV2Repository.getById(1L)).thenReturn(rule);
        BizResult<CouponCodeExportCreateResponse> result = service.create(request(1L, 10), user);
        assertFailAndNoPersist(result);
    }

    @Test
    public void create_rejectsNoPermission_disjointNode() {
        CardVoucherRuleV2 rule = happyRule();
        when(ruleV2Repository.getById(1L)).thenReturn(rule);
        // 发放节点 200，用户节点 100 → 无交集
        when(orgRepository.getByRuleID(1L)).thenReturn(List.of(sendOrg(200L, true)));
        BizResult<CouponCodeExportCreateResponse> result = service.create(request(1L, 10), user);
        assertFailAndNoPersist(result);
    }

    @Test
    public void create_rejectsNoPermission_selectedFalse() {
        CardVoucherRuleV2 rule = happyRule();
        when(ruleV2Repository.getById(1L)).thenReturn(rule);
        // 节点匹配(100)，但 Selected=false（父级显示节点）→ 不授权
        when(orgRepository.getByRuleID(1L)).thenReturn(List.of(sendOrg(100L, false)));
        BizResult<CouponCodeExportCreateResponse> result = service.create(request(1L, 10), user);
        assertFailAndNoPersist(result);
    }

    @Test
    public void create_rejectsInFlight() {
        CardVoucherRuleV2 rule = happyRule();
        when(ruleV2Repository.getById(1L)).thenReturn(rule);
        when(orgRepository.getByRuleID(1L)).thenReturn(List.of(sendOrg(100L, true)));
        when(taskRepository.existsInFlightByRuleID(1L)).thenReturn(true);
        BizResult<CouponCodeExportCreateResponse> result = service.create(request(1L, 10), user);
        assertFailAndNoPersist(result);
    }

    // ---------- 成功用例 ----------

    @Test
    public void create_success() {
        CardVoucherRuleV2 rule = happyRule();
        stubHappyPath(rule);
        // 模拟自增主键回填：taskInsert 回填 uet.id=555，add 回填 task.id=777
        doAnswer(inv -> {
            UserExportTask uet = inv.getArgument(0);
            uet.setId(555L);
            return null;
        }).when(userExportTaskService).taskInsert(any(UserExportTask.class));
        doAnswer(inv -> {
            CouponCodeExportTask task = inv.getArgument(0);
            task.setId(777L);
            return null;
        }).when(taskRepository).add(any(CouponCodeExportTask.class));

        BizResult<CouponCodeExportCreateResponse> result = service.create(request(1L, 123), user);

        assertTrue(BizResultUtil.isSuccess(result));
        assertNotNull(result.getData());
        assertEquals(Long.valueOf(777L), result.getData().getTaskId());

        ArgumentCaptor<UserExportTask> uetCaptor = ArgumentCaptor.forClass(UserExportTask.class);
        verify(userExportTaskService).taskInsert(uetCaptor.capture());
        UserExportTask uet = uetCaptor.getValue();
        assertEquals(ExportTaskStatus.ExportIn.getCode(), uet.getStatus());
        assertEquals(ExportTaskType.CouponCodeExport.getCode(), uet.getExportTaskType());
        assertEquals("券码异步导出中", uet.getDesc());
        assertEquals(123L, uet.getCount());
        assertEquals(100L, uet.getUid());

        ArgumentCaptor<CouponCodeExportTask> taskCaptor = ArgumentCaptor.forClass(CouponCodeExportTask.class);
        verify(taskRepository).add(taskCaptor.capture());
        CouponCodeExportTask task = taskCaptor.getValue();
        assertEquals(1L, task.getRuleID());
        assertEquals("RULE-1", task.getRuleNo());
        assertEquals("测试券模板", task.getRuleName());
        assertEquals(100L, task.getNodeID()); // 可发放方第一个有权限节点
        assertEquals(123, task.getExportCount());
        assertEquals(100L, task.getMpUserID());
        assertEquals("tester", task.getMpUserName());
        assertEquals(555L, task.getUserExportTaskID()); // 回填的 uet.id
        assertEquals(TaskStatusEnum.Wait.getCode(), task.getTaskStatus());
        assertEquals(CouponCodeExportSendResult.NotStarted.getCode(), task.getSendResult());
    }

    // ---------- 事务边界回归守卫 ----------

    /**
     * 锁定事务边界：@DSTransactional 必须在公开入口 create(request) 上（控制器经 Spring 代理调用），
     * 而不能在内层 create(request, user) 重载上——否则同类自调用会绕过代理，事务失效。
     */
    @Test
    public void transactionalAnnotationOnPublicEntryPoint() throws NoSuchMethodException {
        assertTrue(CouponCodeExportService.class
                .getMethod("create", CouponCodeExportCreateRequest.class)
                .isAnnotationPresent(DSTransactional.class));
        assertFalse(CouponCodeExportService.class
                .getMethod("create", CouponCodeExportCreateRequest.class, CMSUserDTO.class)
                .isAnnotationPresent(DSTransactional.class));
    }

    // ---------- fixtures ----------

    private void stubHappyPath(CardVoucherRuleV2 rule) {
        when(ruleV2Repository.getById(1L)).thenReturn(rule);
        when(orgRepository.getByRuleID(1L)).thenReturn(List.of(sendOrg(100L, true)));
        when(taskRepository.existsInFlightByRuleID(1L)).thenReturn(false);
    }

    private void assertFailAndNoPersist(BizResult<CouponCodeExportCreateResponse> result) {
        assertFalse(BizResultUtil.isSuccess(result));
        verify(userExportTaskService, never()).taskInsert(any(UserExportTask.class));
        verify(taskRepository, never()).add(any(CouponCodeExportTask.class));
    }

    private static CouponCodeExportCreateRequest request(Long ruleID, Integer exportCount) {
        CouponCodeExportCreateRequest req = new CouponCodeExportCreateRequest();
        req.setRuleID(ruleID);
        req.setExportCount(exportCount);
        return req;
    }

    private static CardVoucherRuleV2 happyRule() {
        CardVoucherRuleV2 rule = new CardVoucherRuleV2();
        rule.setId(1L);
        rule.setRuleNo("RULE-1");
        rule.setName("测试券模板");
        rule.setRuleStatus(RuleStatus.Active.getCode());
        rule.setValidStartTime(LocalDateTime.now().minusDays(1));
        rule.setValidEndTime(LocalDateTime.now().plusDays(1));
        rule.setStoreOverCount(1_000_000);
        rule.setIsAllSendChannel(true);
        rule.setCreateNodeId(999L);
        return rule;
    }

    private static CardVoucherRuleOrg sendOrg(long nodeId, boolean selected) {
        CardVoucherRuleOrg org = new CardVoucherRuleOrg();
        org.setOrgType(OrgType.Send.getCode());
        org.setNodeId(nodeId);
        org.setSelected(selected);
        return org;
    }

    private static CMSUserDTO buildUser(long nodeId) {
        CMSUserDTO u = new CMSUserDTO();
        u.setId(100L);
        u.setName("tester");
        u.setOrgIdList(List.of(nodeId));
        return u;
    }
}
