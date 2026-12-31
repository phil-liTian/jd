package com.phil.learning.day18;

import com.phil.learning.labs.*;
import java.sql.Connection;

/** 两个真实 JDBC 连接，对比 RC/RR 快照读以及事务回滚。 */
public class Day18Main {
    public static void main(String[] args) throws Exception {
        LabSupport.title(18, "隔离级别、快照读与回滚");
        boolean live = LabSupport.live(args);
        String url = SqlLab.url(live);
        try (var c = SqlLab.connect(url)) {
            SqlLab.execute(c, "CREATE TABLE IF NOT EXISTS lab_account (id BIGINT PRIMARY KEY, balance BIGINT NOT NULL)");
            if (SqlLab.scalar(c, "SELECT COUNT(*) FROM lab_account WHERE id=1") == 0)
                SqlLab.execute(c, "INSERT INTO lab_account VALUES (1,10000)");
        }
        compare(url, Connection.TRANSACTION_READ_COMMITTED, 9900);
        compare(url, Connection.TRANSACTION_REPEATABLE_READ, 9800);
        try (var c = SqlLab.connect(url)) {
            long before = SqlLab.scalar(c, "SELECT balance FROM lab_account WHERE id=1");
            c.setAutoCommit(false);
            SqlLab.execute(c, "UPDATE lab_account SET balance=balance-100 WHERE id=1");
            c.rollback();
            LabSupport.equal(before, SqlLab.scalar(c, "SELECT balance FROM lab_account WHERE id=1"));
            System.out.println("扣款后 rollback：余额保持 " + before);
        }
        System.out.println(live ? "已验证 MySQL 普通 SELECT 的快照读；锁定读请按 day18.sql 双终端操作。" : "本次是 H2 隔离实验；InnoDB read view、间隙锁和死锁请用 MySQL live + SQL 手册。");
    }
    private static void compare(String url, int isolation, long updated) throws Exception {
        try (var reader=SqlLab.connect(url); var writer=SqlLab.connect(url)) {
            SqlLab.execute(writer, "UPDATE lab_account SET balance=10000 WHERE id=1");
            reader.setTransactionIsolation(isolation); reader.setAutoCommit(false);
            long first=SqlLab.scalar(reader,"SELECT balance FROM lab_account WHERE id=1");
            SqlLab.execute(writer,"UPDATE lab_account SET balance=? WHERE id=1",updated);
            long second=SqlLab.scalar(reader,"SELECT balance FROM lab_account WHERE id=1");
            LabSupport.equal(isolation==Connection.TRANSACTION_READ_COMMITTED ? updated : first,second);
            reader.commit();
            System.out.printf("%s：首次读 %d，另一个连接提交后再读 %d%n",isolation==Connection.TRANSACTION_READ_COMMITTED?"RC":"RR",first,second);
        }
    }
}
