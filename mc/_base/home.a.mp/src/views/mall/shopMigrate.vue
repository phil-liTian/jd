<template>
  <div class="app-container">
    <div class="mg-box">
      <pageHead :name="$route.meta.title" />
      <div class="mg-con-box">
        <el-alert title="将所选来源商场的商户迁入同一个目标商场，按为来源商场选择的映射模板转换业态。原商场及原两级业态保存在 Original 字段中。订单、活动等关联记录不随迁移修改。" type="info" :closable="false" show-icon />
        <el-form label-width="100px" class="migration-form" @submit.native.prevent>
          <el-form-item label="数据库连接">
            <el-input v-model="uri" type="password" show-password autocomplete="off" placeholder="输入包含数据库名的 MongoDB URI" :disabled="busy || active" @input="resetConnection" />
            <el-button :loading="connecting" :disabled="!uri || busy || active" @click="connect">加载商场</el-button>
            <span class="hint">连接凭据仅用于当前操作，不保存在浏览器。</span>
          </el-form-item>
          <el-form-item label="来源商场">
            <el-select v-model="sourceMallIds" multiple filterable allow-create :multiple-limit="2" placeholder="按名称搜索并选择，或输入数字商场ID" :disabled="busy || active" @change="sourceChanged">
              <el-option v-for="mall in sourceMalls" :key="mall.id" :value="mall.id" :label="mall.name + ' (' + mall.id + ')'" />
            </el-select>
          </el-form-item>
          <el-form-item v-for="id in sourceMallIds" :key="id" :label="'映射 ' + id">
            <el-select v-model="sourceTemplates[id]" :disabled="busy || active" placeholder="选择此来源商场的业态映射模板" @change="invalidatePreview">
              <el-option label="上海新天地映射" value="10764" />
              <el-option label="东台里新天地映射" value="13087" />
              <el-option label="测试环境映射（100 / 101 → 28880547 / 28880548）" value="-1" />
            </el-select>
          </el-form-item>
          <el-form-item label="目标商场">
            <el-select v-model="targetMallId" filterable :disabled="busy || active" @change="invalidatePreview">
              <el-option v-for="mall in targetMalls" :key="mall.id" :value="mall.id" :label="mall.name + ' (' + mall.id + ')'" />
            </el-select>
          </el-form-item>
        </el-form>
        <el-input v-model="keyword" placeholder="搜索商户名称" clearable class="keyword" :disabled="busy || active" @keyup.enter.native="search" />
        <el-button :disabled="!sourceMallIds.length || busy || active" @click="search">查询</el-button>
        <el-button :loading="selectingAll" :disabled="!sourceMallIds.length || busy || active" @click="selectAllShops">全选全部搜索结果</el-button>
        <el-table ref="shops" v-loading="loading" :data="shops" row-key="id">
          <el-table-column width="45">
            <template slot-scope="scope">
              <el-checkbox :value="isSelected(scope.row)" :disabled="busy || active" @change="value => toggleShop(scope.row, value)" />
            </template>
          </el-table-column>
          <el-table-column prop="id" label="商户ID" width="130" />
          <el-table-column prop="name" label="商户名称" min-width="180" />
          <el-table-column prop="sourceMallName" label="来源商场" min-width="180" />
          <el-table-column prop="category" label="当前业态" min-width="200" />
          <el-table-column prop="originalMallId" label="已备份的原商场ID" width="170" />
        </el-table>
        <el-pagination class="pagination" :current-page="pageIndex" :page-size="pageSize" :total="total" layout="total, prev, pager, next" :disabled="busy || active" @current-change="changePage" />
        <div class="actions">
          <span>已选择 {{ selected.length }} 个商户</span>
          <el-button :disabled="!shops.length || busy || active" @click="selectPage">{{ isPageSelected ? '取消本页' : '全选本页' }}</el-button>
          <el-button :disabled="!selected.length || busy || active" @click="clearSelection">清空选择</el-button>
          <el-button type="primary" :disabled="!selected.length || !targetMallId || busy || active" @click="preview">预览迁移</el-button>
        </div>
        <template v-if="previewRows.length">
          <h3>逐条确认业态映射</h3>
          <p>每条映射确认一次，适用于本次所选且校验通过的商户。默认待确认；未勾选的映射不会执行。</p>
          <el-table :data="groups" row-key="groupKey">
            <el-table-column prop="sourceMallName" label="来源商场" min-width="180" />
            <el-table-column prop="before" label="原一级 / 二级业态（code）" min-width="220" />
            <el-table-column label="目标一级 / 二级业态（code）" min-width="220">
              <template slot-scope="scope">
                {{ scope.row.after }}
                <el-tag v-if="scope.row.mixedCategoryNames" type="warning" size="mini">名称缺失/混杂→其它</el-tag>
              </template>
            </el-table-column>
            <el-table-column label="本次涉及商户" width="110">
              <template slot-scope="scope">{{ scope.row.shopIds.length }} 个</template>
            </el-table-column>
            <el-table-column prop="warning" label="需要核对" min-width="250" />
            <el-table-column label="确认状态" width="190">
              <template slot-scope="scope">
                <el-checkbox v-model="scope.row.confirmed" :disabled="busy || active">{{ scope.row.confirmed ? '已核对并确认' : '待确认，勾选后允许迁移' }}</el-checkbox>
              </template>
            </el-table-column>
          </el-table>
          <h3>商户迁移明细</h3>
          <el-table :data="previewRows">
            <el-table-column prop="sourceMallName" label="来源商场" min-width="180" />
            <el-table-column prop="name" label="商户" min-width="120" />
            <el-table-column prop="before" label="原业态" min-width="220" />
            <el-table-column label="迁移后业态" min-width="220">
              <template slot-scope="scope">
                {{ scope.row.after }}
                <el-tag v-if="scope.row.mixedCategoryNames" type="warning" size="mini">名称缺失/混杂→其它</el-tag>
              </template>
            </el-table-column>
            <el-table-column label="校验结果" min-width="240">
              <template slot-scope="scope"><span :class="{ error: scope.row.error }">{{ scope.row.error || '校验通过，仍需确认上方映射' }}</span></template>
            </el-table-column>
          </el-table>
          <p>校验通过 {{ validCount }} 个，其中已确认映射 {{ confirmedCount }} 个、待确认 {{ validCount - confirmedCount }} 个；异常 {{ previewRows.length - validCount }} 个。只执行已确认映射的商户。</p>
          <el-button type="danger" :disabled="!confirmedGroups.length || busy || active" :loading="creating" @click="execute">迁移已确认映射的 {{ confirmedCount }} 个商户</el-button>
        </template>
        <template v-if="tasks.length">
          <h3>迁移任务</h3>
          <p>任务按顺序执行。暂停或刷新页面后，可重新填写同一数据库连接并继续；需核对的任务请先人工检查。</p>
          <el-button :disabled="busy || active || !uri || !resumable" @click="resume">继续执行</el-button>
          <el-button :disabled="!active || busy" @click="pause">暂停执行</el-button>
          <el-button :disabled="busy" @click="refreshTasks">刷新进度</el-button>
          <el-table :data="tasks">
            <el-table-column prop="taskId" label="任务ID" width="150" />
            <el-table-column prop="label" label="业态转换" min-width="260" />
            <el-table-column prop="taskStatusDesc" label="状态" width="110" />
            <el-table-column prop="succeeded" label="成功" width="80" />
            <el-table-column prop="conflicts" label="冲突" width="80" />
            <el-table-column prop="remaining" label="待处理" width="80" />
            <el-table-column prop="errorSummary" label="说明" min-width="150" />
          </el-table>
        </template>
      </div>
    </div>
  </div>
