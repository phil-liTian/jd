<template>
  <!-- 组织信息表单抽屉组件 开始 -->
  <el-drawer v-model="drawerVisible" :title="title" size="500px" :before-close="handleClose">
    <el-form
      ref="formRef"
      :model="form"
      :rules="rules"
      label-width="100px"
      class="organization-form"
    >
      <el-form-item :label="formLabels.name" prop="name">
        <el-input v-model="form.name" :placeholder="`请输入${formLabels.name}`" />
      </el-form-item>

      <el-form-item :label="formLabels.orgCode" prop="orgCode">
        <el-input
          v-model="form.orgCode"
          :placeholder="`请输入${formLabels.orgCode}`"
          :disabled="isEdit"
        />
      </el-form-item>

      <el-form-item :label="formLabels.desc" prop="desc">
        <el-input v-model="form.desc" :placeholder="`请输入${formLabels.desc}`" type="textarea" />
      </el-form-item>

      <el-form-item class="form-actions" :style="{ paddingLeft: '260px' }">
        <el-button @click="handleCancel">取消</el-button>
        <el-button type="primary" @click="handleSubmit">确定</el-button>
      </el-form-item>
    </el-form>
  </el-drawer>
  <!-- 组织信息表单抽屉组件 结束 -->
</template>

<script setup lang="ts">
  import { ref, reactive, computed, watch } from 'vue';
  import organizationApi from '@/apis/organization/index';
  import { ElMessage } from 'element-plus';
  import { ElForm, ElFormItem, ElInput, ElButton, ElDrawer } from 'element-plus';
  import { OrganizationType } from '@/apis/organization';

  // 定义表单数据类型
  interface OrganizationForm {
    parentId?: number;
    name: string;
    orgCode: string;
    desc: string;
    type: OrganizationType;
  }

  // 定义props类型
  interface Props {
    visible: boolean;
    isEdit?: boolean;
    initialData?: OrganizationForm;
    type?: OrganizationType;
    parentId?: number | string;
  }

  // 定义emit类型
  const emit = defineEmits<{
    (e: 'update:visible', value: boolean): void;
    (e: 'submit', data: OrganizationForm): void;
  }>();

  // 组织类型标签映射
  const organizationTypeLabels = {
    [OrganizationType.GROUP]: {
      name: '集团名称',
      orgCode: '集团编码',
      desc: '集团描述',
    },
    [OrganizationType.PROJECT_GROUP]: {
      name: '项目组名称',
      orgCode: '项目组编码',
      desc: '项目组描述',
    },
    [OrganizationType.PROJECT]: {
      name: '项目名称',
      orgCode: '项目编码',
      desc: '项目描述',
    },
    [OrganizationType.MERCHANT]: {
      name: '商户名称',
      orgCode: '商户编码',
      desc: '商户描述',
    },
  };

  // 动态表单标签计算属性
  const formLabels = computed(() => {
    const type = props.type || OrganizationType.GROUP;
    return organizationTypeLabels[type] || organizationTypeLabels[OrganizationType.GROUP];
  });

  // 动态标题计算属性
  const title = computed(() => {
    const type = props.type || OrganizationType.GROUP;
    const typeNames = {
      [OrganizationType.GROUP]: '集团',
      [OrganizationType.PROJECT_GROUP]: '项目组',
      [OrganizationType.PROJECT]: '项目',
      [OrganizationType.MERCHANT]: '商户',
    };
    const typeName = typeNames[type] || '集团';
    return props.isEdit ? `编辑${typeName}信息` : `新增${typeName}信息`;
  });

  // 导入组织API
  // 表单提交处理
  const handleSubmit = async () => {
    const formEl = unref(formRef);
    if (!formEl) return;

    try {
      // 表单验证
      await formEl.validate();

      // 提交表单数据
      await organizationApi.requestPostOrganizationAddOrUpdate(form);

      // 显示成功消息
      ElMessage.success('组织信息保存成功');

      // 重置表单并关闭抽屉
      resetForm();
      emit('update:visible', false);
      emit('submit', form);
    } catch {
      // 处理表单验证失败或提交错误
      // ElMessage.error('保存失败: ' + '系统异常，请稍后重试');
    }
  };

  // 重置表单
  const resetForm = () => {
    const formEl = unref(formRef);
    formEl?.resetFields();
  };

  // 取消按钮处理
  const handleCancel = () => {
    resetForm();
    emit('update:visible', false);
  };

  // 关闭抽屉前处理
  const handleClose = () => {
    resetForm();
    emit('update:visible', false);
  };

  // 定义props
  const props = withDefaults(defineProps<Props>(), {
    visible: false,
    isEdit: false,
    parentId: '',
    initialData: () => ({
      name: '',
      orgCode: '',
      desc: '',
      type: 1,
    }),
  });

  // 表单引用
  const formRef = ref<InstanceType<typeof ElForm>>();

  // 本地抽屉显示状态
  const drawerVisible = ref(props.visible);

  // 表单数据
  let form = reactive<OrganizationForm>({
    name: '',
    orgCode: '',
    desc: '',
    type: props.type || 1,
  });

  // 监听props变化同步到本地状态
  watch(
    () => props.visible,
    newVal => {
      drawerVisible.value = newVal;
      //  && props.initialData && props.isEdit
      if (newVal) {
        // Object.assign(form, props.initialData || {});
        if (props.initialData && props.isEdit) {
          Object.assign(form, props.initialData);
        } else {
          form = reactive<OrganizationForm>({
            parentId: (props.parentId || '') as number,
            name: '',
            orgCode: '',
            desc: '',
            type: props.type || 1,
          });
        }
      }
    }
  );

  // 监听本地状态变化通知父组件
  watch(drawerVisible, newVal => {
    emit('update:visible', newVal);
  });

  // 表单规则
  const rules = reactive({
    name: [
      { required: true, message: '请输入集团名称', trigger: 'blur' },
      { max: 50, message: '集团名称不能超过50个字符', trigger: 'blur' },
    ],
    orgCode: [
      { required: true, message: '请输入集团编码', trigger: 'blur' },
      { pattern: /^[A-Za-z0-9]+$/, message: '集团编码只能包含字母和数字', trigger: 'blur' },
    ],
    type: [{ required: true, message: '请选择积分模式', trigger: 'change' }],
  });
</script>

<style lang="less">
  .organization-form {
    padding: 10px 0;
    .form-actions {
      position: absolute;
      right: 0px;
      bottom: 0;
      display: flex;
      justify-content: flex-end;
      gap: 10px;
      width: 100%;
      border-top: 1px solid #ebeef5;
      padding-top: 20px;
    }
  }
</style>
