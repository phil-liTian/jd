package com.jd.mallcoo.mp.user.pmsn.innerauth.dao;

import com.jd.mallcoo.InnerAuth.ProjectConfig;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;

import java.util.List;

@Component
public class ProjectConfigDao {

    @Autowired
    @Qualifier("innerAuthMongoTemplate")
    private MongoTemplate mongoTemplate;

    private static final String ProjectStatus = "ProjectStatus";
    private static final String IsDel = "IsDel";

    public List<ProjectConfig> getList() {

        Criteria criteria = Criteria.where(ProjectStatus).is(1).and(IsDel).is(0);
        Query query = new Query(criteria);
        return mongoTemplate.find(query, ProjectConfig.class);
    }
}
