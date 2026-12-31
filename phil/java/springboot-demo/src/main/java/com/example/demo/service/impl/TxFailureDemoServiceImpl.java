package com.example.demo.service.impl;

import com.example.demo.entity.TxFailureResult;
import com.example.demo.service.TxFailureDemoService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.context.ApplicationContext;
import org.springframework.jdbc.core.JdbcTemplate;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Propagation;
import org.springframework.transaction.annotation.Transactional;

@Service
public class TxFailureDemoServiceImpl implements TxFailureDemoService {

    @Autowired
    private JdbcTemplate jdbcTemplate;

    /**
     * 注入 ApplicationContext 用于场景1修复：
     * 通过容器取出代理对象，而非直接用 this 调用。
     */
    @Autowired
    private ApplicationContext ctx;

    // ─── 公共工具 ─────────────────────────────────────────────────────────────

    private void cleanUp() {
        jdbcTemplate.update("DELETE FROM user WHERE username LIKE 'tx_fail_%'");
    }

    private int countByPrefix(String prefix) {
        Integer count = jdbcTemplate.queryForObject(
            "SELECT COUNT(*) FROM user WHERE username LIKE ?", Integer.class, prefix + "%");
        return count == null ? 0 : count;
    }

    private void insertUser(String username) {
        jdbcTemplate.update(
            "INSERT INTO user(username, email, age) VALUES(?, ?, 20)",
            username, username + "@test.com");
    }

    // ─── 场景1：内部调用（self-invocation）─────────────────────────────────────

    /**
     * 外层方法没有 @Transactional，直接用 this 调用内层有 @Transactional 的方法。
     * Spring AOP 代理只拦截从外部进入的调用，this.xxx() 直接调用真实对象，代理不生效。
     */
    @Override
    public TxFailureResult selfInvocationFailure() {
        cleanUp();
        try {
            // this.innerInsertThenThrow() 走的是真实对象，不经过 AOP 代理
            this.innerInsertThenThrow("tx_fail_self_inv");
        } catch (RuntimeException ignored) {}

        int remaining = countByPrefix("tx_fail_self_inv");
        cleanUp();
        return new TxFailureResult(
            "场景1：内部调用（self-invocation）",
            "外层调用 this.innerInsertThenThrow()，绕过 AOP 代理，@Transactional 未生效",
            "通过 ApplicationContext 取出代理Bean再调用，或将事务方法拆到独立的Bean",
            false,
            "数据库残留 " + remaining + " 条（未回滚）",
            "Spring 事务基于 AOP 动态代理实现。this.method() 直接调用目标对象，" +
            "不经过代理，事务拦截器无法介入，导致即使方法抛出异常，事务也未开启，数据不会回滚。"
        );
    }

    /** 有 @Transactional，但只有通过代理对象调用才能生效 */
    @Transactional(rollbackFor = Exception.class)
    public void innerInsertThenThrow(String prefix) {
        insertUser(prefix + "_1");
        insertUser(prefix + "_2");
        throw new RuntimeException("模拟异常");
    }

    @Override
    public TxFailureResult selfInvocationFixed() {
        cleanUp();
        try {
            // 从容器取出代理对象，事务拦截器正常介入
            TxFailureDemoServiceImpl proxy = ctx.getBean(TxFailureDemoServiceImpl.class);
            proxy.innerInsertThenThrow("tx_fail_self_inv");
        } catch (RuntimeException ignored) {}

        int remaining = countByPrefix("tx_fail_self_inv");
        cleanUp();
        return new TxFailureResult(
            "场景1修复：通过代理对象调用",
            "原因：this 调用绕过代理",
            "ctx.getBean() 取出代理Bean后调用，事务正常生效",
            remaining == 0,
            "数据库残留 " + remaining + " 条（0表示已正确回滚）",
            "通过 ApplicationContext.getBean() 取出的是 Spring 代理对象，" +
            "调用经过代理拦截器，事务正常开启并在异常时回滚。"
        );
    }

    // ─── 场景2：方法非 public ───────────────────────────────────────────────────

