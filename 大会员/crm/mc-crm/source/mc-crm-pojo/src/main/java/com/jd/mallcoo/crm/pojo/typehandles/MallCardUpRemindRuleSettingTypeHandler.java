package com.jd.mallcoo.crm.pojo.typehandles;

import com.alibaba.fastjson.JSON;
import com.baomidou.mybatisplus.extension.handlers.AbstractJsonTypeHandler;
import com.jd.mallcoo.crm.pojo.json.MallCardUpRemindRuleSetting;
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
public class MallCardUpRemindRuleSettingTypeHandler extends AbstractJsonTypeHandler<List<MallCardUpRemindRuleSetting>> {
    @Override
    protected List<MallCardUpRemindRuleSetting> parse(String json) {
        return JSON.parseArray(json, MallCardUpRemindRuleSetting.class);
    }

    @Override
    protected String toJson(List<MallCardUpRemindRuleSetting> obj) {
        return JSON.toJSONString(obj);
    }
}
