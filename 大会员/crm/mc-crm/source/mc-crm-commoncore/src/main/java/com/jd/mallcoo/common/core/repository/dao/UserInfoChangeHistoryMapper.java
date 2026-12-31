package com.jd.mallcoo.common.core.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.UserInfoChangeHistory;
import org.springframework.stereotype.Component;

@Component("userInfoChangeHistoryMapperSecond")
public interface UserInfoChangeHistoryMapper extends BaseMapper<UserInfoChangeHistory> {

}