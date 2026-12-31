/*
 * mongosh only. Define globalThis.alipayUpgradeMigration before load().
 * mallId/taskId are required decimal strings; dryRun defaults to true.
 * Stop old generation/dispatch/recovery and control/compensation entries;
 * drain TSP queued/retrying jobs and executing OP calls, then stop BOTH
 * old/new callback consumers and keep them stopped through conversion.
 * See ../alipay-card-upgrade-indexes.md for the complete runbook.
 */
(function () {
    "use strict";
    const options = globalThis.alipayUpgradeMigration;
    const migrationID = "alipay-upgrade-v2/v1";
    const maxLong = 9223372036854775807n;
    function fail(message) { throw new Error("AliPay migration: " + message); }
    function decimal(value, name, positive) {
        if (typeof value !== "string" || !/^(0|[1-9]\d*)$/.test(value))
            fail(name + " must be an explicit decimal string");
        const n = BigInt(value);
        if (n > maxLong || (positive && n === 0n)) fail(name + " is outside Int64 range");
        return n;
    }
    function integer(value, name, fallback) {
        if (value === undefined || value === null) {
            if (fallback !== undefined) return fallback;
            fail(name + " is missing");
        }
        let n;
        if (typeof value === "number" && Number.isSafeInteger(value)) n = BigInt(value);
        else if (value && ["Long", "Int32"].includes(value._bsontype)) {
            const text = value.toString();
            if (!/^-?\d+$/.test(text)) fail(name + " has an invalid BSON integer");
            n = BigInt(text);
        } else fail(name + " must be an exact BSON integer");
        if (n < 0n || n > maxLong) fail(name + " is outside nonnegative Int64 range");
        return n;
    }
    function long(n) {
        if (n < 0n || n > maxLong) fail("Int64 overflow");
        return NumberLong(n.toString());
    }
    function state(value, name) { return Number(integer(value, name)); }
    function date(value, name) {
        if (value == null) return null;
        if (!(value instanceof Date) || !Number.isFinite(value.getTime())) fail(name + " must be BSON date");
        return value;
    }
    function budget(value, fallback, name, max) {
        const n = value === undefined ? fallback : value;
        if (!Number.isSafeInteger(n) || n < 1 || n > max) fail(name + " is outside 1.." + max);
        return n;
    }
    if (!options || typeof options !== "object") fail("alipayUpgradeMigration options are required");
    const mall = decimal(options.mallId, "mallId", true);
    const taskID = decimal(options.taskId, "taskId", true);
    const dryRun = options.dryRun === undefined ? true : options.dryRun;
    if (typeof dryRun !== "boolean") fail("dryRun must be boolean");
    const batchSize = budget(options.batchSize, 100, "batchSize", 500);
    const maxPages = budget(options.maxPages, 20, "maxPages", 1000);
    const maxTimeMs = budget(options.maxTimeMs, 30000, "maxTimeMs", 300000);
    if (!dryRun && (options.oldSchedulerStopped !== true || options.inflightDrained !== true))
        fail("mutation requires oldSchedulerStopped=true and inflightDrained=true");
    if (db.getName() !== "SP_UserCenter") fail("select SP_UserCenter explicitly");
    const tasks = db.getCollection("AliPayCardUpgradeTask");
    const details = db.getCollection("AliPayCardUpgradeDetail");
    const sources = db.getCollection("MallCardSNS");
    const configs = db.getCollection("AliPayCRMConfig");
    const templates = db.getCollection("MemberCardConfigSNS");
    const mallID = long(mall);
    const id = long(taskID);
    const scope = { _id: id, MallID: mallID };
    const detailScope = { TaskID: id, MallID: mallID };
    const sourceScope = { MallID: mallID, SNSType: NumberInt(6), Status: NumberInt(1) };
    const writeOptions = { writeConcern: { w: "majority", wtimeout: 10000 } };
    const started = new Date();
    function page(collection, filter, sort, limit) {
        return collection.find(filter).sort(sort).limit(limit).maxTimeMS(maxTimeMs).toArray();
    }
    function one(collection, filter) { return page(collection, filter, { _id: 1 }, 1)[0]; }
    function write(collection, filter, update) {
        if (dryRun) return;
        const result = collection.updateOne(filter, update, writeOptions);
        if (!result.acknowledged || result.matchedCount !== 1) fail("CAS did not match; keep consumers stopped and inspect/resume");
    }
    const task = one(tasks, scope);
    if (!task) fail("task does not belong to the explicit mallId/taskId");
    const status = state(task.Status, "task.Status");
    const model = task.TaskModelVersion === undefined ? 1 : state(task.TaskModelVersion, "TaskModelVersion");
    if (![10, 11, 12, 20, 21, 22, 30, 90].includes(status)) fail("unknown parent Status=" + status);
    if (![1, 2].includes(model)) fail("unknown TaskModelVersion=" + model);
    if (status === 30 || status === 90 || model === 2) {
        print("READ_ONLY mallId=" + mall + " taskId=" + taskID + " status=" + status + " model=" + model);
        return;
    }
    const running = [20, 21, 22].includes(status);
    if (integer(task.FromVersion, "FromVersion") !== 30n || integer(task.ToVersion, "ToVersion") !== 31n)
        fail("only 30 -> 31 tasks are supported");
    if (task.StatisticsBatch != null) fail("model 1 must not contain a statistics batch");
    if (task.SourceBatch != null && (!Array.isArray(task.SourceBatch) || task.SourceBatch.length !== 0))
        fail("model 1 contains an unrecognized reserved source batch");
    if (task.RetryBatchID != null || (task.RetryBatch != null &&
        (!Array.isArray(task.RetryBatch) || task.RetryBatch.length !== 0)))
        fail("model 1 contains an unrecognized reserved retry batch");
    const retryGuard = {
        RetryBatchID: task.RetryBatchID === undefined ? { $exists: false } : null,
        RetryBatch: task.RetryBatch === undefined ? { $exists: false } :
            task.RetryBatch === null ? null : { $size: 0 }
    };
    const conflict = one(tasks, { MallID: mallID, _id: { $ne: id }, Status: { $nin: [NumberInt(30), NumberInt(90)] } });
    if (conflict) fail("another nonterminal task owns this mall");
    const configRows = page(configs, { MallID: mallID }, { _id: 1 }, 2);
    if (configRows.length !== 1) fail("exactly one AliPayCRMConfig is required");
    const config = configRows[0];
    const owner = integer(config.UpgradeTaskID, "UpgradeTaskID", 0n);
    if (owner !== 0n && owner !== taskID) fail("config belongs to another upgrade round");
    if (integer(config.CardVersion, "CardVersion", 30n) !== 30n) fail("config is already switched or has an unknown version");
    if (state(config.UpgradeStatus, "config.UpgradeStatus") !== status) fail("config/task status mismatch; reconcile before migration");
    if (config.UpgradeLeaseVersion === null) fail("config.UpgradeLeaseVersion must not be null");
    if (integer(config.UpgradeLeaseVersion, "config.UpgradeLeaseVersion", 0n) !== 0n)
        fail("config has an existing lease fence; do not reset another holder's version");
    const targetRows = page(templates, {
        MallID: mallID, SNSType: NumberInt(6), CardVersion: NumberInt(31),
        MemberCardConfigID: long(0n), IsDeleted: false
    }, { _id: 1 }, 2);
    if (targetRows.length > 1 || (running && targetRows.length !== 1)) fail("missing or duplicate 3.1 project template");
    const target = targetRows.length === 1 ? targetRows[0].RefID : null;
    if (target !== null && (typeof target !== "string" || !target.trim())) fail("invalid project template RefID");
    if (task.TargetTemplateID && task.TargetTemplateID !== target) fail("task target differs from current project template");
    if (one(details, { TaskID: id, MallID: { $ne: mallID } })) fail("task contains a detail for another mall");
    if (one(details, { ...detailScope, _id: { $lte: long(0n) } }) ||
        one(details, { ...detailScope, MallCardSNSID: { $lte: long(0n) } })) fail("detail/source IDs must be positive");
    const legacyModelFilter = task.TaskModelVersion === undefined ? { $exists: false } : task.TaskModelVersion;
    let journal = task._UpgradeV2Migration;
    const journalExisted = journal !== undefined;
    if (!journalExisted) {
        const lastDetail = page(details, detailScope, { _id: -1 }, 1)[0];
        const lastDetailSource = page(details, detailScope, { MallCardSNSID: -1 }, 1)[0];
        if (!running && lastDetail) fail("unstarted task unexpectedly contains generated details");
        const lastSource = running ? page(sources, sourceScope, { _id: -1 }, 1)[0] : null;
        const detailSourceMax = lastDetailSource ? integer(lastDetailSource.MallCardSNSID, "MallCardSNSID") : 0n;
        const sourceMax = lastSource ? integer(lastSource._id, "source._id") : 0n;
        journal = {
            ID: migrationID, Revision: long(0n), OriginalStatus: NumberInt(status),
            TargetTemplateID: target, StartedAt: started, Phase: "Validate", Cursor: long(0n),
            DetailUpperID: lastDetail ? long(integer(lastDetail._id, "detail._id")) : long(0n),
            SourceUpperID: long(sourceMax > detailSourceMax ? sourceMax : detailSourceMax),
            Generated: long(0n), Pushed: long(0n), Success: long(0n), Fail: long(0n),
            Retry: long(0n), FailureAttempt: long(0n), InitialTotal: long(0n),
            ScanCursor: long(0n), PushCursor: long(0n), ScanGap: false, PushGap: false
        };
    } else {
        if (!journal || journal.ID !== migrationID || state(journal.OriginalStatus, "migration status") !== status ||
            journal.TargetTemplateID !== target) fail("incompatible migration checkpoint");
        date(journal.StartedAt, "migration.StartedAt");
        for (const key of ["Revision", "Cursor", "DetailUpperID", "SourceUpperID", "Generated", "Pushed", "Success",
            "Fail", "Retry", "FailureAttempt", "InitialTotal", "ScanCursor", "PushCursor"])
            integer(journal[key], "migration." + key);
        if (typeof journal.ScanGap !== "boolean" || typeof journal.PushGap !== "boolean") fail("invalid migration gap markers");
    }
    const phases = ["Validate", "Convert", "Count", "Scan", "Push", "Ready"];
    if (!phases.includes(journal.Phase)) fail("unknown migration phase");
    const upper = integer(journal.SourceUpperID, "SourceUpperID");
    const detailUpper = integer(journal.DetailUpperID, "DetailUpperID");
    if (one(details, { ...detailScope, _id: { $gt: long(detailUpper) } })) fail("details changed after bounds were frozen");
    let revision = integer(journal.Revision, "Revision");
    if (!journalExisted) write(tasks, { ...scope, ...retryGuard, Status: task.Status, TaskModelVersion: legacyModelFilter,
        _UpgradeV2Migration: { $exists: false } }, { $set: { _UpgradeV2Migration: journal } });
    function save() {
        journal.Revision = long(revision + 1n);
        write(tasks, { ...scope, ...retryGuard, Status: task.Status, TaskModelVersion: legacyModelFilter,
            "_UpgradeV2Migration.ID": migrationID, "_UpgradeV2Migration.Revision": long(revision) },
        { $set: { _UpgradeV2Migration: journal } });
        revision++;
    }
    function detailID(d) {
        const n = integer(d._id, "detail._id");
        if (n === 0n) fail("detail._id must be positive");
        return n;
    }
    function converted(d) { return d._UpgradeV2Converted !== undefined; }
    function validate(d) {
        detailID(d);
        const sourceID = integer(d.MallCardSNSID, "MallCardSNSID");
        if (sourceID === 0n || sourceID > upper) fail("invalid detail source bound");
        if (integer(d.MallID, "detail.MallID") !== mall || integer(d.TaskID, "detail.TaskID") !== taskID)
            fail("detail identity is outside the requested scope");
        if (integer(d.UserID, "UserID") === 0n || typeof d.RefID !== "string" || !d.RefID.trim()) fail("invalid fixed card identity");
        const legacyStatus = state(d.Status, "legacy Status");
        if (![0, 1, 2, 3].includes(legacyStatus)) fail("unknown legacy detail Status=" + legacyStatus);
        if (d.LockState != null && ![0, 1].includes(state(d.LockState, "LockState"))) fail("unknown legacy LockState");
        if (d.ProcessState !== undefined && ![1, 2, 3, 4].includes(state(d.ProcessState, "ProcessState")))
            fail("unknown ProcessState");
        if (d.ProcessState != null && state(d.ProcessState, "ProcessState") === 1 && legacyStatus >= 2)
            fail("legacy terminal status conflicts with an executing ProcessState");
        integer(d.RetryCount, "RetryCount", 0n);
        integer(d.MaxRetry, "MaxRetry", 3n);
        for (const key of ["CreateTime", "UpdateTime", "StartTime", "EndTime", "FirstDeliveredAt",
            "NextRetryTime", "PushLeaseExpiresAt", "ProcessLeaseExpiresAt", "DeliveryWaitExpiresAt"])
            date(d[key], key);
        if (d.TargetTemplateID && d.TargetTemplateID !== target) fail("detail target changed");
        if (d.LastRetryBatchID != null) fail("model 1 detail contains an unrecognized retry batch marker");
        if (d.StatisticsPending === true || (d.PendingStatistics != null &&
            (!Array.isArray(d.PendingStatistics) || d.PendingStatistics.length !== 0))) fail("unexpected pending model 2 statistics");
        if (converted(d)) {
            const marker = d._UpgradeV2Converted;
            if (!marker || marker.ID !== migrationID || state(marker.LegacyStatus, "converted.LegacyStatus") !== legacyStatus ||
                marker.TargetTemplateID !== target || integer(d.ReceiptSequence, "ReceiptSequence") !== 1n)
                fail("incompatible converted detail checkpoint");
            const expectedState = legacyStatus >= 2 ? legacyStatus : 4;
            if (state(d.ProcessState, "ProcessState") !== expectedState || d.IsLocked !== (legacyStatus >= 2))
                fail("converted detail was modified by another consumer");
        } else {
            if (d.ReceiptSequence != null && integer(d.ReceiptSequence, "ReceiptSequence") !== 0n)
                fail("model 1 detail has unrecognized receipt sequence");
            if (d.ProcessState != null && [2, 3].includes(state(d.ProcessState, "ProcessState")) &&
                state(d.ProcessState, "ProcessState") !== legacyStatus) fail("legacy/new terminal state mismatch");
        }
        return legacyStatus;
    }
    function conversion(d) {
        const legacyStatus = validate(d);
        const mapping = {
            0: { ProcessState: NumberInt(4), IsLocked: false },
            1: { ProcessState: NumberInt(4), IsLocked: true },
            2: { ProcessState: NumberInt(2), IsLocked: true },
            3: { ProcessState: NumberInt(3), IsLocked: true }
        }[legacyStatus];
        // The external drain confirmation permits conservative re-delivery of old unfinished jobs.
        if (legacyStatus === 1 || (d.ProcessState != null && state(d.ProcessState, "ProcessState") === 1))
            mapping.IsLocked = false;
        const retries = integer(d.RetryCount, "RetryCount", 0n);
        const delivered = legacyStatus !== 0 || retries > 0n || d.FirstDeliveredAt != null || d.StartTime != null || d.EndTime != null;
        const deliveredAt = delivered ? (d.FirstDeliveredAt || d.StartTime || d.EndTime || d.UpdateTime || d.CreateTime || journal.StartedAt) : null;
        return {
            ...mapping, TargetTemplateID: target, FirstDeliveredAt: deliveredAt,
            DeliveryWaitExpiresAt: null, PushLease: null, PushLeaseExpiresAt: null,
            ProcessLease: null, ProcessLeaseExpiresAt: null, LeaseVersion: long(0n),
            NextRetryTime: legacyStatus < 2 ? (d.NextRetryTime || null) : null,
            AttemptCount: long(retries + (legacyStatus >= 2 ? 1n : 0n)),
            PushAttemptCount: long(delivered ? 1n : 0n), RetryCount: long(retries),
            MaxRetry: long(integer(d.MaxRetry, "MaxRetry", 3n)), ReceiptSequence: long(1n),
            Outcome: legacyStatus === 2 ? "Success" : legacyStatus === 3 ? "Failed" : null,
            LastRetryBatchID: null,
            StatisticsPending: false, PendingStatistics: [], StartTime: legacyStatus < 2 ? null : (d.StartTime || null),
            UpdateTime: journal.StartedAt,
            _UpgradeV2Converted: { ID: migrationID, LegacyStatus: NumberInt(legacyStatus), TargetTemplateID: target }
        };
    }
    let pages = 0;
    while (pages < maxPages && new Date().getTime() - started.getTime() < maxTimeMs && journal.Phase !== "Ready") {
        const phase = journal.Phase;
        const cursor = integer(journal.Cursor, "Cursor");
        const bySource = phase === "Push";
        const collection = phase === "Scan" ? sources : details;
        const key = phase === "Scan" ? "_id" : bySource ? "MallCardSNSID" : "_id";
        const rows = page(collection, {
            ...(phase === "Scan" ? sourceScope : detailScope),
            [key]: { $gt: long(cursor), $lte: long(phase === "Scan" || bySource ? upper : detailUpper) }
        }, { [key]: 1, _id: 1 }, batchSize);
        pages++;
        if (rows.length === 0) {
            if (phase === "Validate") journal.Phase = "Convert";
            else if (phase === "Convert") journal.Phase = "Count";
            else if (phase === "Count") journal.Phase = running ? "Scan" : "Push";
            else if (phase === "Scan") {
                if (!journal.ScanGap) journal.ScanCursor = long(upper);
                journal.Phase = "Push";
            } else journal.Phase = "Ready";
            journal.Cursor = long(0n);
            save();
            continue;
        }
        for (const d of rows) {
            if (phase === "Validate") {
                validate(d);
                const sourceID = integer(d.MallCardSNSID, "MallCardSNSID");
                const duplicates = page(details, { ...detailScope, MallCardSNSID: long(sourceID) }, { _id: 1 }, 2);
                if (duplicates.length !== 1) fail("duplicate TaskID/MallCardSNSID");
            } else if (phase === "Convert") {
                validate(d);
                if (!converted(d)) write(details, { _id: d._id, ...detailScope, Status: d.Status,
                    _UpgradeV2Converted: { $exists: false },
                    UpdateTime: d.UpdateTime === undefined ? { $exists: false } : d.UpdateTime }, { $set: conversion(d) });
            } else if (phase === "Count") {
                validate(d);
                if (!dryRun && !converted(d)) fail("conversion is incomplete");
                const snapshot = dryRun && !converted(d) ? { ...d, ...conversion(d) } : d;
                const legacy = state(snapshot.Status, "Status");
                const add = (name, n) => { journal[name] = long(integer(journal[name], name) + n); };
                add("Generated", 1n);
                add("Pushed", snapshot.FirstDeliveredAt == null ? 0n : 1n);
                add("Success", legacy === 2 ? 1n : 0n);
                add("Fail", legacy === 3 ? 1n : 0n);
                const retries = integer(snapshot.RetryCount, "RetryCount", 0n);
                add("Retry", retries);
                add("FailureAttempt", retries + (legacy === 3 ? 1n : 0n));
            } else if (phase === "Scan") {
                const sourceID = integer(d._id, "source._id");
                journal.InitialTotal = long(integer(journal.InitialTotal, "InitialTotal") + 1n);
                const detail = one(details, { ...detailScope, MallCardSNSID: long(sourceID) });
                if (!detail) journal.ScanGap = true;
                if (!journal.ScanGap) journal.ScanCursor = long(sourceID);
            } else {
                validate(d);
                const snapshot = dryRun && !converted(d) ? { ...d, ...conversion(d) } : d;
                const sourceID = integer(d.MallCardSNSID, "MallCardSNSID");
                if (snapshot.FirstDeliveredAt == null || sourceID > integer(journal.ScanCursor, "ScanCursor")) journal.PushGap = true;
                if (!journal.PushGap) journal.PushCursor = long(sourceID);
            }
        }
        journal.Cursor = long(integer(rows[rows.length - 1][key], "page cursor"));
        save();
    }
    if (journal.Phase !== "Ready") {
        print((dryRun ? "DRY_RUN_INCOMPLETE" : "INCOMPLETE") + " mallId=" + mall + " taskId=" + taskID +
            " phase=" + journal.Phase + " cursor=" + journal.Cursor + " pages=" + pages +
            "; TaskModelVersion remains 1. Resume with identical scope and larger/repeated work budgets.");
        return;
    }
    if (!dryRun && one(details, { ...detailScope, "_UpgradeV2Converted.ID": { $ne: migrationID } }))
        fail("not all details converted; model 2 publication refused");
    const generated = integer(journal.Generated, "Generated");
    const initial = integer(journal.InitialTotal, "InitialTotal");
    const complete = running && !journal.ScanGap;
    const finalTask = {
        TaskModelVersion: NumberInt(2), IsActive: true, Initialized: running,
        SourceBoundaryCaptured: running, SourceBatch: [], RetryBatchID: null, RetryBatch: [], TargetTemplateID: target,
        SourceUpperID: long(upper), ScanCursor: journal.ScanCursor, PushCursor: journal.PushCursor,
        ScanCompleted: complete, InitialTotalCount: long(initial),
        TotalCount: long(complete ? generated : (initial > generated ? initial : generated)),
        GeneratedCount: journal.Generated, PushedCount: journal.Pushed, SuccessCount: journal.Success,
        FailCount: journal.Fail, ProcessedCount: long(integer(journal.Success, "Success") + integer(journal.Fail, "Fail")),
        SkippedCount: long(0n), RetryCount: journal.Retry, FailureAttemptCount: journal.FailureAttempt,
        UnresolvedFailCount: journal.Fail, FinalizeRequested: false, StatisticsBatch: null,
        DispatchLease: null, LeaseExpiresAt: null, LeaseVersion: long(0n),
        GenerateLease: null, GenerateLeaseTime: null, NextDispatchTime: journal.StartedAt,
        NextMaintenanceTime: journal.StartedAt, CurrentStep: NumberInt(running ? 2 : 4),
        CurrentStepName: running ? "推送中" : "初始化", UpdateTime: journal.StartedAt
    };
    // Link config before publishing the parent; a crash here leaves model 1 and a resumable Ready phase.
    write(configs, { _id: config._id, MallID: mallID,
        UpgradeTaskID: config.UpgradeTaskID === undefined ? { $exists: false } : config.UpgradeTaskID,
        CardVersion: config.CardVersion === undefined ? { $exists: false } : config.CardVersion,
        UpgradeStatus: config.UpgradeStatus,
        UpgradeLeaseVersion: config.UpgradeLeaseVersion === undefined ? { $exists: false } : config.UpgradeLeaseVersion },
    { $set: { UpgradeTaskID: id, UpgradeLeaseVersion: long(0n), CardVersion: NumberInt(30) } });
    write(tasks, { ...scope, ...retryGuard, Status: task.Status, TaskModelVersion: legacyModelFilter,
        "_UpgradeV2Migration.ID": migrationID, "_UpgradeV2Migration.Revision": long(revision),
        "_UpgradeV2Migration.Phase": "Ready" },
    { $set: finalTask, $unset: { _UpgradeV2Migration: "" } });
    print((dryRun ? "DRY_RUN_READY" : "COMPLETE") + " mallId=" + mall + " taskId=" + taskID +
        " generated=" + generated + " pushed=" + journal.Pushed + " success=" + journal.Success +
        " fail=" + journal.Fail + " initial=" + initial + " scan=" + journal.ScanCursor + " push=" + journal.PushCursor +
        " scanCompleted=" + complete + "; no OP/TSP/source-card writes performed.");
}());
