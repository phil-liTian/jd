-- ============================================================
-- mc-cardvoucher MySQL DDL — Database: CouponCenter
-- 对应 MongoDB CouponCenter 库（已迁移 MySQL：MyBatis-Plus @DS("couponcenter")）
-- 依据实体最新定义梳理，废弃字段不再建索引
-- 生成日期: 2026-07-30
-- ============================================================

CREATE DATABASE IF NOT EXISTS `CouponCenter` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE `CouponCenter`;

-- ------------------------------------------------------------
-- CouponBeToExpireTimeRecord (券即将过期时间记录表)
-- 实体: com.jd.mallcoo.pojo.info.CouponBeToExpireTimeRecord
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `CouponBeToExpireTimeRecord` (
  `id`          BIGINT      NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `MallID`      BIGINT      NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃，使用NodeID)',
  `NodeID`      BIGINT      NOT NULL DEFAULT 0 COMMENT '组织架构节点ID',
  `UserID`      BIGINT      NOT NULL DEFAULT 0 COMMENT '用户ID',
  `CouponID`    BIGINT      NOT NULL DEFAULT 0 COMMENT '券ID',
  `SendTime`    DATETIME    NULL COMMENT '推送时间(应该要做推送的时间)',
  `CreateTime`  DATETIME    NULL COMMENT '创建时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='券即将过期时间记录表';

-- 查询按 SendTime 范围过滤，UserID 供内存排序前置命中（DBA 确认）
CREATE INDEX `idx_userid_sendtime` ON `CouponBeToExpireTimeRecord` (`UserID`, `SendTime`);

-- ------------------------------------------------------------
-- CouponRule (券模板表实体)
-- 实体: com.jd.mallcoo.pojo.rule.CouponRule
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `CouponRule` (
  `id`                 BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `RuleNo`             VARCHAR(64)  NULL COMMENT '卡券模板编号(券中心)',
  `PlatformID`         BIGINT       NOT NULL DEFAULT 0 COMMENT '券模块的券模板ID',
  `PlatformRuleNo`     VARCHAR(64)  NULL COMMENT '卡券模板编号(各券模块自己的编号)',
  `MallID`             BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃)',
  `GroupID`            BIGINT       NOT NULL DEFAULT 0 COMMENT '集团ID(已废弃)',
  `ShopID`             BIGINT       NOT NULL DEFAULT 0 COMMENT '商户ID(已废弃)',
  `Name`               VARCHAR(255) NULL COMMENT '券名称(标题)',
  `Subtitle`           VARCHAR(255) NULL COMMENT '副标题(临时字段)',
  `Type`               INT          NOT NULL DEFAULT 0 COMMENT '卡券类型(CardVoucherType枚举值，临时字段)',
  `PlatformType`       INT          NOT NULL DEFAULT 0 COMMENT '券平台类别',
  `LevelType`          INT          NOT NULL DEFAULT 0 COMMENT '券所属层级(已废弃)',
  `CreateLevelType`    INT          NOT NULL DEFAULT 0 COMMENT '券层级创建类别(已废弃)',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='券模板表实体';

CREATE UNIQUE INDEX `uk_platformid_platformtype` ON `CouponRule` (`PlatformID`, `PlatformType`);
CREATE INDEX `idx_ruleno` ON `CouponRule` (`RuleNo`);

