package com.phil.learning;

import com.phil.learning.day09.*;
import org.junit.jupiter.api.*;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.jdbc.core.JdbcTemplate;
import static org.assertj.core.api.Assertions.*;

/** 故意不在测试上加 Transactional，确保看到真实的提交/回滚结果。 */
@SpringBootTest
class TransactionIntegrationTest {
    @Autowired TransactionLab lab;
    @Autowired TransferService transfers;
    @Autowired JdbcTemplate jdbc;
    @BeforeEach void reset() { lab.reset(); }
    private long balance(long id) { return jdbc.queryForObject("SELECT balance FROM account WHERE id=?", Long.class, id); }
    @Test void successfulTransferConservesMoney() throws Exception {
        lab.run("success"); assertThat(balance(1)).isEqualTo(9900); assertThat(balance(2)).isEqualTo(10100);
    }
    @Test void runtimeExceptionRollsBack() throws Exception {
        lab.run("rollback"); assertThat(balance(1)).isEqualTo(10000); assertThat(balance(2)).isEqualTo(10000);
    }
    @Test void selfInvocationCommitsButFixedVersionRollsBack() throws Exception {
        lab.run("self-call"); assertThat(balance(1)).isEqualTo(9900);
        lab.reset(); lab.run("fixed"); assertThat(balance(1)).isEqualTo(10000);
    }
    @Test void checkedExceptionDependsOnRollbackRule() throws Exception {
        lab.run("checked-default"); assertThat(balance(1)).isEqualTo(9900);
        lab.reset(); lab.run("checked-rollback"); assertThat(balance(1)).isEqualTo(10000);
    }
    @Test void swallowedExceptionCommits() throws Exception {
        lab.run("caught"); assertThat(balance(1)).isEqualTo(9900);
    }
    @Test void requiredAuditRollsBackWithOuterTransaction() throws Exception {
        lab.run("required"); assertThat(balance(1)).isEqualTo(10000);
        assertThat(jdbc.queryForObject("SELECT COUNT(*) FROM transfer_audit", Long.class)).isZero();
    }
    @Test void requiresNewAuditSurvivesOuterRollback() throws Exception {
        lab.run("requires-new"); assertThat(balance(1)).isEqualTo(10000);
        assertThat(jdbc.queryForObject("SELECT COUNT(*) FROM transfer_audit", Long.class)).isEqualTo(1);
    }
    @Test void missingRecipientRollsBackDebit() {
        assertThatThrownBy(() -> transfers.transfer(1, 99, 100, false)).isInstanceOf(IllegalArgumentException.class);
        assertThat(balance(1)).isEqualTo(10000);
    }
    @Test void insufficientFundsDoNotChangeEitherAccount() {
        assertThatThrownBy(() -> transfers.transfer(1, 2, 20000, false)).isInstanceOf(RuntimeException.class);
        assertThat(balance(1)).isEqualTo(10000); assertThat(balance(2)).isEqualTo(10000);
    }
}
