package com.jd.mallcoo.datarepair.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.pojo.UserActive;
import com.jd.mallcoo.datarepair.repository.mapper.UserActiveMapper;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2023-01-03
 */
@Repository
public class UserActiveRepository extends ServiceImpl<UserActiveMapper, UserActive> {
    public List<UserActive> getByProjectIdUserId(Long projectId, Long userId) {
        LambdaQueryWrapper<UserActive> queryWrapper = new LambdaQueryWrapper<UserActive>()
                .eq(UserActive::getProjectId, projectId)
                .eq(UserActive::getUserId, userId);
        return super.list(queryWrapper);
    }

    /**
     * 物理删除
     *
     * @param id
     */
    public void removeById(Long id) {
        super.removeById(id);
    }
}
