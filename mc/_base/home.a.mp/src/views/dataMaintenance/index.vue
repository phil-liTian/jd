<template>
  <div class="app-container data-maintenance">
    <div class="mg-box">
      <div class="mg-tit-bar"><h1>MongoDB 数据维护</h1></div>
      <div class="mg-con-box">
        <section class="mg-search-box section">
          <h2>1. 连接数据库</h2>
          <el-form label-width="120px">
            <el-form-item label="连接字符串">
              <div class="connection-row">
                <el-input
                  v-model="uri"
                  :disabled="busy.execute || busy.command"
                  type="password"
                  show-password
                  autocomplete="new-password"
                  placeholder="填写包含数据库名的完整 mongodb:// 或 mongodb+srv:// URI"
                  @input="onUriChange"
                />
                <el-button
                  type="primary"
                  :loading="busy.connect"
                  :disabled="!uri.trim() || busy.execute || busy.command"
                  @click="connect"
                  >连接</el-button
                >
              </div>
              <div class="hint">
                直接连接 URI 指定的数据库；连接字符串仅保留在当前页面，不支持未替换的 ${...}
                占位符。
              </div>
            </el-form-item>
            <el-form-item v-if="connected" label="当前连接"
              ><span class="status-green">{{ connection.database }}</span
              ><span class="hint target-label">{{ connection.targetLabel }}</span></el-form-item
            >
            <el-form-item label="集合">
              <el-select
                v-model="config.collection"
                filterable
                :disabled="!connected || configLocked"
                placeholder="连接后选择集合"
                @change="onCollectionChange"
              >
                <el-option v-for="name in collections" :key="name" :label="name" :value="name" />
              </el-select>
              <el-button
                :loading="busy.fields"
                :disabled="!connected || !config.collection"
                @click="refreshFields"
                >刷新字段</el-button
              >
              <el-checkbox v-model="sampleWithConditions" :disabled="configLocked"
                >按当前条件采样</el-checkbox
              >
              <div v-if="config.collection" class="hint">
                已采样
                {{ sampledCount }} 条；采样字段可能不完整，可搜索或手动补充字段名，保留大小写。
              </div>
            </el-form-item>
          </el-form>
        </section>

        <section class="mg-search-box section">
          <h2>2. 配置条件与更新</h2>
          <el-alert
            v-if="configLocked"
            title="本任务的配置已固定；修改配置请新建任务。"
            type="info"
            :closable="false"
          />
          <el-form label-width="120px" :disabled="configLocked || !connected || !config.collection">
            <el-form-item label="排序字段">
              <el-select v-model="config.sortField" filterable allow-create default-first-option>
                <el-option
                  v-for="field in fieldOptions"
                  :key="field.name"
                  :label="field.name"
                  :value="field.name"
                  :disabled="config.updates.some(row => row.field === field.name)"
                />
              </el-select>
              <span class="hint"
                >按 MongoDB 规则倒序，支持日期、数组、对象及空值等类型；同值再按 _id 倒序，排序字段不能同时更新。</span
              >
            </el-form-item>
            <el-form-item label="筛选条件">
              <div v-for="(row, index) in config.conditions" :key="row.key" class="rule-row">
                <el-select
                  v-model="row.field"
                  class="field-select"
                  filterable
                  allow-create
                  default-first-option
                  placeholder="选择条件字段"
                  @change="onFieldChange(row, false)"
                >
                  <el-option
                    v-for="field in fieldOptions"
                    :key="field.name"
                    :label="field.name"
                    :value="field.name"
                  />
                </el-select>
                <el-select v-model="row.operator" class="field-select" @change="onOperatorChange(row)">
                  <el-option label="等于" value="EQ" />
                  <el-option label="属于其中之一" value="IN" />
                  <el-option label="大于（时间）" value="GT" />
                  <el-option label="小于（时间）" value="LT" />
                </el-select>
                <el-select v-model="row.value.kind" class="kind-select" @change="onKindChange(row)">
                  <el-option
                    v-for="kind in valueKinds"
                    :key="kind.value"
                    :label="kind.label"
                    :value="kind.value"
                    :disabled="isTimeRange(row) && kind.value !== 'DATE'"
                  />
                </el-select>
                <el-input
                  v-if="row.operator === 'IN'"
                  v-model="row.inText"
                  type="textarea"
                  :autosize="{ minRows: 2, maxRows: 6 }"
                  class="value-input"
                  :placeholder="
                    row.value.kind === 'DATE'
                      ? '每行一个日期，包含时区，例如 2026-10-15T12:00:00+08:00'
                      : '每行一个匹配值，例如10001和10002分两行填写'
                  "
                />
                <el-date-picker
                  v-else-if="row.value.kind === 'DATE'"
                  v-model="row.date"
                  type="datetime"
                  value-format="yyyy-MM-dd HH:mm:ss"
                  placeholder="北京时间"
                  @change="onDateChange(row)"
                />
                <el-select
                  v-else-if="row.value.kind === 'BOOLEAN'"
                  v-model="row.value.text"
                  class="value-input"
                  placeholder="选择布尔值"
                  ><el-option label="true" value="true"/><el-option label="false" value="false"
                /></el-select>
                <el-input
                  v-else
                  v-model="row.value.text"
                  class="value-input"
                  placeholder="填写匹配值，数字按文本输入"
                />
                <el-button
                  type="text"
                  :disabled="config.conditions.length === 1"
                  @click="config.conditions.splice(index, 1)"
                  >删除</el-button
                >
              </div>
              <el-button type="text" icon="el-icon-plus" @click="addCondition">添加条件</el-button
              ><span class="hint"
                >不同条件同时满足（AND）；时间区间请对同一字段添加大于、小于两条条件，不含边界；“属于其中之一”内任意一个值匹配即可（OR）。</span
              >
            </el-form-item>
            <el-form-item label="更新规则">
              <div v-for="(row, index) in config.updates" :key="row.key" class="update-rule">
                <div class="rule-row">
                  <el-select
                    v-model="row.field"
                    class="field-select"
                    filterable
                    allow-create
                    default-first-option
                    placeholder="选择要更新的已有字段"
                    @change="onFieldChange(row, true)"
                  >
                    <el-option
                      v-for="field in fieldOptions"
                      :key="field.name"
                      :label="field.name"
                      :value="field.name"
                      :disabled="updateFieldDisabled(field.name, row)"
                    />
                  </el-select>
                  <el-select v-model="row.valueMode" class="mode-select"
                    ><el-option label="填写新值" value="LITERAL"/><el-option
                      label="执行时当前时间"
                      value="CURRENT_TIME"
                    /><el-option label="数组元素替换并去重" value="ARRAY_REPLACE"
                  /></el-select>
                  <template v-if="row.valueMode !== 'CURRENT_TIME'">
                    <el-select
                      v-model="row.value.kind"
                      class="kind-select"
                      @change="onKindChange(row)"
                      ><el-option
                        v-for="kind in valueKinds"
                        :key="kind.value"
                        :label="kind.label"
                        :value="kind.value"
                        :disabled="
                          row.valueMode === 'ARRAY_REPLACE' &&
                            !['AUTO', 'NUMBER', 'TEXT'].includes(kind.value)
                        "
                    /></el-select>
                    <el-date-picker
                      v-if="row.value.kind === 'DATE'"
                      v-model="row.date"
                      type="datetime"
                      value-format="yyyy-MM-dd HH:mm:ss"
                      placeholder="北京时间"
                      @change="onDateChange(row)"
                    />
                    <el-select
                      v-else-if="row.value.kind === 'BOOLEAN'"
                      v-model="row.value.text"
                      class="value-input"
                      placeholder="选择布尔值"
                      ><el-option label="true" value="true"/><el-option label="false" value="false"
                    /></el-select>
                    <el-input
                      v-else
                      v-model="row.value.text"
                      class="value-input"
                      placeholder="填写新值"
                    />
                  </template>
                  <span v-else class="hint">首次写入时取服务端时间，重试沿用原时间。</span>
                  <el-button
                    type="text"
                    :disabled="config.updates.length === 1"
                    @click="config.updates.splice(index, 1)"
                    >删除</el-button
                  >
                </div>
                <div v-if="row.valueMode === 'ARRAY_REPLACE'" class="rule-row">
                  <span>待替换的旧值</span>
                  <el-select v-model="row.matchKind" class="kind-select">
                    <el-option label="数字" value="NUMBER" />
                    <el-option label="文本" value="TEXT" />
                    <el-option label="自动" value="AUTO" />
                  </el-select>
                  <el-input
                    v-model="row.matchText"
                    type="textarea"
                    :autosize="{ minRows: 2, maxRows: 6 }"
                    class="value-input"
                    placeholder="每行一个旧mallid，上方填写替换后的新值"
                  />
                  <span class="hint"
                    >仅替换命中的元素，结果按首次出现顺序去重；保留原值时备份完整数组。</span
                  >
                </div>
                <div class="backup-row">
                  <el-checkbox v-model="row.backupEnabled">保留原值</el-checkbox>
                  <el-input
                    v-if="row.backupEnabled"
                    v-model="row.backupField"
                    class="field-select"
                    placeholder="新增原值字段，例如 originalMallid"
                  />
                  <span
                    v-if="row.backupEnabled && fields.some(field => field.name === row.backupField)"
                    class="status-orange"
                    >采样中已有该字段，相关文档将跳过。</span
                  >
                  <span v-else-if="row.backupEnabled" class="hint"
                    >已有原值字段（包括 null）不覆盖，缺少源字段时跳过。</span
                  >
                </div>
              </div>
              <el-button type="text" icon="el-icon-plus" @click="addUpdate()"
                >添加更新字段</el-button
              >
              <el-button type="text" @click="addUpdate('UPDATER')">添加更新人（SYSTEM）</el-button>
              <el-button type="text" @click="addUpdate('TIME')">添加更新时间</el-button>
              <div class="hint">
                更新人和更新时间的实际字段也需选择。指定日期按北京时间（UTC+08:00）填写；类型不明确时请选择数字、文本、布尔或日期。
              </div>
            </el-form-item>
            <el-form-item label="每批数量"
              ><el-input-number
                v-model="config.batchSize"
                :min="1"
                :precision="0"
                controls-position="right"
            /></el-form-item>
            <el-form-item label="本次执行">
              <el-radio-group v-model="executionMode" @change="onExecutionModeChange"
                ><el-radio label="TRIAL">少量试刷</el-radio
                ><el-radio label="FULL">正式执行</el-radio></el-radio-group
              >
              <span v-if="executionMode === 'FULL'" class="hint"
                >按 ID 游标分批处理本次符合条件的记录。</span
              >
            </el-form-item>
            <el-form-item v-if="executionMode === 'TRIAL'" label="试刷数量">
              <el-input-number
                v-model="config.maxRecords"
                :min="1"
                :max="Number.MAX_SAFE_INTEGER"
                :precision="0"
                controls-position="right"
              />
              <span class="hint">条，本任务最多处理指定条数，默认 3 条。</span>
            </el-form-item>
          </el-form>
          <div class="actions">
            <el-button
              type="primary"
              plain
              :loading="busy.preview"
              :disabled="configLocked || !connected || !config.collection"
              @click="showPreview"
              >预览</el-button
            >
            <el-button
              type="primary"
              :loading="busy.execute"
              :disabled="configLocked || busy.preview || !connected || !config.collection"
              @click="createAndStart"
              >{{
                executionMode === "TRIAL" ? "试刷 " + config.maxRecords + " 条" : "创建并执行"
              }}</el-button
            >
          </div>
        </section>

        <section v-if="previewResult" class="mg-result-box section">
          <h2>3. 更新预览</h2>
          <div class="preview-counts">
            匹配 <strong>{{ countText(previewResult.matched) }}</strong> 条，原值保留冲突
            <strong class="status-orange">{{ countText(previewResult.backupConflicts) }}</strong>
            条。样例按 ID 倒序；总量为预估，完成后显示实际处理量。
          </div>
          <el-table :data="previewSamples" border>
            <el-table-column label="更新前" min-width="280"
              ><template slot-scope="scope"
                ><pre>{{ pretty(scope.row.before) }}</pre></template
              ></el-table-column
            >
            <el-table-column label="更新后" min-width="280"
              ><template slot-scope="scope"
                ><pre>{{ pretty(scope.row.after) }}</pre></template
              ></el-table-column
            >
            <el-table-column label="检查结果" width="190"
              ><template slot-scope="scope"
                ><span :class="scope.row.skipped ? 'status-orange' : 'status-green'">{{
                  scope.row.skipped ? scope.row.reason : "可更新"
                }}</span></template
              ></el-table-column
            >
            <template slot="empty">没有匹配样例</template>
          </el-table>
          <div class="hint">
            数字和日期保留原始 BSON 类型展示；默认当前时间在执行时生成。预览可选，执行以当前配置为准。
          </div>
        </section>

        <section class="mg-result-box section">
          <h2>4. 任务进度</h2>
          <div class="task-lookup">
            <el-input v-model="taskLookup" placeholder="填写已有任务编号" /><el-button
              :loading="busy.task"
              :disabled="busy.command || busy.execute || busy.task"
              @click="restoreTask(taskLookup)"
              >查看任务</el-button
            >
          </div>
          <template v-if="task">
            <div class="task-heading">
              <strong>任务 {{ task.taskId }}</strong
              ><el-tag :type="taskTagType">{{ task.taskStatusDesc }}</el-tag
              ><span>{{ task.config.collection }}</span>
            </div>
            <el-alert
              v-if="pollError"
              title="进度查询失败，当前显示可能已过期。请重试查询。"
              type="warning"
              :closable="false"
            />
            <el-alert
              v-if="startAccepted && [1, 6, 7].includes(task.taskStatus)"
              title="启动请求已受理，正在确认后台状态。"
              type="info"
              :closable="false"
            />
            <el-alert
              v-if="task.errorSummary"
              :title="task.errorSummary"
              :type="task.taskStatus === 8 ? 'warning' : 'error'"
              :closable="false"
            />
            <el-alert
              v-if="task.taskStatus === 8"
              title="存在未决结果，需人工核对，不支持自动续跑。"
              type="warning"
              :closable="false"
            />
            <el-alert
              v-if="task.taskStatus === 2"
              title="正在确认连接并初始化处理游标，不再准备全量清单。"
              type="info"
              :closable="false"
            />
            <el-alert
              v-if="task.totalEstimated"
              title="总量为预估值；执行期间数据变化可能影响最终处理量，完成后以实际处理量为准。"
              type="info"
              :closable="false"
            />
            <div class="statistics">
              <div v-for="stat in statistics" :key="stat.key">
                <span>{{ stat.key === "total" && task.totalEstimated ? "预估总量" : stat.label }}</span
                ><strong>{{ countText(task[stat.key]) }}</strong>
              </div>
            </div>
            <el-progress
              :percentage="progressPercent"
              :status="task.taskStatus === 4 ? 'success' : undefined"
            />
            <div class="actions">
              <el-button
                :loading="busy.task"
                :disabled="busy.task || busy.command"
                @click="fetchTask(false)"
                >刷新进度</el-button
              >
              <el-button
                type="primary"
                :loading="busy.command"
                :disabled="!canStart"
                @click="startTask"
                >开始 / 恢复</el-button
              >
              <el-button :loading="busy.command" :disabled="!canPause" @click="pauseTask"
                >暂停</el-button
              >
              <el-button
                :disabled="busy.task || busy.command || busy.execute || taskActive"
                @click="newTask"
                >新建任务</el-button
              >
            </div>
            <div class="hint">
              恢复时需重新提供连接并点击“连接”。暂停需等待当前并发批次结束。离开或刷新页面不会暂停后台任务，页面地址只保留任务编号。
            </div>
          </template>
          <div v-else class="hint">配置完成后可直接创建并执行，也可先预览；或输入已有任务编号查看。</div>
        </section>
      </div>
    </div>
  </div>
