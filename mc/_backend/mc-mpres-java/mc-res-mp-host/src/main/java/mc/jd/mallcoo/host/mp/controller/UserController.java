package mc.jd.mallcoo.host.mp.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;
import mc.jd.mallcoo.common.Pager;
import mc.jd.mallcoo.mp.contract.request.CreateUserRequest;
import mc.jd.mallcoo.mp.contract.response.UserDto;
import mc.jd.mallcoo.mp.core.service.UserMongoService;
import mc.jd.mallcoo.mp.core.service.UserMysqlService;

/**
 * @author mallcoo
 */
@RestController
@Tag(name = "用户")
@RequestMapping("user")
public class UserController {

    @Autowired
    private UserMysqlService userService;
    @Autowired
    private UserMongoService userMongoService;

    @PostMapping("create")
    @Operation(summary="新建用户")
    public BizResult<?> create(@RequestBody @Validated CreateUserRequest request) {
        return userService.create(request);
    }

    @GetMapping("query/name")
    @Operation(summary="按姓名查询用户")
    public BizResult<UserDto> getByName(@RequestParam("name") String name) {
        return userMongoService.getByName(name);
    }

    @GetMapping("getPage")
    @Operation(summary="分页查询")
    public BizResult<Pager<UserDto>> getPage() {
        return userService.getPage();
    }
}
