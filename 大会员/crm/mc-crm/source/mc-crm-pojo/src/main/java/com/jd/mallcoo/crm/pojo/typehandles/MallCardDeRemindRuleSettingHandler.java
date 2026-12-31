package com.jd.mallcoo.crm.pojo.typehandles;

import com.alibaba.fastjson.JSON;
import com.baomidou.mybatisplus.extension.handlers.AbstractJsonTypeHandler;
import com.jd.mallcoo.crm.pojo.json.MallCardDeRemindRuleSetting;
import org.apache.ibatis.type.JdbcType;
import org.apache.ibatis.type.MappedJdbcTypes;
import org.apache.ibatis.type.MappedTypes;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-16
 */
@MappedTypes({List.class})
@MappedJdbcTypes(JdbcType.VARCHAR)
public class MallCardDeRemindRuleSettingHandler extends AbstractJsonTypeHandler<List<MallCardDeRemindRuleSetting>> {
    @Override
    protected List<MallCardDeRemindRuleSetting> parse(String json) {
        return JSON.parseArray(json, MallCardDeRemindRuleSetting.class);
    }

    @Override
    protected String toJson(List<MallCardDeRemindRuleSetting> obj) {
        return JSON.toJSONString(obj);
    }
}
