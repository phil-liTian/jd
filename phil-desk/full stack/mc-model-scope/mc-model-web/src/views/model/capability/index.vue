<template>
  <div class="model-capability-page">
    <div class="capability-toolbar">
      <span class="capability-toolbar__count">共 {{ total }} 条</span>
      <el-button v-if="userStore.canWriteScope" type="primary" :icon="Plus" v-permission="PERMISSION_CODE.CAPABILITY_EDIT" @click="handleCreate">新建能力域</el-button>
    </div>

    <div v-loading="loading" class="capability-cards">
      <div v-for="row in data" :key="row.id" class="capability-card" :class="`is-status-${(row as CapabilityVo).status}`">
        <div class="capability-card__head">
          <span class="capability-card__name" :title="row.name">{{ row.name }}</span>
          <el-tag :type="(row as CapabilityVo).status === 1 ? 'success' : 'warning'" effect="light" size="small">
            <span v-if="(row as CapabilityVo).status === 1" class="status-dot" />
            {{ capabilityStatusMap[(row as CapabilityVo).status] }}
          </el-tag>
        </div>
        <div class="capability-card__meta">
          <span class="capability-card__chip">{{ row.code }}</span>
        </div>
        <p v-if="row.description" class="capability-card__desc">{{ row.description }}</p>
        <div class="capability-card__fields">
          <div class="capability-card__fields-title">
            <span>引用字段</span>
            <span class="capability-card__fields-count">{{ row.fieldCodes?.length ?? 0 }}</span>
          </div>
          <div v-if="!row.fieldCodes?.length" class="capability-card__fields-empty">暂无引用字段</div>
          <div v-else class="capability-card__tags">
            <el-tag v-for="fc in row.fieldCodes" :key="fc" size="small" type="info">{{ fc }} · {{ fieldLabel(fc) }}</el-tag>
          </div>
        </div>
        <div class="capability-card__actions">
          <el-button v-if="userStore.canWriteScope" link type="primary" v-permission="PERMISSION_CODE.CAPABILITY_EDIT" @click="handleEdit(row as CapabilityVo)">编辑</el-button>
          <el-button v-if="userStore.canWriteScope && (row as CapabilityVo).status === 1" link type="danger" v-permission="PERMISSION_CODE.CAPABILITY_EDIT" @click="handleDisable(row as CapabilityVo)">停用</el-button>
          <el-button v-if="userStore.canWriteScope && (row as CapabilityVo).status === 1" link type="danger" v-permission="PERMISSION_CODE.CAPABILITY_EDIT" @click="handleDelete(row as CapabilityVo)">删除</el-button>
          <el-button link type="primary" v-permission="PERMISSION_CODE.METADATA_LIST" @click="handleLog(row as CapabilityVo)">日志</el-button>
        </div>
      </div>
      <el-empty v-if="!loading && !data.length" description="暂无能力域" class="capability-cards__empty" />
    </div>

    <div class="capability-pagination">
      <el-pagination
        v-model:current-page="page.pageIndex"
        v-model:page-size="page.pageSize"
        prev-text="上一页"
        next-text="下一页"
        :total="total"
        :page-sizes="[20, 50, 100]"
        layout="total, prev, pager, next, sizes"
        :background="true"
        @size-change="handleSizeChange"
        @current-change="handlePageChange"
      />
    </div>

    <AppDialog v-model:visible="drawerVisible" :mode="drawerMode" :title="drawerTitle" size="small" :submit-loading="submitLoading" @confirm="handleConfirm">
      <el-form ref="formRef" :model="detailForm" :rules="rules" label-width="110px">
        <el-form-item label="能力域code" prop="code">
          <el-select v-model="detailForm.code" :disabled="drawerMode === 'detail'" filterable placeholder="请选择能力域code" style="width: 100%">
            <el-option v-for="item in abilityCodeOptions" :key="item.code" :label="`${item.label}（${item.code}）`" :value="item.code" />
          </el-select>
        </el-form-item>
        <el-form-item label="能力域名称" prop="name">
          <el-input v-model="detailForm.name" :disabled="drawerMode === 'detail'" placeholder="请输入能力域名称" maxlength="50" show-word-limit />
        </el-form-item>
        <el-form-item label="引用字段" prop="fieldCodes">
          <el-select v-model="detailForm.fieldCodes" :disabled="drawerMode === 'detail'" multiple filterable placeholder="请选择引用字段" style="width: 100%">
            <el-option v-for="f in fieldOptions" :key="f.code" :label="f.name" :value="f.code" />
          </el-select>
        </el-form-item>
        <el-form-item label="描述" prop="description">
          <el-input v-model="detailForm.description" :disabled="drawerMode === 'detail'" type="textarea" :rows="3" maxlength="200" show-word-limit />
        </el-form-item>
      </el-form>
    </AppDialog>

    <ChangeLogDrawer v-model:visible="logVisible" :entity-type="ENTITY_TYPE.CAPABILITY" :entity-id="logEntityId" entity-label="能力域" />
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue';
import { ElMessage, ElMessageBox, type FormInstance, type FormRules } from 'element-plus';
import { Plus } from '@element-plus/icons-vue';
import AppDialog from '@/components/AppDialog.vue';
import ChangeLogDrawer from '@/components/ChangeLogDrawer.vue';
import { useModelPage, loadAll } from '@/apis/model';
import { capabilityPageList, capabilitySave, capabilityDisable, capabilityDelete, type CapabilitySaveReq } from '@/apis/model/capability';
import { fieldPageList } from '@/apis/model/field';
import { capabilityStatusMap, ENTITY_TYPE, abilityCodeOptions } from '@/apis/model/types';
import type { CapabilityVo, FieldVo } from '@/apis/model/types';
import { PERMISSION_CODE } from '@/utils/constant/permission';
import { useUserStore } from '@s/modules/user';