    /**
     * Spring AOP（默认基于 JDK 动态代理或 CGLIB）只拦截 public 方法。
     * protected/private/package-private 方法上的 @Transactional 注解会被忽略。
     */
    @Override
    public TxFailureResult nonPublicMethodFailure() {
        cleanUp();
        try {
            nonPublicInsertThenThrow("tx_fail_nonpub");
        } catch (RuntimeException ignored) {}

        int remaining = countByPrefix("tx_fail_nonpub");
        cleanUp();
        return new TxFailureResult(
            "场景2：非 public 方法",
            "@Transactional 标注在 protected 方法上，Spring AOP 不拦截非 public 方法",
            "将事务方法改为 public",
            false,
            "数据库残留 " + remaining + " 条（未回滚）",
            "Spring AOP 代理只对 public 方法生成拦截逻辑。" +
            "protected/private 方法上的 @Transactional 在运行时会被静默忽略，不开启事务。"
        );
    }

    /** protected 方法：@Transactional 在此不生效 */
    @Transactional(rollbackFor = Exception.class)
    protected void nonPublicInsertThenThrow(String prefix) {
        insertUser(prefix + "_1");
        insertUser(prefix + "_2");
        throw new RuntimeException("模拟异常");
    }

    @Override
    public TxFailureResult nonPublicMethodFixed() {
        cleanUp();
        try {
            publicInsertThenThrow("tx_fail_nonpub");
        } catch (RuntimeException ignored) {}

        int remaining = countByPrefix("tx_fail_nonpub");
        cleanUp();
        return new TxFailureResult(
            "场景2修复：public 方法",
            "原因：@Transactional 在非 public 方法上不生效",
            "方法改为 public，AOP 代理正常拦截",
            remaining == 0,
            "数据库残留 " + remaining + " 条（0表示已正确回滚）",
            "public 方法被 AOP 代理拦截，事务正常开启，异常触发回滚。"
        );
    }

    @Transactional(rollbackFor = Exception.class)
    public void publicInsertThenThrow(String prefix) {
        insertUser(prefix + "_1");
        insertUser(prefix + "_2");
        throw new RuntimeException("模拟异常");
    }

    // ─── 场景3：异常被 catch 吞掉 ──────────────────────────────────────────────

    /**
     * @Transactional 通过 AOP 拦截方法执行，在方法抛出异常时才触发回滚。
     * 如果方法内部 catch 住异常并不重新抛出，事务管理器认为方法正常完成，不会回滚。
     */
    @Override
    @Transactional(rollbackFor = Exception.class)
    public TxFailureResult exceptionSwallowedFailure() {
        cleanUp();
        try {
            insertUser("tx_fail_swallow_1");
            insertUser("tx_fail_swallow_2");
            throw new RuntimeException("模拟异常");
        } catch (RuntimeException e) {
            // 吞掉异常：记录日志后不重新抛出，事务管理器看不到异常
            System.err.println("异常已被吞掉: " + e.getMessage());
        }

        int remaining = countByPrefix("tx_fail_swallow");
        cleanUp();
        return new TxFailureResult(
            "场景3：异常被 catch 吞掉",
            "catch 住异常后未重新抛出，事务管理器认为方法正常返回，不触发回滚",
            "catch 后重新抛出异常（throw e 或 throw new RuntimeException(e)）",
            false,
            "数据库残留 " + remaining + " 条（未回滚）",
            "Spring 事务管理器在方法的切面层捕获异常来决定是否回滚。" +
            "若业务代码在内部 catch 异常并不重新抛出，切面层收到的是正常返回，事务提交而非回滚。"
        );
    }

    @Override
    @Transactional(rollbackFor = Exception.class)
    public TxFailureResult exceptionSwallowedFixed() {
        cleanUp();
        try {
            insertUser("tx_fail_swallow_1");
            insertUser("tx_fail_swallow_2");
            throw new RuntimeException("模拟异常");
        } catch (RuntimeException e) {
            System.err.println("捕获异常，记录日志后重新抛出: " + e.getMessage());
            throw e; // 修复关键：重新抛出，让事务管理器感知异常
        } finally {
            int remaining = countByPrefix("tx_fail_swallow");
            cleanUp();
            // finally 中无法 return，用 System.out 记录（真实项目用日志）
            System.out.println("场景3修复 - 残留条数（事务回滚前快照）: " + remaining);
        }
    }

