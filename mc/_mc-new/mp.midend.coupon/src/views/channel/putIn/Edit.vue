<template>
  <el-card shadow="never" style="margin: 0 12px; border: none">
    <h3>投放渠道 - {{ isEdit ? '编辑' : '新增' }}</h3>
    <el-divider />
    <el-form label-width="150" ref="formRef" :model="formData" :rules="rules">
      <el-form-item label="渠道名称：" prop="name">
        <el-input
          v-model="formData.name"
          placeholder="请输入渠道名称"
          style="width: 400px"
          clearable
        />
      </el-form-item>

      <el-form-item label="枚举对应值：" prop="channelEnumValue">
        <el-input
          v-model="formData.channelEnumValue"
          placeholder="请输入枚举数字值"
          style="width: 400px"
          clearable
          @input="handleEnumInput"
        />
      </el-form-item>

      <el-form-item label="类别：" prop="channelType">
        <el-select v-model="formData.channelType" placeholder="请选择类别" style="width: 400px">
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
          triggerWidth="400px"
          show-trigger
          valueField="id"
          @confirm="handleOrgConfirm"
          @cancel="orgSelectorVisible = false"
        />
      </el-form-item>

      <el-form-item label="描述：">
        <el-input
          v-model="formData.desc"
          type="textarea"
          :rows="3"
          style="width: 400px"
          placeholder="请输入渠道描述"
        />
      </el-form-item>
      <el-divider />
      <el-form-item>
        <el-button type="primary" :loading="submitting" @click="handleSubmit"> 保存 </el-button>
        <el-button @click="handleCancel">取消</el-button>
      </el-form-item>
    </el-form>
  </el-card>
</template>

<script setup lang="ts">
  import type { FormInstance, FormRules } from 'element-plus';
  import { CHANNEL_TYPE_OPTIONS } from './constants';
  import type { ChannelType, PutInChannelEditParams } from './types';
  import JdProjectSelector from 'remoteApp/JDProjectSelector';

  defineOptions({
    name: 'PutInChannelEdit',
  });

  definePage({
    name: 'PutInChannelEdit',
    meta: {
      title: '券发放渠道编辑',
      permission: ['mpv_CV_PutInChannelEdit'],
    },
  });

  const route = useRoute();
  const router = useRouter();
  const formRef = ref<FormInstance>();
  const submitting = ref(false);

  const picId = computed(() => Number(route.query.id) || 0);
  const isEdit = computed(() => picId.value > 0);

  // 表单数据
  const formData = ref<PutInChannelEditParams>({
    id: 0,
    channelNo: '',
    name: '',
    channelEnumValue: 0,
    channelType: 2 as ChannelType,
    nodeIDList: null,
    desc: '',
  });

  // 校验规则
  const rules = reactive<FormRules>({
    name: [{ required: true, trigger: 'blur', message: '请输入渠道名称' }],
    channelEnumValue: [{ required: true, trigger: 'blur', message: '请输入枚举对应值' }],
    channelType: [{ required: true, trigger: 'change', message: '请选择类别' }],
  });

  // 组织架构选择器
  const orgSelectorVisible = ref(false);
  const orgSelectedIds = computed({
    get: () => formData.value.nodeIDList ?? [],
    set: (val: number[]) => {
      formData.value.nodeIDList = val.length ? val : null;
    },
  });

  function handleOrgConfirm(selectedList?: Array<{ code: number; name: string; id: number }>) {
    if (selectedList) {
      formData.value.nodeIDList = selectedList.length
        ? selectedList.map(item => item.code || item.id)
        : null;
    }
    orgSelectorVisible.value = false;
  }

  // 枚举值只允许纯数字
  function handleEnumInput(val: string) {
    formData.value.channelEnumValue = val.replace(/\D/g, '') as unknown as number;
  }

  // 编辑模式数据回填
  onMounted(async () => {
    if (!isEdit.value) return;
    try {
      const res = await fetchPutInChannelEdit(picId.value);
      if (res.picModel) {
        Object.assign(formData.value, res.picModel);
      }
    } catch {
      ElMessage.error('获取渠道信息失败');
    }
  });

  // 提交表单
  async function handleSubmit() {
    const valid = await formRef.value?.validate().catch(() => false);
    if (!valid) return;

    submitting.value = true;
    try {
      const params = {
        ...formData.value,
        channelEnumValue: Number(formData.value.channelEnumValue) || 0,
      };
      await postPutInChannelEdit(params);
      ElMessage.success('保存成功');
      router.back();
    } catch (e: unknown) {
      ElMessage.error(e instanceof Error ? e.message : '保存失败');
    } finally {
      submitting.value = false;
    }
  }

  function handleCancel() {
    router.back();
  }
</script>

<style scoped lang="less">
  h3 {
    font-size: 16px;
    font-weight: 600;
    margin: 0 0 8px;
  }
</style>
