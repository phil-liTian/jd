package com.jd.mallcoo.datarepair.repository;

import cn.hutool.core.collection.CollUtil;
import com.baomidou.mybatisplus.core.enums.SqlMethod;
import com.baomidou.mybatisplus.core.toolkit.Constants;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.pojo.User;
import com.jd.mallcoo.datarepair.domain.LogicSimple;
import com.jd.mallcoo.datarepair.dto.LogicUpdateDto;
import com.jd.mallcoo.datarepair.repository.mapper.UserMapper;
import org.apache.ibatis.binding.MapperMethod;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;
import org.springframework.transaction.annotation.Transactional;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2022-12-13
 */
@Repository
public class UserRepo extends ServiceImpl<UserMapper, User> {
    @Autowired
    private UserMapper mapper;

    public List<LogicSimple> getList(long minId, int limit) {
        return mapper.getList(minId, limit);
    }

    @Transactional(rollbackFor = Exception.class)
    public void batchUpdateLogicId(List<LogicUpdateDto> dtos) {
        if (CollUtil.isEmpty(dtos)) {
            return;
        }

        super.executeBatch(dtos, (sqlSession, entity) -> {
            User user = new User();
            user.setId(entity.getId());
            user.setLogicId(entity.getLogicId());
            MapperMethod.ParamMap<Object> param = new MapperMethod.ParamMap<>();
            param.put(Constants.ENTITY, user);
            sqlSession.update(getSqlStatement(SqlMethod.UPDATE_BY_ID), param);
        });
    }
}
