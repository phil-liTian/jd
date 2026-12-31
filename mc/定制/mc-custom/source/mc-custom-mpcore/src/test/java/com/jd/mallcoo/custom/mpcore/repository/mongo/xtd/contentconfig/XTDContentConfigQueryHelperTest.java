package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.contentconfig;

import org.junit.Test;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;

import static org.junit.Assert.assertNotNull;
import static org.junit.Assert.assertTrue;

/**
 * 内容配置列表查询条件构建测试
 */
public class XTDContentConfigQueryHelperTest {

    private static final Long MALL_ID = 1001L;

    @Test
    public void buildListCriteria_仅mallId_包含MallID和IsDel非true() {
        Criteria criteria = XTDContentConfigQueryHelper.buildListCriteria(MALL_ID, null, null);
        Query query = new Query(criteria);
        String json = query.getQueryObject().toJson();
        assertTrue("应包含 MallID", json.contains("\"MallID\""));
        assertTrue("应包含 IsDel ne true", json.contains("\"IsDel\""));
    }

    @Test
    public void buildListCriteria_带firstName_包含FirstName正则() {
        Criteria criteria = XTDContentConfigQueryHelper.buildListCriteria(MALL_ID, "美食", null);
        String json = new Query(criteria).getQueryObject().toJson();
        assertTrue("应包含 FirstName 正则", json.contains("\"FirstName\""));
    }

    @Test
    public void buildListCriteria_带status_包含Status等值() {
        Criteria criteria = XTDContentConfigQueryHelper.buildListCriteria(MALL_ID, null, 1);
        String json = new Query(criteria).getQueryObject().toJson();
        assertTrue("应包含 Status", json.contains("\"Status\""));
    }

    @Test
    public void buildListCriteria_返回非空() {
        Criteria criteria = XTDContentConfigQueryHelper.buildListCriteria(MALL_ID, "x", 0);
        assertNotNull(criteria);
    }
}
