package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.SmsSenderConfigPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.SmsSenderConfigWrapper;
import com.jd.mallcoo.crm.mp.repository.dao.SmsSenderConfigMapper;
import com.jd.mallcoo.crm.pojo.SmsSenderConfig;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-27
 */
@Service
public class SmsSenderConfigRepository extends ServiceImpl<SmsSenderConfigMapper, SmsSenderConfig> {

    @Resource
    private SmsSenderConfigMapper mapper;

    public SmsSenderConfig selectById(Long id) {
        return mapper.selectById(id);
    }

    public SmsSenderConfig selectOneByGroupIdProjectId(Long groupId, Long projectId) {
        return mapper.selectOneByGroupIdProjectId(groupId, projectId);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(SmsSenderConfig config) {
        return mapper.insert(config) == 1;
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(SmsSenderConfig config) {
        return super.updateById(config);
    }

    public List<SmsSenderConfigWrapper> selectPage(SmsSenderConfigPageQueryParam param) {
        return mapper.selectPage(param);
    }

    public long selectCount(SmsSenderConfigPageQueryParam param) {
        return mapper.selectCount(param);
    }
}