    // 因为 fixed 版本会抛异常，包装一层便于 Controller 安全调用
    public TxFailureResult exceptionSwallowedFixedSafe() {
        cleanUp();
        int beforeCount = countByPrefix("tx_fail_swallow");
        try {
            exceptionSwallowedFixed();
        } catch (RuntimeException ignored) {}
        int afterCount = countByPrefix("tx_fail_swallow");
        return new TxFailureResult(
            "场景3修复：重新抛出异常",
            "原因：catch 后吞掉异常导致事务不回滚",
            "catch 后 throw e，让事务管理器感知异常并回滚",
            afterCount == 0,
            "数据库残留 " + afterCount + " 条（0表示已正确回滚）",
            "重新抛出异常后，AOP 切面感知到异常，触发事务回滚，已插入的数据被撤销。"
        );
    }

    // ─── 场景4：受检异常未配置 rollbackFor ──────────────────────────────────────

    /**
     * @Transactional 默认只对 RuntimeException 和 Error 触发回滚。
     * 对于受检异常（checked exception，即 Exception 的非 Runtime 子类），
     * Spring 认为这是"预期内"的业务异常，默认提交事务而非回滚。
     */
    @Override
    @Transactional  // 未配置 rollbackFor，默认只回滚 RuntimeException/Error
    public TxFailureResult checkedExceptionFailure() {
        cleanUp();
        try {
            insertUser("tx_fail_checked_1");
            insertUser("tx_fail_checked_2");
            // 抛出受检异常
            throwCheckedException();
        } catch (Exception e) {
            // 将受检异常包装后重新抛出，让上层感知到
            throw new RuntimeException("包装受检异常（仅用于演示返回）", e);
        }
        return null; // unreachable
    }

    private void throwCheckedException() throws Exception {
        throw new Exception("受检异常：模拟 IO/业务异常");
    }

    // checkedExceptionFailure 包装调用，使 Controller 可安全使用
    public TxFailureResult checkedExceptionFailureSafe() {
        cleanUp();
        try {
            checkedExceptionFailure();
        } catch (RuntimeException ignored) {}
        int remaining = countByPrefix("tx_fail_checked");
        cleanUp();
        return new TxFailureResult(
            "场景4：受检异常未配置 rollbackFor",
            "@Transactional 默认只回滚 RuntimeException/Error，受检异常默认提交事务",
            "使用 @Transactional(rollbackFor = Exception.class)",
            false,
            "数据库残留 " + remaining + " 条（未回滚）",
            "Spring 事务默认行为参考 EJB 规范：受检异常视为可预期错误，不触发回滚。" +
            "需要显式声明 rollbackFor = Exception.class 才能覆盖此行为。"
        );
    }

    @Override
    @Transactional(rollbackFor = Exception.class)  // 修复：显式声明对所有异常都回滚
    public TxFailureResult checkedExceptionFixed() {
        cleanUp();
        try {
            insertUser("tx_fail_checked_1");
            insertUser("tx_fail_checked_2");
            throwCheckedException();
        } catch (Exception e) {
            throw new RuntimeException("包装受检异常", e);
        }
        return null;
    }

    public TxFailureResult checkedExceptionFixedSafe() {
        cleanUp();
        try {
            checkedExceptionFixed();
        } catch (RuntimeException ignored) {}
        int remaining = countByPrefix("tx_fail_checked");
        cleanUp();
        return new TxFailureResult(
            "场景4修复：rollbackFor = Exception.class",
            "原因：受检异常默认不触发回滚",
            "@Transactional(rollbackFor = Exception.class) 覆盖默认行为",
            remaining == 0,
            "数据库残留 " + remaining + " 条（0表示已正确回滚）",
            "显式声明 rollbackFor 后，Spring 对受检异常也触发回滚，数据一致性得以保障。"
        );
    }

    // ─── 场景5：传播级别 NOT_SUPPORTED ─────────────────────────────────────────

    /**
     * Propagation.NOT_SUPPORTED：以非事务方式执行，若当前存在事务则将其挂起。
     * 被标记为 NOT_SUPPORTED 的方法在执行期间没有事务保护，抛出异常后数据不会回滚。
     * 外层事务在此期间也被挂起，对该方法内的操作无能为力。
     */
    @Override
    @Transactional(rollbackFor = Exception.class)
    public TxFailureResult propagationNotSupportedFailure() {
        cleanUp();
        try {
            notSupportedInsertThenThrow("tx_fail_prop");
        } catch (RuntimeException ignored) {}

        int remaining = countByPrefix("tx_fail_prop");
        cleanUp();
        return new TxFailureResult(
            "场景5：传播级别 NOT_SUPPORTED",
            "Propagation.NOT_SUPPORTED 挂起外层事务，方法内无事务保护，异常不触发回滚",
            "使用默认传播级别 REQUIRED，或根据业务需要选择合适的传播级别",
            false,
            "数据库残留 " + remaining + " 条（未回滚）",
            "NOT_SUPPORTED 的设计意图是：某些操作（如发送通知、写审计日志）不应被外层事务影响。" +
            "但若误用在核心业务逻辑上，会导致事务保护缺失，出现部分提交的脏数据。"
        );
    }

