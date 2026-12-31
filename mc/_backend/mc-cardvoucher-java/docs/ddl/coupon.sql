-- ============================================================
-- mc-cardvoucher MySQL DDL — Database: Coupon
-- 对应 MongoDB Coupon 库
-- 生成日期: 2026-07-30
-- 字段名保持 MongoDB PascalCase 命名
-- 主键: ASSIGN_UUID → VARCHAR(64); AUTO → BIGINT AUTO_INCREMENT
-- 复杂字段(List/Map/Object) → JSON 列
-- ============================================================

CREATE DATABASE IF NOT EXISTS `Coupon` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE `Coupon`;

-- ------------------------------------------------------------
-- AuditRuleRecord (券模板审核记录表)
-- Mongo: Coupon.AuditRuleRecord
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `AuditRuleRecord` (
  `id`            VARCHAR(64)  NOT NULL COMMENT '主键(ASSIGN_UUID)',
  `RuleID`        BIGINT       NOT NULL DEFAULT 0 COMMENT '券模板ID',
  `MallID`        BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃)',
  `ShopID`        BIGINT       NOT NULL DEFAULT 0 COMMENT '商户ID(已废弃)',
  `ResultStatus`  INT          NOT NULL DEFAULT 0 COMMENT '审核结果 ActiveStatus',
  `Opinion`       TEXT         NULL COMMENT '审核意见',
  `IsProcessed`   TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否已处理',
  `CreateID`      BIGINT       NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `CreateName`    VARCHAR(255) NULL COMMENT '创建人名',
  `CreateTime`    DATETIME     NULL COMMENT '创建时间',
  `UpdateID`      BIGINT       NOT NULL DEFAULT 0 COMMENT '修改人ID',
  `UpdateName`    VARCHAR(255) NULL COMMENT '修改人名',
  `UpdateTime`    DATETIME     NULL COMMENT '修改时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='券模板审核记录表';

CREATE INDEX `idx_ruleid` ON `AuditRuleRecord` (`RuleID`);

