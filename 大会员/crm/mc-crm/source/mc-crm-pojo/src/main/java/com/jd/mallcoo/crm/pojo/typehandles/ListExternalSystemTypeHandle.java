package com.jd.mallcoo.crm.pojo.typehandles;

import com.alibaba.fastjson.JSON;
import com.baomidou.mybatisplus.extension.handlers.AbstractJsonTypeHandler;
import com.jd.mallcoo.crm.pojo.json.ExternalSystem;
import com.jd.mallcoo.crm.pojo.json.RuleItem;
import org.apache.ibatis.type.JdbcType;
import org.apache.ibatis.type.MappedJdbcTypes;
import org.apache.ibatis.type.MappedTypes;

import java.util.List;

/**
 * @author gelian
 * @date 2020/9/14 18:11
 */
@MappedTypes({List.class})
@MappedJdbcTypes(JdbcType.VARCHAR)
public class ListExternalSystemTypeHandle extends AbstractJsonTypeHandler<List<ExternalSystem>> {
    @Override
    protected List<ExternalSystem> parse(String json) {
        return JSON.parseArray(json, ExternalSystem.class);
    }

    @Override
    protected String toJson(List<ExternalSystem> obj) {
        return JSON.toJSONString(obj);
    }
}
