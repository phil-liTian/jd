package com.jd.mallcoo.crm.pojo.typehandles;

import com.alibaba.fastjson.JSON;
import com.baomidou.mybatisplus.extension.handlers.AbstractJsonTypeHandler;
import com.jd.mallcoo.crm.pojo.json.BonusActivityRuleInfo;
import org.apache.ibatis.type.JdbcType;
import org.apache.ibatis.type.MappedJdbcTypes;
import org.apache.ibatis.type.MappedTypes;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-22
 */
@MappedTypes({List.class})
@MappedJdbcTypes(JdbcType.VARCHAR)
public class BonusActivityRuleInfoTypeHandler extends AbstractJsonTypeHandler<List<BonusActivityRuleInfo>> {
    @Override
    protected List<BonusActivityRuleInfo> parse(String json) {
        return JSON.parseArray(json, BonusActivityRuleInfo.class);
    }

    @Override
    protected String toJson(List<BonusActivityRuleInfo> obj) {
        return JSON.toJSONString(obj);
    }
}
