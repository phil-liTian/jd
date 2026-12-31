#!/usr/bin/env bash
set -euo pipefail

# macOS 在 LC_ALL=C 时，JDK 17 的控制台可能仍使用 ASCII；明确启用 UTF-8。
export LANG=en_US.UTF-8
export LC_ALL=en_US.UTF-8

# 从任意目录调用都能定位到本工程。
cd "$(dirname "$0")"
java_cmd=java
if [ -n "${JAVA_HOME:-}" ]; then java_cmd="$JAVA_HOME/bin/java"; fi
spring_main=""
case "${1:-}" in
    day15|day16|day17|day18|day19|day20|day21|day22|day23|day24|day25|day26|day27|day28|day29|day30)
        remaining_day="${1#day}"
        spring_main="com.phil.learning.day${remaining_day}.Day${remaining_day}Main"
        shift
        ;;
    remaining)
        spring_main=com.phil.learning.labs.RemainingExamplesMain
        shift
        ;;
    mini)
        spring_main=com.phil.learning.day30.MiniServiceMain
        shift
        ;;
    day3|day03)
        spring_main=com.phil.learning.day03.Day03Main
        shift
        ;;
    week1)
        spring_main=com.phil.learning.Week01Main
        shift
        ;;
    day8|day08|core)
        spring_main=com.phil.learning.day08.Day08Main
        shift
        ;;
    day9|day09|transactions)
        spring_main=com.phil.learning.day09.Day09Main
        shift
        ;;
    day10|day11|day12|day13|day14|web)
        spring_main=com.phil.learning.Week02Application
        shift
        ;;
    week2)
        shift
        # 兼容之前的运行命令，源码已经合并进当前工程。
        if [ "${1:-}" = test ]; then
            shift
            exec mvn -B -ntp verify "$@"
        fi
        spring_main=com.phil.learning.Week02Application
        ;;
    test)
        shift
        exec mvn -B -ntp verify "$@"
        ;;
    build)
        shift
        exec mvn -B -ntp package "$@"
        ;;
esac
if [ -n "$spring_main" ]; then
    mvn -B -ntp -DskipTests package
    exec "$java_cmd" -Dfile.encoding=UTF-8 -Dloader.main="$spring_main" \
        -cp target/java-learning-demo-1.0-SNAPSHOT-spring.jar \
        org.springframework.boot.loader.launch.PropertiesLauncher "$@"
fi
mkdir -p target/classes
# Day03 注解示例与 Spring 源码由 Maven 编译；其他基础示例和算法题使用 JDK。
find src/main/java -name '*.java' \
    ! -path '*/com/phil/learning/day1[5-9]/*' \
    ! -path '*/com/phil/learning/day2[0-9]/*' \
    ! -path '*/com/phil/learning/day30/*' \
    ! -path '*/com/phil/learning/labs/*' \
    ! -path '*/com/phil/learning/day08/*' \
    ! -path '*/com/phil/learning/day09/*' \
    ! -path '*/com/phil/learning/day10/*' \
    ! -path '*/com/phil/learning/day11/*' \
    ! -path '*/com/phil/learning/day12/*' \
    ! -path '*/com/phil/learning/day13/*' \
    ! -path '*/com/phil/learning/day14/*' \
    ! -name 'Week02Application.java' \
    ! -path '*/com/phil/learning/day03/AnnotationDemo.java' \
    ! -path '*/com/phil/learning/day03/Day03Main.java' \
    ! -name 'Week01Main.java' -print > target/sources.txt
javac --release 17 -encoding UTF-8 -g -d target/classes @target/sources.txt
# SPI 服务配置等资源也要放进 classpath；Maven 会自动完成这一步。
if [ -d src/main/resources ]; then
    cp -R src/main/resources/. target/classes/
fi
main_class=com.phil.learning.day01.Day01Main
case "${1:-}" in
    basics)
        main_class=com.phil.learning.basics.LeetCodeSyntaxDemo
        shift
        ;;
    day1|day01)
        shift
        ;;
    day2|day02)
        main_class=com.phil.learning.day02.Day02Main
        shift
        ;;
    day4|day04)
        main_class=com.phil.learning.day04.Day04Main
        shift
        ;;
    day5|day05)
        main_class=com.phil.learning.day05.Day05Main
        shift
        ;;
    day6|day06)
        main_class=com.phil.learning.day06.Day06Main
        shift
        ;;
    day7|day07)
        main_class=com.phil.learning.day07.Day07Main
        shift
        ;;
    compile)
        echo "Java 17 源码与资源已编译到 target/classes"
        exit 0
        ;;
esac
"$java_cmd" -Dfile.encoding=UTF-8 -cp target/classes "$main_class" "$@"
