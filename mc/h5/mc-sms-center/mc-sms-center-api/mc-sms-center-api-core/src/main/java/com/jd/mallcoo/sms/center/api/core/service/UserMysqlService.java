package com.jd.mallcoo.sms.center.api.core.service;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import com.jd.mallcoo.sms.center.api.contract.request.CreateUserRequest;
import com.jd.mallcoo.sms.center.api.contract.response.UserDTO;
import com.jd.mallcoo.sms.center.api.core.objmapping.UserMapping;
import com.jd.mallcoo.sms.center.api.core.repository.mysql.UserRepository;
import com.jd.mallcoo.sms.center.common.Pager;
import com.jd.mallcoo.sms.center.common.utils.BizResultUtil;
import com.jd.mallcoo.sms.center.pojo.mysql.entity.User;

import java.util.ArrayList;

/**
 * 用户service
 *
 * @author mallcoo
 */
@Service
public class UserMysqlService {

    @Autowired
    private UserRepository userRepository;

    /**
     * 新建用户
     *
     * @param request
     */
    public BizResult<?> create(CreateUserRequest request) {
        User user = new User();
        user.setName(request.getName());
        user.setMobile(request.getMobile());
        user.setGender(request.getGender());

        userRepository.save(user);

        return BizResultUtil.success();
    }

    /**
     * 根据用户姓名查询用户
     *
     * @param name 用户姓名
     * @return
     */
    public BizResult<UserDTO> getByName(String name) {
        User user = userRepository.getByName(name);
        return BizResultUtil.success(UserMapping.INSTANCE.toDto(user));
    }

    public BizResult<Pager<UserDTO>> getPage() {
        Pager<UserDTO> pager = new Pager<>(1L, 10L, 100L, new ArrayList<>());
        return BizResultUtil.success(pager);
    }
}
