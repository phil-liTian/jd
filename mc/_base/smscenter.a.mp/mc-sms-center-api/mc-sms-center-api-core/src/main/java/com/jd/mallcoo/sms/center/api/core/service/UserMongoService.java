package com.jd.mallcoo.sms.center.api.core.service;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;
import com.jd.mallcoo.sms.center.api.core.repository.mongo.UserMongoRepository;
import com.jd.mallcoo.sms.center.common.utils.BizResultUtil;
import com.jd.mallcoo.sms.center.api.contract.request.CreateUserRequest;
import com.jd.mallcoo.sms.center.api.contract.response.UserDTO;
import com.jd.mallcoo.sms.center.api.core.objmapping.UserMapping;
import com.jd.mallcoo.sms.center.pojo.mongo.User;

/**
 * @author mallcoo
 */
@Service
public class UserMongoService {
    @Autowired
    private UserMongoRepository userRepository;

    /**
     * 新建用户
     *
     * @param request
     */
    public BizResult<?> create(CreateUserRequest request) {
        User user = new User();
        user.setMobile(request.getMobile());
        user.setName(request.getName());
        user.setGender(request.getGender());

        userRepository.insert(user);
        return BizResultUtil.success();
    }

    /**
     * 根据用户姓名查询用户
     *
     * @param name 用户姓名
     * @return
     */
    public BizResult<UserDTO> getByName(String name) {
        User user = userRepository.get(Query.query(Criteria.where("name").is(name)));
        return BizResultUtil.success(UserMapping.INSTANCE.toDto(user));
    }
}
