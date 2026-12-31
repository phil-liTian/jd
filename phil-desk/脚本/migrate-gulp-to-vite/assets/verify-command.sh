#!/bin/bash
# UAT 环境变量注入构建命令示例
# 用法：bash verify-command.sh
# 实际值由发布系统在线上构建前注入；这里给出本地测试 UAT 的示例

MPRES_DOMAIN=mem-mpres-uat.shenyejituan.com \
M_DOMAIN=mem-m-uat.shenyejituan.com \
MP_DOMAIN=mem-mp-uat.shenyejituan.com \
UPLOAD3_DOMAIN=mem-upload3-uat.shenyekeji.com \
I1_DOMAIN=mem-i1-uat.shenyekeji.com \
TRACK_DOMAIN=mem-m.shenyekeji.com/api/track \
MALLOCOO_DOMAIN=shenyejituan.com \
THEME_COLOR="#4a90e2" \
npm run build

# 构建完成后运行全量对比
node verify-build.mjs
