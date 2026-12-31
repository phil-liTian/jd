-- 时间：2023-01-09
-- 内容：新建【消费积分需区分基础和活动积分】功能所需要的字段 补充：增加字段长度限制
ALTER TABLE `bonus_activity_rule` ADD COLUMN `additional_give_bonus_max` decimal(10,0) not null DEFAULT 0 COMMENT '每人额外赠送积分最大值';
ALTER TABLE `consume_user_activity_period` ADD COLUMN `user_additional_bonus` decimal(10,0) not null DEFAULT 0 COMMENT '用户额外获得积分累加';
ALTER TABLE `bonus_rule_setting` ADD COLUMN `activity_rules_version` tinyint not null DEFAULT 1 COMMENT '活动规则版本，1：代表老规则，2：代表新规则';

-- 时间：2023-02-07
-- 内容：优化consume接口
create index idx_consume_trade_no on consume(trade_no);
drop index idx_consume_pid_sid_tno on consume;

-- 时间：2023-02-13
-- 内容：退货退积分修改【交易流水号】长度至64
alter table return_bonus_history modify trade_serial_no VARCHAR(64) not null default '' comment '交易流水号';

-- 时间：2023-02-22
-- 内容：添加索引（张政平提供）
ALTER TABLE bonus_activity_rule_history  ADD INDEX idx_barh_userid(user_id);
ALTER TABLE user_pre_clear_bonus_collect  ADD INDEX idx_upcbc_userid(user_id);
ALTER TABLE bonus_rule_history  ADD INDEX idx_brh_userid(user_id);
ALTER TABLE active_bonus_rule_history  ADD INDEX idx_abrh_userid(user_id);
ALTER TABLE consume_pay  ADD INDEX idx_consumepay_userid(user_id);
ALTER TABLE consume_promotion  ADD INDEX idx_consumepro_userid(user_id);

-- 时间：2023-03-02
-- 内容：新增用户外部编号，与用户中心关联
ALTER TABLE `user` ADD COLUMN `ref_id` VARCHAR(32) not null DEFAULT '' COMMENT '外部编号，与用户中心关联';

-- 时间：2023-03-08
-- 内容：用户ref_id字段创建索引
CREATE INDEX idx_user_refid on user(ref_id);

-- 时间：2023-03-08
-- 内容：crm2.0迁移到crm3.0特有字段（张政平提供）
ALTER TABLE `member_pre_de`  ADD COLUMN `import_id` varchar(64) DEFAULT '' COMMENT '导数据业务ID';

