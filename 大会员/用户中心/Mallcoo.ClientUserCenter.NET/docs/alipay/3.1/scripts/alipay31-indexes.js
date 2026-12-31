// 使用说明见 ../11-数据库索引完整清单.md。默认 plan，仅 create 模式创建索引。
(function () {
  const indexes = [];
  function add(connection, collection, name, key, options) {
    indexes.push({ connection, collection, key, options: Object.assign({ name }, options || {}) });
  }
  function main(collection, name, key, options) {
    add("main", collection, name, key, options);
  }
  function consume(collection, name, key, options) {
    add("consume", collection, name, key, options);
  }

  main("AliPayCardUpgradeTask", "uq_alipay_upgrade_active_mall_v2", { MallID: 1 },
    { unique: true, partialFilterExpression: { TaskModelVersion: 2, IsActive: true } });
  main("AliPayCardUpgradeTask", "ix_alipay_upgrade_dispatch_v2",
    { TaskModelVersion: 1, IsActive: 1, Status: 1, NextDispatchTime: 1 });
  main("AliPayCardUpgradeTask", "ix_alipay_upgrade_maintenance_v2",
    { TaskModelVersion: 1, IsActive: 1, NextMaintenanceTime: 1 });
  main("AliPayCardUpgradeTask", "ix_alipay_rollback_candidates",
    { TaskModelVersion: 1, IsActive: 1, Status: 1, NextMaintenanceTime: 1 });

  main("AliPayCardUpgradeDetail", "uq_alipay_upgrade_detail_source",
    { TaskID: 1, MallCardSNSID: 1 }, { unique: true });
  main("AliPayCardUpgradeDetail", "ix_alipay_upgrade_unsent_v2",
    { TaskID: 1, ProcessState: 1, IsLocked: 1, _id: 1 });
  main("AliPayCardUpgradeDetail", "ix_alipay_upgrade_push_expiry_v2",
    { TaskID: 1, ProcessState: 1, PushLeaseExpiresAt: 1 });
  main("AliPayCardUpgradeDetail", "ix_alipay_upgrade_statistics_v2",
    { TaskID: 1, StatisticsPending: 1, _id: 1 });
  main("AliPayCardUpgradeDetail", "ix_alipay_upgrade_detail_task_page", { TaskID: 1, _id: 1 });
  main("AliPayCardUpgradeDetail", "ix_alipay_upgrade_detail_user_page", { TaskID: 1, UserID: 1, _id: 1 });
  main("AliPayCardUpgradeDetail", "ix_alipay_rollback_detail_page",
    { TaskID: 1, RollbackState: 1, _id: 1 });

  main("AliPayCardUpgradeLog", "ix_alipay_upgrade_log_task_page", { TaskID: 1, CreateTime: -1, _id: -1 });
  main("AliPayCardConfigChangeLog", "ix_alipay_config_change_mall_page", { MallID: 1, CreateTime: -1, _id: -1 });

  main("AliPayCRMConfig", "ix_alipay_upgrade_compensation_malls",
    { UpgradeStatus: 1, AliPayNextCompensationTime: 1 });
  main("MemberCardConfigSNS", "ux_mall_alipay_project_template",
    { MallID: 1, SNSType: 1, CardVersion: 1, MemberCardConfigID: 1 },
    { unique: true, partialFilterExpression: { SNSType: 6, CardVersion: 31, MemberCardConfigID: 0, IsDeleted: false } });

  main("MallCardSNS", "uq_mall_alipay_normal_card_ref", { MallID: 1, SNSType: 1, RefID: 1 },
    { unique: true, partialFilterExpression: { SNSType: 6, Status: 1 } });
  main("MallCardSNS", "ix_alipay_upgrade_source", { MallID: 1, SNSType: 1, Status: 1, _id: 1 });
  main("MallCardSNS", "ix_alipay_upgrade_pending_page",
    { MallID: 1, SNSType: 1, Status: 1, AliPayMigrationPending: 1, _id: 1 });
  main("MallCardSNS", "ix_alipay_rollback_applied_template",
    { MallID: 1, SNSType: 1, Status: 1, AliPayAppliedTemplateID: 1, _id: -1 });
  main("MallCardSNS", "ix_alipay_rollback_required_template",
    { MallID: 1, SNSType: 1, Status: 1, AliPayMigrationTaskID: 1, AliPayRequiredTemplateID: 1, _id: -1 });

  consume("MallCardDistributeRecord", "uq_mall_alipay_distribute_msg", { MallID: 1, SNSType: 1, MsgID: 1 },
    { unique: true, partialFilterExpression: { SNSType: 6 } });
  consume("MallCardDistributeRecord", "ix_alipay_card_notify_identity",
    { SNSType: 1, MsgID: 1, OpenID: 1, Status: 1 });
  consume("MallCardDistributeRecord", "ix_alipay_distribute_user_rewrite",
    { MallID: 1, UserID: 1, SNSType: 1, Status: 1, _id: 1 });
  consume("MallCardSNSTask", "ix_alipay_upgrade_compensation_queue",
    { MallID: 1, MallCardSNSID: 1, SyncState: 1 });

  globalThis.ALIPAY31_INDEX_MANIFEST = indexes;
  const connection = globalThis.ALIPAY31_CONNECTION;
  const mode = globalThis.ALIPAY31_MODE || "plan";
  if (connection !== "main" && connection !== "consume") throw new Error("ALIPAY31_CONNECTION 必须为 main 或 consume，请先核对当前连接实例。");
  if (mode !== "plan" && mode !== "create") throw new Error("ALIPAY31_MODE 必须为 plan 或 create。");
  const target = db.getSiblingDB("SP_UserCenter");
  const collections = target.getCollectionInfos();
  const selected = indexes.filter(index => index.connection === connection);
  function canonical(value) {
    if (Array.isArray(value)) return value.map(canonical);
    if (value && typeof value === "object") {
      const result = {};
      Object.keys(value).sort().forEach(key => { result[key] = canonical(value[key]); });
      return result;
    }
    return value;
  }
  function equal(left, right) { return JSON.stringify(canonical(left)) === JSON.stringify(canonical(right)); }
  function reusableDefinition(existing, wanted, info) {
    const collation = info && info.options && info.options.collation;
    const existingKeys = Object.entries(existing.key);
    const wantedKeys = Object.entries(wanted.key);
    // 唯一约束必须精确一致；普通索引可复用键顺序一致的已有长索引。
    const keysMatch = wanted.options.unique
      ? JSON.stringify(existingKeys) === JSON.stringify(wantedKeys)
      : existingKeys.length >= wantedKeys.length &&
        JSON.stringify(existingKeys.slice(0, wantedKeys.length)) === JSON.stringify(wantedKeys);
    return keysMatch &&
      !!existing.unique === !!wanted.options.unique && !existing.sparse && !existing.hidden &&
      existing.expireAfterSeconds === undefined &&
      equal(existing.partialFilterExpression || null, wanted.options.partialFilterExpression || null) &&
      equal(existing.collation || { locale: "simple" }, collation || { locale: "simple" });
  }
  // 先核查整个连接的定义和重复数据，再开始创建，避免预检失败前已经部分创建。
  const pending = [];
  selected.forEach(index => {
    const info = collections.find(collection => collection.name === index.collection);
    const existing = info ? target.getCollection(index.collection).getIndexes() : [];
    const named = existing.find(item => item.name === index.options.name);
    if (named && !reusableDefinition(named, index, info)) throw new Error("同名索引定义不同且无法复用，需人工核对：" + index.collection + "." + index.options.name);
    const equivalent = existing.find(item => reusableDefinition(item, index, info));
    if (equivalent) {
      print("复用已有索引 " + index.collection + "." + equivalent.name);
      return;
    }
    print((mode === "plan" ? "计划 " : "待创建 ") + index.collection + " " + JSON.stringify(index.key) + " " + JSON.stringify(index.options));
    if (mode === "create" && index.options.unique && info) {
      const group = {};
      Object.keys(index.key).forEach(key => { group[key] = { $ifNull: ["$" + key, null] }; });
      const duplicates = target.getCollection(index.collection).aggregate([
        { $match: index.options.partialFilterExpression || {} },
        { $group: { _id: group, count: { $sum: 1 } } },
        { $match: { count: { $gt: 1 } } }, { $limit: 10 }
      ], { allowDiskUse: true, maxTimeMS: 30000 }).toArray();
      if (duplicates.length) {
        printjson(duplicates);
        throw new Error("唯一索引存在重复键，停止创建：" + index.collection + "." + index.options.name);
      }
    }
    pending.push(index);
  });
  if (mode === "create") pending.forEach(index => {
    const name = target.getCollection(index.collection).createIndex(index.key, index.options);
    print("已创建 " + index.collection + "." + name);
  });
  print("连接类型=" + connection + " 数据库=SP_UserCenter 模式=" + mode + " 检查定义=" + selected.length + " 待新增=" + pending.length);
})();