-- ------------------------------------------------------------
-- RuleAuditModifyRecord (券模板审核更正记录表)
-- Mongo: Coupon.RuleAuditModifyRecord
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `RuleAuditModifyRecord` (
  `id`              VARCHAR(64)  NOT NULL COMMENT '主键(ASSIGN_UUID)',
  `AuditRecordID`   VARCHAR(64)  NULL COMMENT '审核记录ID',
  `RuleID`          BIGINT       NOT NULL DEFAULT 0 COMMENT '券模板ID',
  `RuleInfo`        JSON         NULL COMMENT '券模板信息(JSON)',
  `CreateTime`      DATETIME     NULL COMMENT '创建时间',
  `UpdateTime`      DATETIME     NULL COMMENT '修改时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='券模板审核更正记录表';

CREATE INDEX `idx_auditrecordid` ON `RuleAuditModifyRecord` (`AuditRecordID`);
CREATE INDEX `idx_ruleid` ON `RuleAuditModifyRecord` (`RuleID`);

-- ------------------------------------------------------------
-- CouponConfig (卡券系统配置)
-- Mongo: Coupon.CouponConfig
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `CouponConfig` (
  `id`                   VARCHAR(64)  NOT NULL COMMENT '主键(ASSIGN_UUID)',
  `MallID`               BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃)',
  `NodeID`               BIGINT       NOT NULL DEFAULT 0 COMMENT '组织架构节点ID',
  `IsWXCoupon`           TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否启用微信券体系(已废弃)',
  `IsWXAPN`              TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否强制关注微信公众号(已废弃)',
  `IsVerifyPhone`        TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否需要校验使用者手机',
  `IsAllowCancelRecord`  TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否允许撤销核销',
  `AllowRevokeHours`     INT          NOT NULL DEFAULT 0 COMMENT '核销后多少小时内能撤销(默认24)',
  `AllowRevokeCount`     INT          NOT NULL DEFAULT 0 COMMENT '允许撤销核销次数(0无上限)',
  `LongDayQRCode`        INT          NOT NULL DEFAULT 0 COMMENT '长效二维码(已废弃)',
  `TypeList`             JSON         NULL COMMENT '口令核销开启的券类型集合',
  `CouponSysType`        INT          NOT NULL DEFAULT 0 COMMENT '第三方卡券类型(已废弃)',
  `IsAuditShopRule`      TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否需要审核商户券(已废弃)',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='卡券系统配置';

-- ------------------------------------------------------------
-- PutInChannel (投放渠道实体)
-- Mongo: Coupon.PutInChannel
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `PutInChannel` (
  `id`               BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `ChannelNo`        VARCHAR(64)  NULL COMMENT '渠道编号',
  `Name`             VARCHAR(255) NULL COMMENT '渠道名称',
  `ChannelEnumValue` INT          NOT NULL DEFAULT 0 COMMENT '枚举渠道值',
  `ChannelType`      INT          NOT NULL DEFAULT 0 COMMENT '渠道类型',
  `MallIDList`       JSON         NULL COMMENT '商场ID集合(已废弃)',
  `NodeIDList`       JSON         NULL COMMENT '组织架构节点ID集合',
  `Desc`             TEXT         NULL COMMENT '描述',
  `CreateID`         BIGINT       NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `CreateName`       VARCHAR(255) NULL COMMENT '创建人名称',
  `CreateTime`       DATETIME     NULL COMMENT '创建时间',
  `UpdateID`         BIGINT       NOT NULL DEFAULT 0 COMMENT '最后修改人ID',
  `UpdateName`       VARCHAR(255) NULL COMMENT '最后修改人名称',
  `UpdateTime`       DATETIME     NULL COMMENT '最后修改时间',
  `State`            INT          NOT NULL DEFAULT 0 COMMENT '状态',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='投放渠道实体';

-- 数据初始化：券码导出发券业务渠道。
-- 发券接口按 changeChannel(ChannelEnumValue) 换取 PICID（PutInChannelRepository.getByChannelEnumValue，仅按 ChannelEnumValue 匹配），
-- 缺此行会报「非法的业务渠道」。ChannelType=1(Standard 标准业务)，State=3(Normal 正常)。
-- ChannelEnumValue=79 对应 CouponChangeChannelV2.CouponCodeExport(券码导出)。
-- 无 ChannelEnumValue 唯一索引，故用 WHERE NOT EXISTS 保证幂等。
INSERT INTO `PutInChannel` (`ChannelNo`, `Name`, `ChannelEnumValue`, `ChannelType`, `State`, `CreateTime`)
SELECT 'CouponCodeExport', '券码导出', 79, 1, 3, NOW()
WHERE NOT EXISTS (SELECT 1 FROM `PutInChannel` WHERE `ChannelEnumValue` = 79);

-- ------------------------------------------------------------
-- PutInCouponManage (投放券管理实体)
-- Mongo: Coupon.PutInCouponManage
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `PutInCouponManage` (
  `id`                       BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `CVRID`                    BIGINT       NOT NULL DEFAULT 0 COMMENT '卡券规则ID',
  `CouponCenterRuleID`       BIGINT       NOT NULL DEFAULT 0 COMMENT '券中心卡券规则ID',
  `Type`                     INT          NOT NULL DEFAULT 0 COMMENT '卡券类型',
  `NodeID`                   BIGINT       NOT NULL DEFAULT 0 COMMENT '投放节点ID',
  `MallID`                   BIGINT       NOT NULL DEFAULT 0 COMMENT '已废弃',
  `MallName`                 VARCHAR(255) NULL COMMENT '已废弃',
  `PICID`                    BIGINT       NOT NULL DEFAULT 0 COMMENT '投放渠道ID',
  `PutInChannelNo`           VARCHAR(128) NULL COMMENT '投放渠道编号',
  `PutInChannelName`         VARCHAR(255) NULL COMMENT '投放渠道名称',
  `StoreCount`               INT          NOT NULL DEFAULT 0 COMMENT '已废弃',
  `StoreOverGount`           INT          NOT NULL DEFAULT 0 COMMENT '已废弃',
  `CancelCount`              INT          NOT NULL DEFAULT 0 COMMENT '已废弃',
  `ThirdPartyID`             VARCHAR(128) NULL COMMENT '第三方ID',
  `ThirdPartyName`           VARCHAR(255) NULL COMMENT '第三方名称',
  `TPIID`                    VARCHAR(128) NULL COMMENT '第三方ID子项ID',
  `EPMaxGet`                 INT          NOT NULL DEFAULT 0 COMMENT '每人最多领取数量',
  `IsEPMaxGetInfinite`       TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否每人无限领取',
  `EDMaxGet`                 INT          NOT NULL DEFAULT 0 COMMENT '每日最多领取数量',
  `IsEDMaxGetInfinite`       TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否每日无限领取',
  `EPEDMaxGet`               INT          NOT NULL DEFAULT 0 COMMENT '每人每日最多领取数量',
  `IsEPEDMaxGetInfinite`     TINYINT(1)   NULL COMMENT '是否每人每日无限领取',
  `PlatformType`             INT          NOT NULL DEFAULT 0 COMMENT '券平台类别',
  `GroupID`                  BIGINT       NOT NULL DEFAULT 0 COMMENT '已废弃',
  `GroupRuleID`              BIGINT       NOT NULL DEFAULT 0 COMMENT '已废弃',
  `LevelType`                INT          NOT NULL DEFAULT 0 COMMENT '已废弃',
  `CreateLevelType`          INT          NOT NULL DEFAULT 0 COMMENT '已废弃',
  `PutInLevelType`           INT          NOT NULL DEFAULT 0 COMMENT '已废弃',
  `ShopID`                   BIGINT       NOT NULL DEFAULT 0 COMMENT '已废弃',
  `ShopRuleID`               BIGINT       NOT NULL DEFAULT 0 COMMENT '已废弃',
  `CreateID`                 BIGINT       NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `CreateName`               VARCHAR(255) NULL COMMENT '创建人名称',
  `CreateTime`               DATETIME     NULL COMMENT '创建时间',
  `UpdateID`                 BIGINT       NOT NULL DEFAULT 0 COMMENT '最后修改人ID',
  `UpdateName`               VARCHAR(255) NULL COMMENT '最后修改人名称',
  `UpdateTime`               DATETIME     NULL COMMENT '最后修改时间',
  `State`                    INT          NOT NULL DEFAULT 0 COMMENT '状态',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='投放券管理实体';
CREATE INDEX `idx_cvrid` ON `PutInCouponManage` (`CVRID`);
CREATE INDEX `idx_nodeid` ON `PutInCouponManage` (`NodeID`);
CREATE INDEX `idx_state_id` ON `PutInCouponManage` (`State`, `id`);

-- ------------------------------------------------------------
-- SwitchConfig (开关配置表)
-- Mongo: Coupon.SwitchConfig
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `SwitchConfig` (
  `id`          BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `TypeName`    VARCHAR(255) NULL COMMENT '开关名',
  `SwitchState` VARCHAR(64)  NULL COMMENT '开关状态',
  `Desc`        TEXT         NULL COMMENT '描述',
  `CreateTime`  DATETIME     NULL COMMENT '创建时间',
  `UpdateTime`  DATETIME     NULL COMMENT '修改时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='开关配置表';

-- ------------------------------------------------------------
-- SystemConfig (系统相关配置)
-- 无对应MongoDB集合，新建表
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `SystemConfig` (
  `id`           VARCHAR(64)  NOT NULL COMMENT '主键(ASSIGN_UUID)',
  `SystemID`     BIGINT       NOT NULL DEFAULT 0 COMMENT '系统ID',
  `ConfigKey`    VARCHAR(255) NULL COMMENT '配置Key',
  `ConfigValue`  TEXT         NULL COMMENT '配置Value',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='系统相关配置';

-- ------------------------------------------------------------
-- UseChannel (核销渠道)
-- Mongo: Coupon.UseChannel
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `UseChannel` (
  `id`               BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `Name`             VARCHAR(255) NULL COMMENT '渠道名称',
  `ChannelEnumValue` INT          NOT NULL DEFAULT 0 COMMENT '枚举渠道值',
  `ChannelType`      INT          NOT NULL DEFAULT 0 COMMENT '渠道类型',
  `MallIDList`       JSON         NULL COMMENT '商场ID集合(已废弃)',
  `NodeIDList`       JSON         NULL COMMENT '组织架构节点ID集合',
  `Desc`             TEXT         NULL COMMENT '描述',
  `CreateID`         BIGINT       NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `CreateName`       VARCHAR(255) NULL COMMENT '创建人名称',
  `CreateTime`       DATETIME     NULL COMMENT '创建时间',
  `UpdateID`         BIGINT       NOT NULL DEFAULT 0 COMMENT '最后修改人ID',
  `UpdateName`       VARCHAR(255) NULL COMMENT '最后修改人名称',
  `UpdateTime`       DATETIME     NULL COMMENT '最后修改时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='核销渠道';

-- ------------------------------------------------------------
-- MPPutInCouponRule (后台发券模板表)
-- Mongo: Coupon.MPPutInCouponRule
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `MPPutInCouponRule` (
  `id`               BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `MallID`           BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃)',
  `Title`            VARCHAR(255) NULL COMMENT '发券标题',
  `PutInObject`      INT          NOT NULL DEFAULT 0 COMMENT '投放对象',
  `CardTypeIDList`   JSON         NULL COMMENT '会员卡类型ID集合(已废弃)',
  `Sex`              INT          NOT NULL DEFAULT 0 COMMENT '性别(已废弃)',
  `isAllAge`         TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否全部年龄段(已废弃)',
  `AgeBeng`          INT          NOT NULL DEFAULT 0 COMMENT '年龄段开始(已废弃)',
  `AgeEnd`           INT          NOT NULL DEFAULT 0 COMMENT '年龄段结束(已废弃)',
  `IsRightAway`      TINYINT(1)   NULL COMMENT '是否立刻发送(已废弃)',
  `RightAwayTime`    DATETIME     NULL COMMENT '定时发送时间(已废弃)',
  `PICMList`         JSON         NULL COMMENT '投放ID集合(JSON)',
  `PutInState`       INT          NOT NULL DEFAULT 0 COMMENT '投放状态',
  `PutInTimeBegin`   DATETIME     NULL COMMENT '投放开始时间',
  `PutInTimeEnd`     DATETIME     NULL COMMENT '投放结束时间',
  `SumSendCount`     INT          NOT NULL DEFAULT 0 COMMENT '总需发放券数量',
  `SuccessCount`     INT          NOT NULL DEFAULT 0 COMMENT '投放成功数量',
  `FailCount`        INT          NOT NULL DEFAULT 0 COMMENT '投放失败数量',
  `ExceptionCount`   INT          NOT NULL DEFAULT 0 COMMENT '异常数据数量',
  `Desc`             TEXT         NULL COMMENT '备注',
  `CreateID`         BIGINT       NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `CreateName`       VARCHAR(255) NULL COMMENT '创建人名称',
  `CreateTime`       DATETIME     NULL COMMENT '创建时间',
  `UpdateID`         BIGINT       NOT NULL DEFAULT 0 COMMENT '最后修改人ID',
  `UpdateName`       VARCHAR(255) NULL COMMENT '最后修改人名称',
  `UpdateTime`       DATETIME     NULL COMMENT '最后修改时间',
  `ThirdCode`        VARCHAR(255) NULL COMMENT 'BI的Code(已废弃)',
  `ThirdType`        INT          NOT NULL DEFAULT 0 COMMENT '卡券推送类型(已废弃)',
  `SendNodeType`     INT          NOT NULL DEFAULT 0 COMMENT '发放方节点类型',
  `SendNodeID`       BIGINT       NOT NULL DEFAULT 0 COMMENT '发放方节点ID',
  `SendNodeName`     VARCHAR(255) NULL COMMENT '发放方节点名',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='后台发券模板表';

CREATE INDEX `idx_putinstate` ON `MPPutInCouponRule` (`PutInState`);

-- ------------------------------------------------------------
-- MPPutInInfoTRuleInfo (发券详细信息)
-- Mongo: Coupon.MPPutInInfoTRuleInfo
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `MPPutInInfoTRuleInfo` (
  `id`               BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `MallID`           BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃,使用NodeID代替)',
  `NodeID`           BIGINT       NOT NULL DEFAULT 0 COMMENT '组织架构节点ID',
  `MPPICRID`         BIGINT       NOT NULL DEFAULT 0 COMMENT '后台发券模板ID',
  `UserID`           BIGINT       NOT NULL DEFAULT 0 COMMENT '用户ID',
  `PhoneNumber`      VARCHAR(32)  NULL COMMENT '手机号码',
  `CardNumber`       VARCHAR(64)  NULL COMMENT '会员卡号',
  `NickName`         VARCHAR(255) NULL COMMENT '昵称',
  `CVIID`            BIGINT       NOT NULL DEFAULT 0 COMMENT '券ID',
  `CouponRuleNo`     VARCHAR(64)  NULL COMMENT '券编号',
  `CouponName`       VARCHAR(255) NULL COMMENT '券名称',
  `CVRID`            BIGINT       NOT NULL DEFAULT 0 COMMENT '券模板ID',
  `IsEnable`         TINYINT(1)   NULL COMMENT '是否启用',
  `IsSend`           TINYINT(1)   NULL COMMENT '是否已发送',
  `IsSuccess`        TINYINT(1)   NULL COMMENT '是否成功',
  `Desc`             TEXT         NULL COMMENT '描述',
  `CreateTime`       DATETIME     NULL COMMENT '时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='记录发券之后的发券详细信息';

CREATE INDEX `idx_nodeid_mppicrid` ON `MPPutInInfoTRuleInfo` (`NodeID`, `MPPICRID`);

-- ------------------------------------------------------------
-- CouponChannelStatistics (卡券渠道投放统计)
-- Mongo: Coupon.CouponChannelStatistics
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `CouponChannelStatistics` (
  `id`          VARCHAR(64)  NOT NULL COMMENT '主键(ASSIGN_UUID)',
  `MallID`      BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID',
  `CVRID`       BIGINT       NOT NULL DEFAULT 0 COMMENT '卡券模板ID',
  `PICID`       VARCHAR(64)  NULL COMMENT '渠道编号',
  `Count`       BIGINT       NOT NULL DEFAULT 0 COMMENT '数量',
  `CreateTime`  DATETIME     NULL COMMENT '创建时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='卡券渠道投放统计';

-- ------------------------------------------------------------
-- UserExportTask (用户导出任务表)
-- Mongo: Coupon.UserExportTask
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `UserExportTask` (
  `id`             BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `UID`            BIGINT       NOT NULL DEFAULT 0 COMMENT '后台用户ID',
  `GroupID`        BIGINT       NOT NULL DEFAULT 0 COMMENT '集团ID(已废弃,不再使用)',
  `MallID`         BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃,不再使用)',
  `Email`          VARCHAR(255) NULL COMMENT '发送邮箱地址',
  `ExportTaskType` INT          NOT NULL DEFAULT 0 COMMENT '导出任务类型',
  `QueryString`    LONGTEXT     NULL COMMENT '查询条件(JSON字符串)',
  `DownloadUrl`    VARCHAR(512) NULL COMMENT '下载地址',
  `Status`         INT          NOT NULL DEFAULT 0 COMMENT '导出状态',
  `Desc`           TEXT         NULL COMMENT '返回结果',
  `Count`          BIGINT       NOT NULL DEFAULT 0 COMMENT '要导出的数据总量',
  `UniqueID`       VARCHAR(64)  NULL COMMENT '唯一标识',
  `CreateTime`     DATETIME     NULL COMMENT '创建日期',
  `ExportInTime`   DATETIME     NULL COMMENT '开始导出时间',
  `ExportEndTime`  DATETIME     NULL COMMENT '结束导出时间',
  `ExportTiming`   DATETIME     NULL COMMENT '定时导出时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='用户导出任务表';

-- ------------------------------------------------------------
-- CardVoucherRuleDraft (卡券模板草稿表)
-- 无对应MongoDB集合，新建表
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `CardVoucherRuleDraft` (
  `id`               BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `RuleID`           BIGINT       NULL COMMENT 'CardVoucherRuleV2表ID',
  `RuleJson`         LONGTEXT     NULL COMMENT 'CardVoucherRuleV2表Json字符串',
  `RuleOrgSendJson`  LONGTEXT     NULL COMMENT '可发放方节点集合json',
  `RuleOrgVerifyJson` LONGTEXT    NULL COMMENT '可核销方节点集合Json',
  `AuditStatus`      INT          NOT NULL DEFAULT 0 COMMENT '审核状态',
  `CreateID`         BIGINT       NULL COMMENT '创建人ID',
  `CreateName`       VARCHAR(255) NULL COMMENT '创建人名称',
  `CreateTime`       DATETIME     NULL COMMENT '创建时间',
  `UpdateID`         BIGINT       NULL COMMENT '最后修改人ID',
  `UpdateName`       VARCHAR(255) NULL COMMENT '最后修改人名称',
  `UpdateTime`       DATETIME     NULL COMMENT '最后修改时间',
  `Deleted`          TINYINT(1)   NULL COMMENT '是否删除',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='卡券模板草稿表';

CREATE INDEX `idx_ruleid` ON `CardVoucherRuleDraft` (`RuleID`);

-- ------------------------------------------------------------
-- CardVoucherRuleOrg (券模板组织架构实体)
-- 无对应MongoDB集合，新建表
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `CardVoucherRuleOrg` (
  `id`          BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `OrgType`     INT          NULL COMMENT '组织架构方类型(1:可发放方 2:可核销方)',
  `NodeType`    INT          NULL COMMENT '节点类型(OrgNodeType枚举)',
  `NodeID`      BIGINT       NULL COMMENT '节点ID',
  `ParentID`    BIGINT       NULL COMMENT '父级节点ID',
  `NodeName`    VARCHAR(255) NULL COMMENT '节点名',
  `RuleID`      BIGINT       NULL COMMENT 'CardVoucherRuleV2表ID',
  `CCRuleID`    BIGINT       NULL COMMENT 'CouponRule表ID(券中心模板表主键)',
  `VrID`        BIGINT       NULL COMMENT '核销规则版本ID(VerificationRule表主键)',
  `Selected`    TINYINT(1)   NULL COMMENT '是否已选择',
  `CreateTime`  DATETIME     NULL COMMENT '创建时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='券模板组织架构实体';

CREATE INDEX `idx_ruleid` ON `CardVoucherRuleOrg` (`RuleID`);
CREATE INDEX `idx_ccruleid` ON `CardVoucherRuleOrg` (`CCRuleID`);
CREATE INDEX `idx_vrid` ON `CardVoucherRuleOrg` (`VrID`);
CREATE INDEX `idx_nodeid_selected` ON `CardVoucherRuleOrg` (`NodeID`, `Selected`);
CREATE INDEX `idx_parentid` ON `CardVoucherRuleOrg` (`ParentID`);

-- ------------------------------------------------------------
-- CardVoucherRuleV2 (卡券模板信息实体 V2)
-- Mongo: Coupon.CardVoucherRule (V2表对应去掉V2后缀的Mongo集合名)
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `CardVoucherRule` (
  `id`                    BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `RuleNo`                VARCHAR(64)  NULL COMMENT '卡券模板编号',
  `Name`                  VARCHAR(255) NULL COMMENT '券名称(标题)',
  `Subtitle`              VARCHAR(255) NULL COMMENT '副标题',
  `Type`                  INT          NOT NULL DEFAULT 0 COMMENT '卡券类型',
  `SingleCosts`           DOUBLE       NOT NULL DEFAULT 0 COMMENT '单张成本[元]',
  `ReduceMoney`           DOUBLE       NULL COMMENT '减免金额(代金券专用)',
  `Deductible`            DOUBLE       NULL COMMENT '抵扣条件(代金券专用)',
  `DiscountAmount`        DOUBLE       NULL COMMENT '折扣额度(折扣券专用)',
  `Desc`                  TEXT         NULL COMMENT '简介',
  `ConsumerHotline`       VARCHAR(64)  NULL COMMENT '客服电话',
  `TprNo`                 VARCHAR(128) NULL COMMENT '三方券模板编号',
  `TprName`               VARCHAR(128) NULL COMMENT '三方名',
  `TprCustomParam`        VARCHAR(512) NULL COMMENT '三方券自定义参数',
  `TenantID`              BIGINT       NOT NULL DEFAULT 0 COMMENT '租户ID',
  `IndateType`            INT          NOT NULL DEFAULT 0 COMMENT '有效期类别',
  `FixedDateBegin`        DATETIME     NULL COMMENT '固定日期[开始]',
  `FixedDateEnd`          DATETIME     NULL COMMENT '固定日期[结束]',
  `DelayEffectiveDays`    INT          NOT NULL DEFAULT 0 COMMENT '延后生效天数',
  `DelayEffectiveTime`    TIME         NULL COMMENT '延后生效天数的时分秒',
  `EffectiveDays`         INT          NOT NULL DEFAULT 0 COMMENT '有效天数',
  `EffectiveTime`         TIME         NULL COMMENT '有效天数的时分秒',
  `DateCycleType`         INT          NOT NULL DEFAULT 0 COMMENT '相对有效期周期类别',
  `PartTimeList`          JSON         NULL COMMENT '部分时段集合',
  `StoreCount`            INT          NOT NULL DEFAULT 0 COMMENT '库存总数',
  `StoreOverCount`        INT          NOT NULL DEFAULT 0 COMMENT '剩余库存',
  `UseDesc`               TEXT         NULL COMMENT '使用须知',
  `IsThirdVCode`          TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否第三方券',
  `InsteadMoney`          DOUBLE       NOT NULL DEFAULT 0 COMMENT '抵用金额(元)(停车券专用)',
  `InsteadTime`           BIGINT       NOT NULL DEFAULT 0 COMMENT '抵消时长(分钟)(停车券专用)',
  `CreateNodeType`        INT          NOT NULL DEFAULT 0 COMMENT '创建方节点类型',
  `CreateNodeID`          BIGINT       NOT NULL DEFAULT 0 COMMENT '创建方节点ID',
  `CreateNodeName`        VARCHAR(255) NULL COMMENT '创建方节点名',
  `CreateID`              BIGINT       NOT NULL DEFAULT 0 COMMENT '创建人ID',
  `CreateName`            VARCHAR(255) NULL COMMENT '创建人名称',
  `CreateTime`            DATETIME     NULL COMMENT '创建时间',
  `UpdateID`              BIGINT       NOT NULL DEFAULT 0 COMMENT '最后修改人ID',
  `UpdateName`            VARCHAR(255) NULL COMMENT '最后修改人名称',
  `UpdateTime`            DATETIME     NULL COMMENT '最后修改时间',
  `ExchangeInfo`          TEXT         NULL COMMENT '兑换说明',
  `YouHuiInfo`            TEXT         NULL COMMENT '优惠说明',
  `Subsidy`               DOUBLE       NOT NULL DEFAULT 0 COMMENT '单张补贴[元]',
  `ShowType`              INT          NOT NULL DEFAULT 0 COMMENT '展示类型',
  `DPTList`               JSON         NULL COMMENT '每日可用时段',
  `IsAllSendChannel`     TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否全部业务都支持发放',
  `SendChannelList`      JSON         NULL COMMENT '支持发放的业务渠道集合',
  `UseChannelList`        JSON         NULL COMMENT '可核销业务',
  `VerifiRuleVersionID`   BIGINT       NOT NULL DEFAULT 0 COMMENT '核销商户版本ID',
  `OrgSendMd5`            VARCHAR(64)  NULL COMMENT '可发放方组织架构数据MD5',
  `OrgVerifyMd5`          VARCHAR(64)  NULL COMMENT '可核销方组织架构数据MD5',
  `IsDonation`            TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否支持转赠',
  `DonationCount`         INT          NOT NULL DEFAULT 0 COMMENT '可转赠次数',
  `IsUseDist`             TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否开启使用范围',
  `DistKM`                DOUBLE       NOT NULL DEFAULT 0 COMMENT '使用范围距离(千米)',
  `JumpButton`            JSON         NULL COMMENT '跳转按钮配置',
  `IsExpireMsg`           TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否开启券过期提醒',
  `ExpireMsgTime`         JSON         NULL COMMENT '券过期提醒时间设置',
  `RuleStatus`            INT          NOT NULL DEFAULT 0 COMMENT '券模板状态(1待激活 2已激活 3过期停用 4手动停用 5已删除)',
  `HasDraft`              TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否存在草稿',
  `AuditStatus`           INT          NOT NULL DEFAULT 0 COMMENT '审核状态(1待提交 2审核中 3驳回 4通过)',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='卡券模板信息实体 V2';

CREATE INDEX `idx_ruleno` ON `CardVoucherRule` (`RuleNo`);
