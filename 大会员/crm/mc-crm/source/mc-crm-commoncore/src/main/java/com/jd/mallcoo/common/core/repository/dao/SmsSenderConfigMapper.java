package com.jd.mallcoo.common.core.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.SmsSenderConfig;
import org.springframework.stereotype.Component;

/**
 * @author yuanchengman
 * @date 2021-08-02
 */
@Component("smsSenderConfigMapperSecond")
public interface SmsSenderConfigMapper extends BaseMapper<SmsSenderConfig> {
}
