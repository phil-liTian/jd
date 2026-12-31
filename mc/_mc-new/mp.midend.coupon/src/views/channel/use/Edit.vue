<template>
  <el-card shadow="never" style="margin: 0 12px; border: none">
    <h3>{{ isEdit ? '编辑' : '新增' }}投放渠道</h3>
    <el-divider />

    <el-form ref="formRef" label-width="150" :model="form" :rules="rules">
      <el-form-item label="渠道名称：" prop="name">
        <el-input v-model="form.name" style="width: 400px" placeholder="请输入渠道名称" clearable />
      </el-form-item>

      <el-form-item label="枚举对应值：" prop="channelEnumValue">
        <el-input
          v-model="form.channelEnumValue"
          style="width: 400px"
          placeholder="请输入枚举数字值"
          clearable
          @input="handleEnumInput"
        />
      </el-form-item>

      <el-form-item label="类别：" prop="channelType">
        <el-select v-model="form.channelType" placeholder="请选择类别" style="width: 400px">
          <el-option
            v-for="opt in CHANNEL_TYPE_OPTIONS"
            :key="opt.value"
            :label="opt.label"
            :value="opt.value"
          />
        </el-select>
      </el-form-item>

      <el-form-item label="组织架构：">
        <jd-project-selector
          v-model:modelValueList="orgSelectedIds"
          v-model:visible="orgSelectorVisible"
          selector-type="organization"
          select-mode="multiple"
          valueField="id"
          triggerWidth="400px"
          show-trigger
          @confirm="handleOrgConfirm"
          @cancel="orgSelectorVisible = false"
        />
      </el-form-item>

      <el-form-item label="描述：">
        <el-input
          v-model="form.desc"
          type="textarea"
          style="width: 400px"
          :rows="3"
          placeholder="请输入渠道描述"
        />
      </el-form-item>

      <!-- 提交按钮区 -->
      <el-divider />
      <el-form-item>
        <el-button type="primary" :loading="submitting" @click="handleSubmit">
          {{ isEdit ? '保存' : '提交' }}
        </el-button>
        <el-button @click="handleCancel">取消</el-button>
      </el-form-item>
    </el-form>
  </el-card>
</template>

<script setup lang="ts">
  import type { FormInstance, FormRules } from 'element-plus';
  import { CHANNEL_TYPE_OPTIONS } from './constants';
  import type { ChannelType, UseChannelEditParams } from './types';
  import JdProjectSelector from 'remoteApp/JDProjectSelector';

  defineOptions({
    name: 'UseChannelEdit',
  });

  definePage({
    name: 'UseChannelEdit',
    meta: {
      title: '投放渠道编辑',
    },
  });

  const route = useRoute();
  const router = useRouter();
  const formRef = ref<FormInstance>();
  const submitting = ref(false);

  const ucid = computed(() => Number(route.query.id) || 0);
  const isEdit = computed(() => ucid.value > 0);

  const form = reactive<UseChannelEditParams>({
    id: 0,
    name: '',
    channelEnumValue: 0,
    channelType: 1 as ChannelType,
    nodeIDList: null,
    desc: '',
  });

  // 组织架构选择器
  const orgSelectorVisible = ref(false);
  const orgSelectedItems = ref<Array<{ code: number; name: string }>>([]);
  const orgSelectedIds = computed({
    get: () => form.nodeIDList ?? [],
    set: (val: number[]) => {
      form.nodeIDList = val.length ? val : null;
    },
  });

  function handleOrgConfirm(selectedList?: Array<{ code: number; name: string; id: number }>) {
    if (selectedList) {
      orgSelectedItems.value = selectedList;
      form.nodeIDList = selectedList.length ? selectedList.map(item => item.id) : null;
    }
    orgSelectorVisible.value = false;
  }

  // 枚举值只允许纯数字
  function handleEnumInput(val: string) {
    form.channelEnumValue = val.replace(/\D/g, '') as unknown as number;
  }

  const rules = reactive<FormRules>({
    name: [{ required: true, message: '请输入渠道名称', trigger: 'blur' }],
    channelEnumValue: [{ required: true, message: '请输入枚举对应值', trigger: 'blur' }],
    channelType: [{ required: true, message: '请选择类别', trigger: 'change' }],
  });

  async function loadEditData() {
    if (!isEdit.value) return;
    try {
      const res = await fetchUseChannelEdit(ucid.value);
      if (res.model) {
        const m = res.model;
        form.id = m.id;
        form.name = m.name;
        form.channelEnumValue = m.channelEnumValue;
        form.channelType = m.channelType;
        form.nodeIDList = m.nodeIDList;
        form.desc = m.desc;
      }
    } catch {
      ElMessage.error('获取渠道信息失败');
    }
  }

  async function handleSubmit() {
    const valid = await formRef.value?.validate().catch(() => false);
    if (!valid) return;
    submitting.value = true;
    try {
      const params = { ...form, channelEnumValue: Number(form.channelEnumValue) || 0 };
      await postUseChannelEdit(params);
      ElMessage.success(isEdit.value ? '保存成功' : '创建成功');
      router.back();
    } catch (e: unknown) {
      ElMessage.error(e instanceof Error ? e.message : '提交失败');
    } finally {
      submitting.value = false;
    }
  }

  function handleCancel() {
    router.back();
  }

  onMounted(loadEditData);
</script>
