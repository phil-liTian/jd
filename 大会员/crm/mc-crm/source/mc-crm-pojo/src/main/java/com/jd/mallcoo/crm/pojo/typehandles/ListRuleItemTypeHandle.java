package com.jd.mallcoo.crm.pojo.typehandles;

import com.alibaba.fastjson.JSON;
import com.baomidou.mybatisplus.extension.handlers.AbstractJsonTypeHandler;
import com.jd.mallcoo.crm.pojo.json.MccRule;
import com.jd.mallcoo.crm.pojo.json.RuleItem;
import org.apache.ibatis.type.JdbcType;
import org.apache.ibatis.type.MappedJdbcTypes;
import org.apache.ibatis.type.MappedTypes;

import java.util.List;

/**
 * @author gelian
 * @date 2020/9/14 18:08
 */
@MappedTypes({List.class})
@MappedJdbcTypes(JdbcType.VARCHAR)
public class ListRuleItemTypeHandle extends AbstractJsonTypeHandler<List<RuleItem>> {
    @Override
    protected List<RuleItem> parse(String json) {
        return JSON.parseArray(json, RuleItem.class);
    }

    @Override
    protected String toJson(List<RuleItem> obj) {
        return JSON.toJSONString(obj);
    }
}
