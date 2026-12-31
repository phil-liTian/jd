-- ============================================================
-- mc-cardvoucher MySQL DDL — Database: Coupon_Ext
-- 对应 MongoDB Coupon_Ext 库
-- 生成日期: 2026-07-30
-- ============================================================

CREATE DATABASE IF NOT EXISTS `Coupon_Ext` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE `Coupon_Ext`;

-- ------------------------------------------------------------
-- CouponAffiliate (券附属模板表 — 来自 CouponAffiliateV2 实体)
-- Mongo: Coupon_Ext.CouponAffiliate (V2表对应去掉V2后缀的集合名)
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `CouponAffiliate` (
  `id`                    BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(自增)',
  `CouponID`              BIGINT       NOT NULL DEFAULT 0 COMMENT '券ID(券中心CardVoucherInfo.ID)',
  `PlatformCouponID`      BIGINT       NOT NULL DEFAULT 0 COMMENT '券ID(券模块的券ID)',
  `PlatformRuleID`        BIGINT       NOT NULL DEFAULT 0 COMMENT '券模块的卡券模板ID',
  `PlatformRuleNo`        VARCHAR(64)  NULL COMMENT '券模块的卡券模板编号',
  `CouponCenterRuleID`    BIGINT       NOT NULL DEFAULT 0 COMMENT '券中心的卡券模板ID',
  `CouponCenterRuleNo`    VARCHAR(64)  NULL COMMENT '券中心的卡券模板编号',
  `Name`                  VARCHAR(255) NULL COMMENT '券名称(标题)',
  `Type`                  INT          NOT NULL DEFAULT 0 COMMENT '卡券类型',
  `IsThirdVCode`          TINYINT(1)   NULL COMMENT '是否第三方券',
  `Subtitle`              VARCHAR(255) NULL COMMENT '副标题',
  `SingleCosts`           DOUBLE       NOT NULL DEFAULT 0 COMMENT '单张成本[元]',
  `ReduceMoney`           DOUBLE       NULL COMMENT '减免金额(代金券专用)',
  `Deductible`            DOUBLE       NULL COMMENT '抵扣条件(代金券专用)',
  `DiscountAmount`        DOUBLE       NULL COMMENT '折扣额度(折扣券专用)',
  `Desc`                  TEXT         NULL COMMENT '简介',
  `ConsumerHotline`       VARCHAR(64)  NULL COMMENT '客服电话',
  `PartTimeList`          JSON         NULL COMMENT '部分时段集合',
  `IsPwdForVerify`        TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否开启口令验证',
  `UseDesc`               TEXT         NULL COMMENT '使用须知',
  `InsteadMoney`          DOUBLE       NOT NULL DEFAULT 0 COMMENT '抵用金额(元)(停车券专用)',
  `InsteadTime`           BIGINT       NOT NULL DEFAULT 0 COMMENT '抵消时长(分钟)(停车券专用)',
  `ExchangeInfo`          TEXT         NULL COMMENT '兑换说明',
  `YouHuiInfo`            TEXT         NULL COMMENT '优惠说明',
  `Subsidy`               DOUBLE       NOT NULL DEFAULT 0 COMMENT '单张补贴',
  `ShowType`              INT          NOT NULL DEFAULT 0 COMMENT '展示类型',
  `DPTList`               JSON         NULL COMMENT '每日可用时段',
  `IsAllSendChannel`      TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否全部业务都支持发放',
  `SendChannelList`       JSON         NULL COMMENT '支持发放的业务渠道集合',
  `UseChannelList`        JSON         NULL COMMENT '可核销业务',
  `PlatformType`          INT          NOT NULL DEFAULT 0 COMMENT '券平台类别',
  `DonationCount`         INT          NOT NULL DEFAULT 0 COMMENT '可转赠次数',
  `IsUseDist`             TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否开启使用范围',
  `DistKM`                DOUBLE       NOT NULL DEFAULT 0 COMMENT '使用范围距离(千米)',
  `JumpButton`            JSON         NULL COMMENT '跳转按钮配置',
  `ExpireMsgTime`         JSON         NULL COMMENT '券过期提醒时间设置',
  `UseButton`             JSON         NULL COMMENT '券使用按钮',
  `TprNo`                 VARCHAR(128) NULL COMMENT '三方券模板编号',
  `TprName`               VARCHAR(128) NULL COMMENT '三方名',
  `TprCustomParam`        VARCHAR(512) NULL COMMENT '三方券自定义参数',
  `Remark1`               JSON         NULL COMMENT '备用字段1',
  `Remark2`               JSON         NULL COMMENT '备用字段2',
  `Remark3`               JSON         NULL COMMENT '备用字段3',
  `Remark4`               JSON         NULL COMMENT '备用字段4',
  `Remark5`               JSON         NULL COMMENT '备用字段5',
  `Remark6`               JSON         NULL COMMENT '备用字段6',
  `Remark7`               JSON         NULL COMMENT '备用字段7',
  `Remark8`               JSON         NULL COMMENT '备用字段8',
  `Remark9`               JSON         NULL COMMENT '备用字段9',
  `Remark10`              JSON         NULL COMMENT '备用字段10',
  `CreateTime`            DATETIME     NULL COMMENT '创建时间',
  `UpdateID`              BIGINT       NOT NULL DEFAULT 0 COMMENT '最后修改人ID',
  `UpdateName`            VARCHAR(255) NULL COMMENT '最后修改人名称',
  `UpdateTime`            DATETIME     NULL COMMENT '最后修改时间',
  `State`                 INT          NOT NULL DEFAULT 0 COMMENT '状态',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='券附属模板表';

CREATE UNIQUE INDEX `uk_couponid` ON `CouponAffiliate` (`CouponID`);

-- ------------------------------------------------------------
-- CardVoucherInfoV2 (卡券信息实体 V2)
-- Mongo: Coupon_Ext.CardVoucherInfo (V2表对应去掉V2后缀的集合名)
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `CardVoucherInfo` (
  `id`                    BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `PlatformID`            BIGINT       NOT NULL DEFAULT 0 COMMENT '券模块的券ID',
  `CVRID`                 BIGINT       NOT NULL DEFAULT 0 COMMENT '卡券模板ID(券模块)',
  `CouponCenterRuleID`    BIGINT       NOT NULL DEFAULT 0 COMMENT '卡券模板ID(券中心)',
  `RuleNo`                VARCHAR(64)  NULL COMMENT '券编号',
  `Type`                  INT          NOT NULL DEFAULT 0 COMMENT '卡券类型',
  `CancelCount`           BIGINT       NOT NULL DEFAULT 0 COMMENT '撤销核销次数',
  `Name`                  VARCHAR(255) NULL COMMENT '卡券名称',
  `IsThirdVCode`          TINYINT(1)   NULL COMMENT '是否第三方券',
  `PICID`                 BIGINT       NOT NULL DEFAULT 0 COMMENT '渠道ID',
  `OriginalUID`           BIGINT       NOT NULL DEFAULT 0 COMMENT '原始UID',
  `UserID`                BIGINT       NOT NULL DEFAULT 0 COMMENT '用户ID',
  `UserName`              VARCHAR(255) NULL COMMENT '用户名',
  `NickName`              VARCHAR(255) NULL COMMENT '昵称',
  `CardNo`                VARCHAR(64)  NULL COMMENT '会员号',
  `Mobile`                VARCHAR(32)  NULL COMMENT '手机号码',
  `VerificationSource`    INT          NOT NULL DEFAULT 0 COMMENT '核销来源',
  `OperatorID`            BIGINT       NOT NULL DEFAULT 0 COMMENT '核销人ID',
  `OperatorName`          VARCHAR(255) NULL COMMENT '核销人名称',
  `OperatorTime`          DATETIME     NULL COMMENT '核销时间',
  `UseChannelID1`         VARCHAR(64)  NULL COMMENT '一级核销渠道ID',
  `UseChannelID2`         VARCHAR(64)  NULL COMMENT '二级核销渠道ID',
  `UseChannelID3`         VARCHAR(64)  NULL COMMENT '三级核销渠道ID',
  `UseChannelID4`         VARCHAR(64)  NULL COMMENT '四级核销渠道ID',
  `EnableTime`            DATETIME     NULL COMMENT '启用时间',
  `OverdueTime`           DATETIME     NULL COMMENT '过期时间',
  `VCode`                 VARCHAR(64)  NULL COMMENT '验证码',
  `PlatformVCode`         VARCHAR(64)  NULL COMMENT '验证码(券平台自己的码)',
  `CenterVCode`           VARCHAR(64)  NULL COMMENT '验证码(券中心全局唯一码)',
  `CreateTime`            DATETIME     NULL COMMENT '创建时间',
  `UpdateTime`            DATETIME     NULL COMMENT '最后修改时间',
  `ReceiveState`          INT          NOT NULL DEFAULT 0 COMMENT '领取状态',
  `UseState`              INT          NOT NULL DEFAULT 0 COMMENT '使用状态(单券状态)',
  `State`                 INT          NOT NULL DEFAULT 0 COMMENT '状态',
  `ReceiveTime`           DATETIME     NULL COMMENT '领取时间',
  `PICMID`                BIGINT       NOT NULL DEFAULT 0 COMMENT '投放ID',
  `TraceID`               VARCHAR(64)  NULL COMMENT '追踪ID(四级渠道ID)',
  `BussinessID`           VARCHAR(64)  NULL COMMENT '事务ID(三级渠道ID)',
  `ThirdPartyID`          VARCHAR(64)  NULL COMMENT '第三方ID(一级渠道ID)',
  `ThirdPartyName`        VARCHAR(255) NULL COMMENT '第三方名称(一级渠道名称)',
  `TPIID`                 VARCHAR(64)  NULL COMMENT '第三方ID子项ID(二级渠道ID)',
  `EntranceVoucherInfo`   TEXT         NULL COMMENT '场次信息(场次券专用)',
  `PlatformType`          INT          NOT NULL DEFAULT 0 COMMENT '券平台类别',
  `VerifiRuleVersionID`   BIGINT       NOT NULL DEFAULT 0 COMMENT '核销方版本ID',
  `CreateNodeType`        INT          NOT NULL DEFAULT 0 COMMENT '创建方节点类型',
  `CreateNodeID`          BIGINT       NOT NULL DEFAULT 0 COMMENT '创建方节点ID',
  `UseNodeType`           INT          NOT NULL DEFAULT 0 COMMENT '核销方节点类型',
  `UseNodeID`             BIGINT       NOT NULL DEFAULT 0 COMMENT '核销方节点ID',
  `UseNodeName`           VARCHAR(255) NULL COMMENT '核销方节点名',
  `SendChannel`           INT          NULL COMMENT '发放业务(CouponChangeChannelV2枚举值)',
  `SendNodeType`          INT          NOT NULL DEFAULT 0 COMMENT '发放方节点类型',
  `SendNodeID`            BIGINT       NOT NULL DEFAULT 0 COMMENT '发放方节点ID',
  `SendNodeName`          VARCHAR(255) NULL COMMENT '发放方节点名',
  `IsDonation`            TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否支持转赠',
  `IsExpireMsg`           TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否开启券过期提醒',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='卡券信息实体 V2';

CREATE INDEX `idx_vcode` ON `CardVoucherInfo` (`VCode`);
CREATE INDEX `idx_userid_usestate_id` ON `CardVoucherInfo` (`UserID`, `UseState`, `id` DESC);
CREATE INDEX `idx_usestate_createtime_operatortime` ON `CardVoucherInfo` (`UseState`, `CreateTime`, `OperatorTime`);
CREATE INDEX `idx_updatetime` ON `CardVoucherInfo` (`UpdateTime` DESC);
CREATE INDEX `idx_cvrid` ON `CardVoucherInfo` (`CVRID`);

-- ------------------------------------------------------------
-- CouponDonationInfo (券转赠记录信息表)
-- Mongo: Coupon_Ext.CouponDonationInfo
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `CouponDonationInfo` (
  `id`               BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(自增)',
  `DonationNo`       VARCHAR(64)  NULL COMMENT '转赠标识号(全表唯一GUID)',
  `NodeID`           BIGINT       NULL COMMENT '节点ID',
  `MallID`           BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃)',
  `CVRID`            BIGINT       NOT NULL DEFAULT 0 COMMENT '券模板ID',
  `CVIID`            BIGINT       NOT NULL DEFAULT 0 COMMENT '券ID',
  `Type`             INT          NOT NULL DEFAULT 0 COMMENT '卡券类型',
  `BestowUserID`     BIGINT       NOT NULL DEFAULT 0 COMMENT '赠与人UID',
  `BestowName`       VARCHAR(255) NULL COMMENT '赠与人姓名',
  `BestowMobile`     VARCHAR(32)  NULL COMMENT '赠与人手机号',
  `AcceptUserID`     BIGINT       NOT NULL DEFAULT 0 COMMENT '受赠人UID',
  `AcceptName`       VARCHAR(255) NULL COMMENT '受赠人姓名',
  `AcceptMobile`     VARCHAR(32)  NULL COMMENT '受赠人手机号',
  `AcceptTime`       DATETIME     NULL COMMENT '受赠领取时间',
  `DonationState`    INT          NOT NULL DEFAULT 0 COMMENT '转赠状态',
  `PlatformType`     INT          NOT NULL DEFAULT 0 COMMENT '券平台类别',
  `GroupID`          BIGINT       NOT NULL DEFAULT 0 COMMENT '集团ID(已废弃)',
  `GroupRuleID`      BIGINT       NOT NULL DEFAULT 0 COMMENT '集团券模板ID(已废弃)',
  `LevelType`        INT          NOT NULL DEFAULT 0 COMMENT '券所属层级(已废弃)',
  `CreateLevelType`  INT          NOT NULL DEFAULT 0 COMMENT '券层级创建类别(已废弃)',
  `State`            INT          NOT NULL DEFAULT 0 COMMENT '状态',
  `CreateTime`       DATETIME     NULL COMMENT '创建时间',
  `UpdateTime`       DATETIME     NULL COMMENT '最后修改时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='券转赠记录信息表';

CREATE UNIQUE INDEX `uk_donationno` ON `CouponDonationInfo` (`DonationNo`);
CREATE INDEX `idx_cviid` ON `CouponDonationInfo` (`CVIID`);
CREATE INDEX `idx_nodeid_state` ON `CouponDonationInfo` (`NodeID`, `State`);

-- ------------------------------------------------------------
-- CouponLifeCycle (券生命周期表 V2版)
-- Mongo: Coupon_Ext.CouponLifeCycle
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `CouponLifeCycle` (
  `id`                BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(自增)',
  `MallID`            BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃)',
  `OperatMallID`      BIGINT       NOT NULL DEFAULT 0 COMMENT '操作商场ID(已废弃)',
  `OperatMallName`    VARCHAR(255) NULL COMMENT '操作商场名称(已废弃)',
  `GroupID`           BIGINT       NOT NULL DEFAULT 0 COMMENT '集团ID(已废弃)',
  `ShopID`            BIGINT       NOT NULL DEFAULT 0 COMMENT '商户ID(已废弃)',
  `OperationType`     INT          NOT NULL DEFAULT 0 COMMENT '操作方(已废弃)',
  `OperateNodeType`   INT          NOT NULL DEFAULT 0 COMMENT '操作方节点类型',
  `OperateNodeID`     BIGINT       NOT NULL DEFAULT 0 COMMENT '操作方节点ID',
  `OperateNodeName`   VARCHAR(255) NULL COMMENT '操作方节点名',
  `CVRID`             BIGINT       NOT NULL DEFAULT 0 COMMENT '卡券模板ID',
  `CVIID`             BIGINT       NOT NULL DEFAULT 0 COMMENT '卡券ID',
  `UserID`            BIGINT       NOT NULL DEFAULT 0 COMMENT '用户ID',
  `UserIDOld`         BIGINT       NOT NULL DEFAULT 0 COMMENT '之前的用户ID',
  `CancelTypeList`    JSON         NULL COMMENT '撤销原因状态集合',
  `CancelDesc`        TEXT         NULL COMMENT '撤销核销原因描述',
  `ChangeType`        INT          NOT NULL DEFAULT 0 COMMENT '变更类型 领取/核销/过期/撤销核销/退回/冻结/删除',
  `ChangeTime`        DATETIME     NULL COMMENT '变更时间',
  `ChangeChannel`     INT          NOT NULL DEFAULT 0 COMMENT '变更渠道',
  `ChangePeopleID`    BIGINT       NOT NULL DEFAULT 0 COMMENT '变更人ID',
  `ChangePeople`      VARCHAR(255) NULL COMMENT '变更人',
  `ChangePlatform`    INT          NOT NULL DEFAULT 0 COMMENT '变更平台',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='券生命周期表(V2版)';

CREATE INDEX `idx_cvrid_cviid` ON `CouponLifeCycle` (`CVRID`, `CVIID`);
CREATE INDEX `idx_changetime` ON `CouponLifeCycle` (`ChangeTime` DESC);
CREATE INDEX `idx_operatenodeid_changetype` ON `CouponLifeCycle` (`OperateNodeID`, `ChangeType`);

-- ------------------------------------------------------------
-- EDGetCouponRecord (每日领券记录-投放)
-- Mongo: Coupon_Ext.EDGetCouponRecord
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `EDGetCouponRecord` (
  `id`             BIGINT      NOT NULL AUTO_INCREMENT COMMENT '主键(自增)',
  `MallID`         BIGINT      NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃)',
  `PICMID`         BIGINT      NOT NULL DEFAULT 0 COMMENT '投放ID',
  `Count`          INT         NOT NULL DEFAULT 0 COMMENT '领取数量',
  `GetTimeCount`   BIGINT      NOT NULL DEFAULT 0 COMMENT '领取日期',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='每日领券记录(投放)';

CREATE UNIQUE INDEX `uk_picmid_gettimecount` ON `EDGetCouponRecord` (`PICMID`, `GetTimeCount`);

-- ------------------------------------------------------------
-- PushHis (推送)
-- Mongo: Coupon_Ext.PushHis
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `PushHis` (
  `id`              BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `MallID`          BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID',
  `UserID`          BIGINT       NOT NULL DEFAULT 0 COMMENT '用户ID',
  `NowaDays`        BIGINT       NOT NULL DEFAULT 0 COMMENT '当天日期天数',
  `PushType`        INT          NOT NULL DEFAULT 0 COMMENT '推送类型',
  `PushState`       INT          NOT NULL DEFAULT 0 COMMENT '推送状态',
  `ResponseMsg`     JSON         NULL COMMENT '返回描述(已废弃)',
  `ResponseMsgStr`  TEXT         NULL COMMENT '返回描述String',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='推送';

CREATE INDEX `idx_mallid_userid_nowadays` ON `PushHis` (`MallID`, `UserID`, `NowaDays`);

-- ------------------------------------------------------------
-- ThirdPartyVCode (第三方VCode实体)
-- Mongo: Coupon_Ext.ThirdPartyVCode
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `ThirdPartyVCode` (
  `id`            VARCHAR(64)  NOT NULL COMMENT '主键(ASSIGN_UUID)',
  `BatchNumber`   VARCHAR(64)  NULL COMMENT '批次编号',
  `CVRID`         BIGINT       NOT NULL DEFAULT 0 COMMENT '卡券模板ID',
  `RuleNo`        VARCHAR(64)  NULL COMMENT '卡券模板编号',
  `CVIID`         BIGINT       NOT NULL DEFAULT 0 COMMENT '卡券ID',
  `Type`          INT          NOT NULL DEFAULT 0 COMMENT '卡券类型',
  `MallID`        BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃)',
  `VCode`         VARCHAR(64)  NULL COMMENT '验证码',
  `ImportTime`    DATETIME     NULL COMMENT '导入时间',
  `ImportID`      BIGINT       NOT NULL DEFAULT 0 COMMENT '导入者ID',
  `ImportName`    VARCHAR(255) NULL COMMENT '导入者姓名',
  `UsageTime`     DATETIME     NULL COMMENT '使用时间',
  `UseState`      INT          NOT NULL DEFAULT 0 COMMENT '使用状态',
  `State`         INT          NOT NULL DEFAULT 0 COMMENT '状态',
  `DeleteID`      BIGINT       NOT NULL DEFAULT 0 COMMENT '删除者ID',
  `DeleteName`    VARCHAR(255) NULL COMMENT '删除者姓名',
  `DeleteTime`    DATETIME     NULL COMMENT '删除时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='第三方VCode实体';

CREATE INDEX `idx_cvrid_usestate` ON `ThirdPartyVCode` (`CVRID`, `UseState`);
CREATE UNIQUE INDEX `uk_vcode` ON `ThirdPartyVCode` (`VCode`);

-- ------------------------------------------------------------
-- UserEDGetCouponRecord (每人每日领取记录)
-- Mongo: Coupon_Ext.UserEDGetCouponRecord
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `UserEDGetCouponRecord` (
  `id`             BIGINT      NOT NULL AUTO_INCREMENT COMMENT '主键(自增)',
  `MallID`         BIGINT      NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃)',
  `UID`            BIGINT      NOT NULL DEFAULT 0 COMMENT '用户ID',
  `PICMID`         BIGINT      NOT NULL DEFAULT 0 COMMENT '投放ID',
  `Count`          INT         NOT NULL DEFAULT 0 COMMENT '领取数量',
  `GetTimeCount`   BIGINT      NOT NULL DEFAULT 0 COMMENT '领取日期',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='每人每日领取记录';

CREATE UNIQUE INDEX `uk_picmid_uid_gettimecount` ON `UserEDGetCouponRecord` (`PICMID`, `UID`, `GetTimeCount`);

-- ------------------------------------------------------------
-- UserGetCouponRecord (用户领取券记录)
-- Mongo: Coupon_Ext.UserGetCouponRecord
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `UserGetCouponRecord` (
  `id`                    BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `MallID`   BIGINT      NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃)',
  `UID`      BIGINT      NOT NULL DEFAULT 0 COMMENT '用户ID',
  `PICMID`   BIGINT      NOT NULL DEFAULT 0 COMMENT '投放ID',
  `Count`    INT         NOT NULL DEFAULT 0 COMMENT '领取数量',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='用户领取券记录';

CREATE UNIQUE INDEX `uk_picmid_uid` ON `UserGetCouponRecord` (`PICMID`, `UID`);

-- ------------------------------------------------------------
-- Existing database migration (run separately, not in baseline)
-- 应用发布前，必须先按新唯一键合并重复行，再执行以下旧索引删除和新索引创建语句。
-- 只有新唯一索引创建成功后才能发布应用；此处不提供可能误删数据的自动清理 SQL。
/*
DROP INDEX `uk_mallid_picmid_gettimecount` ON `EDGetCouponRecord`;
DROP INDEX `uk_mallid_picmid_uid` ON `UserGetCouponRecord`;
DROP INDEX `uk_mallid_picmid_uid_gettimecount` ON `UserEDGetCouponRecord`;
CREATE UNIQUE INDEX `uk_picmid_gettimecount` ON `EDGetCouponRecord` (`PICMID`, `GetTimeCount`);
CREATE UNIQUE INDEX `uk_picmid_uid` ON `UserGetCouponRecord` (`PICMID`, `UID`);
CREATE UNIQUE INDEX `uk_picmid_uid_gettimecount` ON `UserEDGetCouponRecord` (`PICMID`, `UID`, `GetTimeCount`);
*/

-- ------------------------------------------------------------
-- VerCancelRecord (撤销核销)
-- Mongo: Coupon_Ext.VerCancelRecord
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `VerCancelRecord` (
  `id`                  VARCHAR(64)  NOT NULL COMMENT '主键(ASSIGN_UUID)',
  `MallID`              BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID',
  `CardVoucherRuleID`   BIGINT       NOT NULL DEFAULT 0 COMMENT '卡券模板ID',
  `CardVoucherInfoID`   BIGINT       NOT NULL DEFAULT 0 COMMENT '卡券ID',
  `Type`                INT          NOT NULL DEFAULT 0 COMMENT '卡券类型',
  `RuleNo`              VARCHAR(64)  NULL COMMENT '卡券模板编号',
  `Name`                VARCHAR(255) NULL COMMENT '卡券名称',
  `VCode`               VARCHAR(64)  NULL COMMENT '验证码',
  `NickName`            VARCHAR(255) NULL COMMENT '昵称',
  `Mobile`              VARCHAR(32)  NULL COMMENT '手机号码',
  `CancelTypeList`      JSON         NULL COMMENT '撤销原因状态集合',
  `CancelDesc`          TEXT         NULL COMMENT '撤销核销原因描述',
  `OperatorTime`        DATETIME     NULL COMMENT '核销时间',
  `CreateTime`          DATETIME     NULL COMMENT '撤销核销时间',
  `OperatorID`          BIGINT       NOT NULL DEFAULT 0 COMMENT '操作人ID',
  `Verification`        VARCHAR(255) NULL COMMENT '操作方(商场Or商家)',
  `OperatorName`        VARCHAR(255) NULL COMMENT '操作人名称',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='撤销核销';

-- ------------------------------------------------------------
-- MPPutInCouponInfo (后台发券详情表)
-- Mongo: Coupon_Ext.MPPutInCouponInfo
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `MPPutInCouponInfo` (
  `id`                    BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `MallID`                BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃,使用NodeID代替)',
  `NodeID`                BIGINT       NOT NULL DEFAULT 0 COMMENT '组织架构节点ID',
  `MPPICRID`              BIGINT       NOT NULL DEFAULT 0 COMMENT '后台发券模板ID',
  `UserID`                BIGINT       NOT NULL DEFAULT 0 COMMENT '用户ID',
  `PhoneNumber`           VARCHAR(32)  NULL COMMENT '手机号码',
  `CardNumber`            VARCHAR(64)  NULL COMMENT '会员卡号',
  `NickName`              VARCHAR(255) NULL COMMENT '昵称',
  `IsEnable`              TINYINT(1)   NULL COMMENT '是否启用',
  `IsSend`                TINYINT(1)   NULL COMMENT '是否已发送',
  `IsSuccess`             TINYINT(1)   NULL COMMENT '是否成功',
  `Desc`                  TEXT         NULL COMMENT '描述(重复用户、无效用户)',
  `CVIID`                 BIGINT       NOT NULL DEFAULT 0 COMMENT '券ID',
  `CVRID`                 BIGINT       NOT NULL DEFAULT 0 COMMENT '券模板ID',
  `Rank`                  INT          NOT NULL DEFAULT 1 COMMENT '排序',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='后台发券详情表';

CREATE INDEX `idx_nodeid_mppicrid` ON `MPPutInCouponInfo` (`NodeID`, `MPPICRID`);

-- ------------------------------------------------------------
-- DailySendCouponStatistics (发券统计-每日)
-- Mongo: Coupon_Ext.DailySendCouponStatistics
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `DailySendCouponStatistics` (
  `id`                BIGINT      NOT NULL AUTO_INCREMENT COMMENT '主键(自增)',
  `MallID`            BIGINT      NOT NULL DEFAULT 0 COMMENT '商场ID',
  `ShopID`            BIGINT      NOT NULL DEFAULT 0 COMMENT '商户ID',
  `CVRID`             BIGINT      NOT NULL DEFAULT 0 COMMENT '券模板ID',
  `Count`             BIGINT      NOT NULL DEFAULT 0 COMMENT '发券数量',
  `CreateTimeCount`   BIGINT      NOT NULL DEFAULT 0 COMMENT '日期的天数',
  `CreateTime`        DATETIME    NULL COMMENT '创建日期',
  `StatisticsType`    INT         NOT NULL DEFAULT 0 COMMENT '统计类别',
  `Only`              VARCHAR(255) NULL COMMENT '唯一值',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='发券统计(每日)';

CREATE UNIQUE INDEX `uk_only` ON `DailySendCouponStatistics` (`Only`);
CREATE INDEX `idx_mallid_shopid_cvrid` ON `DailySendCouponStatistics` (`MallID`, `ShopID`, `CVRID`);

-- ------------------------------------------------------------
-- DailyVerifyStatisticsV2 (每日核销统计)
-- Mongo: Coupon_Ext.DailyVerifyStatisticsV2
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `DailyVerifyStatisticsV2` (
  `id`                BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(自增)',
  `MallID`            BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID',
  `ShopID`            BIGINT       NOT NULL DEFAULT 0 COMMENT '商户ID',
  `CVRID`             BIGINT       NOT NULL DEFAULT 0 COMMENT '券模板ID',
  `Count`             BIGINT       NOT NULL DEFAULT 0 COMMENT '核销数量',
  `CancelCount`       BIGINT       NOT NULL DEFAULT 0 COMMENT '撤销核销数量',
  `CreateTimeCount`   BIGINT       NOT NULL DEFAULT 0 COMMENT '日期的天数',
  `CreateTime`        DATETIME     NULL COMMENT '创建日期',
  `StatisticsType`    INT          NOT NULL DEFAULT 0 COMMENT '统计类别',
  `Only`              VARCHAR(255) NULL COMMENT '唯一值',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='每日核销统计';

CREATE INDEX `idx_mallid_shopid_cvrid` ON `DailyVerifyStatisticsV2` (`MallID`, `ShopID`, `CVRID`);
CREATE UNIQUE INDEX `uk_only` ON `DailyVerifyStatisticsV2` (`Only`);

-- ------------------------------------------------------------
-- TotalSendCouponStatistics (发券统计-累计)
-- Mongo: Coupon_Ext.TotalSendCouponStatistics
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `TotalSendCouponStatistics` (
  `id`              BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(自增)',
  `MallID`          BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID',
  `ShopID`          BIGINT       NOT NULL DEFAULT 0 COMMENT '商户ID',
  `CVRID`           BIGINT       NOT NULL DEFAULT 0 COMMENT '券模板ID',
  `Count`           BIGINT       NOT NULL DEFAULT 0 COMMENT '发券数量',
  `UpdateTime`      DATETIME     NULL COMMENT '更新时间',
  `StatisticsType`  INT          NOT NULL DEFAULT 0 COMMENT '统计类别',
  `Only`            VARCHAR(255) NULL COMMENT '唯一值',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='发券统计(累计)';

CREATE UNIQUE INDEX `uk_only` ON `TotalSendCouponStatistics` (`Only`);
CREATE INDEX `idx_mallid_shopid_cvrid` ON `TotalSendCouponStatistics` (`MallID`, `ShopID`, `CVRID`);

-- ------------------------------------------------------------
-- TotalVerifyStatisticsV2 (累计核销统计实体)
-- Mongo: Coupon_Ext.TotalVerifyStatisticsV2
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `TotalVerifyStatisticsV2` (
  `id`              BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(自增)',
  `MallID`          BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID',
  `ShopID`          BIGINT       NOT NULL DEFAULT 0 COMMENT '商户ID',
  `CVRID`           BIGINT       NOT NULL DEFAULT 0 COMMENT '券模板ID',
  `Count`           BIGINT       NOT NULL DEFAULT 0 COMMENT '核销数量',
  `CancelCount`     BIGINT       NOT NULL DEFAULT 0 COMMENT '撤销核销数量',
  `UpdateTime`      DATETIME     NULL COMMENT '更新时间',
  `StatisticsType`  INT          NOT NULL DEFAULT 0 COMMENT '统计类别',
  `Only`            VARCHAR(255) NULL COMMENT '唯一值',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='累计核销统计实体';

CREATE INDEX `idx_mallid_shopid_cvrid` ON `TotalVerifyStatisticsV2` (`MallID`, `ShopID`, `CVRID`);
CREATE UNIQUE INDEX `uk_only` ON `TotalVerifyStatisticsV2` (`Only`);

-- ------------------------------------------------------------
-- UserGetRuleStatistics (用户领取券数量统计-券模板维度)
-- Mongo: Coupon_Ext.UserGetRuleStatistics
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `UserGetRuleStatistics` (
  `id`            BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `PlatformType`  INT          NOT NULL DEFAULT 0 COMMENT '券渠道',
  `MallID`        BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃,使用NodeID代替)',
  `NodeID`        BIGINT       NOT NULL DEFAULT 0 COMMENT '组织架构节点ID',
  `UserID`        BIGINT       NOT NULL DEFAULT 0 COMMENT '用户ID',
  `RuleID`        BIGINT       NOT NULL DEFAULT 0 COMMENT '券模板ID',
  `Count`         BIGINT       NOT NULL DEFAULT 0 COMMENT '发券数量',
  `UpdateTime`    DATETIME     NULL COMMENT '更新时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='用户领取券数量统计(券模板维度)';

CREATE UNIQUE INDEX `uk_ruleid_userid_nodeid` ON `UserGetRuleStatistics` (`RuleID`, `UserID`, `NodeID`);
CREATE INDEX `idx_userid_updatetime` ON `UserGetRuleStatistics` (`UserID`, `UpdateTime`);

-- ------------------------------------------------------------
-- ChangeCouponFollowUpTask (券变更后续流程补全任务)
-- Mongo: Coupon_Ext.ChangeCouponFollowUpTask
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `ChangeCouponFollowUpTask` (
  `id`              BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `CouponIDList`    JSON         NULL COMMENT '券ID集合',
  `ChangePlatform`  INT          NOT NULL DEFAULT 0 COMMENT '操作平台',
  `ChangeChannel`   INT          NOT NULL DEFAULT 0 COMMENT '操作渠道',
  `ChangePeopleID`  BIGINT       NOT NULL DEFAULT 0 COMMENT '变更人ID',
  `ChangePeople`    VARCHAR(255) NULL COMMENT '变更人名称',
  `ChangeType`      INT          NOT NULL DEFAULT 0 COMMENT '变更类型',
  `NodeType`        INT          NOT NULL DEFAULT 0 COMMENT '核销方节点类型',
  `NodeID`          BIGINT       NOT NULL DEFAULT 0 COMMENT '核销方节点ID',
  `NodeName`        VARCHAR(255) NULL COMMENT '核销方节点名',
  `IsPressIn`       TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否已压入队列',
  `IsLock`          TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否已锁定',
  `LockTime`        DATETIME     NULL COMMENT '锁定时间',
  `CreateTime`      DATETIME     NULL COMMENT '创建时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='券变更后续流程补全任务';

CREATE INDEX `idx_ispressin` ON `ChangeCouponFollowUpTask` (`IsPressIn`);

-- ------------------------------------------------------------
-- CouponExpiredNoticeTask (券过期后通知业务系统任务)
-- Mongo: Coupon_Ext.CouponExpiredNoticeTask
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `CouponExpiredNoticeTask` (
  `id`               BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `MallID`           BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃，使用NodeID代替)',
  `NodeID`           BIGINT       NOT NULL DEFAULT 0 COMMENT '核销方节点ID',
  `CVIID`            BIGINT       NOT NULL DEFAULT 0 COMMENT '券ID',
  `PutInChannelID`   BIGINT       NOT NULL DEFAULT 0 COMMENT '渠道分类ID',
  `BussinessID`      VARCHAR(64)  NULL COMMENT '事务ID(三级渠道ID)',
  `TraceID`          VARCHAR(64)  NULL COMMENT '追踪ID(四级渠道ID)',
  `OverdueTime`      DATETIME     NULL COMMENT '过期时间',
  `ExecuteCount`     INT          NOT NULL DEFAULT 0 COMMENT '执行次数',
  `IsProcess`        TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否已处理',
  `RequestResult`    JSON         NULL COMMENT '请求结果(Map<String,Boolean>)',
  `Request`          TEXT         NULL COMMENT '请求描述',
  `Response`         TEXT         NULL COMMENT '响应描述',
  `CreateTime`       DATETIME     NULL COMMENT '创建时间',
  `UpdateTime`       DATETIME     NULL COMMENT '更新时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='券过期后通知业务系统任务';

CREATE INDEX `idx_createtime` ON `CouponExpiredNoticeTask` (`CreateTime`);
CREATE INDEX `idx_isprocess` ON `CouponExpiredNoticeTask` (`IsProcess`);

-- ------------------------------------------------------------
-- CouponExpireTask (卡券过期任务)
-- Mongo: Coupon_Ext.CouponExpireTask
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `CouponExpireTask` (
  `id`                 BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `MallID`             BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃，使用NodeID代替)',
  `NodeID`             BIGINT       NOT NULL DEFAULT 0 COMMENT '节点ID',
  `CVIID`              BIGINT       NOT NULL DEFAULT 0 COMMENT '卡券ID',
  `PICID`              BIGINT       NOT NULL DEFAULT 0 COMMENT '发券业务ID',
  `OverdueTime`        DATETIME     NULL COMMENT '卡券过期时间',
  `ExecuteCount`       INT          NOT NULL DEFAULT 0 COMMENT '执行次数',
  `OverdueTimeFormat`  INT          NOT NULL DEFAULT 0 COMMENT '卡券过期时间格式化(yyyyMMdd)用作索引',
  `Desc`               TEXT         NULL COMMENT '描述',
  `CreateTime`         DATETIME     NULL COMMENT '创建时间',
  `UpdateTime`         DATETIME     NULL COMMENT '更新时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='卡券过期任务';

CREATE INDEX `idx_nodeid_overduetimeformat` ON `CouponExpireTask` (`NodeID`, `OverdueTimeFormat`);
CREATE INDEX `idx_overduetime` ON `CouponExpireTask` (`OverdueTime`);
CREATE INDEX `idx_picid_overduetime` ON `CouponExpireTask` (`PICID`, `OverdueTime`);

-- ------------------------------------------------------------
-- CouponUserComplementTask (卡券用户信息补全任务)
-- Mongo: Coupon_Ext.CouponUserComplementTask
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `CouponUserComplementTask` (
  `id`            BIGINT   NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `MallID`        BIGINT   NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃,使用NodeID代替)',
  `NodeID`        BIGINT   NOT NULL DEFAULT 0 COMMENT '组织架构节点ID',
  `CVIID`         BIGINT   NOT NULL DEFAULT 0 COMMENT '卡券ID',
  `ExecuteCount`  INT      NOT NULL DEFAULT 0 COMMENT '执行次数',
  `Desc`          TEXT     NULL COMMENT '描述',
  `CreateTime`    DATETIME NULL COMMENT '创建时间',
  `UpdateTime`    DATETIME NULL COMMENT '更新时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='卡券用户信息补全任务';

CREATE INDEX `idx_nodeid` ON `CouponUserComplementTask` (`NodeID`);

-- ------------------------------------------------------------
-- CouponUseStateNotifyTask (卡券状态变更通知任务)
-- Mongo: Coupon_Ext.CouponUseStateNotifyTask
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `CouponUseStateNotifyTask` (
  `id`             BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `MallID`         BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃，使用NodeID代替)',
  `NodeID`         BIGINT       NOT NULL DEFAULT 0 COMMENT '核销方节点ID',
  `CVIID`          BIGINT       NOT NULL DEFAULT 0 COMMENT '券ID',
  `ChangeType`     INT          NOT NULL DEFAULT 0 COMMENT '变更类型',
  `IsPressIn`      TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否已压入队列',
  `IsLock`         TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否已锁定',
  `LockTime`       DATETIME     NULL COMMENT '锁定时间',
  `CreateTime`     DATETIME     NULL COMMENT '任务创建时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='卡券状态变更通知任务';

CREATE INDEX `idx_cviid` ON `CouponUseStateNotifyTask` (`CVIID`);

-- ------------------------------------------------------------
-- MakeCouponUserTask (卡券补全用户信息任务)
-- Mongo: Coupon_Ext.MakeCouponUserTask
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `MakeCouponUserTask` (
  `id`            BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `CVIID`         BIGINT       NOT NULL DEFAULT 0 COMMENT '卡券ID',
  `ExecuteCount`  INT          NOT NULL DEFAULT 0 COMMENT '执行次数',
  `IsProcess`     TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否已处理',
  `Desc`          TEXT         NULL COMMENT '描述',
  `CreateTime`    DATETIME     NULL COMMENT '创建时间',
  `UpdateTime`    DATETIME     NULL COMMENT '更新时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='卡券补全用户信息任务';

-- ------------------------------------------------------------
-- MpSendMsgGroupTask (后台发券结束后的消息聚合任务表)
-- Mongo: Coupon_Ext.MpSendMsgGroupTask
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `MpSendMsgGroupTask` (
  `id`                      BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `MallID`                BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃)',
  `NodeID`                BIGINT       NOT NULL DEFAULT 0 COMMENT '组织架构节点Id',
  `MPPICRID`              BIGINT       NOT NULL DEFAULT 0 COMMENT '后台发券模板ID',
  `TaskStatus`              INT          NOT NULL DEFAULT 0 COMMENT '任务状态',
  `Count`                   INT          NOT NULL DEFAULT 0 COMMENT '任务执行次数',
  `Desc`                    TEXT         NULL COMMENT '备注',
  `ExecTime`                DATETIME     NULL COMMENT '任务下次执行时间',
  `CreateTime`              DATETIME     NULL COMMENT '创建时间',
  `UpdateTime`              DATETIME     NULL COMMENT '修改时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='后台发券结束后的消息聚合任务表';

CREATE INDEX `idx_taskstatus_count_exectime_createtime` ON `MpSendMsgGroupTask` (`TaskStatus`, `Count`, `ExecTime`, `CreateTime`);
CREATE UNIQUE INDEX `uk_mppicrid` ON `MpSendMsgGroupTask` (`MPPICRID`);

-- ------------------------------------------------------------
-- MPSendRequestTask (后台发券调用发券接口请求任务表)
-- Mongo: Coupon_Ext.MPSendRequestTask
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `MPSendRequestTask` (
  `id`                    BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `MallID`                BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃)',
  `NodeID`                BIGINT       NOT NULL DEFAULT 0 COMMENT '组织架构节点Id',
  `MPPICRID`              BIGINT       NOT NULL DEFAULT 0 COMMENT '后台发券模板ID',
  `CouponRequestJson`     LONGTEXT     NULL COMMENT '发券接口入参Json',
  `CouponResponseJson`    LONGTEXT     NULL COMMENT '发券接口回参Json',
  `UserItemListJson`      LONGTEXT     NULL COMMENT '用户信息集合Json',
  `PICMListJson`          LONGTEXT     NULL COMMENT '详细投放信息集合Json',
  `IsSuccess`             TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否执行成功',
  `IsLock`                TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否已锁定',
  `LockTime`              DATETIME     NULL COMMENT '锁定时间',
  `CreateTime`            DATETIME     NULL COMMENT '创建时间',
  `IsHFError`             TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '推送到hangfire是否失败',
  `PushHFCount`           INT          NOT NULL DEFAULT 0 COMMENT '尝试推送到hangfire的次数',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='后台发券调用发券接口请求任务表';

CREATE INDEX `idx_ishferror` ON `MPSendRequestTask` (`IsHFError`);

-- ------------------------------------------------------------
-- MpSendUserMsgTask (后台发券结束后给用户推送消息通知任务表)
-- Mongo: Coupon_Ext.MpSendUserMsgTask
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `MpSendUserMsgTask` (
  `id`                    BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `MallID`                BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃)',
  `NodeID`                BIGINT       NOT NULL DEFAULT 0 COMMENT '组织架构节点Id',
  `MPPICRID`              BIGINT       NOT NULL DEFAULT 0 COMMENT '后台发券模板ID',
  `UserID`                BIGINT       NOT NULL DEFAULT 0 COMMENT '用户ID',
  `Mobile`                VARCHAR(32)  NULL COMMENT '用户手机号',
  `SuccessCount`          INT          NOT NULL DEFAULT 0 COMMENT '发放成功的券数量',
  `TaskStatus`            INT          NOT NULL DEFAULT 0 COMMENT '任务状态',
  `Count`                 INT          NOT NULL DEFAULT 0 COMMENT '任务执行次数',
  `Desc`                  TEXT         NULL COMMENT '备注',
  `ExecTime`              DATETIME     NULL COMMENT '任务下次执行时间',
  `CreateTime`            DATETIME     NULL COMMENT '创建时间',
  `UpdateTime`            DATETIME     NULL COMMENT '修改时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='后台发券结束后给用户推送消息通知任务表';

CREATE INDEX `idx_mppicrid_taskstatus` ON `MpSendUserMsgTask` (`MPPICRID`, `TaskStatus`);
CREATE INDEX `idx_taskstatus_count_exectime_createtime` ON `MpSendUserMsgTask` (`TaskStatus`, `Count`, `ExecTime`, `CreateTime`);
CREATE UNIQUE INDEX `uk_userid_mppicrid` ON `MpSendUserMsgTask` (`UserID`, `MPPICRID`);

-- ------------------------------------------------------------
-- RuleEditJoinPartTask (券模板变更适用商场任务)
-- Mongo: Coupon_Ext.RuleEditJoinPartTask
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `RuleEditJoinPartTask` (
  `id`                BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `GroupID`           BIGINT       NOT NULL DEFAULT 0 COMMENT '集团ID',
  `CVRID`             BIGINT       NOT NULL DEFAULT 0 COMMENT '当前券模板ID',
  `UpdateCVRIDList`   JSON         NULL COMMENT '要修改的券模板ID集合',
  `CreateTime`        DATETIME     NULL COMMENT '创建时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='券模板变更适用商场任务';

CREATE INDEX `idx_cvrid` ON `RuleEditJoinPartTask` (`CVRID`);

-- ------------------------------------------------------------
-- SendAbandonedTask (已发券删除任务)
-- Mongo: Coupon_Ext.SendAbandonedTask
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `SendAbandonedTask` (
  `id`            BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `CouponIDList`  JSON         NULL COMMENT '券ID集合',
  `CreateTime`    DATETIME     NULL COMMENT '创建时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='已发券删除任务';

-- ------------------------------------------------------------
-- SendCouponFollowUpTask (发券接口后续流程补全任务)
-- Mongo: Coupon_Ext.SendCouponFollowUpTask
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `SendCouponFollowUpTask` (
  `id`              BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `CouponIDList`    JSON         NULL COMMENT '券ID集合',
  `ChangePlatform`  INT          NOT NULL DEFAULT 0 COMMENT '领取平台类型',
  `ChangeChannel`   INT          NOT NULL DEFAULT 0 COMMENT '操作渠道',
  `ChangePeopleID`  BIGINT       NOT NULL DEFAULT 0 COMMENT '变更人ID',
  `ChangePeople`    VARCHAR(255) NULL COMMENT '变更人名称',
  `IsPressIn`       TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否已压入队列',
  `IsLock`          TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否已锁定',
  `LockTime`        DATETIME     NULL COMMENT '锁定时间',
  `CreateTime`      DATETIME     NULL COMMENT '创建时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='发券接口后续流程补全任务';

CREATE INDEX `idx_ispressin` ON `SendCouponFollowUpTask` (`IsPressIn`);

-- ------------------------------------------------------------
-- SendCouponNoticeTask (领券通知任务)
-- Mongo: Coupon_Ext.SendCouponNoticeTask
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `SendCouponNoticeTask` (
  `id`             BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `MallID`         BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃,使用NodeID代替)',
  `NodeID`         BIGINT       NOT NULL DEFAULT 0 COMMENT '组织架构节点ID',
  `ChangeChannel`  INT          NOT NULL DEFAULT 0 COMMENT '操作渠道',
  `CVIList`        JSON         NULL COMMENT '卡券ID集合',
  `UserID`         BIGINT       NOT NULL DEFAULT 0 COMMENT '用户ID',
  `ExecuteCount`   INT          NOT NULL DEFAULT 0 COMMENT '执行次数',
  `IsProcess`      TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否已处理',
  `Request`        TEXT         NULL COMMENT '请求描述',
  `Response`       TEXT         NULL COMMENT '响应描述',
  `IsLock`         TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否已被锁住',
  `LockTime`       DATETIME     NULL COMMENT '被锁住的时间',
  `CreateTime`     DATETIME     NULL COMMENT '创建时间',
  `UpdateTime`     DATETIME     NULL COMMENT '更新时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='领券通知任务';

CREATE INDEX `idx_nodeid` ON `SendCouponNoticeTask` (`NodeID`);

-- ------------------------------------------------------------
-- CouponExpiredNoticeTask_Keep (券过期通知任务-留存)
-- Mongo: Coupon_Ext.CouponExpiredNoticeTask_Keep
-- 继承自 CouponExpiredNoticeTask，字段相同
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `CouponExpiredNoticeTask_Keep` (
  `id`               BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `MallID`           BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃，使用NodeID代替)',
  `NodeID`           BIGINT       NOT NULL DEFAULT 0 COMMENT '核销方节点ID',
  `CVIID`            BIGINT       NOT NULL DEFAULT 0 COMMENT '券ID',
  `PutInChannelID`   BIGINT       NOT NULL DEFAULT 0 COMMENT '渠道分类ID',
  `BussinessID`      VARCHAR(64)  NULL COMMENT '事务ID(三级渠道ID)',
  `TraceID`          VARCHAR(64)  NULL COMMENT '追踪ID(四级渠道ID)',
  `OverdueTime`      DATETIME     NULL COMMENT '过期时间',
  `ExecuteCount`     INT          NOT NULL DEFAULT 0 COMMENT '执行次数',
  `IsProcess`        TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否已处理',
  `RequestResult`    JSON         NULL COMMENT '请求结果(Map<String,Boolean>)',
  `Request`          TEXT         NULL COMMENT '请求描述',
  `Response`         TEXT         NULL COMMENT '响应描述',
  `CreateTime`       DATETIME     NULL COMMENT '创建时间',
  `UpdateTime`       DATETIME     NULL COMMENT '更新时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='券过期通知任务-留存';

CREATE INDEX `idx_bussinessid` ON `CouponExpiredNoticeTask_Keep` (`BussinessID`);
CREATE INDEX `idx_traceid` ON `CouponExpiredNoticeTask_Keep` (`TraceID`);
CREATE INDEX `idx_cviid` ON `CouponExpiredNoticeTask_Keep` (`CVIID`);

-- ------------------------------------------------------------
-- OperatingLog (操作日志实体)
-- Mongo: Coupon_Ext.OperatingLog
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `OperatingLog` (
  `id`             BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `MallID`         BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃)',
  `GroupID`        BIGINT       NOT NULL DEFAULT 0 COMMENT '集团ID(已废弃)',
  `Type`           INT          NOT NULL DEFAULT 0 COMMENT '日志类型',
  `SearchID`       VARCHAR(64)  NOT NULL DEFAULT '' COMMENT '查询标识',
  `OperatingDesc`  TEXT         NULL COMMENT '操作说明',
  `TableName`      VARCHAR(128) NULL COMMENT '表名',
  `ContentBefore`  TEXT         NULL COMMENT '操作之前的内容(存储实体)',
  `ContentAfter`   TEXT         NULL COMMENT '操作之后的内容(存储实体)',
  `OperatingID`    BIGINT       NOT NULL DEFAULT 0 COMMENT '操作人ID',
  `OperatingName`  VARCHAR(255) NULL COMMENT '操作人姓名',
  `OperatingTime`  DATETIME     NULL COMMENT '操作时间',
  `SysErrorMsg`    TEXT         NULL COMMENT '系统报错信息',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='操作日志实体';

CREATE INDEX `idx_tablename` ON `OperatingLog` (`TableName`);

-- ------------------------------------------------------------
-- OperatingLog_Keep (操作日志实体-存档)
-- Mongo: Coupon_Ext.OperatingLog_Keep
-- 继承自 OperatingLog，字段相同
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `OperatingLog_Keep` (
  `id`             BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `MallID`         BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃)',
  `GroupID`        BIGINT       NOT NULL DEFAULT 0 COMMENT '集团ID(已废弃)',
  `Type`           INT          NOT NULL DEFAULT 0 COMMENT '日志类型',
  `SearchID`       VARCHAR(64)  NOT NULL DEFAULT '' COMMENT '查询标识',
  `OperatingDesc`  TEXT         NULL COMMENT '操作说明',
  `TableName`      VARCHAR(128) NULL COMMENT '表名',
  `ContentBefore`  TEXT         NULL COMMENT '操作之前的内容(存储实体)',
  `ContentAfter`   TEXT         NULL COMMENT '操作之后的内容(存储实体)',
  `OperatingID`    BIGINT       NOT NULL DEFAULT 0 COMMENT '操作人ID',
  `OperatingName`  VARCHAR(255) NULL COMMENT '操作人姓名',
  `OperatingTime`  DATETIME     NULL COMMENT '操作时间',
  `SysErrorMsg`    TEXT         NULL COMMENT '系统报错信息',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='操作日志实体-存档';

CREATE INDEX `idx_tablename` ON `OperatingLog_Keep` (`TableName`);

-- ------------------------------------------------------------
-- SendCouponNoticeTask_Keep (领券通知任务-存档)
-- Mongo: Coupon_Ext.SendCouponNoticeTask_Keep
-- 继承自 SendCouponNoticeTask，字段相同
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `SendCouponNoticeTask_Keep` (
  `id`             BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `MallID`         BIGINT       NOT NULL DEFAULT 0 COMMENT '商场ID(已废弃,使用NodeID代替)',
  `NodeID`         BIGINT       NOT NULL DEFAULT 0 COMMENT '组织架构节点ID',
  `ChangeChannel`  INT          NOT NULL DEFAULT 0 COMMENT '操作渠道',
  `CVIList`        JSON         NULL COMMENT '卡券ID集合',
  `UserID`         BIGINT       NOT NULL DEFAULT 0 COMMENT '用户ID',
  `ExecuteCount`   INT          NOT NULL DEFAULT 0 COMMENT '执行次数',
  `IsProcess`      TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否已处理',
  `Request`        TEXT         NULL COMMENT '请求描述',
  `Response`       TEXT         NULL COMMENT '响应描述',
  `IsLock`         TINYINT(1)   NOT NULL DEFAULT 0 COMMENT '是否已被锁住',
  `LockTime`       DATETIME     NULL COMMENT '被锁住的时间',
  `CreateTime`     DATETIME     NULL COMMENT '创建时间',
  `UpdateTime`     DATETIME     NULL COMMENT '更新时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='领券通知任务-存档';

CREATE INDEX `idx_nodeid_changechannel` ON `SendCouponNoticeTask_Keep` (`NodeID`, `ChangeChannel`);
CREATE INDEX `idx_nodeid_userid` ON `SendCouponNoticeTask_Keep` (`NodeID`, `UserID`);

-- ------------------------------------------------------------
-- Sequence (自增序列表 — 用于预分配主键ID)
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `Sequence` (
  `Id`     VARCHAR(64) NOT NULL COMMENT '主键(序列名, 如 CardVoucherInfo)',
  `Value`  BIGINT      NOT NULL DEFAULT 0 COMMENT '当前值',
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='自增序列表';

-- ------------------------------------------------------------
-- SendOpenApiFailTask (券状态变更通知开放平台失败任务)
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `SendOpenApiFailTask` (
  `id`           BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `NodeID`       BIGINT       NOT NULL DEFAULT 0 COMMENT '组织节点ID',
  `Priority`     INT          NOT NULL DEFAULT 0 COMMENT '通道类别',
  `NotifyCode`   VARCHAR(64)  NULL COMMENT '通知code',
  `BizData`      TEXT         NULL COMMENT '业务数据（json字符串）',
  `Count`        INT          NOT NULL DEFAULT 0 COMMENT '任务执行次数',
  `Desc`         TEXT         NULL COMMENT '任务执行描述',
  `CreateTime`   DATETIME     NULL COMMENT '创建时间',
  `UpdateTime`   DATETIME     NULL COMMENT '更新时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='券状态变更通知开放平台失败任务';

-- ------------------------------------------------------------
-- KeepLog (卡券数据切割留存日志)
-- 实体: com.jd.mallcoo.cardvoucher.entity.log.KeepLog
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `KeepLog` (
  `id`              BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `TraceID`         VARCHAR(64)  NULL COMMENT '流程追踪ID',
  `TableName`       VARCHAR(128) NULL COMMENT '表名',
  `OperationCount`  INT          NOT NULL DEFAULT 0 COMMENT '操作的数据量',
  `Desc`            TEXT         NULL COMMENT '描述',
  `CreateTime`      DATETIME     NULL COMMENT '操作时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='卡券数据切割留存日志';

-- ------------------------------------------------------------
-- StatisticsLog (统计任务的日志)
-- 实体: com.jd.mallcoo.cardvoucher.entity.log.StatisticsLog
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `StatisticsLog` (
  `id`          BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(AUTO)',
  `LastCVIID`   BIGINT       NOT NULL DEFAULT 0 COMMENT '卡券ID(本次的最后一个ID)',
  `Desc`        TEXT         NULL COMMENT '备注',
  `CreateTime`  DATETIME     NULL COMMENT '操作时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='统计任务的日志';

-- ------------------------------------------------------------
-- CouponCodeExportTask (券码导出任务表)
-- 券码导出功能：先按券模板批量发券生成券码，再导出。此表驱动发券进度。
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `CouponCodeExportTask` (
  `id`                 BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(发券时作为一级渠道 ThirdPartyID)',
  `RuleID`             BIGINT       NOT NULL DEFAULT 0 COMMENT '券模板ID',
  `RuleNo`             VARCHAR(64)  NULL COMMENT '券模板编号(创建时快照)',
  `RuleName`           VARCHAR(255) NULL COMMENT '券模板名称(创建时快照,发券时作为 ThirdPartyName)',
  `NodeID`             BIGINT       NOT NULL DEFAULT 0 COMMENT '发券节点ID(=可发放方第一个有权限节点)',
  `ExportCount`        INT          NOT NULL DEFAULT 0 COMMENT '要导出/发放数量',
  `SuccessCount`       INT          NOT NULL DEFAULT 0 COMMENT '发券成功数',
  `FailCount`          INT          NOT NULL DEFAULT 0 COMMENT '最终失败数(RetryCount耗尽)',
  `TaskStatus`         INT          NOT NULL DEFAULT 0 COMMENT '处理状态(复用TaskStatusEnum:Wait1/Handling2/Success3)',
  `SendResult`         INT          NOT NULL DEFAULT 0 COMMENT '发放结果(CouponCodeExportSendResult:未开始0/全部成功1/部分成功2/全部失败3)',
  `UserExportTaskID`   BIGINT       NOT NULL DEFAULT 0 COMMENT '关联UserExportTask.id',
  `MpUserID`           BIGINT       NOT NULL DEFAULT 0 COMMENT '发起导出的后台用户ID',
  `MpUserName`         VARCHAR(128) NULL COMMENT '发起导出的后台用户名称',
  `LastProcessTime`    DATETIME     NULL COMMENT '上次处理时间(判定Handling超时重新捡起)',
  `CreateTime`         DATETIME     NULL COMMENT '创建时间',
  `UpdateTime`         DATETIME     NULL COMMENT '更新时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='券码导出任务表';

CREATE INDEX `idx_ruleid` ON `CouponCodeExportTask` (`RuleID`);
CREATE INDEX `idx_taskstatus` ON `CouponCodeExportTask` (`TaskStatus`);

-- ------------------------------------------------------------
-- CouponCodeExportDetail (券码导出任务明细表)
-- 每行对应一张待发券码；TPIID = 明细行自增主键 id。
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `CouponCodeExportDetail` (
  `id`            BIGINT       NOT NULL AUTO_INCREMENT COMMENT '主键(发券时作为二级渠道 TPIID)',
  `TaskID`        BIGINT       NOT NULL DEFAULT 0 COMMENT '券码导出任务ID(=一级 ThirdPartyID)',
  `BusinessID`    VARCHAR(64)  NULL COMMENT '三级渠道ID(UUID去连字符)',
  `TraceID`       VARCHAR(64)  NULL COMMENT '四级渠道ID(UUID去连字符,全局唯一,保证发券幂等)',
  `VCode`         VARCHAR(128) NULL COMMENT '发券成功后回写的券码',
  `SendState`     INT          NOT NULL DEFAULT 0 COMMENT '明细三态(CouponCodeExportDetailState:未发送0/发送成功1/发送失败2)',
  `RetryCount`    INT          NOT NULL DEFAULT 0 COMMENT '已重试次数(达3不再重试)',
  `FailReason`    VARCHAR(512) NULL COMMENT '最近一次失败原因',
  `CreateTime`    DATETIME     NULL COMMENT '创建时间',
  `UpdateTime`    DATETIME     NULL COMMENT '更新时间',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='券码导出任务明细表';

CREATE INDEX `idx_taskid_state` ON `CouponCodeExportDetail` (`TaskID`, `SendState`);
CREATE UNIQUE INDEX `uk_traceid` ON `CouponCodeExportDetail` (`TraceID`);
