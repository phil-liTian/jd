package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.OpenConfigPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.OpenConfigWrapper;
import com.jd.mallcoo.crm.mp.repository.dao.OpenConfigMapper;
import com.jd.mallcoo.crm.pojo.OpenConfig;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-27
 */
@Repository
public class OpenConfigRepository extends ServiceImpl<OpenConfigMapper, OpenConfig> {

    @Resource
    private OpenConfigMapper mapper;

    public OpenConfig selectById(Long id) {
        return mapper.selectById(id);
    }

    public OpenConfig selectOneByGroupIdProjectId(Long groupId, Long projectId) {
        return mapper.selectOneByGroupIdProjectId(groupId, projectId);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(OpenConfig config) {
        return super.save(config);
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(OpenConfig config) {
        return super.updateById(config);
    }

    public long selectCount(OpenConfigPageQueryParam param) {
        return mapper.selectCount(param);
    }

    public List<OpenConfigWrapper> selectPage(OpenConfigPageQueryParam param) {
        return mapper.selectPage(param);
    }
}