-- ------------------------------------------------------------
-- PlatformConfig (券模块支持能力配置)
-- 实体: com.jd.mallcoo.pojo.basic.PlatformConfig
-- 注: MallIDList 字段 exist=false（不落库），不建列
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `PlatformConfig` (
  `id`             BIGINT      NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `PlatformType`   INT         NOT NULL DEFAULT 0 COMMENT '券平台类别',
  `StandardType`   INT         NOT NULL DEFAULT 0 COMMENT '标准类型',
  `NodeIDList`     JSON        NULL COMMENT '组织架构节点ID集合',
  `IncludeSupportList` JSON    NULL COMMENT '支持的能力集合(SupportAbility枚举值列表)',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='券模块支持能力配置';

CREATE INDEX `idx_platformtype` ON `PlatformConfig` (`PlatformType`);

-- ------------------------------------------------------------
-- RuleChangeNotifyTask (各渠道券模板变更通知任务表)
-- 实体: com.jd.mallcoo.pojo.taskz.RuleChangeNotifyTask
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `RuleChangeNotifyTask` (
  `id`               BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `GroupID`          BIGINT       NOT NULL DEFAULT 0 COMMENT '集团ID(已废弃，使用NodeID)',
  `MallID`           BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃，使用NodeID)',
  `NodeID`           BIGINT       NOT NULL DEFAULT 0 COMMENT '组织架构节点ID',
  `PlatformType`     INT          NOT NULL DEFAULT 0 COMMENT '券平台类别',
  `PlatformID`       BIGINT       NOT NULL DEFAULT 0 COMMENT '卡券券模板ID(各券模块自己的ID)',
  `PlatformRuleNo`   VARCHAR(64)  NULL COMMENT '卡券模板编号(各券模块自己的编号)',
  `TaskStatus`       INT          NOT NULL DEFAULT 0 COMMENT '1:待执行 2:执行成功 3:执行失败',
  `Count`            INT          NOT NULL DEFAULT 0 COMMENT '执行次数',
  `Desc`             TEXT         NULL COMMENT '备注',
  `CreateTime`       DATETIME     NULL COMMENT '创建时间',
  `UpdateTime`       DATETIME     NULL COMMENT '更新时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='各渠道券模板变更通知任务表';

-- ------------------------------------------------------------
-- ShopRelationTask (商户与业务绑定关系变更表)
-- 实体: com.jd.mallcoo.pojo.taskz.ShopRelationTask
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `ShopRelationTask` (
  `id`              BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `MallID`          BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃，使用NodeID)',
  `NodeID`          BIGINT       NOT NULL DEFAULT 0 COMMENT '组织架构节点ID',
  `CVRID`           BIGINT       NOT NULL DEFAULT 0 COMMENT '券模板ID',
  `CVRNo`           VARCHAR(64)  NULL COMMENT '券模板编号',
  `PICMID`          BIGINT       NOT NULL DEFAULT 0 COMMENT '投放ID',
  `ThirdPartyID`    VARCHAR(64)  NULL COMMENT '第三方ID(投放时传入的一级渠道ID)',
  `ShopIDList`      JSON         NULL COMMENT '对应的商户ID集合',
  `PutInChannelID`  BIGINT       NOT NULL DEFAULT 0 COMMENT '渠道ID(投放时传入的PutInChannelID)',
  `OperateType`     INT          NOT NULL DEFAULT 0 COMMENT '操作类型(1:删除 2:修改)',
  `TaskStatus`      INT          NOT NULL DEFAULT 0 COMMENT '1:待执行 2:执行成功 3:执行失败',
  `Count`           INT          NOT NULL DEFAULT 0 COMMENT '执行次数',
  `Desc`            TEXT         NULL COMMENT '备注',
  `CreateTime`      DATETIME     NULL COMMENT '创建时间',
  `UpdateTime`      DATETIME     NULL COMMENT '更新时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='商户与业务绑定关系变更表';

-- ------------------------------------------------------------
-- VerificationRule (核销规则表)
-- 实体: com.jd.mallcoo.pojo.rule.VerificationRule
-- 注: JoinShopList / JoinMallList 字段 exist=false（不落库），不建列
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `VerificationRule` (
  `id`              BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `MallID`          BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃)',
  `GroupID`         BIGINT       NOT NULL DEFAULT 0 COMMENT '集团ID(已废弃)',
  `PlatformID`      BIGINT       NOT NULL DEFAULT 0 COMMENT '卡券券模板ID(各券模块自己的ID)',
  `PlatformType`    INT          NOT NULL DEFAULT 0 COMMENT '券平台类别',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='核销规则表';

-- ------------------------------------------------------------
-- CouponBeToExpireMsgTask (券即将过期消息通知任务表)
-- 实体: com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponBeToExpireMsgTask
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `CouponBeToExpireMsgTask` (
  `id`          BIGINT      NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `MallID`      BIGINT      NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃，使用NodeID)',
  `NodeID`      BIGINT      NOT NULL DEFAULT 0 COMMENT '组织架构节点ID',
  `UserID`      BIGINT      NOT NULL DEFAULT 0 COMMENT '用户ID',
  `Day`         INT         NOT NULL DEFAULT 0 COMMENT '时间天标识，例：20220314',
  `RefID`       VARCHAR(64) NULL COMMENT '关联ID，用于查数据源',
  `IsSuccess`   TINYINT(1)  NOT NULL DEFAULT 0 COMMENT '是否处理成功',
  `SendTime`    DATETIME    NULL COMMENT '发送时间',
  `Params`      JSON        NULL COMMENT '请求入参(Json)',
  `Desc`        TEXT        NULL COMMENT '执行描述',
  `CreateTime`  DATETIME    NULL COMMENT '创建时间',
  `UpdateTime`  DATETIME    NULL COMMENT '更新时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='券即将过期消息通知任务表';

-- ------------------------------------------------------------
-- HttpTimeOutRetryTask (券中心调用券渠道接口超时重试任务表)
-- 实体: com.jd.mallcoo.pojo.taskz.HttpTimeOutRetryTask
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `HttpTimeOutRetryTask` (
  `id`          BIGINT      NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `Type`        INT         NOT NULL DEFAULT 0 COMMENT '类别(1:发券超时等)',
  `Locked`      TINYINT(1)  NOT NULL DEFAULT 0 COMMENT '锁定数据(true:已锁定)',
  `Count`       INT         NOT NULL DEFAULT 0 COMMENT '任务执行次数',
  `Finished`    TINYINT(1)  NOT NULL DEFAULT 0 COMMENT '任务是否结束',
  `Request`     TEXT        NULL COMMENT '请求入参(Json)',
  `Response`    TEXT        NULL COMMENT '请求回参(Json)',
  `CreateTime`  DATETIME    NULL COMMENT '创建时间',
  `UpdateTime`  DATETIME    NULL COMMENT '更新时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='券中心调用券渠道接口超时重试任务表';

-- ------------------------------------------------------------
-- RecordIDTask (执行任务的当前ID记录表)
-- 实体: com.jd.mallcoo.pojo.taskz.RecordIDTask
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `RecordIDTask` (
  `id`          BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `DataID`      VARCHAR(64)  NULL COMMENT '数据标识',
  `Name`        VARCHAR(255) NULL COMMENT '名称',
  `Desc`        TEXT         NULL COMMENT '描述',
  `UpdateTime`  DATETIME     NULL COMMENT '更新时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='执行任务的当前ID记录表';

-- ------------------------------------------------------------
-- SendCouponResultInformTask (异步发券结果通知任务表)
-- 实体: com.jd.mallcoo.pojo.taskz.SendCouponResultInformTask
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `SendCouponResultInformTask` (
  `id`             BIGINT      NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `SCTID`          VARCHAR(64) NULL COMMENT '异步发券任务表主键ID(SendCouponTask.ID)',
  `MallID`         BIGINT      NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃，使用NodeID)',
  `NodeID`         BIGINT      NOT NULL DEFAULT 0 COMMENT '组织架构节点ID',
  `ChangeChannel`  INT         NOT NULL DEFAULT 0 COMMENT '操作渠道(CouponChangeChannelV2枚举值)',
  `IsPressIn`      TINYINT(1)  NOT NULL DEFAULT 0 COMMENT '是否已推入hangfire',
  `IsLock`         TINYINT(1)  NOT NULL DEFAULT 0 COMMENT '是否已锁定',
  `CreateTime`     DATETIME    NULL COMMENT '创建时间',
  `UpdateTime`     DATETIME    NULL COMMENT '更新时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='异步发券结果通知任务表';

-- ------------------------------------------------------------
-- SendCouponSyncTask (发券后的券信息同步任务表)
-- 实体: com.jd.mallcoo.pojo.taskz.SendCouponSyncTask
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `SendCouponSyncTask` (
  `id`             BIGINT      NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `MallID`         BIGINT      NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃，使用NodeID)',
  `NodeID`         BIGINT      NOT NULL DEFAULT 0 COMMENT '组织架构节点ID',
  `CouponList`     JSON        NULL COMMENT '要同步的券实体集合(SyncCoupon)',
  `PlatformType`   INT         NOT NULL DEFAULT 0 COMMENT '对应渠道(PlatformType枚举值)',
  `Request`        TEXT        NULL COMMENT '访问入参',
  `Response`       TEXT        NULL COMMENT '访问出参',
  `Count`          INT         NOT NULL DEFAULT 0 COMMENT '任务执行次数',
  `IsPressIn`      TINYINT(1)  NOT NULL DEFAULT 0 COMMENT '是否已压入队列',
  `IsLock`         TINYINT(1)  NOT NULL DEFAULT 0 COMMENT '是否已锁定',
  `CreateTime`     DATETIME    NULL COMMENT '创建时间',
  `UpdateTime`     DATETIME    NULL COMMENT '更新时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='发券后的券信息同步任务表';

-- ------------------------------------------------------------
-- SendCouponSyncTask_Keep (发券后的券信息同步任务表 历史记录表)
-- 实体: com.jd.mallcoo.pojo.keep.SendCouponSyncTask_Keep (继承 SendCouponSyncTask)
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `SendCouponSyncTask_Keep` (
  `id`             BIGINT      NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `MallID`         BIGINT      NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃，使用NodeID)',
  `NodeID`         BIGINT      NOT NULL DEFAULT 0 COMMENT '组织架构节点ID',
  `CouponList`     JSON        NULL COMMENT '要同步的券实体集合(SyncCoupon)',
  `PlatformType`   INT         NOT NULL DEFAULT 0 COMMENT '对应渠道(PlatformType枚举值)',
  `Request`        TEXT        NULL COMMENT '访问入参',
  `Response`       TEXT        NULL COMMENT '访问出参',
  `Count`          INT         NOT NULL DEFAULT 0 COMMENT '任务执行次数',
  `IsPressIn`      TINYINT(1)  NOT NULL DEFAULT 0 COMMENT '是否已压入队列',
  `IsLock`         TINYINT(1)  NOT NULL DEFAULT 0 COMMENT '是否已锁定',
  `CreateTime`     DATETIME    NULL COMMENT '创建时间',
  `UpdateTime`     DATETIME    NULL COMMENT '更新时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='发券后的券信息同步任务表 历史记录表';

-- ------------------------------------------------------------
-- SendCouponTask (异步发券任务表)
-- 实体: com.jd.mallcoo.pojo.taskz.SendCouponTask
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `SendCouponTask` (
  `id`                    BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `GroupID`               BIGINT       NOT NULL DEFAULT 0 COMMENT '集团ID(已废弃，使用NodeID)',
  `MallID`                BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃，使用NodeID)',
  `NodeID`                BIGINT       NOT NULL DEFAULT 0 COMMENT '组织架构节点ID',
  `IsAllSuccess`          TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否必须全部成功',
  `ChangePlatform`        INT          NOT NULL DEFAULT 0 COMMENT '领取平台类型(CouponChangePlatformV2枚举值)',
  `ChangeChannel`         INT          NOT NULL DEFAULT 0 COMMENT '操作渠道(CouponChangeChannelV2枚举值)',
  `ReceiveState`          INT          NOT NULL DEFAULT 0 COMMENT '领取状态(ReceiveState枚举值)',
  `ChangePeopleID`        BIGINT       NOT NULL DEFAULT 0 COMMENT '发券人ID',
  `ChangePeople`          VARCHAR(255) NULL COMMENT '发券人',
  `SendShopID`            BIGINT       NOT NULL DEFAULT 0 COMMENT '发券商户ID(已废弃)',
  `SendType`              INT          NOT NULL DEFAULT 0 COMMENT '发券类(已废弃)',
  `SendResultInformUrl`   VARCHAR(512) NULL COMMENT '异步发券结果通知完整url',
  `Count`                 INT          NOT NULL DEFAULT 0 COMMENT '任务执行次数',
  `IsPressIn`             TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否已推入hangfire',
  `IsLock`                TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否已锁定',
  `SendState`             INT          NOT NULL DEFAULT 1 COMMENT '发放状态',
  `SendStateMsg`          VARCHAR(512) NULL COMMENT '发放状态描述',
  `SendSuccess`           TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '发放结果(true:成功)',
  `CreateTime`            DATETIME     NULL COMMENT '创建时间',
  `UpdateTime`            DATETIME     NULL COMMENT '更新时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='异步发券任务表';

-- ------------------------------------------------------------
-- SendCouponTask_Keep (异步发券任务表 历史记录表)
-- 实体: com.jd.mallcoo.pojo.keep.SendCouponTask_Keep (继承 SendCouponTask)
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `SendCouponTask_Keep` (
  `id`                    BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `GroupID`               BIGINT       NOT NULL DEFAULT 0 COMMENT '集团ID(已废弃，使用NodeID)',
  `MallID`                BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃，使用NodeID)',
  `NodeID`                BIGINT       NOT NULL DEFAULT 0 COMMENT '组织架构节点ID',
  `IsAllSuccess`          TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否必须全部成功',
  `ChangePlatform`        INT          NOT NULL DEFAULT 0 COMMENT '领取平台类型(CouponChangePlatformV2枚举值)',
  `ChangeChannel`         INT          NOT NULL DEFAULT 0 COMMENT '操作渠道(CouponChangeChannelV2枚举值)',
  `ReceiveState`          INT          NOT NULL DEFAULT 0 COMMENT '领取状态(ReceiveState枚举值)',
  `ChangePeopleID`        BIGINT       NOT NULL DEFAULT 0 COMMENT '发券人ID',
  `ChangePeople`          VARCHAR(255) NULL COMMENT '发券人',
  `SendShopID`            BIGINT       NOT NULL DEFAULT 0 COMMENT '发券商户ID(已废弃)',
  `SendType`              INT          NOT NULL DEFAULT 0 COMMENT '发券类(已废弃)',
  `SendResultInformUrl`   VARCHAR(512) NULL COMMENT '异步发券结果通知完整url',
  `Count`                 INT          NOT NULL DEFAULT 0 COMMENT '任务执行次数',
  `IsPressIn`             TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否已推入hangfire',
  `IsLock`                TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否已锁定',
  `SendState`             INT          NOT NULL DEFAULT 1 COMMENT '发放状态',
  `SendStateMsg`          VARCHAR(512) NULL COMMENT '发放状态描述',
  `SendSuccess`           TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '发放结果(true:成功)',
  `CreateTime`            DATETIME     NULL COMMENT '创建时间',
  `UpdateTime`            DATETIME     NULL COMMENT '更新时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='异步发券任务表 历史记录表';

-- ------------------------------------------------------------
-- SendCouponTaskDetail (异步发券任务明细表)
-- 实体: com.jd.mallcoo.pojo.taskz.SendCouponTaskDetail
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `SendCouponTaskDetail` (
  `id`                   BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `SCTID`                BIGINT       NOT NULL DEFAULT 0 COMMENT '异步发券任务表主键ID(SendCouponTask.ID)',
  `TraceID`              VARCHAR(64)  NULL COMMENT '券追踪ID(CardVoucherInfo.TraceID)',
  `ThirdPartyID`         VARCHAR(64)  NULL COMMENT '第三方ID(一级渠道ID)',
  `ThirdPartyName`       VARCHAR(255) NULL COMMENT '第三方名称(一级渠道名称)',
  `TPIID`                VARCHAR(64)  NULL COMMENT '第三方子项ID(二级渠道ID)',
  `BussinessID`          VARCHAR(64)  NULL COMMENT '事务ID(非必传)',
  `OrderNo`              VARCHAR(64)  NULL COMMENT '单张券订单号',
  `PICMID`               BIGINT       NOT NULL DEFAULT 0 COMMENT '券模板编号ID(实际传入CVRID)',
  `RuleNo`               VARCHAR(64)  NULL COMMENT '券模板编号',
  `UserID`               BIGINT       NOT NULL DEFAULT 0 COMMENT '用户ID',
  `UserRefID`            VARCHAR(128) NULL COMMENT '用户RefID',
  `UserName`             VARCHAR(255) NULL COMMENT '用户姓名',
  `NickName`             VARCHAR(255) NULL COMMENT '昵称',
  `CardNo`               VARCHAR(64)  NULL COMMENT '会员卡号',
  `Mobile`               VARCHAR(32)  NULL COMMENT '手机号码',
  `EnableTimeC`          DATETIME     NULL COMMENT '券启用时间(场次券专用)',
  `OverdueTimeC`         DATETIME     NULL COMMENT '券过期时间(场次券专用)',
  `EntranceVoucherInfo`  TEXT         NULL COMMENT '券场次信息描述(场次券专用)',
  `CouponID`             BIGINT       NOT NULL DEFAULT 0 COMMENT '券ID(发券成功有值)',
  `Code`                 INT          NOT NULL DEFAULT 0 COMMENT '发券结果Code',
  `CodeMsg`              VARCHAR(512) NULL COMMENT '发券结果Code描述',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='异步发券任务明细表';

-- ------------------------------------------------------------
-- SendCouponTaskDetail_Keep (异步发券任务明细表 历史记录表)
-- 实体: com.jd.mallcoo.pojo.keep.SendCouponTaskDetail_Keep (继承 SendCouponTaskDetail)
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `SendCouponTaskDetail_Keep` (
  `id`                   BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `SCTID`                BIGINT       NOT NULL DEFAULT 0 COMMENT '异步发券任务表主键ID(SendCouponTask.ID)',
  `TraceID`              VARCHAR(64)  NULL COMMENT '券追踪ID(CardVoucherInfo.TraceID)',
  `ThirdPartyID`         VARCHAR(64)  NULL COMMENT '第三方ID(一级渠道ID)',
  `ThirdPartyName`       VARCHAR(255) NULL COMMENT '第三方名称(一级渠道名称)',
  `TPIID`                VARCHAR(64)  NULL COMMENT '第三方子项ID(二级渠道ID)',
  `BussinessID`          VARCHAR(64)  NULL COMMENT '事务ID(非必传)',
  `OrderNo`              VARCHAR(64)  NULL COMMENT '单张券订单号',
  `PICMID`               BIGINT       NOT NULL DEFAULT 0 COMMENT '券模板编号ID(实际传入CVRID)',
  `RuleNo`               VARCHAR(64)  NULL COMMENT '券模板编号',
  `UserID`               BIGINT       NOT NULL DEFAULT 0 COMMENT '用户ID',
  `UserRefID`            VARCHAR(128) NULL COMMENT '用户RefID',
  `UserName`             VARCHAR(255) NULL COMMENT '用户姓名',
  `NickName`             VARCHAR(255) NULL COMMENT '昵称',
  `CardNo`               VARCHAR(64)  NULL COMMENT '会员卡号',
  `Mobile`               VARCHAR(32)  NULL COMMENT '手机号码',
  `EnableTimeC`          DATETIME     NULL COMMENT '券启用时间(场次券专用)',
  `OverdueTimeC`         DATETIME     NULL COMMENT '券过期时间(场次券专用)',
  `EntranceVoucherInfo`  TEXT         NULL COMMENT '券场次信息描述(场次券专用)',
  `CouponID`             BIGINT       NOT NULL DEFAULT 0 COMMENT '券ID(发券成功有值)',
  `Code`                 INT          NOT NULL DEFAULT 0 COMMENT '发券结果Code',
  `CodeMsg`              VARCHAR(512) NULL COMMENT '发券结果Code描述',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='异步发券任务明细表 历史记录表';

-- ------------------------------------------------------------
-- SendOpenNotifyTask (发送开放平台通知任务)
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `SendOpenNotifyTask` (
  `id`           BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键',
  `NodeID`       BIGINT       NOT NULL DEFAULT 0       COMMENT '组织架构节点ID',
  `RefID`        VARCHAR(64)           DEFAULT NULL    COMMENT '标识ID',
  `Priority`     INT          NOT NULL DEFAULT 0       COMMENT '通道类别',
  `NotifyCode`   VARCHAR(64)           DEFAULT NULL    COMMENT '通知code',
  `BizData`      TEXT                                  COMMENT '业务数据（json字符串）',
  `TaskStatus`   INT          NOT NULL DEFAULT 0       COMMENT '1：待执行，2：执行成功，3：执行失败',
  `Count`        INT          NOT NULL DEFAULT 0       COMMENT '任务执行次数',
  `Desc`         TEXT                                  COMMENT '任务执行描述',
  `NextExecTime` DATETIME              DEFAULT NULL    COMMENT '下次执行时间',
  `CreateTime`   DATETIME              DEFAULT NULL    COMMENT '创建时间',
  `UpdateTime`   DATETIME              DEFAULT NULL    COMMENT '更新时间',
  PRIMARY KEY (`id`),
  KEY `idx_taskstatus_nextexectime` (`TaskStatus`, `NextExecTime`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='发送开放平台通知任务';
