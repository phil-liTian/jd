<template>

  <el-table v-loading="loading" :data="tableData" border style="width: 100%">
    <el-table-column type="index" label="编号" width="80" align="center" />
    <el-table-column prop="Content" label="寄语内容" min-width="300" show-overflow-tooltip />
    <el-table-column prop="Sort" label="排序值" width="100" align="center" />
    <el-table-column label="操作" width="150" align="center" fixed="right">
      <template #default="{ row }">
        <el-space wrap style="margin:12px 0;">
          <el-button v-if="checkPermissionFn('MaterialOperate')" plain size="small" :icon="Edit"
            @click="handleEdit(row)">
            编辑
          </el-button>
          <el-button v-if="checkPermissionFn('MaterialOperate')" plain size="small" type="danger" :icon="Delete"
            @click="handleDelete(row)">
            删除
          </el-button>
        </el-space>
      </template>
    </el-table-column>
  </el-table>

  <div style="margin-top: 20px; display: flex; justify-content: flex-end; align-items: center; gap: 10px;">
    <el-button v-if="canAdd" type="primary" :icon="Plus" @click="handleAdd">
      新增
    </el-button>
    <el-pagination v-model:current-page="pagination.pageIndex" v-model:page-size="pagination.pageSize"
      :total="pagination.total" :page-sizes="[10, 20, 50, 100]" layout="total, sizes, prev, pager, next, jumper"
      @size-change="handleSizeChange" @current-change="handleCurrentChange" />
  </div>

  <el-dialog v-model="dialogVisible" :title="dialogTitle" width="600px" @close="handleDialogClose">
    <el-form ref="formRef" :model="formData" :rules="formRules" label-width="100px">
      <el-form-item label="寄语内容" prop="Content">
        <el-input v-model="formData.Content" type="textarea" :rows="4" maxlength="60" show-word-limit
          placeholder="请输入寄语内容（最多60字）" @blur="handleContentBlur" />
      </el-form-item>
      <el-form-item label="排序值" prop="Sort">
        <el-input-number v-model="formData.Sort" :min="0" :max="9999" controls-position="right" style="width: 200px" />
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="dialogVisible = false">取消</el-button>
      <el-button type="primary" :loading="submitLoading" @click="handleSubmit">
        确定
      </el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
defineOptions({ name: 'MaterialPubWishIndex' });

import { ref, reactive, onMounted, computed } from 'vue';
import { ElMessage, ElMessageBox } from 'element-plus';
import { Edit, Delete, Plus } from '@element-plus/icons-vue';
import { useRoute } from 'vue-router';
import {
  MaterialPubWishGetPageListAPI,
  MaterialPubWishGetOneAPI,
  MaterialPubWishDoEditAPI,
  MaterialPubWishDoDeleteAPI
} from './api';
import type { WishItem, WishFormData } from './etypes';
import store from '@/store';

const loading = ref(false);
const tableData = ref<WishItem[]>([]);
const pagination = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0
});

const dialogVisible = ref(false);
const dialogTitle = computed(() => formData.ID > 0 ? '编辑寄语' : '新增寄语');
const submitLoading = ref(false);
const formRef = ref();

const formData = reactive<WishFormData>({
  ID: 0,
  MallID: store.getters.mallId,
  Type: 1,
  LabelBackID: 0,
  Content: '',
  Sort: 0
});

const formRules = {
  Content: [
    { required: true, message: '请输入寄语内容', trigger: 'blur' },
    { max: 60, message: '寄语内容不能超过60字', trigger: 'blur' }
  ],
  Sort: [
    { required: true, message: '请输入排序值', trigger: 'blur' }
  ]
};

// 权限检查函数
const checkPermissionFn = (permission: string): boolean => {
  return (window as any).checkPermission(permission);
};

// 从路由参数获取条件
const routeParams = computed(() => {
  const route = useRoute();
  return {
    labelBackId: Number(route.query.labelBackId) || 0,
    titleId: Number(route.query.titleId) || 0,
    templateId: Number(route.query.templateId) || 0
  };
});

