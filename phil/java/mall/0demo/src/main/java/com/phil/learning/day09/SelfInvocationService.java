package com.phil.learning.day09;

import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

@Service
public class SelfInvocationService {
    private final AccountMapper accounts;
    private final TransferService transfers;
    public SelfInvocationService(AccountMapper accounts, TransferService transfers) {
        this.accounts = accounts; this.transfers = transfers;
    }
    /** entry 本身没有事务，this 调用也不经过代理，因此下面注解不起作用。 */
    public void broken() { this.annotatedButBypassed(); }
    @Transactional
    public void annotatedButBypassed() {
        accounts.debit(1, 100);
        throw new IllegalStateException("模拟自调用：扣款已经自动提交");
    }
    /** 修复：把事务方法放到另一个 Bean，通过注入的代理调用。 */
    public void fixed() { transfers.transfer(1, 2, 100, true); }
}