defineOptions({ name: 'ModelCapabilityList' });
definePage({ name: 'ModelCapabilityList', meta: { title: '能力域管理' } });

const userStore = useUserStore();

// ---- 列表 ----
const { data, total, loading, page, fetchList, onPageChange, onSizeChange } = useModelPage<CapabilityVo>();

const refresh = () => fetchList(capabilityPageList);

// 卡片列表独立分页
const handlePageChange = (p: number) => { onPageChange(p); refresh(); };
const handleSizeChange = (s: number) => { onSizeChange(s); refresh(); };

// ---- 字段选项（提前加载，供列表引用字段列渲染）----
const fieldOptions = ref<FieldVo[]>([]);
const loadFieldOptions = async () => { fieldOptions.value = await loadAll(fieldPageList); };
const fieldLabel = (code: number) => fieldOptions.value.find((f) => f.code === code)?.name ?? String(code);

// ---- 抽屉 ----
const drawerVisible = ref(false);
const drawerMode = ref<'detail' | 'edit'>('detail');
const drawerTitle = ref('');
const submitLoading = ref(false);
const formRef = ref<FormInstance>();

const detailForm = reactive<CapabilitySaveReq>({ code: '', name: '', fieldCodes: [], description: '' });
const rules: FormRules = {
  code: [{ required: true, message: '请选择能力域code', trigger: 'change' }],
  name: [{ required: true, message: '请输入能力域名称', trigger: 'blur' }],
};

const resetDetail = () => { detailForm.id = undefined; detailForm.code = ''; detailForm.name = ''; detailForm.fieldCodes = []; detailForm.description = ''; detailForm.status = 1; };

const handleEdit = (row: CapabilityVo) => { drawerMode.value = 'edit'; drawerTitle.value = `编辑能力域 · ${row.name}`; Object.assign(detailForm, row); drawerVisible.value = true; };
const handleCreate = () => { drawerMode.value = 'edit'; drawerTitle.value = '新建能力域'; resetDetail(); detailForm.status = 1; drawerVisible.value = true; };

const handleDisable = async (row: CapabilityVo) => {
  await ElMessageBox.confirm(`确定停用能力域「${row.name}」吗？`, '停用确认', { type: 'warning' });
  await capabilityDisable(row.id);
  ElMessage.success('停用成功');
  refresh();
};

const handleDelete = async (row: CapabilityVo) => {
  await ElMessageBox.confirm(`确定删除能力域「${row.name}」吗？此操作不可恢复`, '删除确认', { type: 'error' });
  await capabilityDelete(row.id);
  ElMessage.success('删除成功');
  refresh();
};

const handleConfirm = async () => {
  if (!formRef.value) return;
  await formRef.value.validate();
  submitLoading.value = true;
  try {
    await capabilitySave(detailForm);
    ElMessage.success(detailForm.id ? '保存成功' : '创建成功');
    drawerVisible.value = false;
    refresh();
  } catch (e) {
    ElMessage.error((e as Error).message || '操作失败');
  } finally {
    submitLoading.value = false;
  }
};

onMounted(async () => {
  // 提前加载字段选项，供列表引用字段列渲染
  await Promise.all([refresh(), loadFieldOptions()]);
});

