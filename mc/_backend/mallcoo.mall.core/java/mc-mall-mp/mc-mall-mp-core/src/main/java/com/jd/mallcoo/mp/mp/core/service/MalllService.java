package com.jd.mallcoo.mp.mp.core.service;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;

import jakarta.annotation.Resource;
import java.util.List;

/**
 * 项目配置服务
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.ProjectConfigController
 *
 * @author mallcoo
 */
@Service
public class MalllService {

    @Resource
    private MallRepository mallRepository;

    /** 根据商场ID获取商场。 */
    public Mall getById(Long mallId) {
        return mallRepository.findById(mallId);
    }

    /**
     * 获取正常状态的商场列表
     * 从 Controller 挪到 Service 层
     */
    public List<Mall> getMallList() {
        Query query = new Query(Criteria.where("Status").is(Status.Normal.getCode()));
        query.with(Sort.by(Sort.Direction.ASC, "ID"));
        return mallRepository.getMongoTemplate().find(query, Mall.class);
    }
}
