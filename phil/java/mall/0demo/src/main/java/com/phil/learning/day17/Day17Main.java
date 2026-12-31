package com.phil.learning.day17;

import com.phil.learning.labs.*;

/** 五组执行计划对比，不把某个语法机械等同于必定索引失效。 */
public class Day17Main {
    public static void main(String[] args) throws Exception {
        LabSupport.title(17, "五组慢 SQL 与改写");
        boolean live = LabSupport.live(args);
        try (var c = SqlLab.connect(SqlLab.url(live))) {
            SqlLab.seed(c);
            SqlLab.ensureIndex(c,"idx_lab_time","create_time");
            SqlLab.ensureIndex(c,"idx_lab_status","status");
            String[][] pairs = {
                {"SELECT id FROM lab_order WHERE YEAR(create_time)=2026", "SELECT id FROM lab_order WHERE create_time>='2026-01-01' AND create_time<'2027-01-01'"},
                {"SELECT id FROM lab_order WHERE status LIKE '%AID'", "SELECT id FROM lab_order WHERE status='PAID'"},
                {"SELECT * FROM lab_order ORDER BY id LIMIT 5 OFFSET 1500", "SELECT * FROM lab_order WHERE id>1500 ORDER BY id LIMIT 5"},
                {"SELECT * FROM lab_order WHERE status='PAID' ORDER BY create_time", "SELECT id,status FROM lab_order WHERE status='PAID' ORDER BY id"},
                {"SELECT id FROM lab_order WHERE user_id=3 OR amount_cents=100", "SELECT id FROM lab_order WHERE user_id=3 UNION SELECT id FROM lab_order WHERE amount_cents=100"}
            };
            for (int i=0;i<pairs.length;i++) {
                System.out.println("\n对比组 " + (i+1));
                for (String sql : pairs[i]) SqlLab.print(c, "EXPLAIN " + sql);
            }
            System.out.println("第4组改变了投影/排序需求，必须先确认业务允许；第5组需配套索引且不保证更快。");
            System.out.println(live ? "请记录 type/key/rows/Extra；EXPLAIN ANALYZE 会实际执行查询。" : "H2 验证语法；MySQL 优化器结论请运行 live，见 labs/mysql/day17.sql。");
        }
    }
}
