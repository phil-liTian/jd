package com.jd.mallcoo.crm.pojo.typehandles;

import com.alibaba.fastjson.JSON;
import com.baomidou.mybatisplus.extension.handlers.AbstractJsonTypeHandler;
import com.jd.mallcoo.crm.pojo.json.BarShopMallCategory;
import com.jd.mallcoo.crm.pojo.json.MccRule;
import org.apache.ibatis.type.JdbcType;
import org.apache.ibatis.type.MappedJdbcTypes;
import org.apache.ibatis.type.MappedTypes;

import java.util.List;

/**
 * @author gelian
 * @date 2020/9/14 18:07
 */
@MappedTypes({List.class})
@MappedJdbcTypes(JdbcType.VARCHAR)
public class ListMccRuleTypeHandle extends AbstractJsonTypeHandler<List<MccRule>> {
    @Override
    protected List<MccRule> parse(String json) {
        return JSON.parseArray(json, MccRule.class);
    }

    @Override
    protected String toJson(List<MccRule> obj) {
        return JSON.toJSONString(obj);
    }
}
