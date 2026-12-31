package com.phil.learning.day09;

import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;
import java.util.*;

@Service
public class TransactionLab {
    private final AccountMapper accounts;
    private final AuditMapper audits;
    private final TransferService transfers;
    private final SelfInvocationService self;
    public TransactionLab(AccountMapper accounts, AuditMapper audits, TransferService transfers, SelfInvocationService self) {
        this.accounts = accounts; this.audits = audits; this.transfers = transfers; this.self = self;
    }
    @Transactional
    public void reset() { accounts.reset(); audits.reset(); }
    /** 不加事务，确保调用完成后可以看到真实提交/回滚结果。 */
    public Map<String, Object> run(String scenario) throws java.io.IOException {
        String error = "无异常";
        try {
            switch (scenario) {
                case "success" -> transfers.transfer(1, 2, 100, false);
                case "rollback" -> transfers.transfer(1, 2, 100, true);
                case "self-call" -> self.broken();
                case "fixed" -> self.fixed();
                case "checked-default" -> transfers.checkedDefault();
                case "checked-rollback" -> transfers.checkedRollback();
                case "caught" -> transfers.swallowed();
                case "required" -> transfers.auditThenFail(false);
                case "requires-new" -> transfers.auditThenFail(true);
                default -> throw new IllegalArgumentException("未知实验：" + scenario);
            }
        } catch (IllegalStateException | java.io.IOException e) {
            // 此处位于被调用事务代理之外，事务提交/回滚已经完成，捕获只用于展示。
            error = e.getMessage();
        }
        return Map.of("scenario", scenario, "error", error,
                "accounts", accounts.balances(), "auditCount", audits.count());
    }
}
