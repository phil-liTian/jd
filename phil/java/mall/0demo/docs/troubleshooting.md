# 常见故障排查手册

## CPU高

Linux：top找到进程 → top -H -p PID找到高CPU线程 → printf '%x\n' TID → jstack PID查相同nid。连续采样几次区分真实热点与偶然采样；检查GC日志排除GC高开销。macOS用Activity Monitor、sample PID、jcmd PID Thread.print，参数不照搬Linux。

## 内存与OOM

jcmd PID GC.heap_info / jstat -gc PID 1000 5；结合 -Xlog:gc*。jcmd PID GC.heap_dump /tmp/heap-PID.hprof后用MAT看Dominator Tree和GC Roots。堆转储会影响服务且可能包含敏感业务数据，真实线上需按团队流程执行。Heap/Metaspace/Direct Memory/线程不足各查对应资源。计划里的jhat在现代JDK已移除，使用MAT等分析工具。

## 线程阻塞与慢请求

jcmd PID Thread.print，查BLOCKED、等待的monitor和owner；同一线程多次采样。线程池看active/queue/rejection，网络看超时/连接池；不要只增大线程数。死锁查看Found one Java-level deadlock及资源持有顺序。

## 慢SQL

慢日志找到具体语句和参数 → EXPLAIN分析访问路径 → 比较实际rows/耗时 → 检查索引、过滤/排序、锁等待和数据库负载。MySQL SHOW ENGINE INNODB STATUS看近期死锁；实际性能优化要用代表性数据量与测量。

## Linux与Git练习

rg/grep查日志，df -h看磁盘，free -m看内存，ss -lntp看监听，curl -i查看接口状态与traceId；macOS用lsof -iTCP -sTCP:LISTEN。

Git在临时练习仓库做：git init → 两分支改同一行 → merge产生冲突 → 编辑保留正确内容 → git add / git commit。rebase重放提交并重写ID；已共享分支不要单方面force push。当前Java项目不自动改历史。

复盘记录：现象、时间、影响、证据、假设、验证、修复、回归、监控措施。避免仅凭一条日志认定根因。
