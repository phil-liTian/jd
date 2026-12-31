package mc.jd.mallcoo.mp.core.service;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import mc.jd.mallcoo.common.Pager;
import mc.jd.mallcoo.common.utils.BizResultUtil;
import mc.jd.mallcoo.mp.contract.request.CreateUserRequest;
import mc.jd.mallcoo.mp.contract.response.UserDto;
import mc.jd.mallcoo.mp.core.objmapping.UserMapping;
import mc.jd.mallcoo.mp.core.repository.mysql.UserRepository;
import mc.jd.mallcoo.pojo.mysql.entity.User;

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

        userRepository.save(user);
        return BizResultUtil.success();
    }

    /**
     * 根据用户姓名查询用户
     *
     * @param name 用户姓名
     * @return
     */
    public BizResult<UserDto> getByName(String name) {
        User user = userRepository.getByName(name);
        return BizResultUtil.success(UserMapping.INSTANCE.toDto(user));
    }

    public BizResult<Pager<UserDto>> getPage() {
        Pager<UserDto> pager = new Pager<>(1L, 10L, 100L, new ArrayList<>());
        return BizResultUtil.success(pager);
    }
}
