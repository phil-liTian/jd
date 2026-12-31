package com.jd.mallcoo.cardvoucher.mp.service.basic;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleOrgDTO;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleV2SelectItemDTO;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleV2SelectResponse;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.GetRules_Out;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.junit.Test;

import java.time.LocalDateTime;
import java.util.List;

import static org.junit.Assert.*;

public class CardVoucherRuleV2SelectListTest {

    @Test
    public void selectList_rejectsNullRequest() {
        CardVoucherRuleV2Service service = new CardVoucherRuleV2Service();
        BizResult<CardVoucherRuleV2SelectResponse> result = service.selectList(null);
        assertNotNull(result);
        assertNotEquals(Integer.valueOf(0), Integer.valueOf(result.getBizCode()));
        assertTrue(result.getMsg() != null && result.getMsg().contains("查询参数不能为空"));
    }

    @Test
    public void parseApplyChannelList_parsesValid_skipsInvalid() {
        assertNull(CardVoucherRuleV2Service.parseApplyChannelList(null));
        assertNull(CardVoucherRuleV2Service.parseApplyChannelList("  "));
        assertEquals(List.of(1, 3), CardVoucherRuleV2Service.parseApplyChannelList("1,x,3"));
    }

    @Test
    public void toSelectItem_mapsGetRulesOutFields() {
        GetRules_Out out = new GetRules_Out();
        out.setId(10L);
        out.setType(1);
        out.setRuleNo("R001");
        out.setName("满减券");
        out.setCreateNodeType(3);
        out.setCreateNodeId(100L);
        out.setCreateNodeName("静安项目");
        out.setYxq("2026-01-01至2026-12-31");
        out.setStoreCount(1000);
        out.setStoreOverCount(200);
        out.setUpdateTime(LocalDateTime.of(2026, 8, 1, 12, 0));
        CardVoucherRuleOrgDTO org = new CardVoucherRuleOrgDTO();
        org.setNodeId(412L);
        org.setNodeName("L1服务台");
        out.setUseNodeList(List.of(org));

        CardVoucherRuleV2SelectItemDTO item = CardVoucherRuleV2Service.toSelectItem(out);

        assertEquals(10L, item.getId());
        assertEquals(1, item.getType());
        assertEquals("R001", item.getRuleNo());
        assertEquals("满减券", item.getName());
        assertEquals(3, item.getCreateNodeType());
        assertEquals(Long.valueOf(100L), item.getCreateNodeId());
        assertEquals("静安项目", item.getCreateNodeName());
        assertEquals("2026-01-01至2026-12-31", item.getIndateDesc());
        assertEquals(1000, item.getStoreCount());
        assertEquals(200, item.getStoreOverCount());
        assertEquals(LocalDateTime.of(2026, 8, 1, 12, 0), item.getUpdateTime());
        assertEquals(1, item.getOrgVerifyList().size());
        assertEquals(Long.valueOf(412L), item.getOrgVerifyList().get(0).getNodeId());
    }
}
