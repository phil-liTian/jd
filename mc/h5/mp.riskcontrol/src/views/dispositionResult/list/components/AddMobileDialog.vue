<template>
  <el-dialog
    v-model="dialogVisible"
    :title="isBlackList ? '加黑' : '加白'"
    width="700px"
    @close="handleClose"
  >
    <el-form ref="formRef" :rules="formRules" :model="formData">
      <div class="marb30">
        请输入需要添加的手机号，仅支持中国地区11位手机号，不含086或+86区号，不可含有空格或任何符号、字母、汉字。
      </div>
      <div class="seachlist">
        <!-- 黑名单特有：用户登录态操作 -->
        <el-form-item label="用户登录态操作：" prop="loginStatus" v-if="isBlackList">
          <el-radio-group v-model="formData.loginStatus">
            <el-radio :label="1">不影响用户当前登录态，等待到期退登</el-radio>
            <el-radio :label="2">立即移除登录态</el-radio>
          </el-radio-group>
        </el-form-item>
        <div class="memotip" v-if="isBlackList">
          <div class="bar">
            <strong>不影响用户当前登录态：</strong>
            <div class="rtext">
              添加并保存后如用户已有登录状态则不会强制下线，而是待用户登录态时限（自登录之日起30天）到期后自动下线。
            </div>
          </div>
          <div class="bar">
            <strong>立即移除登录态：</strong>
            <div class="rtext">
              添加并保存后立即移除本次添加用户的登录态，用户必须重新登录，在登录时按配置进行拦截。
            </div>
          </div>
        </div>

        <!-- 手机号列表 -->
        <el-row
          :gutter="16"
          class="mg-b-20"
          v-for="(item, index) in formData.mobileList"
          :key="index"
        >
          <el-col :span="8">
            <el-form-item>
              <el-input
                v-model.trim="item.mobile"
                placeholder="输入手机号"
                maxlength="11"
                @blur="checkMobile(item.mobile, index)"
              ></el-input>
              <!-- <template v-if="formData.errorList.length > 0">
                <el-text
                  class="mx-1 errortip"
                  type="danger"
                  v-if="formData.errorList[index]?.failMsg"
                >
                  {{ formData.errorList[index].failMsg }}
                </el-text>
              </template> -->
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item>
              <el-input
                class="wd-320"
                v-model="item.reason"
                placeholder="输入添加原因，不超过10个字"
                maxlength="10"
              ></el-input>
            </el-form-item>
          </el-col>
          <!-- <el-col :span="4">
            <el-form-item>
              <el-button type="primary" @click="deleteItem(index)">删除</el-button>
            </el-form-item>
          </el-col> -->
        </el-row>
        <!-- <el-row>
          <el-button type="primary" @click="addItem" :icon="Plus">添加</el-button>
        </el-row> -->
      </div>
    </el-form>
    <template #footer>
      <div class="dialog-footer">
        <el-button type="primary" round @click="handleSave" :loading="loading">保存</el-button>
        <el-button round plain @click="handleClose">关闭</el-button>
      </div>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
  import { ref, reactive, computed, watch } from 'vue';
  import { ElMessage } from 'element-plus';
  import type { FormInstance, FormRules } from 'element-plus';
  import { Plus } from '@element-plus/icons-vue';
  import { addblackList, addwhiteList } from '@/apis/userriskcontrol';

  // Props
  interface Props {
    modelValue: boolean;
    type: 'black' | 'white'; // black: 加黑, white: 加白
    mallId?: string;
    initialMobile?: string; // 初始手机号
    initialReason?: string; // 初始原因
  }

  const props = withDefaults(defineProps<Props>(), {
    type: 'black',
    mallId: '',
    initialMobile: '',
    initialReason: '',
  });

  // Emits
  const emit = defineEmits<{
    'update:modelValue': [value: boolean];
    success: [];
  }>();

  // 计算属性
  const isBlackList = computed(() => props.type === 'black');

  // 响应式数据
  const dialogVisible = ref(false);
  const formRef = ref<FormInstance>();
  const loading = ref(false);

  const formData = reactive({
    loginStatus: 1,
    mobileList: [
      {
        mobile: '',
        reason: '',
      },
    ],
    errorList: [
      {
        failMsg: '',
      },
    ],
  });

  // 表单校验规则
  const formRules = reactive<FormRules>({
    loginStatus: [{ required: true, message: '请选择用户登录态', trigger: 'change' }],
  });

  // 监听弹窗显示
  watch(
    () => props.modelValue,
    val => {
      dialogVisible.value = val;
      if (val) {
        // 打开弹窗时，如果有初始值则填充
        if (props.initialMobile || props.initialReason) {
          formData.mobileList[0].mobile = props.initialMobile || '';
          formData.mobileList[0].reason = props.initialReason || '';
        }
      }
    }
  );

  // 监听弹窗内部关闭
  watch(dialogVisible, val => {
    emit('update:modelValue', val);
    if (!val) {
      resetData();
    }
  });

  // 校验手机号
  const checkMobile = (mobile: string, index: number) => {
    if (!mobile) {
      formData.errorList[index].failMsg = '';
      return;
    }

    const mobileRegex = /^1[3-9]\d{9}$/;
    if (!mobileRegex.test(mobile)) {
      formData.errorList[index].failMsg = '手机号格式不正确';
    } else {
      formData.errorList[index].failMsg = '';
    }
  };

  // 添加手机号项
  const addItem = () => {
    formData.mobileList.push({ mobile: '', reason: '' });
    formData.errorList.push({ failMsg: '' });
  };

  // 删除手机号项
  const deleteItem = (index: number) => {
    if (formData.mobileList.length <= 1) {
      ElMessage.warning('至少保留一个手机号输入框');
      return;
    }
    formData.mobileList.splice(index, 1);
    formData.errorList.splice(index, 1);
  };

  // 重置数据
  const resetData = () => {
    formData.loginStatus = 1;
    formData.mobileList = [
      {
        mobile: '',
        reason: '',
      },
    ];
    formData.errorList = [
      {
        failMsg: '',
      },
    ];
  };

  // 关闭弹窗
  const handleClose = () => {
    dialogVisible.value = false;
  };

  // 保存
  const handleSave = async () => {
    try {
      // 表单校验
      if (isBlackList.value) {
        const valid = await formRef.value?.validate();
        if (!valid) return;
      }

      // 校验手机号
      let hasError = false;
      const hasMobile = formData.mobileList.some(item => item.mobile);

      if (!hasMobile) {
        ElMessage.error('请至少输入一个手机号');
        return;
      }

      formData.mobileList.forEach((item, index) => {
        if (item.mobile) {
          const mobileRegex = /^1[3-9]\d{9}$/;
          if (!mobileRegex.test(item.mobile)) {
            hasError = true;
          }
        }
      });

      if (hasError) {
        ElMessage.error('存在格式不正确的手机号，请检查');
        return;
      }

      // 过滤掉空手机号的项
      const validMobileList = formData.mobileList.filter(item => item.mobile);

      loading.value = true;

      // 调用API
      const api = isBlackList.value ? addblackList : addwhiteList;
      const res: any = await api({
        mallId: props.mallId,
        loginStatus: formData.loginStatus,
        mobileList: validMobileList,
      });
      if (res?.m === 1) {
        const { bizCode, msg, data } = res.d;
        if (bizCode === 1) {
          ElMessage.success('保存成功');
          dialogVisible.value = false;
          emit('success');
        } else {
          // 处理错误信息
          // if (data && Array.isArray(data)) {
          //   // 更新错误信息
          //   data.forEach((errorItem: any, index: number) => {
          //     if (formData.errorList[index]) {
          //       formData.errorList[index].failMsg = errorItem.failMsg || '';
          //     }
          //   });
          //   ElMessage.error('部分手机号添加失败，请查看详细错误信息');
          // } else {
          //   ElMessage.error(msg || '保存失败');
          // }
          let result = data;
          if (result?.length > 0) {
            if (result[0].failMsg) {
              ElMessage({
                message: result[0].failMsg || '保存失败',
                type: 'error',
              });
              return;
            }
          }
          ElMessage({
            message: msg || '保存失败',
            type: 'error',
          });
        }
      } else {
        ElMessage.error(res?.e || '保存失败');
      }
    } catch (error) {
      console.error('保存失败:', error);
      ElMessage.error('保存失败');
    } finally {
      loading.value = false;
    }
  };
</script>

<style lang="scss" scoped>
  .marb30 {
    margin-bottom: 30px;
  }

  .seachlist {
    padding: 0 20px;
  }

  .mg-b-20 {
    margin-bottom: 20px;
  }

  .wd-320 {
    width: 320px;
  }

  .errortip {
    font-size: 12px;
    margin-top: 4px;
    display: block;
  }

  .memotip {
    margin-bottom: 20px;
    padding: 12px;
    background-color: #f5f7fa;
    border-radius: 4px;

    .bar {
      margin-bottom: 12px;

      &:last-child {
        margin-bottom: 0;
      }

      strong {
        display: block;
        margin-bottom: 4px;
        color: #303133;
      }

      .rtext {
        font-size: 14px;
        color: #606266;
        line-height: 1.6;
      }
    }
  }
</style>