    @Transactional(propagation = Propagation.NOT_SUPPORTED, rollbackFor = Exception.class)
    public void notSupportedInsertThenThrow(String prefix) {
        insertUser(prefix + "_1");
        insertUser(prefix + "_2");
        throw new RuntimeException("模拟异常");
    }

    @Override
    @Transactional(rollbackFor = Exception.class)
    public TxFailureResult propagationNotSupportedFixed() {
        cleanUp();
        try {
            requiredInsertThenThrow("tx_fail_prop");
        } catch (RuntimeException ignored) {}

        int remaining = countByPrefix("tx_fail_prop");
        cleanUp();
        return new TxFailureResult(
            "场景5修复：使用 REQUIRED 传播级别",
            "原因：NOT_SUPPORTED 挂起事务导致操作无保护",
            "改为默认 REQUIRED，加入外层事务",
            remaining == 0,
            "数据库残留 " + remaining + " 条（0表示已正确回滚）",
            "REQUIRED（默认值）：若存在外层事务则加入，否则新建。" +
            "内层方法的操作在同一事务内，异常时外层事务统一回滚，数据一致性正常。"
        );
    }

    @Transactional(propagation = Propagation.REQUIRED, rollbackFor = Exception.class)
    public void requiredInsertThenThrow(String prefix) {
        insertUser(prefix + "_1");
        insertUser(prefix + "_2");
        throw new RuntimeException("模拟异常");
    }

    // ─── 正确写法 ───────────────────────────────────────────────────────────────

    /**
     * 正确写法要点（避免上述五大失效场景）：
     * 1. 方法为 public
     * 2. 从外部通过代理调用（Controller → Service，不用 this）
     * 3. rollbackFor = Exception.class 覆盖默认行为
     * 4. 异常不在内部吞掉，让 AOP 切面感知
     * 5. 使用默认传播级别 REQUIRED
     *
     * 成功路径：所有插入正常完成，事务提交。
     */
    @Override
    @Transactional(rollbackFor = Exception.class)
    public TxFailureResult correctUsageSuccess() {
        cleanUp();
        insertUser("tx_correct_1");
        insertUser("tx_correct_2");
        int committed = countByPrefix("tx_correct");
        cleanUp();
        return new TxFailureResult(
            "正确写法：成功路径",
            "无失效场景",
            "public 方法 + 外部调用 + rollbackFor = Exception.class + 不吞异常 + REQUIRED",
            false,
            "事务提交，共插入 " + committed + " 条",
            "所有操作在同一事务内正常完成，Spring 在方法返回后提交事务。"
        );
    }

    /**
     * 正确写法：失败路径。
     * 插入两条数据后抛出 RuntimeException，事务回滚，两条数据均不保留。
     */
    @Override
    @Transactional(rollbackFor = Exception.class)
    public TxFailureResult correctUsageRollback() {
        cleanUp();
        try {
            insertUser("tx_correct_1");
            insertUser("tx_correct_2");
            // 模拟业务异常，让异常传播到 AOP 切面触发回滚
            throw new RuntimeException("业务异常，触发回滚");
        } catch (RuntimeException e) {
            // 记录日志后重新抛出，绝不吞掉
            System.err.println("捕获异常，重新抛出以触发回滚: " + e.getMessage());
            throw e;
        }
    }

    public TxFailureResult correctUsageRollbackSafe() {
        cleanUp();
        try {
            correctUsageRollback();
        } catch (RuntimeException ignored) {}
        int remaining = countByPrefix("tx_correct");
        cleanUp();
        return new TxFailureResult(
            "正确写法：失败路径",
            "无失效场景",
            "public 方法 + 外部调用 + rollbackFor = Exception.class + 重新抛出异常 + REQUIRED",
            remaining == 0,
            "数据库残留 " + remaining + " 条（0表示已正确回滚）",
            "RuntimeException 传播到 AOP 切面，事务管理器触发回滚，两条插入均被撤销。"
        );
    }
}
