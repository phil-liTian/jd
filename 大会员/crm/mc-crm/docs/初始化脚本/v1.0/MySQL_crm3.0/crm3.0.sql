/*
 Navicat Premium Data Transfer

 Source Server         : crm3.0
 Source Server Type    : MySQL
 Source Server Version : 80020
 Source Host           : hidden-t.mysql:3306
 Source Schema         : crm

 Target Server Type    : MySQL
 Target Server Version : 80020
 File Encoding         : 65001

 Date: 07/07/2021 15:22:50
*/
create database `crm` character set utf8mb4 collate utf8mb4_general_ci;

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------
-- Table structure for active_bonus_rule
-- ----------------------------
DROP TABLE IF EXISTS `active_bonus_rule`;
CREATE TABLE `active_bonus_rule`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID',
  `rule_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '规则名称',
  `bonus_action` tinyint(0) NOT NULL DEFAULT 0 COMMENT '积分动作 for data_dic',
  `action_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '动作名称',
  `reward_fields_type` tinyint(0) NOT NULL DEFAULT 1 COMMENT '奖励要求字段 0:未配置|1:全部字段|2:必填字段',
  `bonus` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '获得积分',
  `weight` int(0) NOT NULL DEFAULT 0 COMMENT '权重',
  `start_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '开始日期',
  `end_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '结束日期',
  `mcc_rule_list` json NOT NULL COMMENT '会员卡类型',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '活跃积分规则' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for active_bonus_rule_history
-- ----------------------------
DROP TABLE IF EXISTS `active_bonus_rule_history`;
CREATE TABLE `active_bonus_rule_history`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID from businesspool id',
  `project_id` bigint(0) NOT NULL COMMENT '项目',
  `user_id` bigint(0) NOT NULL COMMENT '用户ID from user id',
  `active_bonus_rule_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '活跃积分规则ID',
  `ref_id` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '外部单据号',
  `rule_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '规则名称',
  `bonus` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '获得积分',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '活跃积分规则匹配log' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for active_produce_bonus
-- ----------------------------
DROP TABLE IF EXISTS `active_produce_bonus`;
CREATE TABLE `active_produce_bonus`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `group_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '集团名称',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID from businesspool id',
  `bonus_pool_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '积分池名称',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID',
  `project_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '项目名称',
  `user_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '用户ID from user id',
  `member_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '会员id from member id',
  `card_no` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '卡号',
  `mobile` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '手机号',
  `surplus_bonus` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '剩余可用积分',
  `bonus_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '积分时间',
  `bonus_action` int(0) NOT NULL DEFAULT 0 COMMENT '积分动作',
  `action_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '动作名称',
  `bonus` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '积分',
  `expire_time` datetime(3) NOT NULL COMMENT '活动积分过期时间',
  `bonus_history_user_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '积分变更记录ID',
  `biz_desc` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '描述',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_apb_uid_bpid`(`user_id`, `bonus_pool_id`) USING BTREE,
  INDEX `idx_apb_bpid_btime_pid`(`bonus_pool_id`, `bonus_time`, `project_id`) USING BTREE,
  INDEX `idx_apb_bpid_pid_etime`(`bonus_pool_id`, `project_id`, `expire_time`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '活动积分生产表 ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for api_invoke_log
-- ----------------------------
DROP TABLE IF EXISTS `api_invoke_log`;
CREATE TABLE `api_invoke_log`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `task_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '任务Id',
  `invoke_type` tinyint(0) NOT NULL DEFAULT 0 COMMENT ' 调用类型 1:rpc 2:mq 3:rpc and mq',
  `call_url` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '调用地址',
  `call_request` json NOT NULL COMMENT '请求参数',
  `call_response` json COMMENT '响应结果',
  `start_time` datetime(3) NOT NULL COMMENT '调用开始时间',
  `end_time` datetime(3) NOT NULL COMMENT '调用结束时间',
  `duration` bigint(0) NOT NULL DEFAULT 0 COMMENT '调用时长',
  `task_status` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否成功 0:否|1:是',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '任务调用日志' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for api_invoke_task
-- ----------------------------
DROP TABLE IF EXISTS `api_invoke_task`;
CREATE TABLE `api_invoke_task`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID from project id',
  `retry_time` int(0) NOT NULL DEFAULT 0 COMMENT '重试次数',
  `request_type` tinyint(0) NOT NULL DEFAULT 0 COMMENT '请求类型',
  `task_status` tinyint(0) NOT NULL DEFAULT 0 COMMENT '任务状态 0:未运行|1:运行中|2:运行成功|3:运行失败',
  `api_url` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '请求Url地址',
  `invoke_time` datetime(3) DEFAULT CURRENT_TIMESTAMP(3) COMMENT '调用时间',
  `call_type` tinyint(0) NOT NULL DEFAULT 0 COMMENT '调用类型 1:rpc 2:mq 3:rpc and mq',
  `call_request` json NOT NULL COMMENT '请求参数',
  `call_response` json COMMENT '响应结果',
  `last_task_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '上一次失败的任务ID',
  `biz_remark` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `task_version` int(0) NOT NULL DEFAULT 0 COMMENT '乐观锁',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '调用Api task ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for app_key
-- ----------------------------
DROP TABLE IF EXISTS `app_key`;
CREATE TABLE `app_key`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `public_key` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '公钥',
  `private_key` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '私钥',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = 'open接口验签' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for auto_increment
-- ----------------------------
DROP TABLE IF EXISTS `auto_increment`;
CREATE TABLE `auto_increment`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `collection_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '表名',
  `field_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '字段名',
  `business_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '业务id',
  `business_type` int(0) NOT NULL DEFAULT 0 COMMENT '业务类型',
  `max_id` bigint(0) NOT NULL DEFAULT 1 COMMENT 'Max值',
  `step` int(0) NOT NULL DEFAULT 1 COMMENT '步长',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '业务自增管理表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for biz_status_history
