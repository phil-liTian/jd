package com.jd.mallcoo.cardvoucher.mp.service.use;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleOrgDTO;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.verification.CheckVCodeV2Request;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.verification.CheckVCodeV2Response;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.CouponInfoCheckVCode;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.CheckVCodeModel;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.junit.Test;

import java.time.LocalDateTime;
import java.util.List;

import static org.junit.Assert.*;

public class CheckVCodeV2ServiceTest {

    @Test
    public void findMatchedCoupon_findsByVCode_andReturnsNullWhenAbsent() {
        CouponInfoCheckVCode first = new CouponInfoCheckVCode();
        first.setVCode("A");
        CouponInfoCheckVCode second = new CouponInfoCheckVCode();
        second.setVCode("B");
        List<CouponInfoCheckVCode> coupons = List.of(first, second);

        assertSame(second, CheckVCodeV2Service.findMatchedCoupon(coupons, "B"));
        assertNull(CheckVCodeV2Service.findMatchedCoupon(coupons, "C"));
    }

    @Test
    public void checkVCode_rejectsNullAndBlankVCode() {
        CheckVCodeV2Service service = new CheckVCodeV2Service();
        CheckVCodeV2Request blankRequest = new CheckVCodeV2Request();
        blankRequest.setVCode("  ");

        BizResult<CheckVCodeV2Response> nullResult = service.checkVCode(null);
        BizResult<CheckVCodeV2Response> blankResult = service.checkVCode(blankRequest);

        assertEquals(Code.ParameterError.getCode(), nullResult.getBizCode());
        assertEquals(Code.ParameterError.getCode(), blankResult.getBizCode());
    }

    @Test
    public void assembleResponse_mapsUeFields_fromApi() {
        CheckVCodeModel api = new CheckVCodeModel();
        api.setName("春季满100减20券");
        api.setDesc("满100减20");
        api.setUsePartTime("周一至周日 10:00-22:00");
        api.setCardVoucherRuleID(100L);
        api.setRuleNo("QM202604020004");
        api.setThirdVCode(false);
        api.setTprName(null);

        CouponInfoCheckVCode matched = new CouponInfoCheckVCode();
        matched.setVCode("123");
        matched.setType(CardVoucherType.Vouchers.getCode());
        matched.setState(State.Normal.getCode());
        matched.setUseState(UseCouponState.Normal.getCode());
        matched.setNickName("用户0362");
        matched.setMobile("18628530362");
        matched.setUserID(133917474L);
        matched.setSendNodeName("星汇商业集团 / 华东一区");
        matched.setEnableTime(LocalDateTime.of(2026, 4, 9, 0, 0));
        matched.setOverdueTime(LocalDateTime.of(2026, 4, 15, 23, 59, 59));

        CouponInfoCheckVCode other = new CouponInfoCheckVCode();
        other.setVCode("KQ10080202604093001");
        api.setCouponInfos(List.of(matched, other));

        CardVoucherRuleOrgDTO node = new CardVoucherRuleOrgDTO();
        node.setNodeId(412L);
        node.setNodeName("静安项目L1服务台");
        node.setNodeType(4);
        api.setUseNodeList(List.of(node));

        CheckVCodeV2Response resp = CheckVCodeV2Service.assembleResponse(api, matched, "cashier_demo_01");

        assertEquals("QM202604020004", resp.getRuleNo());
        assertEquals(Boolean.FALSE, resp.getIsThirdVCode());
        assertEquals("内部券", resp.getCodeSource());
        assertEquals("星汇商业集团 / 华东一区", resp.getCreateNodeName());
        assertEquals("-", resp.getTprName());
        assertEquals(Integer.valueOf(CardVoucherType.Vouchers.getCode()), resp.getType());
        assertEquals("代金券", resp.getTypeName());
        assertEquals("春季满100减20券", resp.getName());
        assertEquals("123", resp.getVCode());
        assertEquals(Integer.valueOf(State.Normal.getCode()), resp.getState());
        assertEquals("满100减20", resp.getDesc());
        assertEquals("周一至周日 10:00-22:00", resp.getUsePartTime());
        assertEquals("用户0362", resp.getNickName());
        assertEquals("18628530362", resp.getMobile());
        assertEquals(Long.valueOf(133917474L), resp.getUserID());
        assertEquals(Integer.valueOf(UseCouponState.Normal.getCode()), resp.getUseState());
        assertEquals(Integer.valueOf(2), resp.getAvailableCount());
        assertEquals(List.of("123", "KQ10080202604093001"), resp.getRelatedVCodes());
        assertEquals(1, resp.getNodeList().size());
        assertEquals(Long.valueOf(412L), resp.getNodeList().get(0).getNodeId());
        assertEquals("后台核销", resp.getUseSourceName());
        assertEquals("cashier_demo_01", resp.getOperatorAccount());
    }

    @Test
    public void assembleResponse_softDegrades_whenApiFieldsBlank() {
        CheckVCodeModel api = new CheckVCodeModel();
        api.setName("券A");
        api.setDesc("说明");
        api.setUsePartTime("");
        api.setThirdVCode(true);
        CouponInfoCheckVCode matched = new CouponInfoCheckVCode();
        matched.setVCode("ABC");
        matched.setType(CardVoucherType.Vouchers.getCode());
        matched.setState(State.Normal.getCode());
        matched.setUseState(UseCouponState.Normal.getCode());
        matched.setUserID(1L);
        api.setCouponInfos(List.of(matched));

        CheckVCodeV2Response resp = CheckVCodeV2Service.assembleResponse(api, matched, "op1");

        assertEquals("-", resp.getRuleNo());
        assertEquals(Boolean.TRUE, resp.getIsThirdVCode());
        assertEquals("三方券", resp.getCodeSource());
        assertEquals("-", resp.getCreateNodeName());
        assertEquals("-", resp.getTprName());
        assertEquals("ABC", resp.getVCode());
        assertEquals("后台核销", resp.getUseSourceName());
    }
}