// ---- 变更日志 ----
const logVisible = ref(false);
const logEntityId = ref<number | null>(null);
const handleLog = (row: CapabilityVo) => { logEntityId.value = row.id; logVisible.value = true; };
</script>

<style scoped lang="scss">
.model-capability-page {
  display: flex;
  flex-direction: column;
  height: 100%;
  min-height: 0;
  padding: 12px 16px 16px;
  overflow: hidden;
}

// 工具栏：总数 + 新建
.capability-toolbar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 12px;
}
.capability-toolbar__count {
  font-size: 13px;
  color: var(--el-text-color-secondary);
}

// 卡片网格（滚动区）
.capability-cards {
  flex: 1;
  min-height: 0;
  overflow-y: auto;
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(340px, 1fr));
  gap: 16px;
  align-content: start;
  padding: 2px 2px 8px;
}
.capability-cards__empty {
  grid-column: 1 / -1;
  padding: 60px 0;
}

// 卡片
.capability-card {
  position: relative;
  display: flex;
  flex-direction: column;
  gap: 8px;
  padding: 14px 16px;
  border: 1px solid var(--el-border-color-lighter);
  border-radius: 10px;
  background: var(--el-bg-color);
  transition: box-shadow 0.2s ease, border-color 0.2s ease, transform 0.2s ease;

  // 顶部状态色条
  &::before {
    content: '';
    position: absolute;
    top: 0;
    left: 16px;
    right: 16px;
    height: 3px;
    border-radius: 0 0 3px 3px;
    background: transparent;
  }
  &.is-status-0::before { background: var(--el-text-color-disabled); }
  &.is-status-1::before { background: var(--el-color-success); }

  &:hover {
    border-color: var(--el-color-primary-light-5);
    box-shadow: 0 6px 18px rgba(0, 0, 0, 0.08);
    transform: translateY(-2px);
  }
}
@media (prefers-reduced-motion: reduce) {
  .capability-card {
    transition: none;
    &:hover { transform: none; }
  }
}
.capability-card__head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 8px;
}
.capability-card__name {
  font-size: 15px;
  font-weight: 600;
  color: var(--el-text-color-primary);
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}
.capability-card__meta {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 6px;
}
.capability-card__chip {
  display: inline-flex;
  align-items: center;
  padding: 0 8px;
  line-height: 20px;
  border-radius: 4px;
  background: var(--el-fill-color-light);
  font-size: 12px;
  color: var(--el-text-color-regular);
}
// 启用状态呼吸灯
.status-dot {
  display: inline-block;
  width: 6px;
  height: 6px;
  margin-right: 4px;
  border-radius: 50%;
  background: var(--el-color-success);
  vertical-align: middle;
  animation: status-breathe 2s ease-in-out infinite;
}
@keyframes status-breathe {
  0%,
  100% {
    box-shadow: 0 0 0 0 rgba(103, 194, 58, 0.45);
  }
  50% {
    box-shadow: 0 0 0 4px rgba(103, 194, 58, 0);
  }
}
@media (prefers-reduced-motion: reduce) {
  .status-dot {
    animation: none;
  }
}
.capability-card__desc {
  margin: 0;
  font-size: 13px;
  line-height: 1.6;
  color: var(--el-text-color-regular);
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}
.capability-card__fields {
  border-top: 1px dashed var(--el-border-color-lighter);
  padding-top: 8px;
}
.capability-card__fields-title {
  display: flex;
  align-items: center;
  gap: 6px;
  font-size: 12px;
  font-weight: 600;
  color: var(--el-text-color-secondary);

  &::before {
    content: '';
    flex-shrink: 0;
    width: 3px;
    height: 12px;
    border-radius: 2px;
    background: var(--el-color-primary);
  }
}
.capability-card__fields-count {
  padding: 0 6px;
  height: 16px;
  line-height: 16px;
  border-radius: 8px;
  font-size: 11px;
  font-variant-numeric: tabular-nums;
  background: var(--el-color-primary-light-9);
  color: var(--el-color-primary);
}
.capability-card__fields-empty {
  padding: 6px 0;
  font-size: 13px;
  color: var(--el-text-color-placeholder);
}
.capability-card__tags {
  display: flex;
  flex-wrap: wrap;
  gap: 6px;
  margin-top: 6px;
}
.capability-card__actions {
  margin-top: auto;
  padding-top: 8px;
  border-top: 1px solid var(--el-border-color-lighter);
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 2px;
}
// 分页（右对齐）
.capability-pagination {
  display: flex;
  justify-content: flex-end;
  padding-top: 12px;
}
</style>
