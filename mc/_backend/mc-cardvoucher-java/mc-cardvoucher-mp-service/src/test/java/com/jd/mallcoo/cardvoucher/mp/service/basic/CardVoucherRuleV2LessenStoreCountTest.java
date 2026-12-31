package com.jd.mallcoo.cardvoucher.mp.service.basic;

import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.LessenStoreCountV2Request;
import com.jd.mallcoo.cardvoucher.entity.info.ThirdPartyVCode;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleV2Repository;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.junit.Before;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.mockito.InjectMocks;
import org.mockito.Mock;
import org.mockito.MockedStatic;
import org.mockito.junit.MockitoJUnitRunner;
import org.springframework.data.util.Pair;

import java.lang.reflect.Field;
import java.util.Collections;
import java.util.List;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertTrue;
import static org.mockito.ArgumentMatchers.anyList;
import static org.mockito.ArgumentMatchers.anyInt;
import static org.mockito.ArgumentMatchers.anyLong;
import static org.mockito.ArgumentMatchers.anyString;
import static org.mockito.ArgumentMatchers.eq;
import static org.mockito.Mockito.mockStatic;
import static org.mockito.Mockito.never;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;

@RunWith(MockitoJUnitRunner.class)
public class CardVoucherRuleV2LessenStoreCountTest {

    @Mock
    private CardVoucherRuleV2Repository cvrV2Repository;
    @Mock
    private ThirdPartyVCodeService thirdPartyVCodeService;
    @InjectMocks
    private CardVoucherRuleV2Service service;

    @Before
    public void setUpSelfProxy() throws Exception {
        setSelfProxy(service);
    }

    @Test
    public void lessenStoreCount_rejectsNullRequest() {
        BizResult<Integer> result = service.lessenStoreCount(null);
        assertFalse(BizResultUtil.isSuccess(result));
        assertTrue(result.getMsg().contains("参数不能为空"));
    }

    @Test
    public void lessenStoreCount_rejectsEmptyRuleNo() {
        LessenStoreCountV2Request req = new LessenStoreCountV2Request();
        req.setRuleNo(" ");
        req.setCount(1);
        BizResult<Integer> result = service.lessenStoreCount(req);
        assertFalse(BizResultUtil.isSuccess(result));
        assertTrue(result.getMsg().contains("模板编号不能为空"));
    }

    @Test
    public void lessenStoreCount_rejectsNonPositiveCount() {
        LessenStoreCountV2Request req = new LessenStoreCountV2Request();
        req.setRuleNo("R1");
        req.setCount(0);
        BizResult<Integer> result = service.lessenStoreCount(req);
        assertFalse(BizResultUtil.isSuccess(result));
        assertTrue(result.getMsg().contains("数量必须为正整数"));
    }

    @Test
    public void lessenStoreCount_rejectsMissingRule() {
        LessenStoreCountV2Request req = new LessenStoreCountV2Request();
        req.setRuleNo("R-MISS");
        req.setCount(1);
        when(cvrV2Repository.getByRuleNo("R-MISS")).thenReturn(null);
        BizResult<Integer> result = service.lessenStoreCount(req);
        assertFalse(BizResultUtil.isSuccess(result));
        assertTrue(result.getMsg().contains("券模板不存在"));
    }

    @Test
    public void lessenStoreCount_rejectsNonThirdVCode() {
        LessenStoreCountV2Request req = new LessenStoreCountV2Request();
        req.setRuleNo("R-INNER");
        req.setCount(1);
        CardVoucherRuleV2 rule = new CardVoucherRuleV2();
        rule.setId(10L);
        rule.setRuleNo("R-INNER");
        rule.setIsThirdVCode(false);
        rule.setCreateNodeId(100L);
        rule.setStoreOverCount(5);
        when(cvrV2Repository.getByRuleNo("R-INNER")).thenReturn(rule);
        BizResult<Integer> result = service.lessenStoreCount(req);
        assertFalse(BizResultUtil.isSuccess(result));
        assertTrue(result.getMsg().contains("仅第三方券码模板支持此操作"));
    }

    @Test
    public void lessenStoreCount_rejectsInsufficientStore() {
        LessenStoreCountV2Request req = new LessenStoreCountV2Request();
        req.setRuleNo("R-T");
        req.setCount(3);
        CardVoucherRuleV2 rule = thirdRule(2);
        when(cvrV2Repository.getByRuleNo("R-T")).thenReturn(rule);
        CMSUserDTO user = new CMSUserDTO();
        user.setId(1L);
        user.setName("u");
        try (MockedStatic<AuthContextUtil> auth = mockStatic(AuthContextUtil.class)) {
            auth.when(AuthContextUtil::getCurrentUser).thenReturn(user);
            BizResult<Integer> result = service.lessenStoreCount(req);
            assertFalse(BizResultUtil.isSuccess(result));
            assertTrue(result.getMsg().contains("库存不足"));
            verify(thirdPartyVCodeService, never()).getUnusedPageList(anyLong(), anyInt(), anyInt());
        }
    }