-- 时间：2023-04-03
-- 内容：创建降级白名单功能需要的表、字段及索引
CREATE TABLE `grade_white_list`  (
`id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
`group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
`member_pool_id` bigint(0) NOT NULL COMMENT '会员池ID',
`user_id` bigint(0) NOT NULL COMMENT '用户ID from user id',
`member_id` bigint(0) NOT NULL COMMENT '会员ID from member id',
`creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
`creater` varchar(32) NOT NULL DEFAULT '' COMMENT '创建人',
`create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
`updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
`updater` varchar(32) NOT NULL DEFAULT '' COMMENT '更新人',
`update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
`biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除',
`is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
`biz_log_trace_id` varchar(36) NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
PRIMARY KEY (`id`) USING BTREE,	
INDEX `idx_gwhitel_gid_mpid_id`(`group_id`, `member_pool_id`,`id`) USING BTREE,
INDEX `idx_gwhitel_update_time`(`update_time`) USING BTREE,
INDEX `idx_gwhitel_member_id`(`member_id`) USING BTREE,
INDEX `idx_gwhitel_user_id`(`user_id`) USING BTREE  
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '降级白名单' ROW_FORMAT = Dynamic;


CREATE TABLE `grade_white_list_operationlog`  (
`id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
`group_id` bigint(0) NOT NULL COMMENT '集团ID from group id',
`member_pool_id` bigint(0) NOT NULL COMMENT '会员池ID',
`user_id` bigint(0) NOT NULL COMMENT '用户ID from user id',
`member_id` bigint(0) NOT NULL COMMENT '会员ID from member id',
`creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
`creater` varchar(32) NOT NULL DEFAULT '' COMMENT '创建人',
`create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
`updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
`updater` varchar(32) NOT NULL DEFAULT '' COMMENT '更新人',
`update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
`biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除',
`is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
`biz_log_trace_id` varchar(36) NOT NULL DEFAULT '0' COMMENT '业务日志追踪Id',
PRIMARY KEY (`id`) USING BTREE,
INDEX `idx_gwlot_gid_mpid_id`(`group_id`, `member_pool_id`,`id`) USING BTREE,
INDEX `idx_gwlot_update_time`(`update_time`) USING BTREE,
INDEX `idx_gwlot_member_id`(`member_id`) USING BTREE,
INDEX `idx_gwlot_user_id`(`user_id`) USING BTREE 
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '降级白名单' ROW_FORMAT = Dynamic;

create index idx_mpd_memberid on member_pre_de(member_id);
create unique index uniq_mpd_mpid_memberid on grade_white_list(member_pool_id,member_id);
ALTER TABLE `member_pool_config` ADD COLUMN `is_grade_white_list` tinyint not null DEFAULT 0 COMMENT '是否开启降级白名单：0:否|1:是';

-- 时间：2023-04-03
-- 内容：积分结算单-新建索引
create index idx_bpid_createtime on bonus_history_user(bonus_pool_id,create_time);
alter table export_task add ref_id bigint not null default 0 comment '关联mp下载中心Id';

-- 时间：2023-04-10
-- 内容：初始化销控页面配置表、初始化基础数据
CREATE TABLE `maint_page_config`  (
  `id` bigint(0) NOT NULL AUTO_INCREMENT COMMENT '主键',
  `page_route` varchar(128) NOT NULL COMMENT '页面路由',
  `prod_code` varchar(16) NOT NULL COMMENT '锁控产品Code',
  `order` tinyint(0) NOT NULL DEFAULT 0 COMMENT '优先级，数字越大优先级越高',
  `creater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `creater` varchar(32) NOT NULL DEFAULT '' COMMENT '创建人',
  `create_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) COMMENT '创建时间',
  `updater_id` bigint(0) NOT NULL DEFAULT 0 COMMENT '更新人ID',
  `updater` varchar(32) NOT NULL DEFAULT '' COMMENT '更新人',
  `update_time` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3) COMMENT '更新时间',
  `biz_status` tinyint(0) NOT NULL DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除',
  `is_delete` tinyint(0) NOT NULL DEFAULT 0 COMMENT '是否删除 0:否|1:是',
  PRIMARY KEY (`id`) USING BTREE,
  INDEX `idx_mpc_pageroute`(`page_route`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci COMMENT = '销控页面配置' ROW_FORMAT = Dynamic;

insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/organization/groupmanage","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/user/memberlist","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/user/memberdetail","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/user/detail","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/user/memberdemotion","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/user/userpoint","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/user/levelchangelog","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/user/pointchangelog","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/user/custompointlog","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/user/refundlog","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/memberpool/list","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/memberpool/manage","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/pointpool/list","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/pointpool/manage","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/groupriskcontrol/list","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/point/abnormalproject","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/groupriskcontrol/abuser","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/groupriskcontrol/riskrules","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/groupriskcontrol/speciallist","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/report/overview","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/report/pointpreclearing/list","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/report/bonusstatement","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/export/list","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/export/detail","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/message/group/smscodelist","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/oplog/list","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/oplog/difflist","XTCRM3.0",0);

insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/member/log","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/user/projectmemberdemotion","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/point/consumeloglist","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/point/changeloglist","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/member/rules","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/pointpool/projectmanage","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/pointrule/consumepointrules","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/pointrule/consumepointruleedit","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/pointrule/pointactivityrules","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/pointrule/pointactivityruleedit","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/projectriskcontrol/list","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/point/abnormallist","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/projectriskcontrol/abuser","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/projectriskcontrol/riskrules","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/projectriskcontrol/speciallist","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/report/project/overview","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/report/project/userpreclearbonus/list","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/report/project/bonusstatement","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/export/project/list","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/export/project/detail","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/oplog/project/list","XTCRM3.0",0);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/oplog/project/difflist","XTCRM3.0",0);

insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/member/log","XMCRM3.0",9);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/user/projectmemberdemotion","XMCRM3.0",9);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/point/consumeloglist","XMCRM3.0",9);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/point/changeloglist","XMCRM3.0",9);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/member/rules","XMCRM3.0",9);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/pointpool/projectmanage","XMCRM3.0",9);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/pointrule/consumepointrules","XMCRM3.0",9);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/pointrule/consumepointruleedit","XMCRM3.0",9);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/pointrule/pointactivityrules","XMCRM3.0",9);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/pointrule/pointactivityruleedit","XMCRM3.0",9);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/projectriskcontrol/list","XMCRM3.0",9);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/point/abnormallist","XMCRM3.0",9);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/projectriskcontrol/abuser","XMCRM3.0",9);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/projectriskcontrol/riskrules","XMCRM3.0",9);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/projectriskcontrol/speciallist","XMCRM3.0",9);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/report/project/overview","XMCRM3.0",9);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/report/project/userpreclearbonus/list","XMCRM3.0",9);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/report/project/bonusstatement","XMCRM3.0",9);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/export/project/list","XMCRM3.0",9);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/export/project/detail","XMCRM3.0",9);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/oplog/project/list","XMCRM3.0",9);
insert into maint_page_config(`page_route`,`prod_code`,`order`) value("/oplog/project/difflist","XMCRM3.0",9);

