package com.phil.learning.day15;

import com.phil.learning.labs.*;

/** SQL 表设计、关联、聚合、子查询与游标分页。 */
public class Day15Main {
    public static void main(String[] args) throws Exception {
        LabSupport.title(15, "订单表设计与 SQL");
        boolean live = LabSupport.live(args);
        try (var c = SqlLab.connect(SqlLab.url(live))) {
            SqlLab.seed(c);
            SqlLab.print(c, "SELECT o.id, i.product, i.quantity FROM lab_order o JOIN lab_order_item i ON o.id=i.order_id ORDER BY o.id,i.id");
            SqlLab.print(c, "SELECT status, COUNT(*) AS total, SUM(amount_cents) AS amount FROM lab_order GROUP BY status ORDER BY status");
            SqlLab.print(c, "SELECT id FROM lab_order WHERE id IN (SELECT order_id FROM lab_order_item) ORDER BY id");
            SqlLab.print(c, "SELECT id FROM lab_order ORDER BY id LIMIT 5 OFFSET 1500");
            SqlLab.print(c, "SELECT id FROM lab_order WHERE id > ? ORDER BY id LIMIT 5", 1500);
            LabSupport.equal(2000L, SqlLab.scalar(c, "SELECT COUNT(*) FROM lab_order"));
            System.out.println("金额使用整数分；订单与明细分表；游标分页避免跳过前面大量记录。");
            System.out.println(live ? "已在 MySQL 执行。" : "本次使用 H2 验证 SQL 结果；加 live 切换 MySQL。");
        }
    }
}
