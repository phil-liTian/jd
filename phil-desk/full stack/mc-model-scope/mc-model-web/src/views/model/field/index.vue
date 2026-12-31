<template>
  <div class="model-field-page">
    <TableCard storage-key="model-field" :columns="columns" :data="data" :loading="loading" :page="page.pageIndex" :size="page.pageSize" :total="total" fill-height show-refresh @update:page="onPageChange" @update:size="onSizeChange" @refresh="refresh" @change="refresh">
      <template #toolbar>
        <el-button v-if="userStore.canWriteScope" type="primary" :icon="Plus" v-permission="PERMISSION_CODE.FIELD_EDIT" @click="handleCreate">新建字段</el-button>
      </template>
      <template #default="{ isColVisible }">
        <el-table-column v-if="isColVisible('code')" prop="code" label="字段code" width="80" />
        <el-table-column v-if="isColVisible('name')" prop="name" label="字段名称" min-width="120" show-overflow-tooltip />
        <el-table-column v-if="isColVisible('dataType')" label="数据类型" width="120">
          <template #default="{ row }">
            <el-tag :type="(row as FieldVo).dataType === 'SCORE' ? 'danger' : (row as FieldVo).dataType === 'ARRAY' ? 'warning' : 'info'" effect="light" size="small">{{ (row as FieldVo).dataType }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column v-if="isColVisible('mappingField')" prop="mappingField" label="映射字段名" width="150" show-overflow-tooltip />
         <el-table-column v-if="isColVisible('outField')" prop="outField" label="对外输出字段名" width="150" show-overflow-tooltip />
        <el-table-column v-if="isColVisible('saveOnly')" label="只保存不输出" width="110" align="center">
          <template #default="{ row }">
            <el-tag :type="(row as FieldVo).saveOnly ? 'warning' : 'info'" effect="light" size="small">{{ (row as FieldVo).saveOnly ? '是' : '否' }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column v-if="isColVisible('description')" prop="description" label="描述" min-width="150" show-overflow-tooltip />
        <el-table-column v-if="isColVisible('creator')" prop="creator" label="创建人" width="100" show-overflow-tooltip />
        <el-table-column v-if="isColVisible('createTime')" prop="createTime" label="创建时间" width="160" />
        <el-table-column v-if="isColVisible('updator')" prop="updator" label="更新人" width="100" show-overflow-tooltip />
        <el-table-column v-if="isColVisible('updateTime')" prop="updateTime" label="更新时间" width="160" />
        <el-table-column label="操作" fixed="right" width="120" align="center">
          <template #default="{ row }">
            <el-button v-if="userStore.canWriteScope" link type="primary" v-permission="PERMISSION_CODE.FIELD_EDIT" @click="handleEdit(row as FieldVo)">编辑</el-button>
            <el-button link type="primary" v-permission="PERMISSION_CODE.METADATA_LIST" @click="handleLog(row as FieldVo)">日志</el-button>
          </template>
        </el-table-column>
      </template>
    </TableCard>

    <AppDialog v-model:visible="drawerVisible" :mode="drawerMode" :title="drawerTitle" size="small" :submit-loading="submitLoading" @confirm="handleConfirm">
      <el-form ref="formRef" :model="detailForm" :rules="rules" label-width="110px">
        <el-form-item label="字段code" prop="code">
          <el-input-number v-model="detailForm.code" :disabled="drawerMode === 'detail'" :min="0" controls-position="right" />
        </el-form-item>
        <el-form-item label="字段名称" prop="name">
          <el-input v-model="detailForm.name" :disabled="drawerMode === 'detail'" placeholder="请输入字段名称" maxlength="50" show-word-limit />
        </el-form-item>
        <el-form-item label="数据类型" prop="dataType">
          <el-select v-model="detailForm.dataType" :disabled="drawerMode === 'detail'" placeholder="请选择数据类型" clearable style="width: 100%">
            <el-option v-for="o in dataTypeOptions" :key="o" :label="o" :value="o" />
          </el-select>
        </el-form-item>
        <el-form-item label="映射字段名" prop="mappingField">
          <el-input v-model="detailForm.mappingField" :disabled="drawerMode === 'detail'" placeholder="请输入映射字段名" />
        </el-form-item>
        <el-form-item label="输出字段名" prop="outField">
          <el-input v-model="detailForm.outField" :disabled="drawerMode === 'detail'" placeholder="请输入输出字段名" />
        </el-form-item>
        <el-form-item label="只保存不输出" prop="saveOnly">
          <el-switch v-model="detailForm.saveOnly" :disabled="drawerMode === 'detail'" />
          <span class="form-hint">开启后该字段仍落库，但不返回给调用方</span>
        </el-form-item>
        <el-form-item label="描述" prop="description">
          <el-input v-model="detailForm.description" :disabled="drawerMode === 'detail'" type="textarea" :rows="3" maxlength="200" show-word-limit />
        </el-form-item>
      </el-form>
    </AppDialog>

    <ChangeLogDrawer v-model:visible="logVisible" :entity-type="ENTITY_TYPE.FIELD" :entity-id="logEntityId" entity-label="字段" />
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue';
import { ElMessage, type FormInstance, type FormRules } from 'element-plus';
import { Plus } from '@element-plus/icons-vue';
import TableCard from '@/components/TableCard.vue';
import AppDialog from '@/components/AppDialog.vue';
import ChangeLogDrawer from '@/components/ChangeLogDrawer.vue';
import { useModelPage } from '@/apis/model';
import { fieldPageList, fieldSave, type FieldSaveReq } from '@/apis/model/field';
import { ENTITY_TYPE } from '@/apis/model/types';
import type { FieldVo } from '@/apis/model/types';
import { PERMISSION_CODE } from '@/utils/constant/permission';
import { useUserStore } from '@s/modules/user';

defineOptions({ name: 'ModelFieldList' });
definePage({ name: 'ModelFieldList', meta: { title: '字段管理' } });

const userStore = useUserStore();

const columns = [
  { key: 'code', label: '字段code' },
  { key: 'name', label: '字段名称' },
  { key: 'dataType', label: '数据类型' },
  { key: 'outField', label: '输出字段名' },
  { key: 'mappingField', label: '映射字段名' },
  { key: 'saveOnly', label: '只保存不输出' },
  { key: 'description', label: '描述' },
  { key: 'creator', label: '创建人' },
  { key: 'createTime', label: '创建时间' },
  { key: 'updator', label: '更新人' },
  { key: 'updateTime', label: '更新时间' },
  { key: 'action', label: '操作', locked: true },
];

const dataTypeOptions = ['ARRAY', 'SCORE', 'TEXT'];

// ---- 列表 ----
const { data, total, loading, page, fetchList, onPageChange, onSizeChange } = useModelPage<FieldVo>(50);

const refresh = () => fetchList(fieldPageList);

// ---- 抽屉 ----
const drawerVisible = ref(false);
const drawerMode = ref<'detail' | 'edit'>('detail');
const drawerTitle = ref('');
const submitLoading = ref(false);
const formRef = ref<FormInstance>();

const detailForm = reactive<FieldSaveReq>({ code: undefined, name: '', dataType: '', outField: '', mappingField: '', description: '', saveOnly: false });
const rules: FormRules = {
  code: [{ required: true, message: '请输入字段code', trigger: 'blur' }],
  name: [{ required: true, message: '请输入字段名称', trigger: 'blur' }],
  dataType: [{ required: true, message: '请选择数据类型', trigger: 'change' }],
  outField: [{ required: true, message: '请输入输出字段名', trigger: 'blur' }],
  mappingField: [{ required: true, message: '请输入映射字段名', trigger: 'blur' }],
};

const resetDetail = () => { detailForm.id = undefined; detailForm.code = undefined; detailForm.name = ''; detailForm.dataType = ''; detailForm.outField = ''; detailForm.mappingField = ''; detailForm.description = ''; detailForm.saveOnly = false; };

const handleEdit = (row: FieldVo) => { drawerMode.value = 'edit'; drawerTitle.value = `编辑字段 · ${row.name}`; Object.assign(detailForm, row); drawerVisible.value = true; };
const handleCreate = () => { drawerMode.value = 'edit'; drawerTitle.value = '新建字段'; resetDetail(); drawerVisible.value = true; };

const handleConfirm = async () => {
  if (!formRef.value) return;
  await formRef.value.validate();
  submitLoading.value = true;
  try {
    await fieldSave(detailForm);
    ElMessage.success(detailForm.id ? '保存成功' : '创建成功');
    drawerVisible.value = false;
    refresh();
  } catch (e) {
    ElMessage.error((e as Error).message || '操作失败');
  } finally {
    submitLoading.value = false;
  }
};

onMounted(() => { refresh(); });

// ---- 变更日志 ----
const logVisible = ref(false);
const logEntityId = ref<number | null>(null);
const handleLog = (row: FieldVo) => { logEntityId.value = row.id; logVisible.value = true; };
</script>

<style scoped lang="scss">
.model-field-page {
  display: flex;
  flex-direction: column;
  height: 100%;
  min-height: 0;
  padding: 12px 16px 16px;
  overflow: hidden;
}

.form-hint {
  margin-left: 8px;
  font-size: 12px;
  color: var(--el-text-color-secondary);
}
</style>
