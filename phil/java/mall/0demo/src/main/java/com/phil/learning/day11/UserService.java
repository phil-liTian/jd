package com.phil.learning.day11;

import com.phil.learning.day08.Log;
import com.phil.learning.day12.*;
import com.phil.learning.day13.WelcomeNotifier;
import com.github.pagehelper.PageHelper;
import com.github.pagehelper.PageInfo;
import org.springframework.http.HttpStatus;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.transaction.support.TransactionSynchronization;
import org.springframework.transaction.support.TransactionSynchronizationManager;

@Service
public class UserService {
    private final UserMapper mapper;
    private final WelcomeNotifier notifier;
    public UserService(UserMapper mapper, WelcomeNotifier notifier) {
        this.mapper = mapper; this.notifier = notifier;
    }
    public UserRow get(long id) {
        UserRow user = mapper.findById(id);
        if (user == null) throw notFound();
        return user;
    }
    public UserDetail detail(long id) {
        UserDetail user = mapper.findDetail(id);
        if (user == null) throw notFound();
        return user;
    }
    public java.util.List<UserRoleAssignment> assignments(long id) {
        get(id);
        return mapper.findAssignments(id);
    }
    @Transactional(readOnly = true)
    public PageResult<UserRow> list(String keyword, int page, int size) {
        long offset = (long) (page - 1) * size;
        return new PageResult<>(mapper.findPage(keyword, size, offset), mapper.count(keyword), page, size);
    }
    @Log("创建用户")
    @Transactional
    public UserRow create(UserRequest request) {
        UserRow user = new UserRow();
        user.setUsername(request.username()); user.setEmail(request.email());
        mapper.insert(user);
        // 外部通知不能被数据库事务回滚，因此等事务提交成功后再通知。
        TransactionSynchronizationManager.registerSynchronization(new TransactionSynchronization() {
            @Override public void afterCommit() { notifier.notifyUser(user.getId(), user.getUsername()); }
        });
        return user;
    }
    @Transactional(readOnly = true)
    public PageResult<UserRow> listWithPlugin(String keyword, int page, int size) {
        try {
            // 必须紧挨目标查询；插件改写 SQL 并执行 count，不能分页后再过滤结果。
            PageHelper.startPage(page, size);
            PageInfo<UserRow> result = new PageInfo<>(mapper.findFiltered(keyword));
            return new PageResult<>(result.getList(), result.getTotal(), page, size);
        } finally {
            PageHelper.clearPage(); // ThreadLocal 不应泄漏给同一线程的后续请求。
        }
    }
    @Log("更新用户")
    @Transactional
    public UserRow update(long id, UserRequest request) {
        UserRow user = get(id);
        user.setUsername(request.username()); user.setEmail(request.email());
        if (mapper.update(user) != 1) throw notFound();
        return user;
    }
    @Log("删除用户")
    @Transactional
    public void delete(long id) {
        if (mapper.logicalDelete(id) != 1) throw notFound();
    }
    private BusinessException notFound() {
        return new BusinessException(HttpStatus.NOT_FOUND, "USER_NOT_FOUND", "用户不存在");
    }
}
