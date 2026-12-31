# Day21：Redis 分布式锁与幂等

对应30天学习计划第21天。源码位于 `com.phil.learning.day21`，可在 IDEA 直接运行 `Day21Main.main`；重点类为 `Day21Main`。

```bash
bash run.sh day21
bash run.sh day21 live  # 先启动所需中间件
```

## 理解代码

本地时间线：A租约过期，B取得锁，A晚到释放时必须比较自己的token。live 用 Redisson tryLock(waitTime,unit)，不指定 leaseTime 以使用看门狗，再以业务请求键保存下单结果。

## 调试与验收

取得锁成功才进入 try/finally；仅当前线程仍持锁才 unlock。重复调用相同请求键返回同一订单。观察 remainTimeToLive。生产应由数据库唯一键保存结果，不能仅靠短期锁记住历史请求。

## 容易混淆的地方

SET key token NX PX ttl 需单条命令；释放需原子 Lua。看门狗在进程存活且能够正常续期时延长租约；暂停/网络故障仍可能丢锁。保护重要资源可配 fencing token 和数据库约束。固定 leaseTime 到期不保证业务已执行完。

## 运行边界

默认仅租约模型，live 是真实 Redisson。锁不是幂等，锁粒度应包含业务对象ID，不能用一把全局锁串行所有订单。

公共环境变量、服务启动步骤见 [后半程运行指南](remaining-guide.md)。完成后用自己的话复述流程，并记录一个错误假设和修改后的结论。

原生Redis释放锁的核心Lua（必须在Redis端原子执行）：

```lua
if redis.call('get', KEYS[1]) == ARGV[1] then
    return redis.call('del', KEYS[1])
end
return 0
```

获取用 `SET lockKey uniqueToken NX PX 10000`。锁与结果键要区分；返回0代表此时不再拥有这把锁。
