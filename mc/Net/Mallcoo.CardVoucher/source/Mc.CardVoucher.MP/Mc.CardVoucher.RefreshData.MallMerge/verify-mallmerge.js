// 校验 MallMerge 刷数据结果：按 MallID 取批的表（RefreshMode.MallIdIndex）是否已无残留源商场数据。
// 用法：mongosh "<连接串>" verify-mallmerge.js
// 只读脚本，不改任何数据。先改下面三项再跑。

const SOURCE_MALL_IDS = [10764, 13087];
const TARGET_MALL_ID = 13373;
const DB_NAMES = {
  Coupon: "Coupon",
  Coupon_Ext: "Coupon_Ext",
  CouponCenter: "CouponCenter"
};

// 按 MallID 取批的表（与 ProcessorFactory 登记一致）；statOnly 的表还要查 Only 首段
// field: 用于判断残留的字段（默认 MallID；PutInChannel 是数组 MallIDList；CouponAffiliateV2 是本表全量）
// 说明卡片详情：CardVoucherRule / VerificationRule 的 JoinMallList 数组未纳入——
//   它们改的是数组元素且替换逻辑含层级判断，数组里出现源 ID 不一定是漏刷，需人工确认。
const TABLES = [
  { db: "Coupon", name: "PutInCouponManage" },
  { db: "Coupon", name: "PutInChannel", field: "MallIDList" },
  { db: "Coupon_Ext", name: "CardVoucherInfo" },
  { db: "Coupon_Ext", name: "CardVoucherInfo_history" },
  { db: "Coupon_Ext", name: "EDGetCouponRecord" },
  { db: "Coupon_Ext", name: "UserEDGetCouponRecord" },
  { db: "Coupon_Ext", name: "UserGetCouponRecord" },
  { db: "Coupon_Ext", name: "ThirdPartyVCode" },
  { db: "Coupon_Ext", name: "CouponAffiliateV2" },
  { db: "Coupon_Ext", name: "DailySendCouponStatistics", statOnly: true },
  { db: "Coupon_Ext", name: "TotalSendCouponStatistics", statOnly: true },
  { db: "Coupon_Ext", name: "DailyVerifyStatisticsV2", statOnly: true },
  { db: "Coupon_Ext", name: "TotalVerifyStatisticsV2", statOnly: true },
  { db: "Coupon_Ext", name: "CouponExpireTask" },
  { db: "Coupon_Ext", name: "CouponDonationInfo" },
  { db: "CouponCenter", name: "CouponBeToExpireTimeRecord" },
  { db: "CouponCenter", name: "CouponRule" },
  // 关联表：随 CardVoucherInfo 刷，残留说明父表有失败行或冷表未处理
  { db: "Coupon_Ext", name: "CouponLifeCycle", related: true }
];

const sourceIds = SOURCE_MALL_IDS.map(Number);
const sourceFilter = { $in: sourceIds };
const onlyPrefixes = SOURCE_MALL_IDS.map(id => new RegExp("^" + id + "_"));
const rows = [];
let totalLeft = 0;

for (const t of TABLES) {
  const dbName = DB_NAMES[t.db];
  const col = db.getSiblingDB(dbName).getCollection(t.name);
  const field = t.field || "MallID";

  const total = col.estimatedDocumentCount();
  if (total === 0) {
    rows.push({ 库: dbName, 表: t.name, 结果: "集合不存在或为空（跳过）" });
    continue;
  }

  // countDocuments 走索引（MallID / MallIDList 多键索引）；大表无残留时只扫索引，秒级返回
  const left = col.countDocuments({ [field]: sourceFilter });
  const onlyLeft = t.statOnly ? col.countDocuments({ Only: sourceFilter }) : null;
  const moved = col.countDocuments({ [field]: TARGET_MALL_ID });

  totalLeft += left + (onlyLeft || 0);
  rows.push({
    库: dbName,
    表: t.name + (t.related ? "(关联)" : "") + (t.field === "MallIDList" ? "(数组元素)" : ""),
    源残留: left,
    "Only源残留": onlyLeft === null ? "-" : onlyLeft,
    目标现有: moved,
    结果: (left + (onlyLeft || 0)) === 0 ? "OK" : "残留"
  });
}

print("源商场: [" + SOURCE_MALL_IDS.join(", ") + "]  ->  目标商场: " + TARGET_MALL_ID);
printjson(rows);

if (totalLeft === 0) {
  print("\n全部通过：按 MallID 取批的表均无源商场残留。");
} else {
  print("\n存在残留共 " + totalLeft + " 条 —— 原因与处理见 docs/MALL_MERGE_KNOWLEDGE_BASE.md §7.4：");
  print("  1) 唯一索引冲突(11000)等失败行，MallID 仍停在源，需人工处理；");
  print("  2) 该表检查点为 Done/DoneWithErrors 时重跑会整表跳过，要重刷须先删掉对应 key；");
  print("  3) 冷表 CouponLifeCycle 残留：第 5/6 批（冷表两轮）未跑或未跑完。");
  print("\n抽样看残留行：");
  print("  db.getSiblingDB(\"" + DB_NAMES.Coupon_Ext + "\").<表名>.find({MallID:{$in:[" + SOURCE_MALL_IDS.join(",") + "]}}).limit(5)");
}
