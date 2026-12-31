const enumData = {
  bizStatus: {
    1: "正常",
    2: "冻结"
  },
  prodType: {
    1: "系统",
    2: "应用"
  },
  prodLabel: {
    1: "项目层产品",
    2: "集团层产品",
    3: "BI项目组产品"
  },
  prodStatus: {
    0: "待发布",
    1: "已启用",
    2: "已禁用"
  },
  shelfStatus: {
    0: "下架",
    1: "上架"
  },
  mallEntType: {
    1: "正式",
    2: "测试"
  },
  mallApproveStatus: {
    0: "未提交",
    1: "已驳回",
    2: "销管审核",
    3: "项目审核",
    4: "运营审核",
    5: "审核通过"
  },
  projectGroupType: {
    1: "单项目",
    2: "集团项目"
  },
  crmType: {
    1: "云CRM1.0",
    2: "第三方CRM",
    3: "云CRM2.0",
    4: "私有化CRM2.0",
    5: "私有化CRM3.0",
    6: "云CRM3.0"
  },
  projectEntType: {
    1: "正式",
    2: "演示",
    3: "测试"
  },
  projectApproveStatus: {
    0: "未提交",
    1: "已驳回",
    2: "销管审核",
    3: "项目/运营审核",
    4: "审核通过"
  },
  projectReasonType: {
    1: "项目创建时为同步开通",
    2: "多商城BI数据统计",
    3: "其他"
  },
  projectAuditStatus: {
    4: "销管审核",
    5: "销管审核",
    6: "项目/运营审核",
    7: "项目/运营审核"
  },
  mallAuditStatus: {
    4: "销管审核",
    5: "销管审核",
    6: "项目审核",
    7: "项目审核",
    8: "运营审核",
    9: "运营审核"
  },
  developType: {
    1: "猫酷",
    2: "第三方"
  },
  //产品开通订单审核状态
  prodOrderApproveStatus: {
    0: "未提交",
    1: "销管审核",
    2: "已通过",
    3: "已驳回"
  },
  //产品开通订单类型
  prodOrderType: {
    1: "试用",
    2: "付费"
  },
  //定价模式
  pricingModel: {
    1: "时长定价",
    2: "用量定价",
    3: "人天定价",
    4: "按单定价"
  }
};

export default enumData;
