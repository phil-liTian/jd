package com.example.demo.service;

import com.example.demo.entity.TxFailureResult;

public interface TxFailureDemoService {

    /** 场景1：内部调用绕过代理，@Transactional 不生效 */
    TxFailureResult selfInvocationFailure();

    /** 场景1修复：通过注入自身代理或拆分到独立Bean */
    TxFailureResult selfInvocationFixed();

    /** 场景2：方法非 public，AOP 代理不拦截 */
    TxFailureResult nonPublicMethodFailure();

    /** 场景2修复：方法改为 public */
    TxFailureResult nonPublicMethodFixed();

    /** 场景3：异常在方法内被 catch 吞掉，事务感知不到异常 */
    TxFailureResult exceptionSwallowedFailure();

    /** 场景3修复：catch 后重新抛出 */
    TxFailureResult exceptionSwallowedFixed();

    /** 场景4：抛出受检异常但未配置 rollbackFor，默认不回滚 */
    TxFailureResult checkedExceptionFailure();

    /** 场景4修复：rollbackFor = Exception.class */
    TxFailureResult checkedExceptionFixed();

    /** 场景5：传播级别 NOT_SUPPORTED，挂起当前事务 */
    TxFailureResult propagationNotSupportedFailure();

    /** 场景5修复：使用默认传播级别 REQUIRED */
    TxFailureResult propagationNotSupportedFixed();

    /** 正确写法：成功路径（所有操作提交） */
    TxFailureResult correctUsageSuccess();

    /** 正确写法：失败路径（RuntimeException 触发回滚） */
    TxFailureResult correctUsageRollback();
}
