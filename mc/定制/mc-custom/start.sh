#!/bin/bash
# mc-custom 本地启动脚本
# 用法: ./start.sh [api|mp|all|status|stop]

# 自动检测 Java 11
JAVA=$(/usr/libexec/java_home -v 11 2>/dev/null)/bin/java
if [ ! -x "$JAVA" ]; then
  echo "错误：未找到 Java 11，请安装后重试（/usr/libexec/java_home -v 11）"
  exit 1
fi

BASE=$(cd "$(dirname "$0")/source" && pwd)
API_LOG=/tmp/mc-api.log
MP_LOG=/tmp/mc-mp.log

start_api() {
  echo "启动 api（端口 8082）..."
  $JAVA -Dserver.port=8082 -Dmanagement.server.port=8182 \
    -jar "$BASE/mc-custom-host-api/target/mc-custom-host-api.jar" \
    > "$API_LOG" 2>&1 &
  echo "api PID: $!"
}

start_mp() {
  echo "启动 mp（端口 8081）..."
  $JAVA -Dserver.port=8081 -Dmanagement.server.port=8181 \
    -jar "$BASE/mc-custom-host-mp/target/mc-custom-host-mp.jar" \
    > "$MP_LOG" 2>&1 &
  echo "mp PID: $!"
}

show_status() {
  echo "=== 端口监听状态 ==="
  lsof -i :8081,8082 | grep LISTEN || echo "无服务运行"
}

stop_all() {
  echo "停止所有 mc-custom 服务..."
  pkill -f "mc-custom-host-api.jar" && echo "api 已停止" || echo "api 未运行"
  pkill -f "mc-custom-host-mp.jar"  && echo "mp 已停止"  || echo "mp 未运行"
}

case "${1:-all}" in
  api)    start_api ;;
  mp)     start_mp ;;
  all)    start_api; start_mp ;;
  status) show_status ;;
  stop)   stop_all ;;
  *)
    echo "用法: $0 [api|mp|all|status|stop]"
    echo "  api    — 启动 C端接口服务（端口 8082）"
    echo "  mp     — 启动后台管理服务（端口 8081）"
    echo "  all    — 同时启动两个（默认）"
    echo "  status — 查看运行状态"
    echo "  stop   — 停止所有服务"
    exit 1
    ;;
esac