</template>
<script>
import { migrationMalls, migrationShops, previewMigration, createMigrationTask,
  startMigrationTask, pauseMigrationTask, getMigrationTask } from "@/api/shop";
const storageKey = "shopMigrationTaskIds";
export default {
  name: "ShopMigrate",
  data() {
    return { uri: "", malls: [], sourceMallIds: [], sourceTemplates: {}, targetMallId: null, keyword: "",
      shops: [], selected: [], total: 0, pageIndex: 1, pageSize: 20,
      connecting: false, loading: false, selectingAll: false, previewing: false, creating: false,
      previewRows: [], groups: [], confirmed: null, tasks: [], autoRun: false,
      polling: false, timer: null, destroyed: false };
  },
  computed: {
    sourceMalls() { return this.malls; },
    targetMalls() { return this.malls.filter(m => m.status === 1 && !this.sourceMallIds.includes(m.id)); },
    busy() { return this.connecting || this.loading || this.selectingAll || this.previewing || this.creating; },
    active() { return this.autoRun || this.tasks.some(t => [2, 3, 5].includes(t.taskStatus)); },
    resumable() { return this.tasks.some(t => [1, 6, 7].includes(t.taskStatus)); },
    validCount() { return this.previewRows.filter(row => !row.error).length; },
    confirmedGroups() { return this.groups.filter(group => group.confirmed === true); },
    confirmedCount() { return this.confirmedGroups.reduce((sum, group) => sum + group.shopIds.length, 0); },
    selectedIds() { return new Set(this.selected.map(row => row.id)); },
    isPageSelected() { return this.shops.length > 0 && this.shops.every(row => this.selectedIds.has(row.id)); }
  },
  created() {
    try {
      const saved = JSON.parse(sessionStorage.getItem(storageKey) || "[]");
      if (Array.isArray(saved)) this.tasks = saved.filter(t => /^\d+$/.test(t.taskId)).map(t => ({ taskId: t.taskId, label: t.label }));
    } catch (e) { this.tasks = []; }
    if (this.tasks.length) this.refreshTasks();
  },
  beforeDestroy() { this.destroyed = true; this.autoRun = false; clearTimeout(this.timer); },
  methods: {
    result(res) {
      if (!res || !res.d || res.d.bizCode !== 1) throw new Error((res && res.d && res.d.msg) || "操作失败，请重试");
      return res.d.data;
    },
    showError(error) { this.$message.error(error.message || "请求失败，请重试"); },
    invalidatePreview() { this.previewRows = []; this.groups = []; this.confirmed = null; },
    resetConnection() { this.malls = []; this.sourceMallIds = []; this.sourceTemplates = {}; this.targetMallId = null; this.shops = []; this.selected = []; this.total = 0; this.invalidatePreview(); },
    async connect() {
      this.connecting = true;
      try { this.malls = this.result(await migrationMalls({ uri: this.uri })); }
      catch (error) { this.showError(error); }
      finally { this.connecting = false; }
    },
    validMallId(value) {
      const id = String(value).trim();
      return /^[1-9]\d*$/.test(id) && (id.length < 19 || (id.length === 19 && id <= "9223372036854775807"));
    },
    validateSourceIds() {
      if (this.sourceMallIds.some(id => !this.validMallId(id))) {
        this.showError(new Error("请选择下拉列表中的商场；手动输入仅支持数字商场ID，不能输入商场名称"));
        return false;
      }
      return true;
    },
    search() { this.pageIndex = 1; this.clearSelection(); this.loadShops(); },
    changePage(page) { this.pageIndex = page; this.loadShops(); },
    isSelected(row) { return this.selectedIds.has(row.id); },
    toggleShop(row, checked) {
      if (checked) {
        if (!this.selectedIds.has(row.id)) this.selected = [...this.selected, row];
      } else this.selected = this.selected.filter(item => item.id !== row.id);
      this.invalidatePreview();
    },
    selectPage() {
      if (this.isPageSelected) this.selected = this.selected.filter(row => !this.shops.some(item => item.id === row.id));
      else {
        const pageIds = new Set(this.shops.map(row => row.id));
        this.selected = [...this.selected, ...this.shops.filter(row => !this.selectedIds.has(row.id))];
      }
      this.invalidatePreview();
    },
    clearSelection() { this.selected = []; this.invalidatePreview(); },
    async selectAllShops() {
      if (this.busy || this.active || !this.sourceMallIds.length) return;
      if (!this.validateSourceIds()) return;
      this.selectingAll = true; this.invalidatePreview(); this.selected = [];
      try {
        const request = { uri: this.uri, sourceMallIds: this.sourceMallIds.map(id => String(id).trim()), keyword: this.keyword };
        const first = this.result(await migrationShops({ ...request, pageIndex: 1, pageSize: 100 }));
        const total = Number(first.totalCount || 0);
        const rows = [...(first.data || [])];
        const pages = Math.ceil(total / 100);
        for (let page = 2; page <= pages; page++) {
          const data = this.result(await migrationShops({ ...request, pageIndex: page, pageSize: 100 }));
          rows.push(...(data.data || []));
        }
        const unique = new Map();
        rows.forEach(row => unique.set(row.id, row));
        this.selected = Array.from(unique.values());
        this.total = total;
        this.pageIndex = 1; this.pageSize = 20;
        this.shops = (first.data || []).slice(0, this.pageSize);
      } catch (error) { this.showError(error); this.selected = []; }
      finally { this.selectingAll = false; }
    },
    sourceChanged() {
      const valid = this.validateSourceIds();
      this.sourceMallIds = [...new Set(this.sourceMallIds.filter(id => this.validMallId(id)).map(id => String(id).trim()))];
      this.sourceMallIds.forEach(id => {
        if (!this.sourceTemplates[id]) this.$set(this.sourceTemplates, id, ["10764", "13087"].includes(id) ? id : null);
      });
      if (this.sourceMallIds.includes(this.targetMallId)) this.targetMallId = null;
      this.invalidatePreview(); this.selected = []; this.shops = []; this.total = 0; if (valid) this.search();
    },
    async loadShops() {
      if (this.busy || this.active || !this.sourceMallIds.length) return;
      if (!this.validateSourceIds()) return;
      this.loading = true; this.invalidatePreview(); this.shops = []; this.total = 0;
      try {
        const data = this.result(await migrationShops({ uri: this.uri, sourceMallIds: this.sourceMallIds.map(id => String(id).trim()), keyword: this.keyword,
          pageIndex: this.pageIndex, pageSize: this.pageSize }));
        this.shops = data.data || []; this.total = Number(data.totalCount);
      } catch (error) { this.showError(error); }
      finally { this.loading = false; }
    },
    async preview() {
      if (!this.validateSourceIds()) return;
      if (this.sourceMallIds.some(id => !this.sourceTemplates[id])) {
        this.showError(new Error("请为每个来源商场选择业态映射模板")); return;
      }
      this.previewing = true; this.invalidatePreview();
      try {
        const request = { sourceTemplates: { ...this.sourceTemplates }, sourceMallIds: this.sourceMallIds.map(id => String(id).trim()), targetMallId: this.targetMallId, shopIds: this.selected.map(s => s.id) };
        const result = this.result(await previewMigration({ ...request, uri: this.uri }));
        this.previewRows = result.rows; this.groups = result.groups.map(group => ({ ...group, confirmed: false })); this.confirmed = request;
      } catch (error) { this.showError(error); }
      finally { this.previewing = false; }
    },
    saveTasks() {
      try { sessionStorage.setItem(storageKey, JSON.stringify(this.tasks.map(t => ({ taskId: t.taskId, label: t.label })))); }
      catch (e) { this.$message.warning("任务ID未能保存，请记录页面中的任务ID"); }
    },
    async execute() {
      if (this.busy || this.active || !this.confirmed || !this.confirmedGroups.length) return;
      const selectedGroups = this.confirmedGroups.slice();
      try { await this.$confirm(`将已确认的 ${selectedGroups.length} 条业态映射涉及的 ${this.confirmedCount} 个商户从 ${[...new Set(selectedGroups.map(group => group.sourceMallName))].join("、")} 迁移到 ${this.confirmed.targetMallId}，并转换业态、保存原值，是否执行？`, "确认商户迁移", { type: "warning" }); }
      catch (e) { return; }
      this.creating = true;
      try {
        for (const group of selectedGroups) {
          const task = this.result(await createMigrationTask({ targetMallId: this.confirmed.targetMallId, sourceMallId: group.sourceMallId, uri: this.uri,
            sourceTemplates: { [group.sourceMallId]: group.mappingTemplateId }, shopIds: group.shopIds, ruleKey: group.ruleKey, confirmedRuleKey: group.ruleKey, previewToken: group.previewToken }));
          if (!this.tasks.some(t => t.taskId === task.taskId)) this.tasks.push({ ...task, label: group.label });
          this.saveTasks();
        }
        this.invalidatePreview(); this.autoRun = true;
      } catch (error) { this.showError(error); }
      finally { this.creating = false; }
      await this.refreshTasks();
    },
    async resume() {
      if (!this.uri || this.busy || this.active) return;
      this.tasks.forEach(t => { t.started = false; });
      this.autoRun = true; await this.refreshTasks();
    },
    async pause() {
      this.autoRun = false;
      try {
        // 包括尚在本机队列中的Created任务，取消排队后再暂停在途批次。
        for (const task of this.tasks.filter(t => [1, 2, 3, 5].includes(t.taskStatus)))
          this.result(await pauseMigrationTask({ taskId: task.taskId }));
      } catch (error) { this.showError(error); }
      await this.refreshTasks();
    },
    async refreshTasks() {
      if (this.polling || this.destroyed) return;
      clearTimeout(this.timer); this.polling = true;
      try {
        const updated = await Promise.all(this.tasks.map(async task => ({ ...task, ...this.result(await getMigrationTask({ taskId: task.taskId })), label: task.label })));
        if (this.destroyed) return;
        this.tasks = updated;
        if (this.autoRun && !updated.some(t => [2, 3, 5].includes(t.taskStatus))) {
          if (updated.some(t => t.taskStatus === 8)) this.autoRun = false;
          else {
            const next = updated.find(t => [1, 6, 7].includes(t.taskStatus));
            if (next) {
              // 本轮只启动一项；失败时停止自动续跑，等待用户核对后恢复。
              if (next.started && next.taskStatus === 7) this.autoRun = false;
              else {
                this.result(await startMigrationTask({ uri: this.uri, taskId: next.taskId }));
                next.started = true;
              }
            } else this.autoRun = false;
          }
        }
      } catch (error) { this.autoRun = false; this.showError(error); }
      finally {
        this.polling = false;
        if (!this.destroyed && this.active) this.timer = setTimeout(() => this.refreshTasks(), 3000);
      }
    }
  }
};
</script>
<style scoped>
.migration-form { margin-top: 24px; }
.migration-form .el-input { max-width: 640px; margin-right: 12px; }
.hint { color: #909399; margin-left: 12px; }
.keyword { width: 260px; margin: 0 12px 16px 0; }
.pagination { margin: 20px 0; text-align: right; }
.actions { margin: 20px 0; display: flex; gap: 16px; align-items: center; }
.error { color: #f56c6c; }
</style>
