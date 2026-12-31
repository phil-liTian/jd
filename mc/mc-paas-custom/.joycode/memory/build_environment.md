---
name: mc-paas-custom 构建环境
description: 本项目无独立 mvn/JDK，需用 IDEA 内置 Maven + temurin-11 + 公司本地仓库编译的完整命令
type: reference
---

本机未安装独立 mvn 和系统 JDK（java_home 为空）。编译 mc-paas-custom 项目的可用方式：

- Maven: `/Applications/IntelliJ IDEA.app/Contents/plugins/maven/lib/maven3/bin/mvn`
- JDK 11（必须，JDK25 会因 javac/Lombok 不兼容报 ExceptionInInitializerError）: `~/MallcooCode/Java_SDK/temurin-11.0.31/Contents/Home`
- 本地仓库（公司依赖齐全）: `~/MallcooCode/Java_Maven/Mallcoo_Maven/java-repository`，需加 `-Dmaven.repo.local=` 并用 `-o` 离线模式
- 内部仓库 `https://repo.mallcoo.cn/.../mallcoo-maven-public/` 匿名访问返回 401，不要直接走远程

完整命令：
```
export JAVA_HOME="$HOME/MallcooCode/Java_SDK/temurin-11.0.31/Contents/Home"
"/Applications/IntelliJ IDEA.app/Contents/plugins/maven/lib/maven3/bin/mvn" compile \
  -Dmaven.repo.local=$HOME/MallcooCode/Java_Maven/Mallcoo_Maven/java-repository \
  -pl <模块列表> -am -DskipTests -o
```

注意：若 IDEA 构建报"找不到符号 Pager"等跨模块类缺失，通常是 common 模块未成功编译（如误用高版本 JDK），用 JDK 11 全量编译即可。
