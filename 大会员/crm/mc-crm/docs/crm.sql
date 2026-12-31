DROP TABLE user;;/*SkipError*/
CREATE TABLE user(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID' ,
    project_id BIGINT NOT NULL   COMMENT '项目' ,
    mobile VARCHAR(20) NOT NULL   COMMENT '手机号' ,
    nick_name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '昵称' ,
    avatar VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '头像' ,
    black_or_white TINYINT NOT NULL   COMMENT '黑白名单' ,
    data_source BIGINT NOT NULL   COMMENT '数据来源 from datadic biz_enum_value' ,
    business_source_id VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '业务ID' ,
    business_source_data VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '业务参数' ,
    origin_system BIGINT NOT NULL   COMMENT '来源系统 from datadic biz_enum_value' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '用户 用户主表';;

ALTER TABLE user COMMENT '用户';;
DROP TABLE user_active;;/*SkipError*/
CREATE TABLE user_active(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    user_id BIGINT NOT NULL   COMMENT '用户ID from user id' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    project_id BIGINT NOT NULL   COMMENT '激活项目ID from project id' ,
    active_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '激活时间' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '用户激活记录 ';;

ALTER TABLE user_active COMMENT '用户激活记录';;
DROP TABLE organize;;/*SkipError*/
CREATE TABLE organize(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '集团ID' ,
    name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '集团名称' ,
    business_pool_type TINYINT NOT NULL   COMMENT '业务池类型 0:未配置|1:会员积分池统一|2:会员积分池分开' ,
    og_desc VARCHAR(1024) NOT NULL  DEFAULT "" COMMENT '简介' ,
    is_empty TINYINT NOT NULL  DEFAULT 0 COMMENT '是否空集团 0:否|1:是' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '集团 ';;

ALTER TABLE organize COMMENT '集团';;
DROP TABLE project;;/*SkipError*/
CREATE TABLE project(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '项目ID' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    member_pool_id BIGINT NOT NULL   COMMENT '会员池ID from business id' ,
    bonus_pool_id BIGINT NOT NULL   COMMENT '积分池ID from business id' ,
    is_test TINYINT NOT NULL  DEFAULT 0 COMMENT '是否测试项目 0:否|1:是' ,
    project_type TINYINT NOT NULL  DEFAULT 1 COMMENT '项目类型 0:未配置|1:购物中心|2:写字楼|3:住宅|4:酒店|5:其他|' ,
    out_id VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '外部关联ID' ,
    pj_name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '项目名称' ,
    pj_name_en VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '项目英文名称' ,
    address VARCHAR(256) NOT NULL  DEFAULT "" COMMENT '地址' ,
    province_id BIGINT    COMMENT '省ID' ,
    province VARCHAR(32)    COMMENT '省' ,
    city_id BIGINT    COMMENT '市ID' ,
    city VARCHAR(32)    COMMENT '市' ,
    distrcits_id BIGINT    COMMENT '区ID' ,
    distrcits VARCHAR(32)    COMMENT '区' ,
    telphone VARCHAR(20) NOT NULL  DEFAULT "" COMMENT '联系电话' ,
    logo VARCHAR(128) NOT NULL  DEFAULT "" COMMENT 'logo' ,
    pj_desc VARCHAR(1024) NOT NULL  DEFAULT "" COMMENT '简介' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '项目 （商场，写字楼，酒店...）';;

ALTER TABLE project COMMENT '项目';;
DROP TABLE business_pool;;/*SkipError*/
CREATE TABLE business_pool(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '业务池ID' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    business_type TINYINT NOT NULL   COMMENT '业务池类型 0:未配置|1:会员池|2:积分池|3:会员积分池' ,
    name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '业务池名称' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '业务池 业务池';;

ALTER TABLE business_pool COMMENT '业务池';;
DROP TABLE bonus;;/*SkipError*/
CREATE TABLE bonus(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    bonus_pool_id BIGINT NOT NULL   COMMENT '积分池ID from businesspool id' ,
    user_id BIGINT NOT NULL   COMMENT '用户ID from user id' ,
    bonus DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '可用积分' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '积分表 ';;

ALTER TABLE bonus COMMENT '积分表';;
DROP TABLE member;;/*SkipError*/
CREATE TABLE member(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '会员ID' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    member_pool_id BIGINT NOT NULL   COMMENT '会员池ID from businesspool id' ,
    user_id BIGINT NOT NULL   COMMENT '用户ID from user id' ,
    mobile VARCHAR(20) NOT NULL   COMMENT '手机号' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID from project id' ,
    datasource BIGINT NOT NULL   COMMENT '数据来源 from datadic biz_enum_value' ,
    business_source_id VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '业务ID' ,
    business_source_data VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '业务参数' ,
    origin_system BIGINT NOT NULL   COMMENT '来源系统 from datadic biz_enum_value' ,
    card_no VARCHAR(32) NOT NULL   COMMENT '卡号' ,
    member_card_config_id BIGINT NOT NULL   COMMENT '卡等级ID' ,
    title VARCHAR(32) NOT NULL   COMMENT '卡等级名称' ,
    card_level TINYINT NOT NULL   COMMENT '卡级level' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '会员表 ';;

ALTER TABLE member COMMENT '会员表';;
DROP TABLE user_info;;/*SkipError*/
CREATE TABLE user_info(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    user_id BIGINT NOT NULL   COMMENT '用户ID from user id' ,
    user_name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '姓名' ,
    gender TINYINT NOT NULL  DEFAULT 0 COMMENT '性别 0:未配置|1:男|2:女|' ,
    age INT NOT NULL  DEFAULT 0 COMMENT '年龄' ,
    birthday DATE    COMMENT '生日' ,
    id_num VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '身份证号' ,
    email VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '邮箱' ,
    education TINYINT NOT NULL  DEFAULT 0 COMMENT '学历 0:未配置|1:初中|2:高中|3:专科|4:本科|5:研究生|6:博士|7:保密|' ,
    marital TINYINT NOT NULL  DEFAULT 0 COMMENT '婚姻状况 0:未配置|1:未婚|2:已婚|3:保密|' ,
    has_children TINYINT NOT NULL  DEFAULT 0 COMMENT '是否有子女 0:未配置|1:是|2:否|3:保密|' ,
    children_count INT NOT NULL  DEFAULT 0 COMMENT '子女个数' ,
    province_id BIGINT    COMMENT '省ID' ,
    province VARCHAR(32)    COMMENT '省' ,
    city_id BIGINT    COMMENT '市ID' ,
    city VARCHAR(32)    COMMENT '市' ,
    distrcits_id BIGINT    COMMENT '区ID' ,
    distrcits VARCHAR(32)    COMMENT '区' ,
    address VARCHAR(128) NOT NULL   COMMENT '详细地址' ,
    business VARCHAR(32) NOT NULL   COMMENT '职业' ,
    income TINYINT NOT NULL  DEFAULT 0 COMMENT '收入 0:未配置|1:3000以下|2:3000-5000|3:5000-8000|4:8000-15000|5:15000-20000|6:25000以上|7:保密' ,
    conveyance TINYINT NOT NULL  DEFAULT 0 COMMENT '交通工具 0:未配置|1:地铁|2:公交|3:自驾|4:骑行|5:步行|' ,
    wechat VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '微信号' ,
    reference VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '推荐人' ,
    invite_code VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '授权码' ,
    hobby_list json NOT NULL   COMMENT '业务爱好' ,
    third_card_no VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '第三方卡号' ,
    is_postal TINYINT NOT NULL  DEFAULT 1 COMMENT '是否接受邮递 0:否|1:是' ,
    car_no VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '车牌号' ,
    credentials_type TINYINT NOT NULL  DEFAULT 0 COMMENT '证件类型 0:未配置|1:身份证|2:军官证|3:护照|4:港澳居民通行证|5:台湾居民通行证|6:其他' ,
    credentials VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '证件号' ,
    child_birthday1 DATE    COMMENT '子女生日1' ,
    child_birthday2 DATE    COMMENT '子女生日2' ,
    child_birthday3 DATE    COMMENT '子女生日3' ,
    focusinfo_list json    COMMENT '关注信息' ,
    accept_info_type_list json    COMMENT '接受信息方式' ,
    shopping_interest_list json    COMMENT '购物喜好' ,
    active_interest_list json    COMMENT '活动喜好' ,
    remark1 VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '备注1' ,
    remark2 VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '备注2' ,
    remark3 VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '备注3' ,
    remark4 VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '备注4' ,
    remark5 VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '备注5' ,
    remark6 VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '备注6' ,
    remark7 VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '备注7' ,
    remark8 VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '备注8' ,
    remark9 VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '备注9' ,
    remark10 VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '备注10' ,
    remark11 VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '备注11' ,
    remark12 VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '备注12' ,
    remark13 VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '备注13' ,
    remark14 VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '备注14' ,
    remark15 VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '备注15' ,
    remark16 VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '备注16' ,
    remark17 VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '备注17' ,
    remark18 VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '备注18' ,
    remark19 VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '备注19' ,
    remark20 VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '备注20' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '用户资料 ';;

ALTER TABLE user_info COMMENT '用户资料';;
DROP TABLE member_card_config;;/*SkipError*/
CREATE TABLE member_card_config(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    member_pool_id BIGINT NOT NULL   COMMENT '会员池ID from businesspool id' ,
    title VARCHAR(32) NOT NULL   COMMENT '卡样名称' ,
    code VARCHAR(32) NOT NULL   COMMENT '卡样类别代码' ,
    card_level TINYINT NOT NULL   COMMENT '卡样等级' ,
    is_default TINYINT NOT NULL   COMMENT '是否默认等级' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '会员卡等级 ';;

ALTER TABLE member_card_config COMMENT '会员卡等级';;
DROP TABLE grade_change_rule;;/*SkipError*/
CREATE TABLE grade_change_rule(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    member_pool_id BIGINT NOT NULL   COMMENT '业务池ID from businesspool id' ,
    grade_type TINYINT NOT NULL   COMMENT '升降级类型 0:未设置|1:升级2:降级|3:保级' ,
    current_mcc_id BIGINT NOT NULL   COMMENT '当前卡等级' ,
    position_mcc_id BIGINT NOT NULL   COMMENT '目标卡等级' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '会员升降级规则 ';;

ALTER TABLE grade_change_rule COMMENT '会员升降级规则';;
DROP TABLE grade_condition;;/*SkipError*/
CREATE TABLE grade_condition(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    member_pool_id BIGINT NOT NULL   COMMENT '会员池ID from businesspool id' ,
    grade_change_rule_id BIGINT NOT NULL   COMMENT '升降级规则ID from gradechangerule id' ,
    degrade_time_condition TINYINT NOT NULL   COMMENT '降级时间条件' ,
    upgrade_time_condition TINYINT NOT NULL   COMMENT '升级时间条件' ,
    degrade_condition TINYINT NOT NULL   COMMENT '降级条件' ,
    upgrade_condition TINYINT NOT NULL   COMMENT '升级条件' ,
    condition_value DECIMAL(32,10) NOT NULL   COMMENT '升级数值' ,
    gradetime_year_condition TINYINT NOT NULL   COMMENT '升降级时间年度条件' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '升降级规则条件 ';;

ALTER TABLE grade_condition COMMENT '升降级规则条件';;
DROP TABLE grade_record;;/*SkipError*/
CREATE TABLE grade_record(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    project_id BIGINT NOT NULL  DEFAULT 0 COMMENT '项目ID from project id' ,
    member_pool_id BIGINT NOT NULL   COMMENT '会员池ID from business id' ,
    grade_type TINYINT NOT NULL  DEFAULT 0 COMMENT '升降级类型 0:未设置|1:升级|2：降级' ,
    card_no VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '卡号' ,
    user_id BIGINT NOT NULL   COMMENT '用户id from user id' ,
    member_id BIGINT NOT NULL   COMMENT '会员id from member id' ,
    consume_bonus_id BIGINT NOT NULL   COMMENT '消费积分id' ,
    mobile VARCHAR(32) NOT NULL   COMMENT '手机号' ,
    is_create_card TINYINT NOT NULL  DEFAULT 0 COMMENT '是否创建卡 0:否|1:是' ,
    title_after VARCHAR(32) NOT NULL   COMMENT '调整后卡样名称' ,
    card_type_after_id BIGINT NOT NULL   COMMENT '调整后卡样id' ,
    title_before VARCHAR(32) NOT NULL   COMMENT '调整前卡样名称' ,
    card_type_before_id BIGINT NOT NULL   COMMENT '调整前卡样id' ,
    is_hand_adjustment TINYINT NOT NULL  DEFAULT 0 COMMENT '是否手动调整 0:否|1:是' ,
    bonus DECIMAL(32,2) NOT NULL   COMMENT '升级后积分值' ,
    is_recalculate_create TINYINT NOT NULL  DEFAULT 0 COMMENT '是否属于重算记录 0:否|1:是' ,
    is_invalid TINYINT NOT NULL  DEFAULT 0 COMMENT '是否属于无效记录 0:否|1:是' ,
    remark VARCHAR(32) NOT NULL   COMMENT '备注' ,
    grade_change_rule_id BIGINT NOT NULL  DEFAULT 0 COMMENT '升降级规则ID' ,
    grade_change_type TINYINT NOT NULL  DEFAULT 0 COMMENT '升降级变更类型 0:未设置|1:自动升降级|2:手工调整|' ,
    start_time DATETIME(3)    COMMENT '计算开始时间' ,
    end_time DATETIME(3)    COMMENT '计算结束时间' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '升降级记录表 ';;

ALTER TABLE grade_record COMMENT '升降级记录表';;
DROP TABLE data_dic;;/*SkipError*/
CREATE TABLE data_dic(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    biz_type TINYINT NOT NULL   COMMENT '业务类型' ,
    biz_name VARCHAR(32) NOT NULL   COMMENT '业务名称' ,
    biz_enum_name VARCHAR(32) NOT NULL   COMMENT '业务枚举名称' ,
    biz_enum_value VARCHAR(32) NOT NULL   COMMENT '业务枚举值' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '数据字典 ';;

ALTER TABLE data_dic COMMENT '数据字典';;
DROP TABLE bonus_config;;/*SkipError*/
CREATE TABLE bonus_config(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    bonus_pool_id BIGINT NOT NULL   COMMENT '积分池ID from businesspool id' ,
    bonus_ex_deadline INT NOT NULL  DEFAULT 7 COMMENT '消费兑换积分有效期' ,
    bonus_limit_setting TINYINT NOT NULL  DEFAULT 1 COMMENT '超上限积分处理方式 0:未配置|1:消费积0分，其他驳回|2:进超上限审核列表|' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '积分配置 ';;

ALTER TABLE bonus_config COMMENT '积分配置';;
DROP TABLE bonus_history_user;;/*SkipError*/
CREATE TABLE bonus_history_user(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    bonus_pool_id BIGINT NOT NULL   COMMENT '积分池ID from businesspool id' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID from project id' ,
    user_id BIGINT NOT NULL   COMMENT '用户ID from user id' ,
    business_source_id VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '业务ID' ,
    business_source_data VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '业务参数' ,
    shop_id BIGINT NOT NULL  DEFAULT 0 COMMENT '商户ID' ,
    member_id BIGINT NOT NULL  DEFAULT 0 COMMENT '会员ID' ,
    bonus_id BIGINT NOT NULL  DEFAULT 0 COMMENT '积分ID' ,
    card_no VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '会员卡号' ,
    mobile VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '用户手机号' ,
    bonus_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '积分时间' ,
    refid VARCHAR(128) NOT NULL   COMMENT '外部单号' ,
    bonus_action INT NOT NULL   COMMENT '积分动作' ,
    action_name VARCHAR(32) NOT NULL   COMMENT '动作名称' ,
    bonus DECIMAL(32,2) NOT NULL   COMMENT '变更积分' ,
    useable_bonus DECIMAL(32,2) NOT NULL   COMMENT '可用积分' ,
    real_bonus DECIMAL(32,2) NOT NULL   COMMENT '实际积分' ,
    is_return_bonus TINYINT NOT NULL  DEFAULT 0 COMMENT '是否属于积分退还 0:否|1:是' ,
    bhu_desc VARCHAR(256) NOT NULL  DEFAULT "" COMMENT '描述' ,
    other VARCHAR(256) NOT NULL  DEFAULT "" COMMENT '预留拓展子段' ,
    calculate_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '计算时间' ,
    audit_status TINYINT NOT NULL  DEFAULT 0 COMMENT '审核状态 0:未设置|1:已通过|2:已关闭|3:待审核|' ,
    auditor VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '审核人' ,
    auditor_id BIGINT NOT NULL  DEFAULT 0 COMMENT '审核人ID' ,
    audit_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '审核时间' ,
    audit_remark VARCHAR(256) NOT NULL  DEFAULT "" COMMENT '审核备注' ,
    exceed_limit_reason VARCHAR(256) NOT NULL  DEFAULT "" COMMENT '超上限原因' ,
    audit_index BIGINT NOT NULL   COMMENT '审核通过后自增长Inex' ,
    device_type TINYINT NOT NULL  DEFAULT 0 COMMENT '设备类型 0:未设置|1:android|2:ios|3:web|' ,
    channel1 VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '应用一级渠道' ,
    channel2 VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '应用二级渠道' ,
    channel3 VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '应用三级渠道' ,
    expand VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '拓展渠道' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '会员积分变更历史 ';;

ALTER TABLE bonus_history_user COMMENT '会员积分变更历史';;
DROP TABLE bonus_limit;;/*SkipError*/
CREATE TABLE bonus_limit(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    bonus_pool_id BIGINT NOT NULL   COMMENT '积分池ID from businesspool id' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID from project id' ,
    total_bonus_day DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '每天积分总上限' ,
    total_bonus_per_day DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '每天积分个人总上限' ,
    bonus_action INT NOT NULL  DEFAULT 0 COMMENT '积分类型 from data_dic' ,
    total_times_day INT NOT NULL  DEFAULT 0 COMMENT '每天次数总上限' ,
    total_times_per_day INT NOT NULL  DEFAULT 0 COMMENT '每天个人次总上限' ,
    total_bonus_per_month DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '每月个人积分总上限' ,
    total_times_per_month INT NOT NULL  DEFAULT 0 COMMENT '每月个人次数总上限' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '积分上限 ';;

ALTER TABLE bonus_limit COMMENT '积分上限';;
DROP TABLE bonus_action_statistics;;/*SkipError*/
CREATE TABLE bonus_action_statistics(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    bonus_pool_id BIGINT NOT NULL   COMMENT '积分池ID from businesspool id' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID from project id' ,
    bonus_action INT NOT NULL   COMMENT '积分类型 from data_dic biz_enum_value' ,
    stat_date DATE NOT NULL   COMMENT '统计日期' ,
    stat_bonus DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '累计积分' ,
    stat_count INT NOT NULL  DEFAULT 0 COMMENT '累计次数' ,
    user_id BIGINT NOT NULL  DEFAULT 0 COMMENT '用户id from user id' ,
    shop_id BIGINT NOT NULL  DEFAULT 0 COMMENT '商户id from shop id' ,
    statistic_type TINYINT NOT NULL  DEFAULT 0 COMMENT '统计类型 0:未设置|1:商场日统计|2:商场用户日统计|3:商户日统计|4:商户用户日统计|5:商场用户月统计|8:商户用户月统计|' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '积分类型统计(积分上限使用) ';;

ALTER TABLE bonus_action_statistics COMMENT '积分类型统计(积分上限使用)';;
DROP TABLE user_sns_info;;/*SkipError*/
CREATE TABLE user_sns_info(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID from project id' ,
    user_id BIGINT NOT NULL  DEFAULT 0 COMMENT '用户id from user id' ,
    union_id VARCHAR(128)    COMMENT '平台统一ID' ,
    open_id VARCHAR(128)    COMMENT '平台公账号ID' ,
    sns_enum TINYINT    COMMENT 'SNS类别 from data_dic biz_enum_value' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '用户与openid关联表 ';;

ALTER TABLE user_sns_info COMMENT '用户与openid关联表';;
DROP TABLE member_pool_config;;/*SkipError*/
CREATE TABLE member_pool_config(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    member_pool_id BIGINT NOT NULL   COMMENT '会员池ID from businesspool id' ,
    is_cardno_default TINYINT NOT NULL  DEFAULT 1 COMMENT '是否默认卡号规则 0:否|1:是' ,
    cardno_pre VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '自定义卡号前缀' ,
    cardno_length INT NOT NULL  DEFAULT 7 COMMENT '卡号长度' ,
    fiscal_start_month INT NOT NULL  DEFAULT 1 COMMENT '财年月份' ,
    is_auto_upgrade TINYINT NOT NULL  DEFAULT 0 COMMENT '是否开启自动升级 0:否|1:是' ,
    is_auto_degrade TINYINT NOT NULL  DEFAULT 0 COMMENT '是否开启自动降级 0:否|1:是' ,
    is_degrade_calculate TINYINT NOT NULL  DEFAULT 0 COMMENT '是否开启降级计算 0:否|1:是' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '会员池配置 ';;

ALTER TABLE member_pool_config COMMENT '会员池配置';;
DROP TABLE user_tag;;/*SkipError*/
CREATE TABLE user_tag(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID from project id' ,
    user_id BIGINT NOT NULL  DEFAULT 0 COMMENT '用户ID from user id' ,
    tags json NOT NULL   COMMENT '用户标签' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '用户标签 ';;

ALTER TABLE user_tag COMMENT '用户标签';;
DROP TABLE tags;;/*SkipError*/
CREATE TABLE tags(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID from project id' ,
    name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '标签名称' ,
    tag_desc VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '标签描述' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '项目标签 ';;

ALTER TABLE tags COMMENT '项目标签';;
DROP TABLE cons_bonus_history;;/*SkipError*/
CREATE TABLE cons_bonus_history(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    bonus_pool_id BIGINT NOT NULL   COMMENT '积分池ID from businesspool id' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID from project id' ,
    user_id BIGINT NOT NULL   COMMENT '用户ID from user id' ,
    mobile VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '用户手机号' ,
    business_source_id VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '业务ID' ,
    business_source_data VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '业务参数' ,
    shop_id BIGINT NOT NULL  DEFAULT 0 COMMENT '商户ID' ,
    shop_name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '商户名称' ,
    shop_code VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '商户编号' ,
    member_id BIGINT NOT NULL  DEFAULT 0 COMMENT '会员ID' ,
    card_no VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '会员卡号' ,
    bonus_id BIGINT NOT NULL  DEFAULT 0 COMMENT '积分ID' ,
    commerical_type_id BIGINT NOT NULL  DEFAULT 0 COMMENT '业态ID' ,
    commerical_type_name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '业态名称' ,
    amount DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '消费金额' ,
    real_amount DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '实际消费金额' ,
    return_amount DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '已退消费金额' ,
    return_bonus DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '已退消费积分' ,
    return_lock TINYINT NOT NULL  DEFAULT 0 COMMENT '退货单lock 0:否|1:是' ,
    cons_refund_type TINYINT NOT NULL  DEFAULT 1 COMMENT '退单状态 0:未配置|1:未退单|2:退单中|3:退单完成|' ,
    is_join_return TINYINT NOT NULL  DEFAULT 0 COMMENT '是否参与满赠 0:否|1:是' ,
    current_return_id BIGINT NOT NULL  DEFAULT 0 COMMENT '当前处理的退单ID 当前处理的退单ID' ,
    scale DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '积分消费比例' ,
    trade_id VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '内部交易编号' ,
    trade_no VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '交易单号' ,
    trade_serial_no VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '交易流水号（监听盒子生成的唯一的交易流水号）' ,
    device_id VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '设备ID' ,
    trade_time DATETIME(3) NOT NULL   COMMENT '交易时间' ,
    cons_bonus_origin TINYINT    COMMENT '消费积分来源 0:未配置|1:posbox|2:扫码积分|3:客服台积分|4:拍照积分|5:pos机|6:线下CRM|7:口碑|8:平安付|9:点评|' ,
    bonus DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '积分' ,
    real_bonus DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '实际积分' ,
    cbg_remark VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '描述' ,
    other VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '预留拓展字段' ,
    bonus_calculate_detail VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '积分计算详情' ,
    audit_status TINYINT NOT NULL  DEFAULT 2 COMMENT '审核状态 0:未配置|1:已关闭|2:已通过|3:待审核|' ,
    card_type_id BIGINT NOT NULL  DEFAULT 0 COMMENT '当前卡等级ID' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '消费积分记录 ';;

ALTER TABLE cons_bonus_history COMMENT '消费积分记录';;
DROP TABLE consume_sku;;/*SkipError*/
CREATE TABLE consume_sku(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID' ,
    goods_name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '商品名称' ,
    sku_number VARCHAR(32) NOT NULL  DEFAULT "" COMMENT 'sku编号' ,
    goods_type VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '商品类别' ,
    goods_unit_cost DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '商品单价' ,
    goods_number DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '数量' ,
    goods_total_price DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '总价（原价）' ,
    discounts_amount DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '优惠金额' ,
    deal_with_amount DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '应付金额' ,
    trade_id VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '内部交易编号' ,
    biz_remark VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '备注' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '消费SKU ';;

ALTER TABLE consume_sku COMMENT '消费SKU';;
DROP TABLE consume;;/*SkipError*/
CREATE TABLE consume(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID' ,
    user_id BIGINT NOT NULL  DEFAULT 0 COMMENT '用户ID from user id' ,
    member_id BIGINT NOT NULL  DEFAULT 0 COMMENT '会员ID' ,
    bonus_id BIGINT NOT NULL  DEFAULT 0 COMMENT '积分ID' ,
    trade_id VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '内部交易编号' ,
    ref_id VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '业务关联ID' ,
    shop_id BIGINT NOT NULL  DEFAULT 0 COMMENT '商户ID' ,
    shop_code VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '第三方商户编号' ,
    amount DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '交易金额' ,
    trade_serial_no VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '交易流水号' ,
    trade_no VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '交易单号' ,
    device_id VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '设备ID' ,
    trade_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '交易时间' ,
    is_complate TINYINT NOT NULL  DEFAULT 1 COMMENT '是否整单 0:否|1:是' ,
    cons_bonusorigin TINYINT NOT NULL  DEFAULT 0 COMMENT '消费积分来源 0:未配置' ,
    c_desc VARCHAR(128) NOT NULL   COMMENT '描述' ,
    other VARCHAR(128) NOT NULL   COMMENT '预留拓展字段' ,
    total_amount DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '订单总金额 应付金额+优惠金额' ,
    promotion_amount DECIMAL(32,2) NOT NULL   COMMENT '优惠金额' ,
    business_source_id VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '业务ID' ,
    business_source_data VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '业务参数' ,
    device_type TINYINT NOT NULL  DEFAULT 0 COMMENT '设备类型 0:未设置|1:android|2:ios|3:web|' ,
    channel1 VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '应用一级渠道' ,
    channel2 VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '应用二级渠道' ,
    channel3 VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '应用三级渠道' ,
    expand VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '拓展渠道' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '消费表 ';;

ALTER TABLE consume COMMENT '消费表';;
DROP TABLE consume_pay;;/*SkipError*/
CREATE TABLE consume_pay(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID' ,
    user_id BIGINT NOT NULL  DEFAULT 0 COMMENT '用户ID from user id' ,
    member_id BIGINT NOT NULL  DEFAULT 0 COMMENT '会员ID' ,
    bonus_id BIGINT NOT NULL  DEFAULT 0 COMMENT '积分ID' ,
    trade_id VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '内部交易编号' ,
    ref_id VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '业务关联ID' ,
    trade_serial_no VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '交易流水号' ,
    trade_no VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '交易单号' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    consume_id BIGINT NOT NULL  DEFAULT 0 COMMENT '消费单ID' ,
    pay_type TINYINT NOT NULL  DEFAULT 0 COMMENT '支付方式 0:未配置' ,
    amount DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '支付金额' ,
    pay_no VARCHAR(128) NOT NULL   COMMENT '支付单号' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '消费支付表 ';;

ALTER TABLE consume_pay COMMENT '消费支付表';;
DROP TABLE consume_promotion;;/*SkipError*/
CREATE TABLE consume_promotion(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID' ,
    user_id BIGINT NOT NULL  DEFAULT 0 COMMENT '用户ID from user id' ,
    member_id BIGINT NOT NULL  DEFAULT 0 COMMENT '会员ID' ,
    bonus_id BIGINT NOT NULL  DEFAULT 0 COMMENT '积分ID' ,
    trade_id VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '内部交易编号' ,
    ref_id VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '业务关联ID' ,
    trade_serial_no VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '交易流水号' ,
    trade_no VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '交易单号' ,
    consume_id BIGINT NOT NULL  DEFAULT 0 COMMENT '消费单ID' ,
    promotion_type TINYINT   DEFAULT 0 COMMENT '优惠类型 0:未配置' ,
    rule_no VARCHAR(128)    COMMENT '优惠规则编码' ,
    no VARCHAR(128)    COMMENT '优惠码' ,
    cp_desc VARCHAR(128)    COMMENT '优惠说明' ,
    amount DECIMAL(32,2)    COMMENT '优惠金额' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '消费优惠表 ';;

ALTER TABLE consume_promotion COMMENT '消费优惠表';;
DROP TABLE bonus_rule;;/*SkipError*/
CREATE TABLE bonus_rule(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID' ,
    bonus_pool_id BIGINT NOT NULL   COMMENT '积分池ID from businesspool id' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID' ,
    rule_name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '规则名称' ,
    rule_level TINYINT NOT NULL   COMMENT '规则层级' ,
    effective_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '生效日期' ,
    is_simple_rule_mode TINYINT NOT NULL  DEFAULT 1 COMMENT '换算规则是否为简易模式 0:否|1:是' ,
    computing_mode TINYINT NOT NULL  DEFAULT 1 COMMENT '积分计算方式 0:未配置' ,
    mcc_rule_list json NOT NULL   COMMENT '会员卡类型' ,
    category_list json NOT NULL   COMMENT '业态ID集合' ,
    shop_list json NOT NULL   COMMENT '商户ID集合' ,
    rule_item_list json NOT NULL   COMMENT '积分规则明细' ,
    mbr_desc VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '描述' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '消费积分规则 ';;

ALTER TABLE bonus_rule COMMENT '消费积分规则';;
DROP TABLE bonus_activity_rule;;/*SkipError*/
CREATE TABLE bonus_activity_rule(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID' ,
    bonus_pool_id BIGINT NOT NULL   COMMENT '积分池ID from businesspool id' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID' ,
    rule_name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '规则名称' ,
    start_time DATETIME(3) NOT NULL   COMMENT '开始日期' ,
    end_time DATETIME(3) NOT NULL   COMMENT '结束日期' ,
    join_time_type TINYINT NOT NULL  DEFAULT 0 COMMENT '参与时间类型 0:未配置|1:全部|2:每月|3:每周|' ,
    join_time_detail json    COMMENT '参与时间详情' ,
    is_birthday TINYINT NOT NULL  DEFAULT 0 COMMENT '是否本人生日 0:否|1:是' ,
    birthday_type TINYINT NOT NULL  DEFAULT 0 COMMENT '本人生日积分类型 0:未配置|1:生日当天|2:生日当月|3:生日当周|' ,
    is_filial_birthday TINYINT   DEFAULT 0 COMMENT '是否子女生日 0:否|1:是' ,
    filial_birthday_type TINYINT   DEFAULT 0 COMMENT '子女生日积分类型 0:未配置|1:生日当天|2:生日当月|3:生日当周|' ,
    mcc_id_list json    COMMENT '会员卡类型' ,
    external_system_list json    COMMENT '外部系统条件限制' ,
    enjoy_alone TINYINT   DEFAULT 0 COMMENT '是否叠加 0:否|1:是' ,
    multiple INT NOT NULL  DEFAULT 1 COMMENT '倍率' ,
    category_list json    COMMENT '业态集合' ,
    shop_list json    COMMENT '商户集合' ,
    activity_clear_time_type TINYINT NOT NULL  DEFAULT 0 COMMENT '活动积分清零时间 0:未配置|1:无需单独清零|2:在固定时间点清零|3:一定时长清零|' ,
    activity_clear_time DATETIME(3)    COMMENT '清零时间' ,
    clear_delay_days INT NOT NULL  DEFAULT 0 COMMENT '清零推后天数' ,
    is_limite_num TINYINT NOT NULL  DEFAULT 0 COMMENT '是否次数限制 0:否|1:是' ,
    limite_type TINYINT NOT NULL  DEFAULT 0 COMMENT '次数限制类型 0:未配置|1:活动期间每人|2:活动期间每人每天|3:活动期间每人每周|4:活动期间每人每月|' ,
    limite_num INT NOT NULL  DEFAULT 0 COMMENT '次数限制次数' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '消费积分活动规则 ';;

ALTER TABLE bonus_activity_rule COMMENT '消费积分活动规则';;
DROP TABLE active_bonus_rule;;/*SkipError*/
CREATE TABLE active_bonus_rule(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID' ,
    bonus_pool_id BIGINT NOT NULL   COMMENT '积分池ID from businesspool id' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID' ,
    rule_name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '规则名称' ,
    bonus_action TINYINT NOT NULL  DEFAULT 0 COMMENT '积分动作 for data_dic' ,
    action_name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '动作名称' ,
    reward_fields_type TINYINT NOT NULL  DEFAULT 1 COMMENT '奖励要求字段 0:未配置|1:全部字段|2:必填字段' ,
    bonus DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '获得积分' ,
    weight INT NOT NULL  DEFAULT 0 COMMENT '权重' ,
    start_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '开始日期' ,
    end_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '结束日期' ,
    mcc_rule_list json NOT NULL   COMMENT '会员卡类型' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '活跃积分规则 ';;

ALTER TABLE active_bonus_rule COMMENT '活跃积分规则';;
DROP TABLE bonus_clear_rule;;/*SkipError*/
CREATE TABLE bonus_clear_rule(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID' ,
    bonus_pool_id BIGINT NOT NULL   COMMENT '积分池ID from businesspool id' ,
    clear_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '清除时间' ,
    clear_year TINYINT NOT NULL  DEFAULT 0 COMMENT '清除截止年 0:未设置|1:本年度2:去年|3:前年' ,
    clear_end_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '清除积分截止时间' ,
    up_version INT NOT NULL  DEFAULT 1 COMMENT '更改的版本' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '积分清零 ';;

ALTER TABLE bonus_clear_rule COMMENT '积分清零';;
DROP TABLE bonus_limit_shop;;/*SkipError*/
CREATE TABLE bonus_limit_shop(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    total_bonus_day DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '每天总上限（积分）' ,
    total_bonus_per_day DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '每天个人总上限（积分）' ,
    total_times_day INT NOT NULL  DEFAULT 0 COMMENT '每天总上线（次数）' ,
    total_times_per_day INT NOT NULL  DEFAULT 0 COMMENT '每天个人总上线（次数）' ,
    total_bonus_per_month DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '每月个人总上线（积分）' ,
    total_times_per_month INT NOT NULL  DEFAULT 0 COMMENT '每月个人总上线（次数）' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '积分上限（单商户） ';;

ALTER TABLE bonus_limit_shop COMMENT '积分上限（单商户）';;
DROP TABLE bonus_rule_setting;;/*SkipError*/
CREATE TABLE bonus_rule_setting(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID' ,
    extra_max_bonus DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '额外赠送最大积分值 0:否|1:是' ,
    max_multple INT NOT NULL  DEFAULT 0 COMMENT '最大倍数' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '消费积分活动规则配置 ';;

ALTER TABLE bonus_rule_setting COMMENT '消费积分活动规则配置';;
DROP TABLE return_bonus_rule;;/*SkipError*/
CREATE TABLE return_bonus_rule(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID' ,
    bonus_pool_id BIGINT NOT NULL   COMMENT '积分池ID from businesspool id' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID' ,
    day_limit INT NOT NULL  DEFAULT 0 COMMENT '可退积分时间（天）' ,
    min_bonus DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '积分下限' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '退货退积分规则 ';;

ALTER TABLE return_bonus_rule COMMENT '退货退积分规则';;
DROP TABLE biz_status_history;;/*SkipError*/
CREATE TABLE biz_status_history(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID from project id' ,
    bus_id VARCHAR(32) NOT NULL   COMMENT '业务表ID' ,
    bus_type TINYINT NOT NULL  DEFAULT 0 COMMENT '业务表类型 0:未设置|1:user|2:member|3:shop|' ,
    bus_status TINYINT NOT NULL  DEFAULT 0 COMMENT '业务逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    remark VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '备注' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '业务状态变更记录 ';;

ALTER TABLE biz_status_history COMMENT '业务状态变更记录';;
DROP TABLE auto_increment;;/*SkipError*/
CREATE TABLE auto_increment(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    collection_name VARCHAR(32)    COMMENT '表名' ,
    field_name VARCHAR(32) NOT NULL   COMMENT '字段名' ,
    group_id BIGINT NOT NULL  DEFAULT 0 COMMENT '集团ID' ,
    project_id BIGINT NOT NULL  DEFAULT 0 COMMENT '项目ID' ,
    bonus_pool_id BIGINT NOT NULL  DEFAULT 0 COMMENT '积分池ID from businesspool id' ,
    member_pool_id BIGINT NOT NULL  DEFAULT 0 COMMENT '会员池ID from businesspool id' ,
    max_id BIGINT NOT NULL  DEFAULT 1 COMMENT 'Max值' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '业务自增管理表 ';;

ALTER TABLE auto_increment COMMENT '业务自增管理表';;
DROP TABLE region;;/*SkipError*/
CREATE TABLE region(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    name VARCHAR(32)   DEFAULT "" COMMENT '区域名称' ,
    parent_id BIGINT   DEFAULT 0 COMMENT '父节点ID from region id' ,
    depth TINYINT   DEFAULT 1 COMMENT '层级深度 1:第一层|2:第二层|3:第三层' ,
    zip_code VARCHAR(32)   DEFAULT "" COMMENT '行政编码' ,
    version TINYINT   DEFAULT 0 COMMENT '版本号' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '区域表（省市区） ';;

ALTER TABLE region COMMENT '区域表（省市区）';;
DROP TABLE bonus_clear_remind_inform;;/*SkipError*/
CREATE TABLE bonus_clear_remind_inform(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    bonus_pool_id BIGINT NOT NULL   COMMENT '积分池ID from businesspool id' ,
    bcrtype TINYINT NOT NULL  DEFAULT 0 COMMENT '类型 0:未配置|1:积分清零提醒|2:|积分清零通知' ,
    is_open_remind TINYINT NOT NULL  DEFAULT 0 COMMENT '是否开启通知 0:否|1:是' ,
    bonus_clear_day INT NOT NULL  DEFAULT 0 COMMENT '预提醒提前天数' ,
    send_msg_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '发送时间' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '积分清零提醒 ';;

ALTER TABLE bonus_clear_remind_inform COMMENT '积分清零提醒';;
DROP TABLE change_mobile_history;;/*SkipError*/
CREATE TABLE change_mobile_history(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID' ,
    project_id BIGINT NOT NULL   COMMENT '项目' ,
    user_id BIGINT NOT NULL   COMMENT '用户ID from user id' ,
    old_mobile VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '修改之前手机号' ,
    new_mobile VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '修改之后手机号' ,
    remaik VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '备注' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '更改手机号记录 ';;

ALTER TABLE change_mobile_history COMMENT '更改手机号记录';;
DROP TABLE app_key;;/*SkipError*/
CREATE TABLE app_key(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    public_key VARCHAR(32)    COMMENT '公钥' ,
    private_key VARCHAR(32)    COMMENT '私钥' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = 'open接口验签 ';;

ALTER TABLE app_key COMMENT 'open接口验签';;
DROP TABLE sms_sender_config;;/*SkipError*/
CREATE TABLE sms_sender_config(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID from project id' ,
    sms_channel VARCHAR(32) NOT NULL   COMMENT '短信通道' ,
    sender_class VARCHAR(128)    COMMENT '短信发送类的类名' ,
    cnfig_items json    COMMENT '组织名称' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '短信发送配置 ';;

ALTER TABLE sms_sender_config COMMENT '短信发送配置';;
DROP TABLE open_config;;/*SkipError*/
CREATE TABLE open_config(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID from project id' ,
    platform_type TINYINT NOT NULL  DEFAULT 1 COMMENT '开放平台类型 0:未设置|1:mallcoo' ,
    cnfig_items json    COMMENT '组织名称' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '开放平台配置 ';;

ALTER TABLE open_config COMMENT '开放平台配置';;
DROP TABLE member_pre_de_task;;/*SkipError*/
CREATE TABLE member_pre_de_task(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    user_id BIGINT NOT NULL  DEFAULT 0 COMMENT '用户ID from user id' ,
    member_pool_id BIGINT NOT NULL   COMMENT '会员池ID from business id' ,
    member_id BIGINT NOT NULL  DEFAULT 0 COMMENT '会员卡ID' ,
    bonus DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '积分' ,
    amount DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '交易金额' ,
    mobile VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '手机号' ,
    order_time DATETIME(3)    COMMENT '订单时间' ,
    calculate_time DATETIME(3)    COMMENT '计算时间' ,
    messages VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '处理消息' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '预降级计算任务表 ';;

ALTER TABLE member_pre_de_task COMMENT '预降级计算任务表';;
DROP TABLE member_pre_de;;/*SkipError*/
CREATE TABLE member_pre_de(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID from project id' ,
    member_pool_id BIGINT NOT NULL   COMMENT '会员池ID from business id' ,
    user_id BIGINT NOT NULL  DEFAULT 0 COMMENT '用户ID from user id' ,
    project_name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '商场名称' ,
    member_id BIGINT NOT NULL  DEFAULT 0 COMMENT '会员卡ID' ,
    card_no VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '会员卡号' ,
    mobile VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '手机号' ,
    start_time DATETIME(3)    COMMENT '计算开始时间' ,
    end_time DATETIME(3)    COMMENT '计算结束时间' ,
    run_time DATETIME(3)    COMMENT '计算执行时间' ,
    card_type_before_id BIGINT NOT NULL  DEFAULT 0 COMMENT '调整前等级' ,
    card_type_before_level INT NOT NULL  DEFAULT 0 COMMENT '调整前等级Level' ,
    title_before VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '调整前等级名称' ,
    card_type_after_id BIGINT NOT NULL  DEFAULT 0 COMMENT '目标等级' ,
    card_type_after_level INT NOT NULL  DEFAULT 0 COMMENT '目标等级 Level' ,
    title_after VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '目标等级名称' ,
    is_de TINYINT NOT NULL  DEFAULT 0 COMMENT '是否降级 0:否|1:是' ,
    pre_de_detail_list json NOT NULL   COMMENT '降级预计算周期详情' ,
    biz_remark VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '降级描述' ,
    is_relegation TINYINT NOT NULL  DEFAULT 0 COMMENT '是否有保级记录 0:否|1:是' ,
    grade_change_rule_id BIGINT NOT NULL  DEFAULT 0 COMMENT '降级规则ID' ,
    condition_value DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '升降级数值' ,
    current_condition_value DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '当前会员升降级数值' ,
    de_grade_condition TINYINT NOT NULL  DEFAULT 0 COMMENT '降级条件 0:未设置|1:积分小于|2:金额小于|3:消费次数小于|4:消费积分小于|' ,
    pre_relegation_list json NOT NULL   COMMENT '预保级记录List' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '预降级记录 ';;

ALTER TABLE member_pre_de COMMENT '预降级记录';;
DROP TABLE member_pre_de_retry_task;;/*SkipError*/
CREATE TABLE member_pre_de_retry_task(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    member_pool_id BIGINT NOT NULL   COMMENT '会员池ID from business id' ,
    run_status TINYINT   DEFAULT 0 COMMENT '运行状态 0代表待运行，1代表运行完成，2代表运行中' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '降级预计算重算任务表 ';;

ALTER TABLE member_pre_de_retry_task COMMENT '降级预计算重算任务表';;
DROP TABLE member_upde_remind_setting;;/*SkipError*/
CREATE TABLE member_upde_remind_setting(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    member_pool_id BIGINT NOT NULL   COMMENT '会员池ID from businesspool id' ,
    up_remind_switch TINYINT NOT NULL  DEFAULT 0 COMMENT '升级提醒开关 0:否|1:是' ,
    de_remind_switch TINYINT NOT NULL  DEFAULT 0 COMMENT '降级提醒开关 0:否|1:是' ,
    up_remind_rule_list json NOT NULL   COMMENT '升级预提醒规则设置集合' ,
    de_remind_rule_list json NOT NULL   COMMENT '降级预提醒规则设置集合' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '升降级预提醒设置 ';;

ALTER TABLE member_upde_remind_setting COMMENT '升降级预提醒设置';;
DROP TABLE member_upde_task;;/*SkipError*/
CREATE TABLE member_upde_task(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    member_pool_id BIGINT NOT NULL   COMMENT '会员池ID from business id' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID from project id' ,
    user_id BIGINT NOT NULL   COMMENT '用户ID from user id' ,
    consume_bonus_id BIGINT NOT NULL  DEFAULT 0 COMMENT '消费积分ID' ,
    upde_task_type TINYINT NOT NULL  DEFAULT 0 COMMENT '类型 0:未配置|1:正常升降级|2:退货退积分重算|' ,
    sync_state TINYINT NOT NULL  DEFAULT 0 COMMENT '升级执行状态 0:未配置|1:不存在|2:处理中|3:成功|4:失败|' ,
    run_number INT NOT NULL  DEFAULT 0 COMMENT '执行次数' ,
    err_message VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '提示消息' ,
    order_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '订单时间' ,
    calculate_time DATETIME(3)    COMMENT '计算时间' ,
    is_upde_retry TINYINT(1) NOT NULL  DEFAULT 0 COMMENT '是否降级重算 0:否|1:是' ,
    is_up_limit TINYINT(1) NOT NULL  DEFAULT 0 COMMENT '是否超上限 0:否|1:是' ,
    bonus_action INT NOT NULL  DEFAULT 0 COMMENT '积分动作' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT(1) NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '升降级任务表 ';;

ALTER TABLE member_upde_task COMMENT '升降级任务表';;
DROP TABLE member_pre_upde_lock;;/*SkipError*/
CREATE TABLE member_pre_upde_lock(
    id VARCHAR(128) NOT NULL   COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    value_str VARCHAR(32) NOT NULL  DEFAULT "" COMMENT 'string值' ,
    value_long BIGINT NOT NULL  DEFAULT 0 COMMENT 'long值' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '升降级与计算lock ';;

ALTER TABLE member_pre_upde_lock COMMENT '升降级与计算lock';;
DROP TABLE api_invoke_task;;/*SkipError*/
CREATE TABLE api_invoke_task(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID from project id' ,
    retry_time INT NOT NULL  DEFAULT 0 COMMENT '重试次数' ,
    request_type TINYINT NOT NULL  DEFAULT 0 COMMENT '请求类型' ,
    task_status TINYINT NOT NULL  DEFAULT 0 COMMENT '任务状态 0:未运行|1:运行中|2:运行成功|3:运行失败' ,
    api_url VARCHAR(128) NOT NULL  DEFAULT 0 COMMENT '请求Url地址' ,
    invoke_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '调用时间' ,
    request_param json NOT NULL   COMMENT '请求参数' ,
    result_data json    COMMENT '响应结果' ,
    last_task_id BIGINT NOT NULL  DEFAULT 0 COMMENT '上一次失败的任务ID' ,
    biz_remark VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '备注' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '调用Api task ';;

ALTER TABLE api_invoke_task COMMENT '调用Api task';;
DROP TABLE api_invoke_data;;/*SkipError*/
CREATE TABLE api_invoke_data(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID from group id' ,
    queueId BIGINT NOT NULL  DEFAULT 0 COMMENT '调用Api失败日志ID' ,
    json_data json    COMMENT '请求参数' ,
    api_url VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '请求Url地址' ,
    result_data json    COMMENT '返回参数' ,
    call_time DATETIME(3)    COMMENT '调用时间' ,
    is_succeed TINYINT NOT NULL  DEFAULT 0 COMMENT '是否成功 0:否|1:是' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '调用Api请求体 ';;

ALTER TABLE api_invoke_data COMMENT '调用Api请求体';;
DROP TABLE shop;;/*SkipError*/
CREATE TABLE shop(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID' ,
    name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '名称' ,
    secondary_name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '补充名称' ,
    search_num VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '快速查询号' ,
    pinyin VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '拼音' ,
    shop_code VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '商家编号' ,
    commercial_type_id INT NOT NULL  DEFAULT 0 COMMENT '业态ID 一级' ,
    commercial_type_name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '业态名称 一级' ,
    sub_commercial_type_id INT NOT NULL  DEFAULT 0 COMMENT '业态ID 二级' ,
    sub_commercial_type_name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '业态名称 二级' ,
    shop_type TINYINT NOT NULL  DEFAULT 0 COMMENT '商户类型' ,
    shop_mode TINYINT NOT NULL  DEFAULT 0 COMMENT '商户模式' ,
    logo VARCHAR(128) NOT NULL  DEFAULT "" COMMENT 'Logo' ,
    photo VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '商户、品牌宣传图片(头图)' ,
    tel_phone_list json NOT NULL   COMMENT '商户电话列表' ,
    biz_desc VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '简介' ,
    rank INT NOT NULL  DEFAULT 0 COMMENT '排序字段、权重' ,
    address VARCHAR(128) NOT NULL  DEFAULT "" COMMENT '地址' ,
    third_shop_id VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '外部系统商户ID' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '商户 ';;

ALTER TABLE shop COMMENT '商户';;
DROP TABLE category;;/*SkipError*/
CREATE TABLE category(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID' ,
    parent_id INT NOT NULL  DEFAULT 0 COMMENT '父业态Code' ,
    code INT NOT NULL  DEFAULT 0 COMMENT '编号' ,
    name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '名称' ,
    level INT NOT NULL  DEFAULT 0 COMMENT '层级' ,
    third_category_id VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '外部系统业态ID' ,
    parent_third_category_id VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '外部系统业态父级ID' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '业态 ';;

ALTER TABLE category COMMENT '业态';;
DROP TABLE active_produce_bonus;;/*SkipError*/
CREATE TABLE active_produce_bonus(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID' ,
    group_name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '集团名称' ,
    bonus_pool_id BIGINT NOT NULL   COMMENT '积分池ID from businesspool id' ,
    bonus_pool_name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '积分池名称' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID' ,
    project_name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '项目名称' ,
    user_id BIGINT NOT NULL  DEFAULT 0 COMMENT '用户ID from user id' ,
    member_id BIGINT NOT NULL  DEFAULT 0 COMMENT '会员id from member id' ,
    card_no VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '卡号' ,
    mobile VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '手机号' ,
    surplus_bonus DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '剩余可用积分' ,
    bonus_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '积分时间' ,
    bonus_action INT NOT NULL  DEFAULT 0 COMMENT '积分动作' ,
    action_name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '动作名称' ,
    bonus DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '积分' ,
    expire_time DATETIME(3) NOT NULL   COMMENT '活动积分过期时间' ,
    bonus_history_user_id BIGINT NOT NULL  DEFAULT 0 COMMENT '积分变更记录ID' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '活动积分生产表 ';;

ALTER TABLE active_produce_bonus COMMENT '活动积分生产表';;
DROP TABLE project_basic_total_bonus;;/*SkipError*/
CREATE TABLE project_basic_total_bonus(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID' ,
    group_name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '集团名称' ,
    bonus_pool_id BIGINT NOT NULL   COMMENT '积分池ID from businesspool id' ,
    bonus_pool_name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '积分池名称' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID' ,
    project_name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '项目名称' ,
    user_id BIGINT NOT NULL  DEFAULT 0 COMMENT '用户ID from user id' ,
    member_id BIGINT NOT NULL  DEFAULT 0 COMMENT '会员id from member id' ,
    card_no VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '卡号' ,
    mobile VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '手机号' ,
    surplus_bonus DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '剩余可用积分' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '用户商场基础可用总积分 ';;

ALTER TABLE project_basic_total_bonus COMMENT '用户商场基础可用总积分';;
DROP TABLE project_expire_bonus;;/*SkipError*/
CREATE TABLE project_expire_bonus(
    id BIGINT NOT NULL AUTO_INCREMENT  COMMENT '主键' ,
    group_id BIGINT NOT NULL   COMMENT '集团ID' ,
    group_name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '集团名称' ,
    bonus_pool_id BIGINT NOT NULL   COMMENT '积分池ID from businesspool id' ,
    bonus_pool_name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '积分池名称' ,
    project_id BIGINT NOT NULL   COMMENT '项目ID' ,
    project_name VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '项目名称' ,
    user_id BIGINT NOT NULL  DEFAULT 0 COMMENT '用户ID from user id' ,
    member_id BIGINT NOT NULL  DEFAULT 0 COMMENT '会员id from member id' ,
    card_no VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '卡号' ,
    mobile VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '手机号' ,
    surplus_bonus DECIMAL(32,2) NOT NULL  DEFAULT 0 COMMENT '剩余可用积分' ,
    expire_time DATETIME(3)    COMMENT '积分过期时间' ,
    clear_end_time DATETIME(3)    COMMENT '计算积分截止时间' ,
    bonus_clear_rule_id BIGINT    COMMENT '清零规则ID' ,
    bonus_clear_rule_version INT    COMMENT '清零规则版本' ,
    creater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '创建人ID' ,
    creater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '创建人' ,
    create_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '创建时间' ,
    updater_id BIGINT NOT NULL  DEFAULT 0 COMMENT '更新人ID' ,
    updater VARCHAR(32) NOT NULL  DEFAULT "" COMMENT '更新人' ,
    update_time DATETIME(3) NOT NULL  DEFAULT current_timestamp(3) COMMENT '更新时间' ,
    biz_status TINYINT NOT NULL  DEFAULT 1 COMMENT '逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除' ,
    is_delete TINYINT NOT NULL  DEFAULT 0 COMMENT '是否删除 0:否|1:是' ,
    PRIMARY KEY (id)
)ENGINE=INNODB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COMMENT = '用户商场基础积分清零表 ';;

ALTER TABLE project_expire_bonus COMMENT '用户商场基础积分清零表';;
