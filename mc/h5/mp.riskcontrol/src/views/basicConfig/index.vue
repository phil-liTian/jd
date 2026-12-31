<template>
  <div class="page-container">
    <div class="page-header">
      <div class="page-title">{{ $route.meta.title }}</div>
    </div>

    <div class="page-body" v-loading="isLoading">
      <!-- 平台策略开关 -->
      <el-form ref="formRef" :model="form" :rules="rules" label-width="auto">
        <el-form-item label="平台策略" prop="enablePlatformRisk">
          <div>
            <div class="dis_inline_flex_center">
              <el-switch
                v-model="form.enablePlatformRisk"
                :active-value="1"
                :inactive-value="0"
                :disabled="
                  !checkPermission([
                    {
                      appId: '5',
                      permissions: [qyPermisstion.PrjBaseConfigPlatformStrategyEnable],
                    },
                  ])
                "
              />
              <div style="margin-left: 8px">
                {{ form.enablePlatformRisk === 1 ? '已开启' : '已关闭' }}
              </div>
            </div>
            <div class="config-item-desc">
              开启后，平台策略参与用户风险等级计算；关闭开关时，仅自定义策略参与用户风险等级计算。
            </div>
          </div>
        </el-form-item>
        <el-form-item prop="sensitivityLevel">
          <!-- 👇 关键：使用 label 插槽放图标 -->
          <template #label>
            <div class="dis_flex_center">
              <span>风险分数叠加敏感度</span>
              <el-tooltip
                content="风险分数叠加敏感度控制当前系统对风险等级叠加是否敏感"
                placement="top-start"
                :enterable="false"
              >
                <el-icon class="tooltip-icon" size="16"><InfoFilled /></el-icon>
              </el-tooltip>
            </div>
          </template>
          <div style="max-width: 100%; width: 940px">
            <el-radio-group
              v-model="form.sensitivityLevel"
              class="sensitivity-radio"
              @change="handleChangeSensitivityLevel"
              :disabled="
                !checkPermission([
                  {
                    appId: '5',
                    permissions: [qyPermisstion.PrjBaseConfigRiskScoreSensitivitySet],
                  },
                ])
              "
            >
              <el-radio :label="0"
                ><span class="sensitivity-radio-tag sensitivity-radio-tag--1"
                  >低敏感度</span
                ></el-radio
              >
              <el-radio :label="1"
                ><span class="sensitivity-radio-tag sensitivity-radio-tag--2"
                  >中敏感度</span
                ></el-radio
              >
              <el-radio :label="2">
                <span class="sensitivity-radio-tag sensitivity-radio-tag--3"
                  >高敏感度</span
                ></el-radio
              >
            </el-radio-group>

            <!-- 敏感度表格 -->
            <RiskSensitivityTable :sensitivityType="getSensitivityType" />
          </div>
        </el-form-item>

        <el-form-item label=" ">
          <!-- 底部按钮 -->
          <el-button
            v-if="
              checkPermission([
                {
                  appId: '5',
                  permissions: [
                    qyPermisstion.PrjBaseConfigPlatformStrategyEnable,
                    qyPermisstion.PrjBaseConfigRiskScoreSensitivitySet,
                  ],
                },
              ])
            "
            type="primary"
            @click="handleSave"
            round
            >保存</el-button
          >
          <!-- <el-button @click="handleCancel" round>取消</el-button> -->
        </el-form-item>
      </el-form>
    </div>
  </div>
</template>

<script setup lang="ts">
  import { reactive, onMounted, ref, computed } from 'vue';
  import { ElMessage, type FormRules } from 'element-plus';
  import { InfoFilled } from '@element-plus/icons-vue';
  import {
    createProjectConfigApi,
    updateProjectConfigApi,
    getProjectConfigByProjectIdApi,
  } from '@/apis/risk/index';
  import { useUserStoreWithOut } from '@/store/modules/user';
  import RiskSensitivityTable from './components/RiskSensitivityTable.vue';

  // 表单类型定义
  interface ConfigForm {
    id: string | number;
    projectId: string;
    projectName: string;
    sensitivityLevel: string | number;
    sensitivityCoefficient?: string;
    kValueCoefficient?: string;
    enablePlatformRisk: number;
    returnMode?: number;
    status?: number;
  }

  const { mallId, basicInfo } = useUserStoreWithOut();
  const isLoading = ref(false);
  const formRef = ref();

  const rules = reactive<FormRules>({
    sensitivityLevel: [{ required: true, message: '请选择风险分数叠加敏感度', trigger: 'change' }],
  });

  // 响应式表单
  const form = reactive<ConfigForm>({
    id: 0,
    projectId: mallId,
    projectName: basicInfo?.MallInfo?.name || '',
    enablePlatformRisk: 0,
    sensitivityLevel: 2, // 默认高风险
    status: 1,
    sensitivityCoefficient: '0.5000', // 默认风险系数0.5000
    // kValueCoefficient: '0.5000',
    // returnMode: 1,
  });

  const handleChangeSensitivityLevel = (value: number) => {
    const obj = {
      0: '0.2000',
      1: '0.3000',
      2: '0.5000',
    };
    form.sensitivityCoefficient = obj[value] || '';
  };

  // 查询配置详情
  const fetchConfigDetail = async () => {
    try {
      isLoading.value = true;

      const res = await getProjectConfigByProjectIdApi({
        projectId: mallId,
      });

      if (res.m === 1) {
        const { bizCode, data } = res.d;
        if (bizCode === 1 && data?.id) {
          Object.assign(form, {
            id: data.id,
            projectId: data.projectId,
            projectName: data.projectName,
            sensitivityLevel: data.sensitivityLevel,
            sensitivityCoefficient: data.sensitivityCoefficient,
            kValueCoefficient: data.kValueCoefficient,
            enablePlatformRisk: data.enablePlatformRisk,
            returnMode: data.returnMode,
            status: data.status,
          });
        }
      } else {
        ElMessage.error(res?.e || '获取配置失败');
      }
    } catch (error) {
      console.log(error);
    } finally {
      isLoading.value = false;
    }
  };

  // 保存配置
  const handleSave = async () => {
    const valid = await formRef.value?.validate();
    if (!valid) return;
    if (isLoading.value) return;
    try {
      isLoading.value = true;

      // 判断是创建还是更新
      if (form?.id) {
        await updateProjectConfigApi(form);
        ElMessage.success('更新配置成功');
      } else {
        await createProjectConfigApi(form);
        ElMessage.success('创建配置成功');
      }
    } catch (error) {
      console.error('保存配置失败:', error);
      ElMessage.error('保存配置失败，请稍后重试');
    } finally {
      isLoading.value = false;
    }
  };

  // 计算敏感度类型
  const getSensitivityType = computed(() => {
    if (form.sensitivityLevel === 2) return 'high';
    if (form.sensitivityLevel === 1) return 'medium';
    if (form.sensitivityLevel === 0) return 'low';
    return '';
  });

  // 页面加载时查询配置
  onMounted(() => {
    fetchConfigDetail();
  });
</script>

<style lang="scss" scoped>
  .config-item-desc {
    line-height: 22px;
    font-size: 12px;
    color: #909399;
  }

  .sensitivity-radio {
    &-tag {
      display: inline-block;
      font-size: 14px;
      &--1 {
        color: #34cbbf;
      }
      &--2 {
        color: #fa7f14;
      }
      &--3 {
        color: #ff4d4f;
      }
    }
    :deep(.el-radio) {
      margin-right: 24px;
    }
  }
</style>
