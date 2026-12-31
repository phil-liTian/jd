# Day29：线上排查与 Git

对应30天学习计划第29天。源码位于 `com.phil.learning.day29`，可在 IDEA 直接运行 `Day29Main.main`；重点类为 `Day29Main`。

```bash
bash run.sh day29
```

## 理解代码

有限CPU循环与监视器竞争：输出PID、线程CPU时间、BLOCKED线程的持锁者。observe模式维持20秒，供另一终端jstack查看；默认很快退出。

## 调试与验收

Linux top -H -p PID定位高CPU线程TID，printf转十六进制后匹配jstack nid。Java Thread.getId不是OS TID。慢SQL先看监控/慢日志/EXPLAIN，锁阻塞看等待者与持有者；OOM结合GC日志与堆转储。

## 容易混淆的地方

不要把高CPU直接等同死循环，也可能GC/序列化；低CPU慢请求可能锁/网络/线程池排队。Git merge保留分支结构，rebase重写提交历史，共享分支重写需团队协作。实验不自动更改仓库历史。

## 运行边界

本地有限实验；详细命令与排查流程见 troubleshooting.md。macOS没有Linux top -H参数，使用jcmd Thread.print结合本机工具。

公共环境变量、服务启动步骤见 [后半程运行指南](remaining-guide.md)。完成后用自己的话复述流程，并记录一个错误假设和修改后的结论。