-- ----------------------------
DROP TABLE IF EXISTS `biz_status_history`;
CREATE TABLE `biz_status_history`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID from project id',
  `bus_id` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '业务表ID',
  `bus_type` tinyint(0) NOT NULL DEFAULT 0 COMMENT '业务表类型 0:未设置|1:user|2:member|3:shop|',
  `bus_status` tinyint(0) NOT NULL DEFAULT 0 COMMENT '业务逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `remark` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `h_bus_id_bus_type_id`(`bus_id`, `bus_type`, `id`) USING BTREE,
  INDEX `h_gid_creattime`(`group_id`, `create_time`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '业务状态变更记录' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus
-- ----------------------------
DROP TABLE IF EXISTS `bonus`;
CREATE TABLE `bonus`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID from businesspool id',
  `user_id` bigint(0) NOT NULL COMMENT '用户ID from user id',
  `bonus` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '可用积分',
  `total_bonus` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '历史总积分',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_bonus_gid_bpid_uid_bs`(`group_id`, `bonus_pool_id`, `user_id`, `biz_status`) USING BTREE,
  INDEX `idx_bonus_uid_bpid_gid`(`user_id`, `bonus_pool_id`, `group_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '积分表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus_action_statistics
-- ----------------------------
DROP TABLE IF EXISTS `bonus_action_statistics`;
CREATE TABLE `bonus_action_statistics`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID from project id',
  `bonus_action` int(0) NOT NULL COMMENT '积分类型 from data_dic biz_enum_value',
  `stat_date` date NOT NULL COMMENT '统计日期',
  `stat_bonus` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '累计积分',
  `stat_count` int(0) NOT NULL DEFAULT 0 COMMENT '累计次数',
  `user_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '用户id from user id',
  `shop_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '商户id from shop id',
  `statistic_type` tinyint(0) NOT NULL DEFAULT 0 COMMENT '统计类型 0:未设置|1:商场日统计|2:商场用户日统计|3:商户日统计|4:商户用户日统计|5:商场用户月统计|6:商户用户月统计|7:项目全部统计',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_bas_pid_uid_ba`(`project_id`, `user_id`, `bonus_action`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '积分类型统计(积分上限使用)' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus_activity_rule
-- ----------------------------
DROP TABLE IF EXISTS `bonus_activity_rule`;
CREATE TABLE `bonus_activity_rule`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID from businesspool id',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID',
  `rule_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '规则名称',
  `start_time` datetime(3) NOT NULL COMMENT '开始日期',
  `end_time` datetime(3) NOT NULL COMMENT '结束日期',
  `join_time_type` tinyint(0) NOT NULL DEFAULT 0 COMMENT '参与时间类型 0:未配置|1:全部|2:每月|3:每周|',
  `join_time_detail` json COMMENT '参与时间详情',
  `is_birthday` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否本人生日 0:否|1:是',
  `birthday_type` tinyint(0) DEFAULT 0 COMMENT '本人生日积分类型 0:未配置|1:生日当天|2:生日当月|3:生日当周|',
  `is_filial_birthday` tinyint(0) DEFAULT 0 COMMENT '是否子女生日 0:否|1:是',
  `filial_birthday_type` tinyint(0) DEFAULT NULL COMMENT '子女生日积分类型 0:未配置|1:生日当天|2:生日当月|3:生日当周|',
  `mcc_id_list` json COMMENT '会员卡类型',
  `external_system_list` json COMMENT '外部系统条件限制',
  `enjoy_alone` tinyint(0) DEFAULT 0 COMMENT '是否叠加 0:否|1:是',
  `multiple` int(0) DEFAULT NULL COMMENT '倍率',
  `category_list` json COMMENT '业态集合',
  `shop_list` json COMMENT '商户集合',
  `activity_clear_time_type` tinyint(0) NOT NULL COMMENT '活动积分清零时间 0:未配置|1:无需单独清零|2:在固定时间点清零|3:一定时长清零|',
  `activity_clear_time` datetime(3) DEFAULT NULL COMMENT '清零时间',
  `clear_delay_days` int(0) DEFAULT 0 COMMENT '清零推后天数',
  `is_limite_num` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否次数限制 0:否|1:是',
  `limite_type` tinyint(0) DEFAULT 0 COMMENT '次数限制类型 0:未配置|1:活动期间每人|2:活动期间每人每天|3:活动期间每人每周|4:活动期间每人每月|',
  `limite_num` int(0) DEFAULT 0 COMMENT '次数限制次数',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '消费积分活动规则' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus_activity_rule_history
-- ----------------------------
DROP TABLE IF EXISTS `bonus_activity_rule_history`;
CREATE TABLE `bonus_activity_rule_history`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID from businesspool id',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID from project id',
  `user_id` bigint(0) NOT NULL COMMENT '用户ID from user id',
  `ref_id` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '外部单据号,积分操作关联业务唯一ID',
  `bonus` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '获得积分',
  `bonus_activity_rule_Info_list` json COMMENT '消费活动规则',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '消费活动积分规则匹配log ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus_clear_remind_inform
-- ----------------------------
DROP TABLE IF EXISTS `bonus_clear_remind_inform`;
CREATE TABLE `bonus_clear_remind_inform`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID',
  `bcrtype` tinyint(0) NOT NULL DEFAULT 0 COMMENT '类型 0:未配置|1:积分清零提醒|2:|积分清零通知',
  `is_open_remind` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否开启通知 0:否|1:是',
  `bonus_clear_day` int(0) NOT NULL DEFAULT 0 COMMENT '预提醒提前天数',
  `send_msg_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '发送时间',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `project_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '项目ID 积分池层的时候为0',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  `is_project_alone_setting` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否本项目独立配置 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_bcri_gid_bpid_bcrtype`(`bonus_pool_id`, `group_id`) USING BTREE,
  INDEX `idx_bcri_gid_creattime`(`group_id`, `create_time`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '积分清零提醒' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus_clear_remind_inform_item
-- ----------------------------
DROP TABLE IF EXISTS `bonus_clear_remind_inform_item`;
CREATE TABLE `bonus_clear_remind_inform_item`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `bcri_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '积分清零提醒表ID from积分清零提醒Id',
  `bonus_clear_day` int(0) NOT NULL DEFAULT 0 COMMENT '预提醒提前天数',
  `send_msg_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '发送时间',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = ' ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus_clear_remindsend_message_task
-- ----------------------------
DROP TABLE IF EXISTS `bonus_clear_remindsend_message_task`;
CREATE TABLE `bonus_clear_remindsend_message_task`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `member_pool_id` bigint(0) NOT NULL COMMENT '会员池ID from business id',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID from businesspool id',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID from project id',
  `user_id` bigint(0) NOT NULL COMMENT '用户ID from user id',
  `member_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '会员ID',
  `cur_expire_score` bigint(0) DEFAULT NULL COMMENT '过期时间当天将要过期的积分总值',
  `total_expire_score` bigint(0) DEFAULT NULL COMMENT '在过期时间前要过期的总积分',
  `send_time` datetime(3) DEFAULT NULL COMMENT '发送时间',
  `mobile` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '手机号',
  `card_no` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '卡号',
  `expire_time` datetime(3) DEFAULT NULL COMMENT '过期时间',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_bcrm_uid_bpid`(`user_id`, `bonus_pool_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '积分订单化积分过期提醒Task ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus_clear_rule
-- ----------------------------
DROP TABLE IF EXISTS `bonus_clear_rule`;
CREATE TABLE `bonus_clear_rule`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID from businesspool id',
  `clear_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '清除时间',
  `clear_year` tinyint(0) NOT NULL DEFAULT 0 COMMENT '清除截止年 0:未设置|1:本年度2:去年|3:前年',
  `clear_end_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '清除积分截止时间',
  `up_version` bigint(0) NOT NULL DEFAULT 1 COMMENT '更改的版本',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '积分清零 ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus_config
-- ----------------------------
DROP TABLE IF EXISTS `bonus_config`;
CREATE TABLE `bonus_config`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID',
  `bonus_ex_deadline` int(0) NOT NULL DEFAULT 7 COMMENT '消费兑换积分有效期',
  `bonus_limit_setting` tinyint(0) NOT NULL DEFAULT 1 COMMENT '超上限积分处理方式 0:未配置|1:消费积0分，其他驳回|2:进超上限审核列表|',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '积分配置' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus_history_user
-- ----------------------------
DROP TABLE IF EXISTS `bonus_history_user`;
CREATE TABLE `bonus_history_user`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID from businesspool id',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID from project id',
  `pj_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '项目名称',
  `user_id` bigint(0) NOT NULL COMMENT '用户ID from user id',
  `business_source_id` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '业务ID',
  `business_source_data` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '业务参数',
  `shop_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '商户ID',
  `member_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '会员ID',
  `bonus_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '积分ID',
  `card_no` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '会员卡号',
  `mobile` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '用户手机号',
  `bonus_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '积分时间',
  `refid` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '外部单号',
  `bonus_action` int(0) NOT NULL COMMENT '积分动作',
  `action_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '动作名称',
  `desired_bonus` decimal(32, 2) NOT NULL COMMENT '应得积分',
  `bonus` decimal(32, 2) NOT NULL COMMENT '实得积分',
  `useable_bonus` decimal(32, 2) NOT NULL COMMENT '可用积分',
  `real_bonus` decimal(32, 2) NOT NULL COMMENT '剩余积分',
  `is_return_bonus` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否属于积分退还 0:否|1:是',
  `bhu_desc` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '描述',
  `other` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '预留拓展子段',
  `calculate_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '计算时间',
  `audit_status` tinyint(0) NOT NULL DEFAULT 0 COMMENT '审核状态 0:未设置|1:已通过|2:已关闭|3:待审核|',
  `auditor` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '审核人',
  `auditor_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '审核人ID',
  `audit_time` datetime(3) DEFAULT NULL COMMENT '审核时间',
  `audit_remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '审核备注',
  `exceed_limit_reason` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '超上限原因',
  `audit_index` bigint(0) DEFAULT NULL COMMENT '审核通过后自增长Inex',
  `device_type` tinyint(0) NOT NULL DEFAULT 0 COMMENT '设备类型 0:未设置|1:android|2:ios|3:web|',
  `channel1` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '应用一级渠道',
  `channel2` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '应用二级渠道',
  `channel3` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '应用三级渠道',
  `expand` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '拓展渠道',
  `bonus_activity_rule_info_list` json COMMENT '命中消费活动规则',
  `return_bonus_history_user_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '退单关联的变更记录ID',
  `is_return_accomplish` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否退单完成 0:否|1:是',
  `card_type_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '当前卡等级ID',
  `discard_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '作废状态',
  `discard_time` datetime(3) DEFAULT NULL COMMENT '作废时间',
  `discard_remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '作废原因',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `member_pool_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '会员池ID',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `index_project_id`(`project_id`) USING BTREE,
  INDEX `index_group_id`(`group_id`) USING BTREE,
  INDEX `PK_BHU_UserID`(`user_id`) USING BTREE,
  INDEX `PK_BHU_MemberID`(`member_id`) USING BTREE,
  INDEX `PK_BHU_Mobile_BonusPoolID`(`mobile`, `bonus_pool_id`) USING BTREE,
  INDEX `PK_BHU_RefID_BonusPoolID`(`refid`, `bonus_pool_id`) USING BTREE,
  INDEX `idx_bhu_gid_pid_as_id`(`group_id`, `project_id`, `audit_status`, `id`) USING BTREE,
  INDEX `idx_bhu_pid_refid_ba`(`project_id`, `refid`, `bonus_action`) USING BTREE,
  INDEX `idx_bhu_uid`(`user_id`) USING BTREE,
  INDEX `idx_bhu_bpid_audits_id`(`bonus_pool_id`, `audit_status`, `id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '会员积分变更历史 ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus_limit
-- ----------------------------
DROP TABLE IF EXISTS `bonus_limit`;
CREATE TABLE `bonus_limit`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID from project id',
  `total_bonus_day` decimal(32, 2) DEFAULT NULL COMMENT '每天积分总上限',
  `total_bonus_per_day` decimal(32, 2) DEFAULT NULL COMMENT '每天积分个人总上限',
  `bonus_action` int(0) NOT NULL DEFAULT 0 COMMENT '积分类型 from data_dic',
  `total_times_day` int(0) DEFAULT NULL COMMENT '每天次数总上限',
  `total_times_per_day` int(0) DEFAULT NULL COMMENT '每天个人次总上限',
  `total_bonus_per_month` decimal(32, 2) DEFAULT NULL COMMENT '每月个人积分总上限',
  `total_times_per_month` int(0) DEFAULT NULL COMMENT '每月个人次数总上限',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '积分上限' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus_limit_shop
-- ----------------------------
DROP TABLE IF EXISTS `bonus_limit_shop`;
CREATE TABLE `bonus_limit_shop`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID',
  `total_bonus_day` decimal(32, 2) DEFAULT NULL COMMENT '每天总上限（积分）',
  `total_bonus_per_day` decimal(32, 2) DEFAULT NULL COMMENT '每天个人总上限（积分）',
  `total_times_day` int(0) DEFAULT NULL COMMENT '每天总上线（次数）',
  `total_times_per_day` int(0) DEFAULT NULL COMMENT '每天个人总上线（次数）',
  `total_bonus_per_month` decimal(32, 2) DEFAULT NULL COMMENT '每月个人总上线（积分）',
  `total_times_per_month` int(0) DEFAULT NULL COMMENT '每月个人总上线（次数）',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '积分上限（单商户）' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus_order
-- ----------------------------
DROP TABLE IF EXISTS `bonus_order`;
CREATE TABLE `bonus_order`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `bonus_clear_rule_id` bigint(0) DEFAULT NULL COMMENT '清零规则ID from清零规则表ID',
  `bonus_Clear_rule_version` bigint(0) DEFAULT NULL COMMENT '清零规则版本',
  `expire_time` datetime(3) DEFAULT NULL COMMENT '过期时间',
  `clear_end_time` datetime(3) DEFAULT NULL COMMENT '计算积分的截止时间',
  `active_produce_bonus_time` datetime(3) DEFAULT NULL COMMENT '对应使用活动积分产生时间',
  `use_time` datetime(3) DEFAULT NULL COMMENT '对应扣减产生时间',
  `produce_bonus_action` int(0) DEFAULT NULL COMMENT '对应使用积分的积分动作',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `member_pool_id` bigint(0) NOT NULL COMMENT '会员池ID from business id',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID from businesspool id',
  `project_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '项目ID from project id',
  `user_id` bigint(0) NOT NULL COMMENT '用户ID from user id',
  `member_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '会员ID',
  `card_no` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '卡号',
  `mobile` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '手机号',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `product_bonus_history_user_id` bigint(0) DEFAULT NULL COMMENT '对应使用积分的ID',
  `produce_project_id` bigint(0) DEFAULT NULL COMMENT '对应使用积分ProjectID',
  `produce_bonus` decimal(32, 2) DEFAULT NULL COMMENT '对应使用积分',
  `produce_bonus_type` int(0) DEFAULT NULL COMMENT '对应使用积分类型 1代表基础积分，2代表活动积分',
  `biz_desc` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '描述',
  `consume_project_id` bigint(0) DEFAULT NULL COMMENT '对应扣减积分的ProjectID',
  `consume_bonus` decimal(32, 2) DEFAULT NULL COMMENT '对应扣减积分',
  `consume_action_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '扣减积分动作名称',
  `consume_bonus_action` int(0) DEFAULT NULL COMMENT '扣减积分动作',
  `bonus_history_user_id` bigint(0) DEFAULT NULL COMMENT '扣减积分对应积分变更记录ID',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_bo_uid_bpid`(`user_id`, `bonus_pool_id`) USING BTREE,
  INDEX `idx_bo_bpid_usetime_ppid_cpid`(`bonus_pool_id`, `use_time`, `produce_project_id`, `consume_project_id`) USING BTREE,
  INDEX `idx_bo_bpid_acbtime_ppid`(`bonus_pool_id`, `active_produce_bonus_time`, `produce_project_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '积分订单化表 ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus_order_basic_clear_task
-- ----------------------------
DROP TABLE IF EXISTS `bonus_order_basic_clear_task`;
CREATE TABLE `bonus_order_basic_clear_task`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID from businesspool id',
  `project_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '项目ID from project id',
  `user_id` bigint(0) NOT NULL COMMENT '用户ID from user id',
  `member_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '会员ID',
  `card_no` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '卡号',
  `mobile` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '手机号',
  `clear_type` tinyint(0) DEFAULT NULL COMMENT '清零方式 1代表走基础积分清零方式，2代表走活动积分清零方式',
  `calculate_time` datetime(3) DEFAULT NULL COMMENT '积分计算时间',
  `active_bonus_expire_time` datetime(3) DEFAULT NULL COMMENT '过期时间',
  `bonus_clear_rule_id` bigint(0) DEFAULT NULL COMMENT '积分清零ID',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_bobct_uid_bpid`(`user_id`, `bonus_pool_id`) USING BTREE,
  INDEX `idx_bobct_bpid_id`(`bonus_pool_id`, `id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '积分订单化积分清零任务表 ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus_order_error
-- ----------------------------
DROP TABLE IF EXISTS `bonus_order_error`;
CREATE TABLE `bonus_order_error`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `member_pool_id` bigint(0) NOT NULL COMMENT '会员池ID from business id',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID from businesspool id',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID from project id',
  `user_id` bigint(0) NOT NULL COMMENT '用户ID from user id',
  `member_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '会员ID',
  `card_no` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '卡号',
  `mobile` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '手机号',
  `remark` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '备注',
  `error_message` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '错误描述',
  `bonus_history_user_id` bigint(0) NOT NULL COMMENT '积分变更记录ID from bonus_history_user id',
  `user_produce_bonus` decimal(32, 2) DEFAULT NULL COMMENT '用户剩余活动积分',
  `user_project_expire_bonus` decimal(32, 2) DEFAULT NULL COMMENT '用户清零表积分',
  `user_project_surplus_bonus` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '用户商场剩余积分',
  `user_total_bonus` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '用户总积分',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_bor_uid_bpid`(`user_id`, `bonus_pool_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '积分订单化记录异常积分记录表 ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus_order_lock_task
-- ----------------------------
DROP TABLE IF EXISTS `bonus_order_lock_task`;
CREATE TABLE `bonus_order_lock_task`  (
  `id` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '主键',
  `group_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '集团ID from group id',
  `value_str` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT 'string值',
  `value_long` bigint(0) NOT NULL DEFAULT 0 COMMENT 'long值',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_bolt_vl`(`value_long`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '积分订单化-积分订单异步锁或者任务表 ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus_order_member_task
-- ----------------------------
DROP TABLE IF EXISTS `bonus_order_member_task`;
CREATE TABLE `bonus_order_member_task`  (
  `id` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '主键',
  `bonus_pool_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '积分池ID from businesspool id',
  `task_count` bigint(0) NOT NULL DEFAULT 0 COMMENT 'long值',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_bomt_bpid_tc`(`bonus_pool_id`, `task_count`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '积分订单化-执行User_Task任务 ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus_order_task
-- ----------------------------
DROP TABLE IF EXISTS `bonus_order_task`;
CREATE TABLE `bonus_order_task`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID from businesspool id',
  `bonus_pool_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '积分池名称',
  `project_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '项目ID',
  `project_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '项目名称',
  `user_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '用户ID from user id',
  `member_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '会员id from member id',
  `card_no` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '卡号',
  `mobile` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '手机号',
  `bonus_history_user_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '积分变更记录ID from bonus_history_user id',
  `bonus_action` int(0) NOT NULL COMMENT '积分动作',
  `action_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '动作名称',
  `bonus` decimal(32, 2) NOT NULL COMMENT '积分',
  `task_type` int(0) NOT NULL COMMENT '任务类型',
  `bonus_expire_time` datetime(3) DEFAULT NULL COMMENT '过期时间',
  `biz_desc` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '描述',
  `bonus_time` datetime(3) DEFAULT NULL COMMENT '积分时间 积分时间（产生积分业务的时间）',
  `usable_bonus` decimal(32, 2) DEFAULT NULL COMMENT '会员积分余额',
  `calculate_time` datetime(3) DEFAULT NULL COMMENT '积分计算时间',
  `bonus_clear_rule_id` bigint(0) DEFAULT NULL COMMENT '积分清零ID from 积分清零表ID',
  `is_user_backroll` tinyint(0) DEFAULT NULL COMMENT '是否重算 0:否|1:是',
  `return_bonus_history_user_id` bigint(0) DEFAULT NULL COMMENT '退单关联的变更记录ID',
  `is_return_accomplish` tinyint(0) DEFAULT NULL COMMENT '是否退单完成',
  `is_return_bonus` tinyint(0) DEFAULT NULL COMMENT '是否属于积分退还 积分退还业务部触发升降级',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_bot_uid_bpid`(`user_id`, `bonus_pool_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '积分订单化任务表 ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus_order_user_backroll
-- ----------------------------
DROP TABLE IF EXISTS `bonus_order_user_backroll`;
CREATE TABLE `bonus_order_user_backroll`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `member_pool_id` bigint(0) NOT NULL COMMENT '会员池ID from business id',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID from businesspool id',
  `project_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '项目ID from project id',
  `pj_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '项目名称',
  `user_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '用户ID from user id',
  `member_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '会员ID',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_boub_uid_bpid`(`user_id`, `bonus_pool_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '积分订单化用户重算任务表 ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus_pre_clearing_collect
-- ----------------------------
DROP TABLE IF EXISTS `bonus_pre_clearing_collect`;
CREATE TABLE `bonus_pre_clearing_collect`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `report_id` bigint(0) NOT NULL COMMENT '导出报表ID',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID',
  `project_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '项目名称',
  `collect_type` tinyint(0) NOT NULL DEFAULT 1 COMMENT '统计类型 1：按标准时间，2：按指定时间',
  `collect_time` datetime(0) DEFAULT NULL COMMENT '统计日期 若值为0000-00-00代表所剩余可用积分',
  `bonus` decimal(32, 2) DEFAULT NULL COMMENT '积分',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '积分清零预计算统计 ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus_project_collect
-- ----------------------------
DROP TABLE IF EXISTS `bonus_project_collect`;
CREATE TABLE `bonus_project_collect`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `report_id` bigint(0) NOT NULL COMMENT '导出报表ID',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID',
  `project_name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '项目名称',
  `total_bonus` decimal(32, 2) DEFAULT NULL COMMENT '本期获得总积分',
  `used_bonus` decimal(32, 2) DEFAULT NULL COMMENT '本期消耗总积分',
  `clearing_bonus` decimal(32, 2) DEFAULT NULL COMMENT '本期清零积分',
  `difference_bonus` decimal(32, 2) DEFAULT NULL COMMENT '本期积分差额',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '商场积分统计 ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus_rule
-- ----------------------------
DROP TABLE IF EXISTS `bonus_rule`;
CREATE TABLE `bonus_rule`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID',
  `rule_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '规则名称',
  `rule_level` tinyint(0) NOT NULL COMMENT '规则层级',
  `effective_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '生效日期',
  `is_simple_rule_mode` tinyint(0) NOT NULL DEFAULT 1 COMMENT '换算规则是否为简易模式 0:否|1:是',
  `computing_mode` tinyint(0) NOT NULL DEFAULT 1 COMMENT '积分计算方式 0:未配置',
  `mcc_rule_list` json NOT NULL COMMENT '会员卡类型',
  `category_list` json COMMENT '业态ID集合',
  `shop_list` json COMMENT '商户ID集合',
  `rule_item_list` json NOT NULL COMMENT '积分规则明细',
  `mbr_desc` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '描述',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '消费积分规则' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus_rule_history
-- ----------------------------
DROP TABLE IF EXISTS `bonus_rule_history`;
CREATE TABLE `bonus_rule_history`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID from businesspool id',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID from project id',
  `user_id` bigint(0) NOT NULL COMMENT '用户ID from user id',
  `ref_id` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '外部单据号,积分操作关联业务唯一ID',
  `bonus` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '获得积分',
  `bonus_rule_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '消费积分规则ID',
  `rule_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '规则名称',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '消费积分规则匹配log' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus_rule_setting
-- ----------------------------
DROP TABLE IF EXISTS `bonus_rule_setting`;
CREATE TABLE `bonus_rule_setting`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID from businesspool id',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID',
  `extra_max_bonus` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '额外赠送最大积分值',
  `max_multple` int(0) NOT NULL DEFAULT 0 COMMENT '最大倍数',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '消费积分活动规则配置' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for bonus_statement_collect
-- ----------------------------
DROP TABLE IF EXISTS `bonus_statement_collect`;
CREATE TABLE `bonus_statement_collect`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `report_id` bigint(0) NOT NULL COMMENT '导出报表ID',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `point_used_project_id` bigint(0) DEFAULT NULL COMMENT '积分使用项目ID',
  `point_used_project_name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '积分使用项目名称',
  `point_origin_project_id` bigint(0) DEFAULT NULL COMMENT '积分获得项目ID',
  `point_origin_project_name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '积分获得项目名称',
  `bonus` decimal(32, 2) DEFAULT NULL COMMENT '本期使用的积分',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '积分对账单统计 ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for business_pool
-- ----------------------------
DROP TABLE IF EXISTS `business_pool`;
CREATE TABLE `business_pool`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '业务池ID',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `business_type` tinyint(0) NOT NULL COMMENT '业务池类型 0:未配置|1:会员池|2:积分池|3:会员积分池',
  `name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '业务池名称',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `remark` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '业务池' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for category
-- ----------------------------
DROP TABLE IF EXISTS `category`;
CREATE TABLE `category`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID',
  `parent_id` int(0) NOT NULL DEFAULT 0 COMMENT '父业态Code',
  `code` int(0) NOT NULL DEFAULT 0 COMMENT '编号',
  `name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '名称',
  `level` int(0) NOT NULL DEFAULT 0 COMMENT '层级',
  `third_category_id` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '外部系统业态ID',
  `parent_third_category_id` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '外部系统业态父级ID',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `import_id` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '导数据ID',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_category_ptid_name`(`parent_id`, `name`) USING BTREE,
  INDEX `idx_category_pid_gid_code`(`project_id`, `group_id`, `code`) USING BTREE,
  INDEX `idx_category_tcid`(`third_category_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '业态' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for change_mobile_history
-- ----------------------------
DROP TABLE IF EXISTS `change_mobile_history`;
CREATE TABLE `change_mobile_history`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `project_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '项目',
  `user_id` bigint(0) NOT NULL COMMENT '用户ID from user id',
  `old_mobile` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '修改之前手机号',
  `new_mobile` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '修改之后手机号',
  `remark` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_cmh_uid`(`user_id`) USING BTREE,
  INDEX `idx_cmh_gid_creattime`(`group_id`, `create_time`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '更改手机号记录' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for cons_bonus_history
-- ----------------------------
DROP TABLE IF EXISTS `cons_bonus_history`;
CREATE TABLE `cons_bonus_history`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID from project id',
  `user_id` bigint(0) NOT NULL COMMENT '用户ID from user id',
  `mobile` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '用户手机号',
  `business_source_id` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '业务ID',
  `business_source_data` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '业务参数',
  `shop_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '商户ID',
  `shop_name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '\"\"' COMMENT '商户名称',
  `shop_code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '商户编号',
  `member_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '会员ID',
  `card_no` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '会员卡号',
  `bonus_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '积分ID',
  `commerical_type_id` int(0) NOT NULL DEFAULT 0 COMMENT '业态ID',
  `commerical_type_name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '\"\"' COMMENT '业态名称',
  `amount` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '消费金额',
  `real_amount` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '实际消费金额',
  `return_amount` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '已退消费金额',
  `return_bonus` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '已退消费积分',
  `return_lock` tinyint(0) NOT NULL DEFAULT 0 COMMENT '退货单lock 0:否|1:是',
  `cons_refund_type` tinyint(0) NOT NULL DEFAULT 1 COMMENT '退单状态 0:未配置|1:未退单|2:退单中|3:退单完成|',
  `is_join_return` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否参与满赠 0:否|1:是',
  `current_return_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '当前处理的退单ID 当前处理的退单ID',
  `scale` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '积分消费比例',
  `trade_id` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '内部交易编号',
  `trade_no` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '交易单号',
  `trade_serial_no` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '交易流水号（监听盒子生成的唯一的交易流水号）',
  `device_id` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '设备ID',
  `trade_time` datetime(3) NOT NULL COMMENT '交易时间',
  `cons_bonus_origin` tinyint(0) DEFAULT NULL COMMENT '消费积分来源 0:未配置|1:posbox|2:扫码积分|3:客服台积分|4:拍照积分|5:pos机|6:线下CRM|7:口碑|8:平安付|9:点评|',
  `bonus` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '积分',
  `real_bonus` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '实际积分',
  `cbg_remark` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '描述',
  `other` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '预留拓展字段',
  `bonus_calculate_detail` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '积分计算详情',
  `audit_status` tinyint(0) NOT NULL DEFAULT 0 COMMENT '审核状态',
  `discard_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '消费积分作废状态 0:未设置，1：正常，2：废弃',
  `discard_time` datetime(3) DEFAULT NULL COMMENT '作废时间',
  `discard_remark` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '作废原因',
  `card_type_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '当前卡等级ID',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `member_pool_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '会员池ID',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_cbh_gid_pid_id`(`group_id`, `project_id`, `id`) USING BTREE,
  INDEX `idx_cbh_tradeid`(`trade_id`) USING BTREE,
  INDEX `idx_cbh_uid_mpid`(`user_id`, `member_pool_id`) USING BTREE,
  INDEX `idx_cbh_pid_sid`(`shop_id`) USING BTREE,
  INDEX `idx_cbh_mobile`(`mobile`) USING BTREE,
  INDEX `idx_cbh_pid_creattime`(`project_id`, `create_time`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '消费积分记录' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for consume
-- ----------------------------
DROP TABLE IF EXISTS `consume`;
CREATE TABLE `consume`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID',
  `user_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '用户ID from user id',
  `member_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '会员ID',
  `bonus_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '积分ID',
  `trade_id` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '内部交易编号',
  `ref_id` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '业务关联ID',
  `shop_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '商户ID',
  `shop_code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '第三方商户编号',
  `amount` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '交易金额',
  `trade_serial_no` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '交易流水号',
  `trade_no` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '交易单号',
  `device_id` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '设备ID',
  `trade_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '交易时间',
  `is_complate` tinyint(0) NOT NULL DEFAULT 1 COMMENT '是否整单 0:否|1:是',
  `cons_bonusorigin` tinyint(0) NOT NULL DEFAULT 0 COMMENT '消费积分来源 0:未配置',
  `c_desc` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '描述',
  `other` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '预留拓展字段',
  `total_amount` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '订单总金额 应付金额+优惠金额',
  `promotion_amount` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '优惠金额',
  `business_source_id` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '业务ID',
  `business_source_data` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '业务参数',
  `device_type` tinyint(0) NOT NULL DEFAULT 0 COMMENT '设备类型 0:未设置|1:android|2:ios|3:web|',
  `channel1` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '应用一级渠道',
  `channel2` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '应用二级渠道',
  `channel3` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '应用三级渠道',
  `expand` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '拓展渠道',
  `consume_photo_list` json COMMENT '购物小票列表',
  `app_channel_id` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '应用渠道ID',
  `app_channel_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '应用渠道名称',
  `discard_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '作废状态',
  `discard_time` datetime(3) DEFAULT NULL COMMENT '作废时间',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_consume_gid_pid_creattime`(`group_id`, `project_id`, `create_time`) USING BTREE,
  INDEX `idx_consume_pid_trade_id`(`trade_id`) USING BTREE,
  INDEX `idx_consume_pid_uid`(`user_id`) USING BTREE,
  INDEX `idx_consume_pid_sid_tno`(`project_id`, `shop_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '消费表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for consume_pay
-- ----------------------------
DROP TABLE IF EXISTS `consume_pay`;
CREATE TABLE `consume_pay`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID',
  `user_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '用户ID from user id',
  `member_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '会员ID',
  `bonus_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '积分ID',
  `trade_id` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '内部交易编号',
  `ref_id` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '业务关联ID',
  `trade_serial_no` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '交易流水号',
  `trade_no` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '交易单号',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `consume_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '消费单ID',
  `pay_type` tinyint(0) NOT NULL DEFAULT 0 COMMENT '支付方式 0:未配置',
  `amount` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '支付金额',
  `pay_no` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '支付单号',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_cp_trade_id`(`trade_id`) USING BTREE,
  INDEX `idx_cp_pid_gid`(`project_id`, `group_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '消费支付表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for consume_promotion
-- ----------------------------
DROP TABLE IF EXISTS `consume_promotion`;
CREATE TABLE `consume_promotion`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID',
  `user_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '用户ID from user id',
  `member_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '会员ID',
  `bonus_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '积分ID',
  `trade_id` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '内部交易编号',
  `ref_id` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '业务关联ID',
  `trade_serial_no` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '交易流水号',
  `trade_no` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '交易单号',
  `consume_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '消费单ID',
  `promotion_type` int(0) DEFAULT 0 COMMENT '优惠类型',
  `rule_no` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '优惠规则编码',
  `no` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '优惠码',
  `cp_desc` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '优惠说明',
  `amount` decimal(32, 2) DEFAULT NULL COMMENT '优惠金额',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_cpt_trade_id`(`trade_id`) USING BTREE,
  INDEX `idx_cpt_pid_gid`(`project_id`, `group_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '消费优惠表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for consume_sku
-- ----------------------------
DROP TABLE IF EXISTS `consume_sku`;
CREATE TABLE `consume_sku`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID',
  `goods_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '商品名称',
  `sku_number` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT 'sku编号',
  `goods_type` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '商品类别',
  `goods_unit_cost` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '商品单价',
  `goods_number` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '数量',
  `goods_unit` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '单位',
  `goods_total_price` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '总价（原价）',
  `discounts_amount` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '优惠金额',
  `deal_with_amount` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '应付金额',
  `trade_id` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '内部交易编号',
  `biz_remark` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_cs_trade_id`(`trade_id`) USING BTREE,
  INDEX `idx_cs_pid_gid`(`project_id`, `group_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '消费SKU ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for consume_user_activity_period
-- ----------------------------
DROP TABLE IF EXISTS `consume_user_activity_period`;
CREATE TABLE `consume_user_activity_period`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID from businesspool id',
  `project_id` bigint(0) NOT NULL COMMENT '项目',
  `user_id` bigint(0) NOT NULL COMMENT '用户ID from user id',
  `bonus_activity_rule_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '消费活动规则ID',
  `stat_bonus` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '累计积分',
  `stat_count` int(0) NOT NULL DEFAULT 0 COMMENT '累计次数',
  `stat_date` date DEFAULT NULL COMMENT '统计日期',
  `limite_type` tinyint(0) NOT NULL DEFAULT 0 COMMENT '次数限制类型 0:未配置|1:活动期间每人|2:活动期间每人每天|3:活动期间每人每周|4:活动期间每人每月|',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_cuap_uid_barid_statd`(`user_id`, `bonus_activity_rule_id`, `stat_date`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '消费活动规则-参与次数限制记录' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for crm_report_forms_export
-- ----------------------------
DROP TABLE IF EXISTS `crm_report_forms_export`;
CREATE TABLE `crm_report_forms_export`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID from businesspool id',
  `filepath` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '文件地址',
  `creater_type` int(0) DEFAULT NULL COMMENT '生成类型 1代表积分对账单，2代表即将清零积分预结算-按标准清零时间统计，3代表即将清零积分预结算-统计某个时间前过期的积分',
  `creater_status` int(0) DEFAULT NULL COMMENT '0：未设置，1：待生成，2：生成中，3：已生成，4：生成失败',
  `begin_time` datetime(3) DEFAULT NULL COMMENT '开始时间',
  `end_time` datetime(3) DEFAULT NULL COMMENT '结束时间',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `project_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '项目ID 项目层时有效',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_crfe_gid`(`group_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '积分订单化导出任务表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for cs_ticket_bonus
-- ----------------------------
DROP TABLE IF EXISTS `cs_ticket_bonus`;
CREATE TABLE `cs_ticket_bonus`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '集团ID',
  `project_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '项目ID',
  `member_pool_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '会员池ID',
  `bonus_pool_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '积分池ID',
  `shop_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '商户ID',
  `shop_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '商户名称',
  `user_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '用户ID',
  `user_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '用户名',
  `member_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '会员ID',
  `mobile` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '手机号',
  `card_no` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '会员卡号',
  `cs_ticket_bonus_inc_no` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '客服台积分自增单号',
  `cs_ticket_photo` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT 'pos小票图片地址',
  `device_id` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '设备ID',
  `serial_no` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '交易流水号',
  `amount` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '消费金额',
  `bonus` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '积分结果',
  `pos_ticket_bonus_status` tinyint(0) NOT NULL DEFAULT 0 COMMENT '积分状态 0：未设置，1：待审核，2：已审核，3：驳回',
  `approved_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '审核时间',
  `verify_time` datetime(3) DEFAULT NULL COMMENT '服务端处理时间',
  `approved_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '审核人ID',
  `approver` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '审核人',
  `verify_msg` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '审核结果',
  `verify_err_code` tinyint(0) NOT NULL DEFAULT 0 COMMENT '审核状态码',
  `remark` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注',
  `bonus_action` tinyint(0) NOT NULL DEFAULT 0 COMMENT '积分类型',
  `trade_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '交易时间',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_cstb_gid_pid`(`group_id`, `project_id`) USING BTREE,
  INDEX `idx_cstb_mobile`(`mobile`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '客服台积分 ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for data_dic
-- ----------------------------
DROP TABLE IF EXISTS `data_dic`;
CREATE TABLE `data_dic`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `biz_type` tinyint(0) NOT NULL COMMENT '业务类型',
  `biz_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '业务名称',
  `biz_enum_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '业务枚举名称',
  `biz_enum_value` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '业务枚举值',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '数据字典' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for download_record
-- ----------------------------
DROP TABLE IF EXISTS `download_record`;
CREATE TABLE `download_record`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT,
  `export_task_id` bigint(0) DEFAULT NULL,
  `download_ip` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `download_device` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(0) DEFAULT NULL COMMENT '创建时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for export_task
-- ----------------------------
DROP TABLE IF EXISTS `export_task`;
CREATE TABLE `export_task`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT,
  `group_id` bigint(0) DEFAULT NULL,
  `project_id` bigint(0) DEFAULT NULL,
  `task_name` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `task_type` int(0) DEFAULT NULL,
  `sql_where` varchar(2000) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `page_size` int(0) DEFAULT NULL,
  `export_count` int(0) DEFAULT NULL,
  `exportdata_source` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `export_status` tinyint(0) DEFAULT NULL COMMENT '0:待生成;1:生成中2:已生成;3:生成失败;',
  `error_reason` varchar(5000) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `task_createtime` datetime(0) DEFAULT NULL COMMENT '任务创建时间',
  `task_finishtime` datetime(0) DEFAULT NULL COMMENT '任务完成时间',
  `download_desc` varchar(500) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `download_url` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(0) DEFAULT NULL COMMENT '创建时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `data_control` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '{}' COMMENT '数据控制配置',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for grade_change_rule
-- ----------------------------
DROP TABLE IF EXISTS `grade_change_rule`;
CREATE TABLE `grade_change_rule`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `member_pool_id` bigint(0) NOT NULL COMMENT '业务池ID',
  `grade_type` tinyint(0) NOT NULL COMMENT '升降级类型',
  `current_mcc_id` bigint(0) NOT NULL COMMENT '当前卡等级',
  `position_mcc_id` bigint(0) NOT NULL COMMENT '目标卡等级',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '会员升降级规则' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for grade_condition
-- ----------------------------
DROP TABLE IF EXISTS `grade_condition`;
CREATE TABLE `grade_condition`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `member_pool_id` bigint(0) NOT NULL COMMENT '会员池ID',
  `grade_change_rule_id` bigint(0) NOT NULL COMMENT '升降级规则ID from gradechangerule id',
  `degrade_time_condition` tinyint(0) NOT NULL COMMENT '降级时间条件',
  `upgrade_time_condition` tinyint(0) NOT NULL COMMENT '升级时间条件',
  `degrade_condition` tinyint(0) NOT NULL COMMENT '降级条件',
  `upgrade_condition` tinyint(0) NOT NULL COMMENT '升级条件',
  `condition_value` decimal(32, 10) NOT NULL COMMENT '升级数值',
  `gradetime_year_condition` tinyint(0) NOT NULL DEFAULT 0 COMMENT '升降级时间年度条件',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '升降级规则条件' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for grade_record
-- ----------------------------
DROP TABLE IF EXISTS `grade_record`;
CREATE TABLE `grade_record`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `project_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '项目ID',
  `member_pool_id` bigint(0) NOT NULL COMMENT '会员池ID from business id',
  `grade_type` tinyint(0) NOT NULL DEFAULT 0 COMMENT '升降级类型 0:未设置|1:升级|2：降级',
  `card_no` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '卡号',
  `user_id` bigint(0) NOT NULL COMMENT '用户id from user id',
  `member_id` bigint(0) NOT NULL COMMENT '会员id from member id',
  `consume_bonus_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '消费积分id',
  `mobile` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '手机号',
  `is_create_card` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否创建卡 0:否|1:是',
  `title_after` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '调整后卡样名称',
  `card_type_after_id` bigint(0) NOT NULL COMMENT '调整后卡样id',
  `title_before` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '调整前卡样名称',
  `card_type_before_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '调整前卡样id',
  `is_hand_adjustment` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否手动调整 0:否|1:是',
  `bonus` decimal(32, 2) NOT NULL COMMENT '升级后积分值',
  `is_recalculate_create` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否属于重算记录 0:否|1:是',
  `is_invalid` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否属于无效记录 0:否|1:是',
  `remark` varchar(3072) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注',
  `grade_change_rule_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '升降级规则ID',
  `grade_change_type` tinyint(0) NOT NULL DEFAULT 0 COMMENT '升降级变更类型 0:未设置|1:自动升降级|2:手工调整|',
  `start_time` datetime(3) DEFAULT NULL COMMENT '计算开始时间',
  `end_time` datetime(3) DEFAULT NULL COMMENT '计算结束时间',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `trigger_project_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '触发升级项目ID',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_gr_gid_icc_pid_id`(`group_id`, `is_create_card`, `project_id`, `id`) USING BTREE,
  INDEX `idx_gr_uid_mpid_id`(`user_id`, `member_pool_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '升降级记录表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for mall_bonus_rule_setting
-- ----------------------------
DROP TABLE IF EXISTS `mall_bonus_rule_setting`;
CREATE TABLE `mall_bonus_rule_setting`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID',
  `extra_max_bonus` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '额外赠送最大积分值 0:否|1:是',
  `max_multple` int(0) NOT NULL DEFAULT 0 COMMENT '最大倍数',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '商场消费积分活动规则配置' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for member
-- ----------------------------
DROP TABLE IF EXISTS `member`;
CREATE TABLE `member`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '会员ID',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `member_pool_id` bigint(0) NOT NULL COMMENT '会员池ID',
  `user_id` bigint(0) NOT NULL COMMENT '用户ID from user id',
  `mobile` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '手机号',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID from project id',
  `datasource` bigint(0) NOT NULL COMMENT '数据来源 from datadic biz_enum_value',
  `business_source_id` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '业务ID',
  `business_source_data` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '业务参数',
  `origin_system` bigint(0) NOT NULL DEFAULT 1 COMMENT '来源系统',
  `card_no` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '卡号',
  `member_card_config_id` bigint(0) NOT NULL COMMENT '卡等级ID',
  `title` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '卡等级名称',
  `card_level` tinyint(0) NOT NULL COMMENT '卡级level',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `import_id` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '导数据ID',
  `import_user_id` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '导数据UserID',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_member_mobile`(`mobile`) USING BTREE,
  INDEX `idx_member_cardno`(`card_no`) USING BTREE,
  INDEX `idx_member_gid_mpid_id`(`group_id`, `member_pool_id`, `id`) USING BTREE,
  INDEX `idx_member_uid`(`user_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '会员表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for member_card_config
-- ----------------------------
DROP TABLE IF EXISTS `member_card_config`;
CREATE TABLE `member_card_config`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `member_pool_id` bigint(0) NOT NULL COMMENT '会员池ID',
  `title` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '卡样名称',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '卡样类别代码',
  `card_level` tinyint(0) NOT NULL COMMENT '卡样等级',
  `is_default` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否默认等级',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `import_id` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '导数据ID',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '会员卡等级' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for member_pool_config
-- ----------------------------
DROP TABLE IF EXISTS `member_pool_config`;
CREATE TABLE `member_pool_config`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `member_pool_id` bigint(0) NOT NULL COMMENT '会员池ID',
  `is_cardno_default` tinyint(0) NOT NULL DEFAULT 1 COMMENT '是否默认卡号规则 0:否|1:是',
  `cardno_pre` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '自定义卡号前缀',
  `cardno_length` int(0) NOT NULL DEFAULT 7 COMMENT '卡号长度',
  `fiscal_start_month` int(0) NOT NULL DEFAULT 1 COMMENT '财年月份',
  `is_auto_upgrade` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否开启自动升级 0:否|1:是',
  `is_auto_degrade` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否开启自动降级 0:否|1:是',
  `is_degrade_calculate` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否开启降级计算 0:否|1:是',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  `is_customized_upgrade` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否开启定制升级规则开关',
  `customized_url` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '定制规则地址',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '会员池配置' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for member_pre_de
-- ----------------------------
DROP TABLE IF EXISTS `member_pre_de`;
CREATE TABLE `member_pre_de`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID from project id',
  `member_pool_id` bigint(0) NOT NULL COMMENT '会员池ID',
  `user_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '用户ID from user id',
  `project_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '商场名称',
  `member_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '会员卡ID',
  `card_no` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '会员卡号',
  `mobile` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '手机号',
  `start_time` datetime(3) DEFAULT NULL COMMENT '计算开始时间',
  `end_time` datetime(3) DEFAULT NULL COMMENT '计算结束时间',
  `run_time` datetime(3) DEFAULT NULL COMMENT '计算执行时间',
  `card_type_before_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '调整前等级',
  `card_type_before_level` int(0) NOT NULL DEFAULT 0 COMMENT '调整前等级Level',
  `title_before` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '调整前等级名称',
  `card_type_after_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '目标等级',
  `card_type_after_level` int(0) NOT NULL DEFAULT 0 COMMENT '目标等级 Level',
  `title_after` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '目标等级名称',
  `is_de` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否降级 0:否|1:是',
  `pre_de_detail_list` json NOT NULL COMMENT '降级预计算周期详情',
  `biz_remark` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '降级描述',
  `is_relegation` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否有保级记录 0:否|1:是',
  `grade_change_rule_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '降级规则ID',
  `condition_value` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '升降级数值',
  `current_condition_value` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '当前会员升降级数值',
  `de_grade_condition` tinyint(0) NOT NULL DEFAULT 0 COMMENT '降级条件 0:未设置|1:积分小于|2:金额小于|3:消费次数小于|4:消费积分小于|',
  `pre_relegation_list` json NOT NULL COMMENT '预保级记录List',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_mpd_mobile`(`mobile`) USING BTREE,
  INDEX `idx_mpd_cardno`(`card_no`) USING BTREE,
  INDEX `idx_mpd_mpid_uid`(`member_pool_id`, `user_id`) USING BTREE,
  INDEX `idx_mpd_gid_createtime`(`group_id`, `create_time`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '预降级记录' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for member_pre_de_retry_task
-- ----------------------------
DROP TABLE IF EXISTS `member_pre_de_retry_task`;
CREATE TABLE `member_pre_de_retry_task`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `member_pool_id` bigint(0) NOT NULL COMMENT '会员池ID from business id',
  `run_status` tinyint(0) DEFAULT 0 COMMENT '运行状态 0代表待运行，1代表运行完成，2代表运行中',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_mpdrt_gid_mpid_rs`(`group_id`, `member_pool_id`, `run_status`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '降级预计算重算任务表 ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for member_pre_de_task
-- ----------------------------
DROP TABLE IF EXISTS `member_pre_de_task`;
CREATE TABLE `member_pre_de_task`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `user_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '用户ID from user id',
  `member_pool_id` bigint(0) NOT NULL COMMENT '会员池ID from business id',
  `member_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '会员卡ID',
  `bonus` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '积分',
  `amount` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '交易金额',
  `mobile` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '手机号',
  `order_time` datetime(3) DEFAULT NULL COMMENT '订单时间',
  `calculate_time` datetime(3) DEFAULT NULL COMMENT '计算时间',
  `messages` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '处理消息',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_mpdt_gid`(`group_id`) USING BTREE,
  INDEX `idx_mpdt_uid_mpid`(`user_id`, `member_pool_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '预降级计算任务表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for member_pre_upde_lock
-- ----------------------------
DROP TABLE IF EXISTS `member_pre_upde_lock`;
CREATE TABLE `member_pre_upde_lock`  (
  `id` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `value_str` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT 'string值',
  `value_long` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT 'long值',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '升降级与计算lock' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for member_upde_remind_setting
-- ----------------------------
DROP TABLE IF EXISTS `member_upde_remind_setting`;
CREATE TABLE `member_upde_remind_setting`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `member_pool_id` bigint(0) NOT NULL COMMENT '会员池ID',
  `up_remind_switch` tinyint(0) NOT NULL DEFAULT 0 COMMENT '升级提醒开关 0:否|1:是',
  `de_remind_switch` tinyint(0) NOT NULL DEFAULT 0 COMMENT '降级提醒开关 0:否|1:是',
  `up_remind_rule_list` json NOT NULL COMMENT '升级预提醒规则设置集合',
  `de_remind_rule_list` json NOT NULL COMMENT '降级预提醒规则设置集合',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '升降级预提醒设置' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for member_upde_task
-- ----------------------------
DROP TABLE IF EXISTS `member_upde_task`;
CREATE TABLE `member_upde_task`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `member_pool_id` bigint(0) NOT NULL COMMENT '会员池ID from business id',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID from project id',
  `user_id` bigint(0) NOT NULL COMMENT '用户ID from user id',
  `consume_bonus_id` bigint(0) DEFAULT 0 COMMENT '消费积分ID',
  `upde_task_type` tinyint(0) NOT NULL DEFAULT 0 COMMENT '类型 0:未配置|1:正常升降级|2:退货退积分重算|',
  `sync_state` tinyint(0) NOT NULL DEFAULT 1 COMMENT '升级执行状态',
  `run_number` int(0) NOT NULL DEFAULT 0 COMMENT '执行次数',
  `err_message` text CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci COMMENT '提示消息',
  `order_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '订单时间',
  `calculate_time` datetime(3) DEFAULT NULL COMMENT '计算时间',
  `is_upde_retry` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否降级重算 0:否|1:是',
  `is_up_limit` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否超上限 0:否|1:是',
  `bonus_action` int(0) NOT NULL DEFAULT 0 COMMENT '积分动作',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(1) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_mut_uid`(`user_id`) USING BTREE,
  INDEX `idx_mudt_ss_bs_ct`(`sync_state`, `biz_status`, `create_time`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '升降级任务表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for open_config
-- ----------------------------
DROP TABLE IF EXISTS `open_config`;
CREATE TABLE `open_config`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '集团ID from organize id',
  `project_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '项目ID from project id',
  `platform_type` tinyint(0) NOT NULL DEFAULT 1 COMMENT '开放平台类型 0:未设置|1:mallcoo',
  `config_items` json COMMENT '组织名称',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '开放平台配置 ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for organize
-- ----------------------------
DROP TABLE IF EXISTS `organize`;
CREATE TABLE `organize`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '集团ID',
  `name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '集团名称',
  `business_pool_type` tinyint(0) NOT NULL COMMENT '业务池类型 0:未配置|1:会员积分池统一|2:会员积分池分开',
  `is_multi_project` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否是多项目集团',
  `og_desc` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '简介',
  `is_empty` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否空集团 0:否|1:是',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '集团' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for pdman_db_version
-- ----------------------------
DROP TABLE IF EXISTS `pdman_db_version`;
CREATE TABLE `pdman_db_version`  (
  `DB_VERSION` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `VERSION_DESC` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL,
  `CREATED_TIME` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for pdman_up_risk_user_record
-- ----------------------------
DROP TABLE IF EXISTS `pdman_up_risk_user_record`;
CREATE TABLE `pdman_up_risk_user_record`  (
  `id` bigint(0) NOT NULL DEFAULT 0 COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `user_id` bigint(0) NOT NULL COMMENT '用户ID',
  `mobile` varchar(20) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL COMMENT '手机号',
  `black_white` tinyint(0) NOT NULL DEFAULT 0 COMMENT '名单类型 0：未设置，1：黑名单，2：白名单',
  `mark_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '标记人ID',
  `marker` varchar(32) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '' COMMENT '标记人',
  `mark_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '标记时间',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是'
) ENGINE = InnoDB CHARACTER SET = utf8 COLLATE = utf8_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for project
-- ----------------------------
DROP TABLE IF EXISTS `project`;
CREATE TABLE `project`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '项目ID',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `member_pool_id` bigint(0) NOT NULL COMMENT '会员池ID from business id',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID from business id',
  `is_test` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否测试项目 0:否|1:是',
  `project_type` tinyint(0) NOT NULL DEFAULT 1 COMMENT '项目类型 0:未配置|1:购物中心|2:写字楼|3:住宅|4:酒店|5:其他|',
  `out_id` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '外部关联ID',
  `pj_name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '项目名称',
  `pj_name_en` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '项目英文名称',
  `address` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '地址',
  `province_id` bigint(0) DEFAULT NULL COMMENT '省ID',
  `province` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '省',
  `city_id` bigint(0) DEFAULT NULL COMMENT '市ID',
  `city` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '市',
  `districts_id` bigint(0) DEFAULT NULL COMMENT '区ID',
  `districts` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '区',
  `telphone` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '联系电话',
  `logo` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT 'logo',
  `pj_desc` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '简介',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_pjt_gid_pj_name`(`group_id`, `pj_name`) USING BTREE,
  INDEX `idx_pjt_pj_name`(`pj_name`) USING BTREE,
  INDEX `idx_pjt_mpid`(`member_pool_id`) USING BTREE,
  INDEX `idx_pjt_bpid`(`bonus_pool_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '项目' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for project_basic_total_bonus
-- ----------------------------
DROP TABLE IF EXISTS `project_basic_total_bonus`;
CREATE TABLE `project_basic_total_bonus`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `group_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '集团名称',
  `business_pool_id` bigint(0) NOT NULL COMMENT '积分池ID from businesspool id',
  `business_pool_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '积分池名称',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID',
  `project_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '项目名称',
  `user_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '用户ID from user id',
  `member_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '会员id from member id',
  `card_no` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '卡号',
  `mobile` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '手机号',
  `surplus_bonus` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '剩余可用积分',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_pbtb_uid_bpid`(`user_id`, `business_pool_id`) USING BTREE,
  INDEX `idx_pbtb_bpid_pid`(`business_pool_id`, `project_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '用户商场基础可用总积分' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for project_expire_bonus
-- ----------------------------
DROP TABLE IF EXISTS `project_expire_bonus`;
CREATE TABLE `project_expire_bonus`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `group_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '集团名称',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID from businesspool id',
  `bonus_pool_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '积分池名称',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID',
  `project_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '项目名称',
  `user_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '用户ID from user id',
  `member_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '会员id from member id',
  `card_no` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '卡号',
  `mobile` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '手机号',
  `surplus_bonus` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '剩余可用积分',
  `expire_time` datetime(3) DEFAULT NULL COMMENT '积分过期时间',
  `clear_end_time` datetime(3) DEFAULT NULL COMMENT '计算积分截止时间',
  `bonus_clear_rule_id` bigint(0) DEFAULT NULL COMMENT '清零规则ID',
  `bonus_clear_rule_version` bigint(0) DEFAULT NULL COMMENT '清零规则版本',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_peb_uid_bpid`(`user_id`, `bonus_pool_id`) USING BTREE,
  INDEX `idx_peb_bpid_pid_et`(`bonus_pool_id`, `project_id`, `expire_time`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '用户商场基础积分清零表 ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for region
-- ----------------------------
DROP TABLE IF EXISTS `region`;
CREATE TABLE `region`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '' COMMENT '区域名称',
  `parent_id` bigint(0) DEFAULT 0 COMMENT '父节点ID from region id',
  `depth` tinyint(0) DEFAULT 1 COMMENT '层级深度 1:第一层|2:第二层|3:第三层',
  `zip_code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT '' COMMENT '行政编码',
  `version` tinyint(0) DEFAULT 0 COMMENT '版本号',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_region_bs_depth`(`biz_status`, `depth`) USING BTREE,
  INDEX `idx_region_ptid_bs`(`parent_id`, `biz_status`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '区域表（省市区）' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for return_bonus_history
-- ----------------------------
DROP TABLE IF EXISTS `return_bonus_history`;
CREATE TABLE `return_bonus_history`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID from businesspool id',
  `project_id` bigint(0) NOT NULL COMMENT '项目',
  `user_id` bigint(0) NOT NULL COMMENT '用户ID from user id',
  `shop_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '商户ID',
  `shop_name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '商户名称',
  `card_no` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '会员卡号',
  `mobile` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '用户手机号',
  `shop_code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '商户编号',
  `commercial_type_id` int(0) NOT NULL DEFAULT 0 COMMENT '业态ID',
  `commercial_type_name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '\"\"' COMMENT '业态名称',
  `consume_amount` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '消费金额',
  `trade_time` datetime(3) DEFAULT NULL COMMENT '交易时间',
  `return_amount` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '退金额',
  `is_amount_difference` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否已经补差价 0:否|1:是',
  `sync_state` tinyint(0) NOT NULL DEFAULT 0 COMMENT '整单异步处理状态 0:未设置|1:处理中|2:成功|3:失败|',
  `err_msg` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '单据异常提示',
  `order_start_time` datetime(3) DEFAULT NULL COMMENT '退单创建时间',
  `order_finish_time` datetime(3) DEFAULT NULL COMMENT '退单完成时间',
  `trade_id` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '交易ID',
  `trade_serial_no` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '交易流水号',
  `sync_times` int(0) NOT NULL DEFAULT 0 COMMENT '重试执行次数',
  `return_serial_no` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '外部退货单号',
  `channel` tinyint(0) NOT NULL COMMENT '渠道 0:未设置|1:后台|2:开放接口|3:支付宝口碑|4:积分商城|5:天猫云Mall|6:微信商圈|',
  `third_party_id` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '第三方ID',
  `third_party_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '第三方名称',
  `current_return_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '当前退单ID',
  `cons_bonus_history_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '消费积分表关联ID',
  `bonus_sync_state` tinyint(0) NOT NULL DEFAULT 0 COMMENT '积分异步处理状态 0:未设置|1:处理中|2:成功|3:失败|',
  `bonus_err_code` int(0) NOT NULL DEFAULT 0 COMMENT '退积分异常状态码',
  `bonus_err_msg` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '退积分异常提示',
  `comsume_bonus` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '扣除消费积分',
  `real_bonus` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '实际扣除积分',
  `bonus_difference` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '积分差值',
  `bonus_amount_difference` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '积分差价',
  `is_bonus_need_difference` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否需要补差价 0:否|1:是',
  `discard_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '作废状态',
  `discard_time` datetime(3) DEFAULT NULL COMMENT '作废时间',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `member_pool_id` bigint(0) NOT NULL DEFAULT 0 COMMENT 'from businesspool id',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_rbh_gid`(`group_id`, `project_id`) USING BTREE,
  INDEX `idx_rbh_cbhid`(`cons_bonus_history_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '退货退积分记录单' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for return_bonus_rule
-- ----------------------------
DROP TABLE IF EXISTS `return_bonus_rule`;
CREATE TABLE `return_bonus_rule`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `bonus_pool_id` bigint(0) NOT NULL COMMENT '积分池ID',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID',
  `day_limit` int(0) NOT NULL DEFAULT 0 COMMENT '可退积分时间（天）',
  `min_bonus` decimal(32, 2) NOT NULL DEFAULT 0.00 COMMENT '积分下限',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '退货退积分规则' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for risk_bonus_rule
-- ----------------------------
DROP TABLE IF EXISTS `risk_bonus_rule`;
CREATE TABLE `risk_bonus_rule`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `project_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '项目ID',
  `project_name` varchar(32) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '' COMMENT '项目名称',
  `rule_name` varchar(32) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '' COMMENT '规则名称',
  `start_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '规则开始时间',
  `end_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '规则结束时间',
  `rule_type` tinyint(0) NOT NULL DEFAULT 1 COMMENT '规则类型 0：未设置，1：单笔消费金额，2：单笔积分，3：疑似重复积分',
  `is_all_shop` tinyint(0) NOT NULL DEFAULT 1 COMMENT '是否适用全部商户 0：未设置，1：否，2：是',
  `shop_list` json COMMENT '适用商户集合 当不适用全部商户时，此字段配置部分可适用商户',
  `category_list` json COMMENT '适用业态集合',
  `abnormal_value` decimal(32, 2) DEFAULT NULL COMMENT '异常阀值 金额阀值或积分阀值',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_rbr_gid`(`group_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8 COLLATE = utf8_general_ci COMMENT = '异常积分规则 ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for risk_setting
-- ----------------------------
DROP TABLE IF EXISTS `risk_setting`;
CREATE TABLE `risk_setting`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `bonus_limit_setting` tinyint(0) DEFAULT NULL COMMENT '超上限积分处理方式 0：未配置，1：消费积0分 其他驳回，2：进超上限审核列表',
  `black_rule_list` json COMMENT '黑名单限制规则 0：未设置，1：开卡，2：增加积分（消费），3：增加积分（其他），4：使用积分',
  `black_refuse_rule_list` json COMMENT '黑名单用户直接驳回规则 0：未设置，1：异常积分规则，2：积分上限规则',
  `white_rule_list` json COMMENT '白名单不受限规则 0：未设置，1：异常积分规则，2：积分上限 规则，3：异常用户规则',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_risk_setting_gid`(`group_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8 COLLATE = utf8_general_ci COMMENT = '风控基础设置 风控基础设置，只跟集团层关联' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for risk_user_audit_history
-- ----------------------------
DROP TABLE IF EXISTS `risk_user_audit_history`;
CREATE TABLE `risk_user_audit_history`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID',
  `project_name` varchar(32) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '' COMMENT '项目名称',
  `user_id` bigint(0) NOT NULL COMMENT '用户ID',
  `mobile` varchar(20) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL COMMENT '手机号',
  `risk_type` tinyint(0) NOT NULL DEFAULT 0 COMMENT '标记类型 0：未设置，1：异常用户风控，2：IMS系统判定，3：其他',
  `risk_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '标记时间',
  `risk_reason` varchar(1024) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '' COMMENT '标记原因',
  `risk_consume_list` json COMMENT '异常行为信息',
  `process_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '处理状态 0：未设置，1：待处理，2：已处理',
  `process_result` tinyint(0) NOT NULL DEFAULT 0 COMMENT '处理结果 0：未设置，1：暂不处置，2：标记为白名单，3：标记为黑名单',
  `processor_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '处理人ID',
  `processor` varchar(32) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '' COMMENT '处理人',
  `process_time` datetime(3) DEFAULT NULL COMMENT '处理时间',
  `process_remark` varchar(1024) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '' COMMENT '处理备注',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_ruah_mobile`(`mobile`) USING BTREE,
  INDEX `idx_ruah_gid_pid_ps`(`group_id`, `project_id`, `process_status`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8 COLLATE = utf8_general_ci COMMENT = '异常用户审核历史 ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for risk_user_history
-- ----------------------------
DROP TABLE IF EXISTS `risk_user_history`;
CREATE TABLE `risk_user_history`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `project_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '项目ID',
  `user_id` bigint(0) NOT NULL COMMENT '用户ID',
  `operate_type` tinyint(0) NOT NULL DEFAULT 0 COMMENT '操作类型 0：未设置，1：标记为黑名单，2：标记为白名单，3：移出黑名单，4：移出白名单',
  `operate_remark` varchar(1024) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '' COMMENT '操作备注',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_ruh_uid`(`user_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8 COLLATE = utf8_general_ci COMMENT = '用户黑白名单标记历史 ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for risk_user_record
-- ----------------------------
DROP TABLE IF EXISTS `risk_user_record`;
CREATE TABLE `risk_user_record`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `project_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '项目ID',
  `user_id` bigint(0) NOT NULL COMMENT '用户ID',
  `mobile` varchar(20) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL COMMENT '手机号',
  `black_white` tinyint(0) NOT NULL DEFAULT 0 COMMENT '名单类型 0：未设置，1：黑名单，2：白名单',
  `mark_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '标记人ID',
  `marker` varchar(32) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '' COMMENT '标记人',
  `mark_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '标记时间',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_rur_gid_uid`(`group_id`, `user_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8 COLLATE = utf8_general_ci COMMENT = '用户黑白名单记录 ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for shedlock
-- ----------------------------
DROP TABLE IF EXISTS `shedlock`;
CREATE TABLE `shedlock`  (
  `name` varchar(64) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL,
  `lock_until` timestamp(3) NOT NULL,
  `locked_at` timestamp(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3),
  `locked_by` varchar(255) CHARACTER SET utf8 COLLATE utf8_general_ci NOT NULL,
  PRIMARY KEY (`name`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8 COLLATE = utf8_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for shop
-- ----------------------------
DROP TABLE IF EXISTS `shop`;
CREATE TABLE `shop`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID',
  `name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '名称',
  `secondary_name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '\"\"' COMMENT '补充名称',
  `search_num` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '快速查询号',
  `pinyin` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '\"\"' COMMENT '拼音',
  `shop_code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '商家编号',
  `commercial_type_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '业态ID 一级',
  `commercial_type_name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '\"\"' COMMENT '业态名称 一级',
  `sub_commercial_type_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '业态ID 二级',
  `sub_commercial_type_name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '\"\"' COMMENT '业态名称 二级',
  `shop_type` tinyint(0) NOT NULL DEFAULT 0 COMMENT '商户类型',
  `shop_mode` tinyint(0) NOT NULL DEFAULT 0 COMMENT '商户模式',
  `logo` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT 'Logo',
  `photo` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '商户、品牌宣传图片(头图)',
  `tel_phone_list` json NOT NULL COMMENT '商户电话列表',
  `biz_desc` text CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci,
  `weight` int(0) NOT NULL DEFAULT 0 COMMENT '排序字段、权重',
  `address` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '地址',
  `third_shop_id` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '外部系统商户ID',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `import_id` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '导数据ID',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_shop_pid_sctid`(`project_id`, `sub_commercial_type_id`) USING BTREE,
  INDEX `idx_shop_sn`(`search_num`) USING BTREE,
  INDEX `idx_shop_tsid`(`third_shop_id`) USING BTREE,
  INDEX `idx_shop_name`(`name`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '商户' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for sms_code
-- ----------------------------
DROP TABLE IF EXISTS `sms_code`;
CREATE TABLE `sms_code`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '集团ID',
  `project_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '项目ID',
  `mobile` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '手机号',
  `code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '验证码',
  `content` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '短信内容',
  `send_result` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '发送结果',
  `sms_type` tinyint(0) NOT NULL DEFAULT 0 COMMENT '验证码类型 0-未设置，1-注册，2-登录，3-忘记密码，4-修改密码，5-绑定手机，6-积分兑换，7-更换手机号',
  `expired_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '过期时间',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_sc_gid_mobile_st_code`(`group_id`, `mobile`, `sms_type`, `code`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = ' ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for sms_sender_config
-- ----------------------------
DROP TABLE IF EXISTS `sms_sender_config`;
CREATE TABLE `sms_sender_config`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '集团ID',
  `project_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '项目ID from project id',
  `sms_channel` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '短信通道',
  `sender_class` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '短信发送类的类名',
  `config_items` json NOT NULL COMMENT '组织名称',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '短信发送配置 ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for tags
-- ----------------------------
DROP TABLE IF EXISTS `tags`;
CREATE TABLE `tags`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID from project id',
  `name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '标签名称',
  `tag_desc` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '标签描述',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '项目标签' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for unique_biz_key
-- ----------------------------
DROP TABLE IF EXISTS `unique_biz_key`;
CREATE TABLE `unique_biz_key`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `biz_key` varchar(200) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '集团ID',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  UNIQUE INDEX `idx_biz_key`(`biz_key`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '唯一索引' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for user
-- ----------------------------
DROP TABLE IF EXISTS `user`;
CREATE TABLE `user`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `project_id` bigint(0) NOT NULL COMMENT '项目',
  `mobile` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '手机号',
  `nick_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '昵称',
  `avatar` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '头像',
  `black_or_white` tinyint(0) NOT NULL DEFAULT 0 COMMENT '黑白名单',
  `data_source` bigint(0) NOT NULL COMMENT '数据来源 from datadic biz_enum_value',
  `business_source_id` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '业务ID',
  `business_source_data` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '业务参数',
  `origin_system` bigint(0) NOT NULL DEFAULT 1 COMMENT '来源系统',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `import_id` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '导数据ID',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_user_gid_mobile`(`group_id`, `mobile`) USING BTREE,
  INDEX `idx_user_mobile`(`mobile`) USING BTREE,
  INDEX `idx_user_gid_id`(`group_id`, `id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '用户' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for user_active
-- ----------------------------
DROP TABLE IF EXISTS `user_active`;
CREATE TABLE `user_active`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `user_id` bigint(0) NOT NULL COMMENT '用户ID from user id',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `project_id` bigint(0) NOT NULL COMMENT '激活项目ID from project id',
  `active_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '激活时间',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_ua_uid_gid_pid`(`user_id`, `group_id`, `project_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '用户激活记录' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for user_behavior
-- ----------------------------
DROP TABLE IF EXISTS `user_behavior`;
CREATE TABLE `user_behavior`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `ip` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT 'ip',
  `user_agent` varchar(1000) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT 'User-Agent',
  `extended_info` varchar(1000) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '扩展信息',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '用户行为追踪头' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for user_info
-- ----------------------------
DROP TABLE IF EXISTS `user_info`;
CREATE TABLE `user_info`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `user_id` bigint(0) NOT NULL COMMENT '用户ID from user id',
  `user_name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '\"\"' COMMENT '姓名',
  `gender` tinyint(0) NOT NULL DEFAULT 0 COMMENT '性别 0:未配置|1:男|2:女|',
  `age` int(0) NOT NULL DEFAULT 0 COMMENT '年龄',
  `birthday` date DEFAULT NULL COMMENT '生日',
  `id_num` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '身份证号',
  `email` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '\"\"' COMMENT '邮箱',
  `education` tinyint(0) NOT NULL DEFAULT 0 COMMENT '学历 0:未配置|1:初中|2:高中|3:专科|4:本科|5:研究生|6:博士|7:保密|',
  `marital` tinyint(0) NOT NULL DEFAULT 0 COMMENT '婚姻状况 0:未配置|1:未婚|2:已婚|3:保密|',
  `has_children` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否有子女 0:未配置|1:否|2:是|3:保密|',
  `children_count` int(0) NOT NULL DEFAULT 0 COMMENT '子女个数',
  `province_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '省ID',
  `province` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '省',
  `city_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '市ID',
  `city` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '市',
  `districts_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '区ID',
  `districts` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '区',
  `address` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '详细地址',
  `business` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '职业',
  `income` tinyint(0) NOT NULL DEFAULT 0 COMMENT '收入 0:未配置|1:3000以下|2:3000-5000|3:5000-8000|4:8000-15000|5:15000-20000|6:25000以上|7:保密',
  `conveyance` tinyint(0) NOT NULL DEFAULT 0 COMMENT '交通工具 0:未配置|1:地铁|2:公交|3:自驾|4:骑行|5:步行|',
  `wechat` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '微信号',
  `reference` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '推荐人',
  `invite_code` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '授权码',
  `hobby_list` json COMMENT '业务爱好',
  `third_card_no` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '第三方卡号',
  `is_postal` tinyint(0) NOT NULL DEFAULT 1 COMMENT '是否接受邮递 0:否|1:是',
  `car_no` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '车牌号',
  `credentials_type` tinyint(0) NOT NULL DEFAULT 0 COMMENT '证件类型 0:未配置|1:身份证|2:军官证|3:护照|4:港澳居民通行证|5:台湾居民通行证|6:其他',
  `credentials` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '证件号',
  `child_birthday1` date DEFAULT NULL COMMENT '子女生日1',
  `child_birthday2` date DEFAULT NULL COMMENT '子女生日2',
  `child_birthday3` date DEFAULT NULL COMMENT '子女生日3',
  `focus_info_list` json COMMENT '关注信息',
  `accept_info_type_list` json COMMENT '接受信息方式',
  `shopping_interest_list` json COMMENT '购物喜好',
  `active_interest_list` json COMMENT '活动喜好',
  `remark1` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注1',
  `remark2` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注2',
  `remark3` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注3',
  `remark4` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注4',
  `remark5` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注5',
  `remark6` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注6',
  `remark7` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注7',
  `remark8` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注8',
  `remark9` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注9',
  `remark10` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注10',
  `remark11` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注11',
  `remark12` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注12',
  `remark13` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注13',
  `remark14` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注14',
  `remark15` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注15',
  `remark16` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注16',
  `remark17` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注17',
  `remark18` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注18',
  `remark19` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注19',
  `remark20` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注20',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_ui_uid`(`user_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '用户资料' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for user_info_field_setting
-- ----------------------------
DROP TABLE IF EXISTS `user_info_field_setting`;
CREATE TABLE `user_info_field_setting`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `code_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '字段代码名称',
  `display_name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '字段显示名称',
  `icon` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '图标',
  `field_type` tinyint(0) NOT NULL COMMENT '字段类型 1: \"文本类\",  2: \"文本类（多行）\",  3: \"数字类\",  4: \"车牌类\",  5: \"单选类\",  6: \"多选类\",  7: \"日期类\",  8: \"图片类\",  9: \"省市区\",  10: \"多级下拉选择\", 11：\"证件类\"',
  `field_content` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '字段内容',
  `is_display` tinyint(0) NOT NULL DEFAULT 1 COMMENT '是否在C端显示 0:否|1:是',
  `is_required` tinyint(0) NOT NULL COMMENT '是否必填 0:否|1:是',
  `is_modified` tinyint(0) NOT NULL DEFAULT 1 COMMENT '是否可修改 0:否|1:是',
  `has_default_value` tinyint(0) DEFAULT NULL COMMENT '是否有默认值 0:否|1:是',
  `default_value` varchar(3072) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '默认值',
  `minLength` tinyint(0) DEFAULT NULL COMMENT '字段最小长度',
  `maxLength` tinyint(0) DEFAULT NULL COMMENT '字段最大长度',
  `placeHolder` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '输入提示',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '用户资料字段配置 ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for user_logout_history
-- ----------------------------
DROP TABLE IF EXISTS `user_logout_history`;
CREATE TABLE `user_logout_history`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID from project id',
  `user_id` bigint(0) NOT NULL COMMENT '项目ID from project id',
  `mobile` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '手机号',
  `logout_type` int(0) NOT NULL DEFAULT 0 COMMENT '注销类型',
  `logout_way` int(0) NOT NULL DEFAULT 0 COMMENT '注销方式',
  `remark` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '备注',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '用户登出历史表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for user_pre_clear_bonus_collect
-- ----------------------------
DROP TABLE IF EXISTS `user_pre_clear_bonus_collect`;
CREATE TABLE `user_pre_clear_bonus_collect`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `report_id` bigint(0) NOT NULL COMMENT '导出报表ID',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID',
  `user_name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '姓名',
  `user_id` bigint(0) NOT NULL COMMENT '用户ID from user id',
  `mobile` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL COMMENT '手机号',
  `bonus_pool_total_bonus` decimal(32, 2) DEFAULT NULL COMMENT '积分池剩余可用总积分',
  `project_total_bonus` decimal(32, 2) DEFAULT NULL COMMENT '本商场剩余可用总积分',
  `bonus_pool_clear_bonus` decimal(32, 2) DEFAULT NULL COMMENT '积分池截止日期前要清零积分',
  `project_clear_bonus` decimal(32, 2) DEFAULT NULL COMMENT '本商场截止日期前要清零积分',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_upcbc_report_id`(`report_id`) USING BTREE,
  INDEX `idx_upcbc_mobile`(`mobile`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '用户预清理积分计算报表 ' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for user_sns_info
-- ----------------------------
DROP TABLE IF EXISTS `user_sns_info`;
CREATE TABLE `user_sns_info`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID from project id',
  `user_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '用户id from user id',
  `union_id` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '平台统一ID',
  `open_id` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci DEFAULT NULL COMMENT '平台公账号ID',
  `sns_enum` tinyint(0) DEFAULT NULL COMMENT 'SNS类别 from data_dic biz_enum_value',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_usi_pid_uid_oid`(`project_id`, `user_id`, `open_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '用户与openid关联表' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for user_tag
-- ----------------------------
DROP TABLE IF EXISTS `user_tag`;
CREATE TABLE `user_tag`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
  `project_id` bigint(0) NOT NULL COMMENT '项目ID from project id',
  `user_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '用户ID from user id',
  `tags` json NOT NULL COMMENT '用户标签',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  `biz_log_trace_id` varchar(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_utag_pid_uid`(`project_id`, `user_id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '用户标签' ROW_FORMAT = Dynamic;


SET FOREIGN_KEY_CHECKS = 1;