</template>

<script>
import * as api from "@/api/dataMaintenance";

let rowSequence = 0;
function conditionRow() {
  return { key: ++rowSequence, field: "", operator: "EQ", inText: "", value: { kind: "AUTO", text: "" }, date: "" };
}
function updateRow(preset) {
  return {
    ...conditionRow(),
    valueMode: preset === "TIME" ? "CURRENT_TIME" : "LITERAL",
    value: {
      kind: preset === "UPDATER" ? "TEXT" : preset === "TIME" ? "DATE" : "AUTO",
      text: preset === "UPDATER" ? "SYSTEM" : ""
    },
    matchText: "",
    matchKind: "NUMBER",
    backupEnabled: !preset,
    backupField: "",
    preset: preset || "",
    lastField: ""
  };
}

export default {
  name: "DataMaintenance",
  data() {
    return {
      uri: "",
      connected: false,
      connection: {},
      collections: [],
      fields: [],
      sampledCount: 0,
      config: {
        collection: "",
        sortField: "_id",
        conditions: [conditionRow()],
        updates: [updateRow()],
        batchSize: 1000,
        maxRecords: 3
      },
      executionMode: "TRIAL",
      sampleWithConditions: false,
      previewResult: null,
      task: null,
      taskLookup: "",
      viewedTaskId: "",
      startAccepted: false,
      seenActive: false,
      baselineError: "",
      pollError: false,
      busy: {
        connect: false,
        fields: false,
        preview: false,
        execute: false,
        task: false,
        command: false
      },
      connectionEpoch: 0,
      metadataEpoch: 0,
      viewEpoch: 0,
      pollTimer: null,
      disposed: false,
      valueKinds: [
        { value: "AUTO", label: "自动识别" },
        { value: "NUMBER", label: "数字" },
        { value: "TEXT", label: "文本" },
        { value: "BOOLEAN", label: "布尔" },
        { value: "DATE", label: "日期" }
      ],
      statistics: [
        { key: "total", label: "任务总量" },
        { key: "succeeded", label: "成功" },
        { key: "conflicts", label: "冲突" },
        { key: "failed", label: "失败" },
        { key: "remaining", label: "未处理" },
        { key: "needsReview", label: "需核对" }
      ]
    };
  },
  computed: {
    configLocked() {
      return !!this.task || this.busy.execute || this.busy.task;
    },
    fieldOptions() {
      const fields = this.fields.slice();
      const names = [
        "_id",
        this.config.sortField,
        ...this.config.conditions.map(row => row.field),
        ...this.config.updates.map(row => row.field)
      ];
      names.filter(Boolean).forEach(name => {
        if (!fields.some(field => field.name === name)) fields.push({ name, observedTypes: [] });
      });
      return fields;
    },
    previewSamples() {
      return ((this.previewResult && this.previewResult.samples) || []).map(sample => {
        try {
          return JSON.parse(sample);
        } catch (e) {
          return { before: sample, after: "", skipped: true, reason: "样例格式无法解析" };
        }
      });
    },
    taskActive() {
      return !!this.task && ([2, 3, 5].includes(this.task.taskStatus) || this.startAccepted);
    },
    canStart() {
      return (
        !!this.task &&
        [1, 6, 7].includes(this.task.taskStatus) &&
        this.connected &&
        !this.busy.task &&
        !this.busy.command &&
        !this.busy.execute
      );
    },
    canPause() {
      return (
        !!this.task &&
        ([1, 2, 3].includes(this.task.taskStatus) || this.startAccepted) &&
        !this.busy.task &&
        !this.busy.command &&
        !this.busy.execute
      );
    },
    taskTagType() {
      return this.task.taskStatus === 4
        ? "success"
        : [7, 8].includes(this.task.taskStatus)
        ? "danger"
        : this.task.taskStatus === 6
        ? "warning"
        : "info";
    },
    // 仅百分比转换为安全的小数；计数及填写值始终保留文本。
    progressPercent() {
      if (
        !this.task ||
        !/^\d+$/.test(this.task.total || "") ||
        !/^\d+$/.test(this.task.remaining || "") ||
        /^0+$/.test(this.task.total)
      )
        return 0;
      if (this.task.taskStatus === 4) return 100;
      const total = this.task.total,
        remaining = this.task.remaining;
      if (typeof window.BigInt === "function") {
        const t = window.BigInt(total),
          r = window.BigInt(remaining);
        return Math.max(0, Math.min(99.99, Number(((t - r) * window.BigInt(10000)) / t) / 100));
      }
      // 旧浏览器仅对百分比使用近似比值，显示及传输的计数不变。
      return Math.max(
        0,
        Math.min(99.99, Math.floor((1 - Number(remaining) / Number(total)) * 10000) / 100)
      );
    }
  },
  watch: {
    config: {
      deep: true,
      handler() {
        this.invalidatePreview();
        if (this.sampleWithConditions) {
          this.metadataEpoch++;
          this.busy.fields = false;
        }
      }
    },
    "$route.query.taskId"(id) {
      if (id && String(id) !== this.viewedTaskId) this.restoreTask(String(id));
      else if (!id && this.viewedTaskId) this.detachTask();
    }
  },
  created() {
    if (this.$route.query.taskId) this.restoreTask(String(this.$route.query.taskId));
  },
  beforeDestroy() {
    this.disposed = true;
    this.connectionEpoch++;
    this.metadataEpoch++;
    this.viewEpoch++;
    this.clearPoll();
  },
  methods: {
    // 双层成功才读取数据；业务失败保持页面状态，外层和网络错误沿用请求器提示。
    readData(res) {
      if (!res || res.m != 1) return null;
      if (!res.d || res.d.bizCode != 1) {
        this.$message.warning((res.d && res.d.msg) || "操作失败，请重试");
        return null;
      }
      if (res.d.data === null || res.d.data === undefined) {
        this.$message.warning("接口未返回有效数据，请重试");
        return null;
      }
      return res.d.data;
    },
    countText(value) {
      return String(value == null ? "0" : value).replace(/\B(?=(\d{3})+(?!\d))/g, ",");
    },
    pretty(value) {
      return typeof value === "string" ? value : JSON.stringify(value, null, 2);
    },
    invalidatePreview() {
      this.previewResult = null;
    },
    onUriChange() {
      this.connectionEpoch++;
      this.metadataEpoch++;
      this.connected = false;
      this.connection = {};
      this.collections = [];
      this.fields = [];
      this.sampledCount = 0;
      this.busy.connect = false;
      this.busy.fields = false;
      this.invalidatePreview();
      if (!this.task) {
        this.config.collection = "";
        this.resetRules();
      }
    },
    // URI与请求版本同时比对，过期连接结果不得写回当前页面。
    async connect() {
      const epoch = ++this.connectionEpoch,
        uri = this.uri.trim();
      this.metadataEpoch++;
      this.connected = false;
      this.connection = {};
      this.collections = [];
      this.fields = [];
      this.invalidatePreview();
      this.busy.connect = true;
      try {
        const connectionRes = await api.testConnection({ uri });
        if (this.disposed || epoch !== this.connectionEpoch) return;
        const connection = this.readData(connectionRes);
        if (!connection) return;
        const collectionsRes = await api.listCollections({ uri });
        if (this.disposed || epoch !== this.connectionEpoch) return;
        const collections = this.readData(collectionsRes);
        if (!collections) return;
        this.connection = connection;
        this.collections = collections;
        this.connected = true;
        if (this.task && collections.includes(this.config.collection)) this.refreshFields();
      } catch (e) {
        /* 请求器已提示，保持未连接状态。 */
      } finally {
        if (epoch === this.connectionEpoch) this.busy.connect = false;
      }
    },
    resetRules() {
      this.config.conditions = [conditionRow()];
      this.config.updates = [updateRow()];
      this.config.sortField = "_id";
      this.sampleWithConditions = false;
    },
    onCollectionChange() {
      this.metadataEpoch++;
      this.fields = [];
      this.sampledCount = 0;
      this.invalidatePreview();
      this.resetRules();
      if (this.config.collection) this.refreshFields();
    },
    // 集合切换或筛选改变后，仅接受仍属于当前集合的字段响应。
    async refreshFields() {
      const epoch = ++this.metadataEpoch,
        connectionEpoch = this.connectionEpoch,
        collection = this.config.collection;
      if (!this.connected || !collection) return;
      this.busy.fields = true;
      try {
        const conditions = this.sampleWithConditions
          ? this.config.conditions.map(row => this.toCondition(row))
          : [];
        const res = await api.listFields({
          uri: this.uri.trim(),
          config: { collection, sortField: this.config.sortField, conditions }
        });
        if (
          this.disposed ||
          epoch !== this.metadataEpoch ||
          connectionEpoch !== this.connectionEpoch ||
          collection !== this.config.collection
        )
          return;
        const data = this.readData(res);
        if (!data) return;
        this.fields = data.fields || [];
        this.sampledCount = data.sampledCount;
      } catch (e) {
        /* 保持当前集合的已有建议，不接纳旧响应。 */
      } finally {
        if (epoch === this.metadataEpoch) this.busy.fields = false;
      }
    },
    addCondition() {
      this.config.conditions.push(conditionRow());
    },
    addUpdate(preset) {
      this.config.updates.push(updateRow(preset));
    },
    updateFieldDisabled(name, row) {
      return (
        name === "_id" ||
        name === this.config.sortField ||
        this.config.updates.some(other => other !== row && other.field === name)
      );
    },
    // 自动名称使用英文前缀，保留源字段其余大小写；手动命名不随字段切换覆盖。
    defaultBackupField(field) {
      return field ? "original" + field.charAt(0).toUpperCase() + field.slice(1) : "";
    },
    onFieldChange(row, update) {
      const field = this.fields.find(field => field.name === row.field);
      const kinds = [
        ...new Set(
          ((field && field.observedTypes) || []).map(
            type =>
              ({
                int: "NUMBER",
                long: "NUMBER",
                double: "NUMBER",
                string: "TEXT",
                bool: "BOOLEAN",
                date: "DATE"
              }[type] || "AUTO")
          )
        )
      ];
      if (!row.preset) row.value.kind = kinds.length === 1 ? kinds[0] : "AUTO";
      if (!update && this.isTimeRange(row)) this.onOperatorChange(row);
      if (
        update &&
        (!row.backupField || row.backupField === this.defaultBackupField(row.lastField))
      )
        row.backupField = this.defaultBackupField(row.field);
      row.lastField = row.field;
    },
    isTimeRange(row) {
      return row.operator === "GT" || row.operator === "LT";
    },
    // 时间比较使用明确的BSON日期，切换自其他类型时清空旧值，避免误用数字或文本。
    onOperatorChange(row) {
      if (this.isTimeRange(row) && row.value.kind !== "DATE") {
        row.value = { kind: "DATE", text: "" };
        row.date = "";
      }
    },
    onKindChange(row) {
      if (row.value.kind === "DATE" && row.value.text) row.date = this.dateDisplay(row.value.text);
    },
    onDateChange(row) {
      row.value.text = row.date ? row.date.replace(" ", "T") + "+08:00" : "";
    },
    dateDisplay(text) {
      const date = new Date(text);
      if (Number.isNaN(date.getTime())) return "";
      const parts = new Intl.DateTimeFormat("en-GB", {
        timeZone: "Asia/Shanghai",
        year: "numeric",
        month: "2-digit",
        day: "2-digit",
        hour: "2-digit",
        minute: "2-digit",
        second: "2-digit",
        hourCycle: "h23"
      }).formatToParts(date);
      const part = name => parts.find(item => item.type === name).value;
      return `${part("year")}-${part("month")}-${part("day")} ${part("hour")}:${part(
        "minute"
      )}:${part("second")}`;
    },
    onExecutionModeChange() {
      this.config.maxRecords = this.executionMode === "TRIAL" ? 3 : null;
    },
    // 多值按行拆分，文本保留原始空格；数字始终作为字符串提交。
    toCondition(row) {
      if (row.operator === "IN") {
        const texts = (row.inText || "").split(/\r?\n/).filter(text => text.length > 0);
        return {
          field: row.field,
          operator: "IN",
          values: texts.map(text => ({
            kind: row.value.kind,
            text: row.value.kind === "TEXT" ? text : text.trim()
          }))
        };
      }
      return { field: row.field, operator: row.operator || "EQ", value: { ...row.value } };
    },
    // 只输出后端契约字段，行key、日期展示与快捷标记不发送；数字保持字符串。
    toConfig() {
      return {
        collection: this.config.collection,
        sortField: this.config.sortField,
        batchSize: this.config.batchSize,
        maxRecords: this.executionMode === "TRIAL" ? this.config.maxRecords : null,
        conditions: this.config.conditions.map(row => this.toCondition(row)),
        updates: this.config.updates.map(row => {
          const update = {
            field: row.field,
            valueMode: row.valueMode,
            backupEnabled: row.backupEnabled
          };
          if (row.valueMode !== "CURRENT_TIME")
            update.value = { kind: row.value.kind, text: row.value.text };
          if (row.valueMode === "ARRAY_REPLACE") {
            update.matchValues = (row.matchText || "").split(/\r?\n/).filter(text => text.length > 0)
              .map(text => ({ kind: row.matchKind, text: row.matchKind === "TEXT" ? text : text.trim() }));
          }
          if (row.backupEnabled) update.backupField = row.backupField;
          return update;
        })
      };
    },
    validateConfig() {
      const config = this.toConfig(),
        fields = new Set(),
        backups = new Set();
      const validField = name =>
        name &&
        name.trim() &&
        !name.trim().startsWith("$") &&
        !name.includes(".") &&
        !name.includes("\0");
      const validValue = value =>
        value && (value.kind === "TEXT" || String(value.text || "").length > 0);
      let error = "";
      if (!config.collection || !validField(config.sortField)) error = "请选择集合和合法排序字段";
      else if (
        !config.conditions.length ||
        config.conditions.some(row =>
          !validField(row.field) ||
          (row.operator === "IN"
            ? !row.values.length || row.values.some(value => !validValue(value))
            : !validValue(row.value))
        )
      )
        error = "请填写完整的筛选条件；多值每行一个，空文本请使用等于并选择文本类型";
      else if (config.conditions.some(row => this.isTimeRange(row) && row.value.kind !== "DATE"))
        error = "大于/小于时间条件必须选择日期类型";
      else if (!config.updates.length) error = "至少配置一个更新字段";
      for (const row of config.updates) {
        const name = row.field.trim();
        if (
          !validField(row.field) ||
          name === "_id" ||
          name === config.sortField.trim() ||
          fields.has(name)
        )
          error = "更新字段不能为空、重复或是主键/排序字段";
        fields.add(name);
        if (row.valueMode !== "CURRENT_TIME" && !validValue(row.value))
          error = "请填写更新值；空文本请明确选择文本类型";
        if (row.valueMode === "ARRAY_REPLACE" &&
            (!['AUTO', 'NUMBER', 'TEXT'].includes(row.value.kind) || !row.matchValues.length ||
             row.matchValues.some(value => !validValue(value))))
          error = "数组替换请填写旧值及新值，类型仅支持数字、文本或自动";
      }
      for (const row of config.updates.filter(row => row.backupEnabled)) {
        const name = (row.backupField || "").trim();
        if (
          !validField(name) ||
          name === "_id" ||
          name === config.sortField.trim() ||
          fields.has(name) ||
          backups.has(name)
        )
          error = "原值字段必须合法且不与主键、排序或更新字段重名";
        backups.add(name);
      }
      if (error) {
        this.$message.warning(error);
        return false;
      }
      return true;
    },
    async showPreview() {
      if (!this.validateConfig()) return;
      const config = this.toConfig(),
        key = JSON.stringify(config),
        epoch = this.connectionEpoch;
      this.invalidatePreview();
      this.busy.preview = true;
      try {
        const res = await api.preview({ uri: this.uri.trim(), config });
        if (
          this.disposed ||
          epoch !== this.connectionEpoch ||
          key !== JSON.stringify(this.toConfig())
        )
          return;
        const data = this.readData(res);
        if (!data) return;
        this.previewResult = data;
      } catch (e) {
        /* 请求器提示错误；预览失败不影响按当前配置直接执行。 */
      } finally {
        this.busy.preview = false;
      }
    },
    async createAndStart() {
      if (this.configLocked || this.busy.preview || !this.connected || !this.validateConfig()) return;
      this.busy.execute = true;
      try {
        const request = {
          uri: this.uri.trim(),
          config: this.toConfig()
        };
        const res = await api.createTask(request);
        if (this.disposed) return;
        const task = this.readData(res);
        if (!task) return;
        this.task = task;
        this.hydrateConfig(task.config);
        this.viewedTaskId = String(task.taskId);
        this.taskLookup = this.viewedTaskId;
        this.viewEpoch++;
        this.setTaskUrl(this.viewedTaskId);
        this.invalidatePreview();
        await this.submitStart();
      } catch (e) {
        /* 已创建的任务编号保留，启动失败可手动重试。 */
      } finally {
        this.busy.execute = false;
      }
    },
    async startTask() {
      if (!this.canStart) return;
      this.busy.command = true;
      this.clearPoll();
      try {
        await this.submitStart();
      } catch (e) {
        /* 请求器已提示网络错误，保留原任务状态供重新连接后重试。 */
      } finally {
        this.busy.command = false;
      }
    },
    async submitStart() {
      const id = this.viewedTaskId,
        epoch = this.viewEpoch,
        baseline = this.task.errorSummary || "";
      const res = await api.start({ taskId: id, uri: this.uri.trim() });
      if (this.disposed || epoch !== this.viewEpoch) return;
      const data = this.readData(res);
      if (!data) return;
      this.task = data;
      this.baselineError = baseline;
      this.startAccepted = ![4, 8].includes(data.taskStatus);
      this.seenActive = [2, 3, 5].includes(data.taskStatus);
      this.$message.success("启动请求已受理，请查看任务进度");
      this.schedulePoll();
    },
    async pauseTask() {
      if (!this.canPause) return;
      this.busy.command = true;
      this.clearPoll();
      const id = this.viewedTaskId,
        epoch = this.viewEpoch;
      try {
        const res = await api.pause({ taskId: id });
        if (this.disposed || epoch !== this.viewEpoch) return;
        const data = this.readData(res);
        if (!data) return;
        this.task = data;
        this.startAccepted = false;
        this.schedulePoll();
      } catch (e) {
        /* 状态不变，用户可刷新确认。 */
      } finally {
        this.busy.command = false;
      }
    },
    setTaskUrl(taskId) {
      this.$router.replace({ path: this.$route.path, query: taskId ? { taskId } : {} });
    },
    // 刷新/手工定位只查询平台任务，不自动连接业务库或恢复更新。
    async restoreTask(taskId) {
      const id = String(taskId || "").trim();
      if (!/^\d+$/.test(id) || /^0+$/.test(id)) {
        this.$message.warning("请填写合法任务编号");
        return;
      }
      this.detachTask();
      this.viewedTaskId = id;
      this.taskLookup = id;
      this.onUriChange();
      this.setTaskUrl(id);
      await this.fetchTask(true);
    },
    hydrateConfig(config) {
      this.executionMode = config.maxRecords == null ? "FULL" : "TRIAL";
      this.config = {
        ...config,
        conditions: config.conditions.map(row => ({
          ...conditionRow(),
          field: row.field,
          operator: row.operator || "EQ",
          inText: (row.values || []).map(value => value.text).join("\n"),
          value: { ...(row.value || (row.values || [])[0] || { kind: "AUTO", text: "" }) },
          date: row.value && row.value.kind === "DATE" ? this.dateDisplay(row.value.text) : ""
        })),
        updates: config.updates.map(row => ({
          ...updateRow(),
          ...row,
          matchText: (row.matchValues || []).map(value => value.text).join("\n"),
          matchKind: (row.matchValues || [])[0] ? row.matchValues[0].kind : "NUMBER",
          value: row.value ? { ...row.value } : { kind: "DATE", text: "" },
          date: row.value && row.value.kind === "DATE" ? this.dateDisplay(row.value.text) : "",
          lastField: row.field
        }))
      };
    },
    // 每次请求完成后才安排下一次；失败停止自动查询，手工重试可继续。
    async fetchTask(hydrate) {
      if (!this.viewedTaskId || this.busy.task || this.disposed) return;
      this.clearPoll();
      const id = this.viewedTaskId,
        epoch = this.viewEpoch;
      this.busy.task = true;
      let success = false;
      try {
        const res = await api.getTask({ taskId: id });
        if (this.disposed || epoch !== this.viewEpoch) return;
        const data = this.readData(res);
        if (!data) {
          this.pollError = true;
          return;
        }
        this.task = data;
        this.pollError = false;
        if (hydrate) this.hydrateConfig(data.config);
        if ([2, 3, 5].includes(data.taskStatus)) this.seenActive = true;
        if (
          [4, 8].includes(data.taskStatus) ||
          ([6, 7].includes(data.taskStatus) &&
            (this.seenActive || (data.errorSummary && data.errorSummary !== this.baselineError)))
        )
          this.startAccepted = false;
        success = true;
      } catch (e) {
        if (epoch === this.viewEpoch) this.pollError = true;
      } finally {
        if (epoch === this.viewEpoch) {
          this.busy.task = false;
          if (success) this.schedulePoll();
        }
      }
    },
    schedulePoll() {
      this.clearPoll();
      if (
        !this.disposed &&
        this.task &&
        ([1, 2, 3, 5].includes(this.task.taskStatus) || this.startAccepted)
      )
        this.pollTimer = setTimeout(() => this.fetchTask(false), 2000);
    },
    clearPoll() {
      if (this.pollTimer) clearTimeout(this.pollTimer);
      this.pollTimer = null;
    },
    detachTask() {
      this.clearPoll();
      this.viewEpoch++;
      this.task = null;
      this.viewedTaskId = "";
      this.startAccepted = false;
      this.seenActive = false;
      this.pollError = false;
      this.busy.task = false;
      this.invalidatePreview();
    },
    newTask() {
      if (this.taskActive) return;
      this.detachTask();
      this.setTaskUrl("");
    }
  }
};
</script>

