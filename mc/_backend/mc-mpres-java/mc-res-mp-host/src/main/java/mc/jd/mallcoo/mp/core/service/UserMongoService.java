package mc.jd.mallcoo.mp.core.service;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;
import mc.jd.mallcoo.common.utils.BizResultUtil;
import mc.jd.mallcoo.mp.core.objmapping.UserMapping;
import mc.jd.mallcoo.mp.core.repository.mongo.UserMongoRepository;
import mc.jd.mallcoo.mp.contract.request.CreateUserRequest;
import mc.jd.mallcoo.mp.contract.response.UserDto;
import mc.jd.mallcoo.pojo.mongo.User;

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
        User user = userRepository.get(Query.query(Criteria.where("name").is(name)));
        return BizResultUtil.success(UserMapping.INSTANCE.toDto(user));
    }
}
