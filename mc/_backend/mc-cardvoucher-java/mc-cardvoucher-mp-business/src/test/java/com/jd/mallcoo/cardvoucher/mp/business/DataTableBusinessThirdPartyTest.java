package com.jd.mallcoo.cardvoucher.mp.business;

import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliateV2;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import org.junit.Test;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.List;
import java.util.Map;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertTrue;

/**
 * {@link DataTableBusiness#thirdPartyVCodeToDataTable} 单元测试
 * <p>
 * 第三方券导出列须与第三方券列表页表格一致（9 列），表头顺序固定。
 * 纯静态方法 + POJO，沿用仓库现有 JUnit4 无 mock 风格。
 */
public class DataTableBusinessThirdPartyTest {

    /** 期望的 9 列表头（顺序即 List.vue 表格列顺序） */
    private static final List<String> EXPECTED_HEADERS = Arrays.asList(
            "券类型",
            "券模板编号",
            "券名称",
            "券码（验证码）",
            "使用状态",
            "状态",
            "三方名",
            "三方券模板编号",
            "三方券业务参数"
    );

    private static CardVoucherInfoV2 info(long id, int type, String name, String vCode,
                                          int useState, int state, String thirdPartyName) {
        CardVoucherInfoV2 info = new CardVoucherInfoV2();
        info.setId(id);
        info.setType(type);
        info.setName(name);
        info.setVCode(vCode);
        info.setUseState(useState);
        info.setState(state);
        info.setThirdPartyName(thirdPartyName);
        return info;
    }

    private static CouponAffiliateV2 affiliate(long couponID, String platformRuleNo,
                                               String tprNo, String tprCustomParam) {
        CouponAffiliateV2 affiliate = new CouponAffiliateV2();
        affiliate.setCouponID(couponID);
        affiliate.setPlatformRuleNo(platformRuleNo);
        affiliate.setTprNo(tprNo);
        affiliate.setTprCustomParam(tprCustomParam);
        return affiliate;
    }

    @Test
    public void columnsMatchTableHeadersInOrder() {
        List<CardVoucherInfoV2> infoList = Collections.singletonList(
                info(1, 1, "满100减20券", "C1234567", 1, 3, "三方A"));
        List<CouponAffiliateV2> affiliateList = Collections.singletonList(
                affiliate(1, "TPL000001", "TP001", "{\"key\":\"value\"}"));

        List<Map<String, Object>> table = DataTableBusiness.thirdPartyVCodeToDataTable(infoList, affiliateList);

        assertEquals(1, table.size());
        assertEquals(EXPECTED_HEADERS, new ArrayList<>(table.get(0).keySet()));
    }

    @Test
    public void mapsAllFieldsToExpectedValues() {
        List<CardVoucherInfoV2> infoList = Collections.singletonList(
                info(9, 1, "满100减20券", "C1234567", 1, 3, "三方A"));
        List<CouponAffiliateV2> affiliateList = Collections.singletonList(
                affiliate(9, "TPL000001", "TP001", "{\"key\":\"value\"}"));

        Map<String, Object> row = DataTableBusiness.thirdPartyVCodeToDataTable(infoList, affiliateList).get(0);

        assertEquals("代金券", row.get("券类型"));
        assertEquals("TPL000001", row.get("券模板编号"));
        assertEquals("满100减20券", row.get("券名称"));
        assertEquals("C1234567", row.get("券码（验证码）"));
        assertEquals("已使用", row.get("使用状态"));
        assertEquals("正常", row.get("状态"));
        assertEquals("三方A", row.get("三方名"));
        assertEquals("TP001", row.get("三方券模板编号"));
        assertEquals("{\"key\":\"value\"}", row.get("三方券业务参数"));
    }

    @Test
    public void missingAffiliateFillsTemplateAndThirdPartyColumnsWithEmpty() {
        List<CardVoucherInfoV2> infoList = Collections.singletonList(
                info(5, 3, "兑换券", "C7", 3, 1, "三方B"));
        // 附属列表为空：券模板编号 / 三方券模板编号 / 三方券业务参数 应为空串
        List<CouponAffiliateV2> affiliateList = Collections.emptyList();

        Map<String, Object> row = DataTableBusiness.thirdPartyVCodeToDataTable(infoList, affiliateList).get(0);

        assertEquals("兑换券", row.get("券类型"));
        assertEquals("", row.get("券模板编号"));
        assertEquals("未使用", row.get("使用状态"));
        assertEquals("删除", row.get("状态"));
        assertEquals("", row.get("三方券模板编号"));
        assertEquals("", row.get("三方券业务参数"));
    }

    @Test
    public void nullInputsReturnEmptyTable() {
        assertTrue(DataTableBusiness.thirdPartyVCodeToDataTable(null, null).isEmpty());
        assertTrue(DataTableBusiness.thirdPartyVCodeToDataTable(Collections.emptyList(), null).isEmpty());
    }
}