<style lang="scss" scoped>
.data-maintenance {
  max-width: 1600px;
  margin: 0 auto;
  padding: 0 16px;
}
.section {
  padding: 20px;
  border-bottom: 1px solid #e4e7ed;
}
h2 {
  font-size: 16px;
  margin: 0 0 20px;
  color: #303133;
}
.connection-row,
.rule-row,
.backup-row,
.task-lookup,
.task-heading {
  display: flex;
  align-items: center;
  gap: 12px;
}
.connection-row .el-input {
  flex: 1;
}
.connection-row .el-button {
  flex-shrink: 0;
}
.rule-row {
  flex-wrap: wrap;
  margin-bottom: 10px;
}
.field-select {
  width: 210px;
}
.kind-select {
  width: 110px;
}
.mode-select {
  width: 165px;
}
.value-input {
  width: 240px;
}
.update-rule {
  padding: 12px 0;
  border-bottom: 1px dashed #e4e7ed;
}
.backup-row {
  flex-wrap: wrap;
}
.equals,
.hint {
  color: #909399;
  font-size: 12px;
}
.target-label {
  margin-left: 12px;
  word-break: break-all;
}
.actions,
.preview-counts,
.task-heading {
  margin: 16px 0;
}
.task-lookup .el-input {
  max-width: 360px;
}
.statistics {
  display: flex;
  flex-wrap: wrap;
  gap: 24px;
  margin: 24px 0;
}
.statistics div {
  min-width: 120px;
}
.statistics span,
.statistics strong {
  display: block;
}
.statistics span {
  color: #909399;
  font-size: 12px;
  margin-bottom: 6px;
}
.statistics strong {
  font-size: 22px;
  font-weight: normal;
  color: #303133;
}
pre {
  margin: 0;
  white-space: pre-wrap;
  word-break: break-all;
  max-height: 240px;
  overflow: auto;
}
.el-alert {
  margin: 12px 0;
}
@media (max-width: 768px) {
  .data-maintenance {
    padding: 0;
  }
  .connection-row {
    flex-wrap: wrap;
  }
  .connection-row .el-input {
    flex-basis: 100%;
  }
  .section {
    padding: 12px;
  }
}
</style>
