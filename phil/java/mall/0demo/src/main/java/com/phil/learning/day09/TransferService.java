package com.phil.learning.day09;

import com.phil.learning.day08.Log;
import com.phil.learning.day11.BusinessException;
import org.springframework.http.HttpStatus;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.*;
import java.io.IOException;

@Service
public class TransferService {
    private final AccountMapper accounts;
    private final AuditService audit;
    public TransferService(AccountMapper accounts, AuditService audit) {
        this.accounts = accounts; this.audit = audit;
    }
    @Log("转账")
    @Transactional(isolation = Isolation.READ_COMMITTED)
    public void transfer(long from, long to, long amount, boolean failAfterDebit) {
        if (from == to || amount <= 0) throw new IllegalArgumentException("转账账号必须不同且金额必须为正");
        debit(from, amount);
        // 断点：这里抛 RuntimeException，经代理调用会回滚之前的扣款。
        if (failAfterDebit) throw new IllegalStateException("模拟：扣款后失败");
        if (accounts.credit(to, amount) != 1) throw new IllegalArgumentException("收款账号不存在");
    }
    /** 默认不回滚受检异常。 */
    @Transactional
    public void checkedDefault() throws IOException {
        debit(1, 100);
        throw new IOException("模拟受检异常：默认提交");
    }
    @Transactional(rollbackFor = IOException.class)
    public void checkedRollback() throws IOException {
        debit(1, 100);
        throw new IOException("模拟受检异常：rollbackFor 回滚");
    }
    @Transactional
    public void swallowed() {
        debit(1, 100);
        try {
            throw new IllegalStateException("模拟业务失败");
        } catch (IllegalStateException e) {
            // 故意吞掉异常：事务代理看见正常返回，扣款会提交。
        }
    }
    @Transactional
    public void auditThenFail(boolean independentAudit) {
        debit(1, 100);
        if (independentAudit) audit.requiresNew("外层失败，独立审计保留");
        else audit.required("外层失败，同一事务审计回滚");
        throw new IllegalStateException("模拟外层事务失败");
    }
    private void debit(long from, long amount) {
        if (accounts.debit(from, amount) != 1)
            throw new BusinessException(HttpStatus.CONFLICT, "INSUFFICIENT_BALANCE", "账号不存在或余额不足");
    }
}
