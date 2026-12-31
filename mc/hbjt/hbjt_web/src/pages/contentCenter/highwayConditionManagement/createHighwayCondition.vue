<script setup lang="ts">
import { dayjs, FormInstance, FormRules } from 'element-plus';
import { closeCurTab } from '@/components/tagNav';
import { useRouter } from 'vue-router';
import { addOrUpdate } from '@/api/contentCenter';
import { getFormData } from '@/api/informationManage';

interface RuleForm {
  channelCode: string
  infoName: string
  infoContent: string
  releaseTime: string
}

const router = useRouter();
const route = useRoute();
const { id, type } = route.query;
const loading = ref(false);
const ruleForm = reactive<RuleForm>({
  channelCode: '4',
  infoName: '',
  infoContent: '',
  releaseTime: '0',
});
const ruleFormRef = ref<FormInstance>();
const rules = reactive<FormRules<RuleForm>>({
  channelCode: [
    { required: true, message: '该内容不可为空', trigger: 'change' },
  ],
  infoName: [
    { required: true, message: '该内容不可为空', trigger: 'blur' },
  ],
  infoContent: [
    { required: true, message: '该内容不可为空', trigger: 'blur' },
  ],
  releaseTime: [
    { required: true, message: '该内容不可为空', trigger: 'change' },
  ],
});

const onClose = () => {
  closeCurTab().finally(() => {
    router.push({
      path: '/contentCenter/highwayConditionManagement',
      query: { _t: Date.now() },
    });
  });
};

const submitForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return;
  await formEl.validate((valid) => {
    if (valid) {
      const params:any = {
        channelCode: ruleForm.channelCode,
        infoName: ruleForm.infoName,
        infoContent: ruleForm.infoContent,
        releaseTime: dayjs().format('YYYY-MM-DD HH:mm:ss'),
        id: id || '',
      };
      if (type !== 'edit') {
        delete params.id;
      }
      addOrUpdate(params)
        .then(() => {
          ElMessage.success('操作成功');
          onClose();
        })
        .catch(() => {
          ElMessage.error('操作失败');
        });
    }
  });
};

const resetForm = (formEl: FormInstance | undefined) => {
  if (!formEl) return;
  formEl.resetFields();
  onClose();
};

const getDataById = () => {
  if ((type === 'edit' || type === 'view') && id != null) {
    loading.value = true;
    getFormData(id)
      .then((res) => {
        ruleForm.channelCode = res.data.data.channelCode || '4';
        ruleForm.infoName = res.data.data.infoName || '';
        ruleForm.infoContent = res.data.data.infoContent || '';
        ruleForm.releaseTime = '0';
      })
      .finally(() => {
        loading.value = false;
      });
  }
};

getDataById();
</script>

<template>
  <div class="lz-pane" v-loading="loading" element-loading-text="正在获取信息。。。">
    <el-form
      :disabled="type === 'view'"
      ref="ruleFormRef"
      :model="ruleForm"
      :rules="rules"
      label-position="left"
      style="margin-top: 2%; margin-left:50px;"
      :label-width="100"
    >
      <el-form-item label="内容频道:" prop="channelCode">
        <el-radio-group v-model="ruleForm.channelCode">
          <el-radio label="4">路况头条</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item label="路况标题:" prop="infoName">
        <el-input
          v-clearEmoij
          v-model.trim="ruleForm.infoName"
          style="width: 300px"
          clearable
          placeholder="请输入标题"
          maxlength="10"
          show-word-limit />
      </el-form-item>
      <el-form-item label="路况介绍:" prop="infoContent">
        <el-input
          :autosize="{ minRows: 15 }"
          type="textarea"
          v-clearEmoij
          v-model.trim="ruleForm.infoContent"
          style="width: 600px"
          clearable
          placeholder="请输入"
          maxlength="1000"
          show-word-limit />
      </el-form-item>
      <el-form-item label="发布时间:" prop="releaseTime">
        <el-radio-group v-model="ruleForm.releaseTime">
          <el-radio label="0">立即发布</el-radio>
        </el-radio-group>
      </el-form-item>
    </el-form>
    <div style="text-align: center">
      <el-button type="primary" @click="submitForm(ruleFormRef)" v-if="type !== 'view'">保存</el-button>
      <el-button @click="resetForm(ruleFormRef)">取消</el-button>
    </div>
  </div>
</template>

<style scoped lang="scss">

</style>
