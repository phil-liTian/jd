package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.employee;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.employee.Employee;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-04-08
 */
@Repository
public class EmployeeRepository extends BaseRepository<Employee> {

    /**
     * 判断是否存在
     * @param mallId
     * @param workNumber
     * @return
     */
    public  boolean exists(long mallId,String  workNumber){
        try {
            var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("WorkNumber").is(workNumber)
                    .and("IsDel").is(false);
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate.exists(new Query(where), Employee.class);
        }catch (Exception ex){
            return false;
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    public Employee delete(Employee employee){
        var where = Criteria.where(DBConsts.MAll_ID).is(employee.getMallid()).and(DBConsts.ID).is(employee.getId())
                .and("IsDel").is(false);
        Update update = new Update();
        update.set("IsDel",true);
        update.set(DBConsts.UPDATOR_ID,employee.getUpdatorId());
        update.set(DBConsts.UPDATOR,employee.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify
                (new Query(where), update, Employee.class);
    }
}
