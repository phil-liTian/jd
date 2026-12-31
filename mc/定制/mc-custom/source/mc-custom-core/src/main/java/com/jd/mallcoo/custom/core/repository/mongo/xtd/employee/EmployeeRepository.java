package com.jd.mallcoo.custom.core.repository.mongo.xtd.employee;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.employee.Employee;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2025-04-08
 */
@Repository
public class EmployeeRepository extends BaseRepository<Employee> {

    /**
     * 获取员工数据
     * @param mallId
     * @param workNumber
     * @return
     */
    public Employee getEmployee(long mallId,String workNumber){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("WorkNumber").is(workNumber)
                .and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), Employee.class);
    }
}
