#!/bin/bash

# 数据库初始化脚本
# 用法: ./init_db.sh

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
SQL_DIR="${SCRIPT_DIR}/../scripts/sql"

DB_HOST="111.228.13.106"
DB_USER="root"
DB_PASS="O1l(8DA2N_"
DB_NAME="admin"

echo "开始执行 SQL 初始化脚本..."

# 执行 sys_login_log.sql
echo "执行 sys_login_log.sql..."
mysql -h"${DB_HOST}" -u"${DB_USER}" -p"${DB_PASS}" --default-auth=mysql_native_password "${DB_NAME}" < "${SQL_DIR}/sys/sys_login_log.sql"
if [ $? -eq 0 ]; then
    echo "sys_login_log.sql 执行成功"
else
    echo "sys_login_log.sql 执行失败"
    exit 1
fi

# 执行 sys_user.sql
echo "执行 sys_user.sql..."
mysql -h"${DB_HOST}" -u"${DB_USER}" -p"${DB_PASS}" --default-auth=mysql_native_password "${DB_NAME}" < "${SQL_DIR}/sys/sys_user.sql"
if [ $? -eq 0 ]; then
    echo "sys_user.sql 执行成功"
else
    echo "sys_user.sql 执行失败"
    exit 1
fi

echo "数据库初始化完成!"