// 设置 Type 值
const updateType = () => {
  if (routeParams.value.labelBackId > 0) {
    formData.Type = 4;
    formData.LabelBackID = routeParams.value.labelBackId;
  } else if (routeParams.value.titleId > 0) {
    formData.Type = 2;
    formData.LabelBackID = routeParams.value.titleId;
  } else if (routeParams.value.templateId > 0) {
    formData.Type = 5;
    formData.LabelBackID = routeParams.value.templateId;
  } else {
    formData.Type = 1;
    formData.LabelBackID = 0;
  }
};

// 表情符过滤
const filterEmoji = (str: string): string => {
  const ranges = [
    '\ud83c[\udf00-\udfff]',
    '\ud83d[\udc00-\ude4f]',
    '\ud83d[\ude80-\udeff]'
  ];
  return str.replace(new RegExp(ranges.join('|'), 'g'), '');
};

const handleContentBlur = () => {
  if (formData.Content) {
    formData.Content = filterEmoji(formData.Content);
  }
};

const getList = async () => {
  loading.value = true;
  try {
    const res: any = await MaterialPubWishGetPageListAPI({
      MallID: store.getters.mallId,
      LabelBackID: routeParams.value.labelBackId,
      TitleID: routeParams.value.titleId,
      TemplateID: routeParams.value.templateId,
      PageIndex: pagination.pageIndex,
      PageSize: pagination.pageSize
    });
    if (res.Code === 1) {
      tableData.value = res.Data.Data;
      pagination.total = res.Data.Count;
    } else {
      ElMessage.error(res.Message || '获取寄语列表失败');
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取寄语列表失败');
  } finally {
    loading.value = false;
  }
};

const handleEdit = async (row: WishItem) => {
  loading.value = true;
  try {
    const res: any = await MaterialPubWishGetOneAPI(row.ID);
    if (res.Code === 1) {
      Object.assign(formData, res.Data.Data);
      updateType();
      dialogVisible.value = true;
    } else {
      ElMessage.error(res.Message || '获取寄语详情失败');
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取寄语详情失败');
  } finally {
    loading.value = false;
  }
};

const handleDelete = (row: WishItem) => {
  ElMessageBox.confirm('确定要删除该寄语吗？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(async () => {
    try {
      const res: any = await MaterialPubWishDoDeleteAPI(row.ID);
      if (res.Code === 1) {
        ElMessage.success('删除成功');
        getList();
      } else {
        ElMessage.error(res.Message || '删除失败');
      }
    } catch (error: any) {
      ElMessage.error(error?.message || '删除失败');
    }
  }).catch(() => { });
};

const handleAdd = () => {
  formData.ID = 0;
  formData.Content = '';
  formData.Sort = 0;
  updateType();
  dialogVisible.value = true;
};

const handleSubmit = async () => {
  await formRef.value.validate();
  submitLoading.value = true;
  try {
    const res: any = await MaterialPubWishDoEditAPI(formData);
    if (res.Code === 1) {
      ElMessage.success(formData.ID > 0 ? '编辑成功' : '新增成功');
      dialogVisible.value = false;
      getList();
    } else {
      ElMessage.error(res.Message || '保存失败');
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '保存失败');
  } finally {
    submitLoading.value = false;
  }
};

const handleDialogClose = () => {
  formRef.value?.resetFields();
};

const handleSizeChange = () => {
  pagination.pageIndex = 1;
  getList();
};

const handleCurrentChange = () => {
  getList();
};

const canAdd = computed(() => {
  if (routeParams.value.titleId > 0) {
    return checkPermissionFn('TitleOperate');
  }
  return checkPermissionFn('MaterialOperate');
});

onMounted(() => {
  updateType();
  getList();
});
</script>

<style scoped>
.app-container {
  padding: 20px;
}
</style>
