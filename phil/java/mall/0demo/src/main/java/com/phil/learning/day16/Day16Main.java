package com.phil.learning.day16;

import com.phil.learning.labs.*;

/** 联合索引与执行计划；真实 InnoDB 结论必须在 MySQL live 模式观察。 */
public class Day16Main {
    public static void main(String[] args) throws Exception {
        LabSupport.title(16, "联合索引、覆盖索引与回表");
        boolean live = LabSupport.live(args);
        try (var c = SqlLab.connect(SqlLab.url(live))) {
            SqlLab.seed(c);
            SqlLab.ensureIndex(c,"idx_lab_user_status_time","user_id,status,create_time");
            SqlLab.print(c, "EXPLAIN SELECT user_id,status,create_time FROM lab_order WHERE user_id=3 AND status='PAID' ORDER BY create_time");
            SqlLab.print(c, "EXPLAIN SELECT amount_cents FROM lab_order WHERE user_id=3 AND status='PAID'");
            SqlLab.print(c, "EXPLAIN SELECT id FROM lab_order WHERE status='PAID'");
            System.out.println("比较完整左前缀与缺少 user_id；实际选择还受数据分布和优化器影响。");
            System.out.println(live ? "观察 key、rows、Extra，覆盖查询与回表查询对比。" : "H2 计划仅用于学习 EXPLAIN 操作；B+树、聚簇索引与 Using index 请运行 live。");
        }
    }
}