    @Test
    public void lessenStoreCount_rejectsInsufficientCodes() {
        LessenStoreCountV2Request req = new LessenStoreCountV2Request();
        req.setRuleNo("R-T");
        req.setCount(2);
        CardVoucherRuleV2 rule = thirdRule(5);
        when(cvrV2Repository.getByRuleNo("R-T")).thenReturn(rule);
        when(thirdPartyVCodeService.getUnusedPageList(10L, 2, 1))
                .thenReturn(Pair.of(List.of(code("A")), 1L));
        CMSUserDTO user = new CMSUserDTO();
        user.setId(1L);
        user.setName("u");
        try (MockedStatic<AuthContextUtil> auth = mockStatic(AuthContextUtil.class)) {
            auth.when(AuthContextUtil::getCurrentUser).thenReturn(user);
            BizResult<Integer> result = service.lessenStoreCount(req);
            assertFalse(BizResultUtil.isSuccess(result));
            assertEquals(Code.DataIsLessThanTheNumberOfDeleted.getDesc(), result.getMsg());
            verify(cvrV2Repository, never()).reduceStock(anyString(), anyInt());
        }
    }

    @Test
    public void lessenStoreCount_rejectsWhenFetchedCodesAreFewerThanRequested() {
        LessenStoreCountV2Request req = new LessenStoreCountV2Request();
        req.setRuleNo("R-T");
        req.setCount(2);
        CardVoucherRuleV2 rule = thirdRule(5);
        when(cvrV2Repository.getByRuleNo("R-T")).thenReturn(rule);
        when(thirdPartyVCodeService.getUnusedPageList(10L, 2, 1))
                .thenReturn(Pair.of(List.of(code("A")), 2L));
        CMSUserDTO user = new CMSUserDTO();
        user.setId(1L);
        user.setName("u");
        try (MockedStatic<AuthContextUtil> auth = mockStatic(AuthContextUtil.class)) {
            auth.when(AuthContextUtil::getCurrentUser).thenReturn(user);
            BizResult<Integer> result = service.lessenStoreCount(req);
            assertFalse(BizResultUtil.isSuccess(result));
            assertEquals(Code.DataIsLessThanTheNumberOfDeleted.getDesc(), result.getMsg());
            verify(thirdPartyVCodeService, never()).logicalDeleteByCvrId(
                    anyList(), anyLong(), anyString());
        }
    }

    @Test
    public void lessenStoreCount_returnsFailureWhenTransactionalStockReductionFails() {
        LessenStoreCountV2Request req = new LessenStoreCountV2Request();
        req.setRuleNo("R-T");
        req.setCount(2);
        CardVoucherRuleV2 rule = thirdRule(5);
        List<ThirdPartyVCode> codes = List.of(code("A"), code("B"));
        when(cvrV2Repository.getByRuleNo("R-T")).thenReturn(rule);
        when(thirdPartyVCodeService.getUnusedPageList(10L, 2, 1))
                .thenReturn(Pair.of(codes, 2L));
        when(thirdPartyVCodeService.logicalDeleteByCvrId(codes, 1L, "u"))
                .thenReturn(Collections.emptyList());
        when(cvrV2Repository.reduceStock("R-T", 2)).thenReturn(0);
        CMSUserDTO user = new CMSUserDTO();
        user.setId(1L);
        user.setName("u");
        try (MockedStatic<AuthContextUtil> auth = mockStatic(AuthContextUtil.class)) {
            auth.when(AuthContextUtil::getCurrentUser).thenReturn(user);
            BizResult<Integer> result = service.lessenStoreCount(req);
            assertFalse(BizResultUtil.isSuccess(result));
            assertEquals("库存不足，扣减失败", result.getMsg());
            verify(thirdPartyVCodeService).logicalDeleteByCvrId(codes, 1L, "u");
            verify(cvrV2Repository).reduceStock("R-T", 2);
        }
    }

    @Test
    public void lessenStoreCount_successReducesStock() {
        LessenStoreCountV2Request req = new LessenStoreCountV2Request();
        req.setRuleNo("R-T");
        req.setCount(2);
        CardVoucherRuleV2 rule = thirdRule(5);
        when(cvrV2Repository.getByRuleNo("R-T")).thenReturn(rule);
        List<ThirdPartyVCode> codes = List.of(code("A"), code("B"));
        when(thirdPartyVCodeService.getUnusedPageList(10L, 2, 1))
                .thenReturn(Pair.of(codes, 2L));
        when(thirdPartyVCodeService.logicalDeleteByCvrId(eq(codes), eq(1L), eq("u")))
                .thenReturn(Collections.emptyList());
        when(cvrV2Repository.reduceStock("R-T", 2)).thenReturn(1);
        CMSUserDTO user = new CMSUserDTO();
        user.setId(1L);
        user.setName("u");
        try (MockedStatic<AuthContextUtil> auth = mockStatic(AuthContextUtil.class)) {
            auth.when(AuthContextUtil::getCurrentUser).thenReturn(user);
            BizResult<Integer> result = service.lessenStoreCount(req);
            assertTrue(BizResultUtil.isSuccess(result));
            assertEquals(Integer.valueOf(2), result.getData());
            verify(cvrV2Repository).reduceStock("R-T", 2);
        }
    }

    private static CardVoucherRuleV2 thirdRule(int storeOver) {
        CardVoucherRuleV2 rule = new CardVoucherRuleV2();
        rule.setId(10L);
        rule.setRuleNo("R-T");
        rule.setIsThirdVCode(true);
        rule.setCreateNodeId(100L);
        rule.setStoreOverCount(storeOver);
        return rule;
    }

    private static ThirdPartyVCode code(String v) {
        ThirdPartyVCode t = new ThirdPartyVCode();
        t.setCardVoucherRuleID(10L);
        t.setVCode(v);
        return t;
    }

    private void setSelfProxy(CardVoucherRuleV2Service selfProxy) throws Exception {
        Field selfField = CardVoucherRuleV2Service.class.getDeclaredField("self");
        selfField.setAccessible(true);
        selfField.set(service, selfProxy);
    }
}
