<template>
  <el-dialog
    v-model="dialogVisible"
    :title="isEdit ? '编辑外部调用规则' : '新增外部调用规则'"
    width="900px"
    :before-close="handleCancel"
    destroy-on-close
    class="el-dialog-callrule"
  >
    <el-form
      ref="formRef"
      :model="form"
      label-width="120px"
      class="rule-setting-form"
      :hide-required-asterisk="true"
    >
      <!-- 业务安全等级 -->
      <el-form-item
        label="业务安全等级"
        prop="securityLevel"
        :error="errors.securityLevel"
        :class="{ 'is-error': errors.securityLevel }"
      >
        <el-select
          v-model="form.securityLevel"
          placeholder="请选择安全等级"
          style="width: 320px"
          @change="handleSecurityLevelChange"
        >
          <el-option
            v-for="item in securityLevelOptions"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </el-form-item>

      <!-- 业务场景 -->
      <el-form-item
        label="业务场景"
        prop="businessScene"
        :error="errors.businessScene"
        :class="{ 'is-error': errors.businessScene }"
      >
        <el-select
          v-model="form.businessScene"
          placeholder="请选择业务场景"
          style="width: 320px"
          @change="handleBusinessSceneChange"
        >
          <el-option
            v-for="(label, value) in businessSceneMap"
            :key="value"
            :label="label"
            :value="value"
          />
        </el-select>
      </el-form-item>

      <!-- 调用条件 -->
      <div class="section-title">调用条件</div>
      <div class="rule-section">
        <div v-for="(andGroup, andIndex) in form.andGroups" :key="andIndex" class="and-group-card">
          <div class="and-group-header" v-if="form.andGroups.length > 1">
            <el-button
              class="and-group-del-button"
              link
              :icon="Delete"
              @click="handleDeleteAndGroup(andIndex)"
            >
            </el-button>
          </div>
          <div class="condition-list" v-if="andGroup.conditions?.length > 0">
            <div
              v-for="(condition, condIndex) in andGroup.conditions"
              :key="condIndex"
              class="condition-item-wrapper"
            >
              <div class="condition-item">
                <RuleItem
                  v-if="fieldOptions.length"
                  :model-value="{
                    field: condition.field,
                    operator: condition.operator,
                    value: condition.value,
                  }"
                  @update:model-value="val => handleConditionValueChange(andIndex, condIndex, val)"
                  :ruleOptions="fieldOptions"
                  class="condition-selector"
                />
                <el-button link @click="handleDeleteCondition(andIndex, condIndex)">
                  <el-icon size="16"><Close /></el-icon>
                </el-button>
              </div>
              <!-- 条件错误信息 -->
              <div v-if="getConditionError(andIndex, condIndex)" class="condition-error">
                {{ getConditionError(andIndex, condIndex) }}
              </div>
            </div>
          </div>
          <div class="condition-actions" :style="andGroup.conditions?.length > 0 ? 'margin-top: 8px;' : ''">
            <el-button type="primary" :icon="Plus" link @click="handleAddCondition(andIndex)">
              并且
            </el-button>
          </div>
        </div>
        <el-button type="primary" :icon="Plus" link @click="handleAddAndGroup">或者</el-button>
      </div>

      <!-- 调用外部能力 -->
      <div class="section-title">调用外部能力</div>
      <el-form-item
        prop="externalAbilities"
        label-width="0"
        :error="errors.externalAbilities"
        :class="{ 'is-error': errors.externalAbilities }"
      >
        <div class="ability-section">
          <el-checkbox-group v-model="form.externalAbilities" disabled>
            <el-checkbox
              v-for="(item, index) in checkBoxGroup"
              :key="index"
              :label="{ source: item.source, ability: item.ability, enabled: true }"
              v-show="checkIsShow(item.source, item.ability)"
            >
              {{ item.mainType }} - {{ item.subType }}
            </el-checkbox>
          </el-checkbox-group>
        </div>
      </el-form-item>
    </el-form>

    <template #footer>
      <div class="dialog-footer">
        <el-button round @click="handleCancel">取消</el-button>
        <el-button type="primary" round @click="handleSave" :loading="loading">保存</el-button>
      </div>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
  import { ref, reactive, watch, computed, onMounted, nextTick } from 'vue';
  import { Close, Delete, Plus } from '@element-plus/icons-vue';
  import RuleItem from './RuleItem.vue';
  import { getExternalConditionFieldsApi } from '@/apis/risk';

  // 类型定义
  interface RuleCondition {
    field: string;
    operator: string;
    value: string | Array<string>;
  }

  interface MetricSelectorValue {
    field: string;
    operator: string;
    value: string | Array<string>;
  }

  interface AndGroup {
    relation: string;
    conditions: RuleCondition[];
  }

  interface FormData {
    id?: string | number;
    businessScene: string;
    securityLevel: string;
    andGroups: AndGroup[];
    externalAbilities: string[];
  }

  interface CheckBoxItem {
    source: string;
    ability: string;
    enabled: boolean;
    mainType: string;
    subType: string;
  }

  interface Props {
    modelValue: boolean;
    editData?: any;
  }

  interface FieldOption {
    fieldKey: string;
    displayName: string;
    unit: string | null;
    operators: string[];
  }

  const props = defineProps<Props>();
  const emit = defineEmits<{
    'update:modelValue': [value: boolean];
    save: [data: any];
  }>();

  // 响应式数据
  const dialogVisible = ref(false);
  const formRef = ref();
  const loading = ref(false);
  const isEdit = computed(() => !!props.editData?.id);
  const fieldOptions = ref<FieldOption[]>([]);

  // 错误状态管理
  const errors = reactive<Record<string, string>>({
    securityLevel: '',
    businessScene: '',
    externalAbilities: '',
  });

  // 条件错误存储：使用 Map 结构存储每个条件的错误信息
  const conditionErrors = reactive<Map<string, string>>(new Map());

  // 生成条件错误 key
  const getConditionKey = (andIndex: number, condIndex: number): string => {
    return `and_${andIndex}_cond_${condIndex}`;
  };

  // 获取条件错误信息
  const getConditionError = (andIndex: number, condIndex: number): string => {
    return conditionErrors.get(getConditionKey(andIndex, condIndex)) || '';
  };

  // 清除所有错误
  const clearAllErrors = () => {
    errors.securityLevel = '';
    errors.businessScene = '';
    errors.externalAbilities = '';
    conditionErrors.clear();
  };

  // 清除指定条件错误
  const clearConditionError = (andIndex: number, condIndex: number) => {
    conditionErrors.delete(getConditionKey(andIndex, condIndex));
  };

  enum BusinessScene {
    LOGIN_SMS_CODE = 'LOGIN_SMS_CODE',
    LOGIN_ONE_CLICK = 'LOGIN_ONE_CLICK',
    LOGIN_SILENT = 'LOGIN_SILENT',
    REGISTER = 'REGISTER',
    TICKET_SUBMITTED = 'TICKET_SUBMITTED',
    CONFIRM_PAY_WITH_BENEFIT = 'CONFIRM_PAY_WITH_BENEFIT',
  }

  const SCENE_TO_ABILITY_MAP: Record<string, string[]> = {
    [BusinessScene.LOGIN_SMS_CODE]: ['IDENTITY_CHECK'],
    [BusinessScene.LOGIN_ONE_CLICK]: ['IDENTITY_CHECK'],
    [BusinessScene.LOGIN_SILENT]: ['IDENTITY_CHECK'],
    [BusinessScene.REGISTER]: ['IDENTITY_CHECK'],
    [BusinessScene.TICKET_SUBMITTED]: ['TRANSACTION_CHECK'],
    [BusinessScene.CONFIRM_PAY_WITH_BENEFIT]: ['TRANSACTION_CHECK'],
  };

  enum SecurityLevel {
    LOW = 'low',
    MEDIUM = 'medium',
    HIGH = 'high',
  }

  const businessSceneMap: Record<string, string> = {
    [BusinessScene.LOGIN_SMS_CODE]: '登录（验证码）',
    [BusinessScene.LOGIN_ONE_CLICK]: '登录（一键授权/联名卡）',
    [BusinessScene.LOGIN_SILENT]: '登录（静默自动登录）',
    [BusinessScene.REGISTER]: '注册',
    [BusinessScene.TICKET_SUBMITTED]: '票据提交',
    [BusinessScene.CONFIRM_PAY_WITH_BENEFIT]: '确认付款（使用权益）',
  };

  const securityLevelMap: Record<string, string> = {
    [SecurityLevel.LOW]: '低',
    [SecurityLevel.MEDIUM]: '中',
    [SecurityLevel.HIGH]: '高',
  };

  const securityLevelOptions = reactive([
    { value: SecurityLevel.HIGH, label: securityLevelMap[SecurityLevel.HIGH] },
    { value: SecurityLevel.MEDIUM, label: securityLevelMap[SecurityLevel.MEDIUM] },
    { value: SecurityLevel.LOW, label: securityLevelMap[SecurityLevel.LOW] },
  ]);

  const checkBoxGroup: CheckBoxItem[] = reactive([
    {
      mainType: '同盾',
      subType: '营销反欺诈',
      source: 'TONGDUN',
      ability: 'MARKETING_CHECK', // marketing
      enabled: true,
    },
    {
      mainType: '同盾',
      subType: '交易反欺诈',
      source: 'TONGDUN',
      ability: 'TRANSACTION_CHECK', // order_create
      enabled: true,
    },
    {
      mainType: '同盾',
      subType: '身份反欺诈',
      source: 'TONGDUN',
      ability: 'IDENTITY_CHECK', // login/register
      enabled: true,
    },
  ]);

  const form = reactive<FormData>({
    id: 0,
    businessScene: '',
    securityLevel: '',
    andGroups: [
      {
        relation: 'AND',
        conditions: [
          {
            field: '',
            operator: '',
            value: '',
          },
        ],
      },
    ],
    externalAbilities: [] as string[],
  });

  // 监听弹窗显示/隐藏
  watch(
    () => props.modelValue,
    val => {
      dialogVisible.value = val;
      clearAllErrors();
      if (val && props.editData) {
        fillFormData(props.editData);
      } else if (val) {
        resetForm();
      }
    }
  );

  watch(dialogVisible, val => {
    emit('update:modelValue', val);
  });

  // ==================== 字段变化处理 - 自动清除错误 ====================

  // 业务安全等级变化
  const handleSecurityLevelChange = (value: string) => {
    if (value) {
      errors.securityLevel = '';
    }
  };

  // 业务场景变化
  const handleBusinessSceneChange = (value: string) => {
    if (value) {
      errors.businessScene = '';
    }

    // 原有业务逻辑：自动过滤外部能力
    if (!value) {
      form.externalAbilities = [];
      return;
    }

    const allowedAbilities = SCENE_TO_ABILITY_MAP[value] || [];
    form.externalAbilities = checkBoxGroup
      .filter(item => allowedAbilities.includes(item.ability))
      .map(item => ({
        source: item.source,
        ability: item.ability,
        enabled: true,
      }));

    // 如果外部能力有值，清除外部能力错误
    if (form.externalAbilities.length > 0) {
      errors.externalAbilities = '';
    }
  };

  // 监听 form.securityLevel 变化（通过 v-model 直接修改时触发）
  watch(
    () => form.securityLevel,
    newVal => {
      if (newVal) {
        errors.securityLevel = '';
      }
    }
  );

  // 监听 form.businessScene 变化（通过 v-model 直接修改时触发）
  watch(
    () => form.businessScene,
    newVal => {
      if (newVal) {
        errors.businessScene = '';
      }
    }
  );

  // 监听外部能力变化
  watch(
    () => form.externalAbilities,
    newVal => {
      if (newVal && newVal.length > 0) {
        errors.externalAbilities = '';
      }
    },
    { deep: true }
  );

  // 获取字段列表
  const fetchFieldOptions = async () => {
    try {
      const res: any = await getExternalConditionFieldsApi();
      if (res.bizCode === 1) {
        fieldOptions.value = res.data || [];
      }
    } catch (error) {
      console.error('获取字段列表失败:', error);
    }
  };

  onMounted(() => {
    fetchFieldOptions();
  });

  const resetForm = () => {
    Object.assign(form, {
      id: 0,
      businessScene: '',
      securityLevel: '',
      andGroups: [
        {
          relation: 'AND',
          conditions: [
            {
              field: '',
              operator: '',
              value: '',
            },
          ],
        },
      ],
      externalAbilities: [],
    });
    clearAllErrors();
  };

  const fillFormData = (data: any) => {
    form.id = data.id;
    form.businessScene = data.businessScene || '';
    form.securityLevel = data.securityLevel || '';

    if (data.callConditions) {
      try {
        const conditionsData = JSON.parse(data.callConditions);
        form.andGroups = conditionsData.conditions;
      } catch (error) {
        console.error('解析调用条件失败:', error);
      }
    }

    if (data.externalAbilities) {
      try {
        const abilitiesData = JSON.parse(data.externalAbilities);
        form.externalAbilities = abilitiesData;
      } catch (e) {
        console.error('解析外部能力失败:', e);
      }
    }
  };

  // 处理条件值变化 - 清除对应错误
  const handleConditionValueChange = (
    andIndex: number,
    condIndex: number,
    value: MetricSelectorValue
  ) => {
    const conditions = form.andGroups[andIndex]?.conditions;
    if (conditions) {
      conditions[condIndex] = {
        field: value.field,
        operator: value.operator,
        value: value.value,
      };
      // 值变化时清除该条件的错误
      clearConditionError(andIndex, condIndex);
    }
  };

  const handleAddAndGroup = () => {
    form.andGroups.push({
      relation: 'AND',
      conditions: [
        {
          field: '',
          operator: '',
          value: '',
        },
      ],
    });
  };

  const handleDeleteAndGroup = (index: number) => {
    form.andGroups.splice(index, 1);
    // 清除被删除组相关的错误
    conditionErrors.forEach((_, key) => {
      if (key.startsWith(`and_${index}_`)) {
        conditionErrors.delete(key);
      }
    });
  };

  const handleAddCondition = (andIndex: number) => {
    form.andGroups[andIndex]?.conditions?.push({
      field: '',
      operator: '',
      value: '',
    });
  };

  const handleDeleteCondition = (andIndex: number, condIndex: number) => {
    form.andGroups[andIndex]?.conditions?.splice(condIndex, 1);
    // 清除被删除条件的错误
    conditionErrors.delete(getConditionKey(andIndex, condIndex));
  };

  // ==================== 统一校验逻辑 ====================

  /**
   * 校验单个条件
   * @returns { isValid: boolean; errorMessage: string }
   */
  const validateCondition = (
    condition: RuleCondition
  ): { isValid: boolean; errorMessage: string } => {
    if (!condition.field) {
      return { isValid: false, errorMessage: '请选择字段' };
    }
    if (!condition.operator) {
      return { isValid: false, errorMessage: '请选择操作符' };
    }
    // 如果操作符不是 IS_NULL，则必须输入值
    if (
      condition.operator !== 'IS_NULL' &&
      (condition.value === '' || condition.value === null || condition.value === undefined)
    ) {
      return { isValid: false, errorMessage: '请输入值' };
    }
    return { isValid: true, errorMessage: '' };
  };

  /**
   * 校验所有条件
   * @returns { isValid: boolean; firstErrorKey: string | null }
   */
  const validateAllConditions = (): { isValid: boolean; firstErrorKey: string | null } => {
    conditionErrors.clear();

    for (let andIndex = 0; andIndex < form.andGroups.length; andIndex++) {
      const andGroup = form.andGroups[andIndex];
      if (!andGroup.conditions || andGroup.conditions.length === 0) {
        continue;
      }

      for (let condIndex = 0; condIndex < andGroup.conditions.length; condIndex++) {
        const condition = andGroup.conditions[condIndex];
        const { isValid, errorMessage } = validateCondition(condition);

        if (!isValid) {
          const key = getConditionKey(andIndex, condIndex);
          conditionErrors.set(key, errorMessage);
          return { isValid: false, firstErrorKey: key };
        }
      }
    }

    return { isValid: true, firstErrorKey: null };
  };

  /**
   * 校验表单所有字段
   * @returns { isValid: boolean; firstErrorField: string | null }
   */
  const validateForm = (): { isValid: boolean; firstErrorField: string | null } => {
    // 清除所有旧错误
    clearAllErrors();

    // 1. 校验业务安全等级
    if (!form.securityLevel) {
      errors.securityLevel = '请选择安全等级';
      return { isValid: false, firstErrorField: 'securityLevel' };
    }

    // 2. 校验业务场景
    if (!form.businessScene) {
      errors.businessScene = '请选择业务场景';
      return { isValid: false, firstErrorField: 'businessScene' };
    }

    // 3. 校验调用条件
    const conditionsResult = validateAllConditions();
    if (!conditionsResult.isValid) {
      return { isValid: false, firstErrorField: conditionsResult.firstErrorKey };
    }

    // 4. 校验外部能力
    if (!form.externalAbilities || form.externalAbilities.length === 0) {
      errors.externalAbilities = '请至少选择一个外部能力';
      return { isValid: false, firstErrorField: 'externalAbilities' };
    }

    return { isValid: true, firstErrorField: null };
  };

  /**
   * 滚动到第一个错误字段
   */
  const scrollToFirstError = (firstErrorField: string | null) => {
    if (!firstErrorField) return;

    nextTick(() => {
      let targetElement: HTMLElement | null = null;

      // 如果是条件错误，定位到对应的条件项
      if (firstErrorField.startsWith('and_')) {
        const match = firstErrorField.match(/and_(\d+)_cond_(\d+)/);
        if (match) {
          const andIndex = parseInt(match[1]);
          const condIndex = parseInt(match[2]);
          const conditionItems = document.querySelectorAll('.condition-item-wrapper');
          // 计算目标索引
          let targetIndex = 0;
          for (let i = 0; i < andIndex; i++) {
            targetIndex += form.andGroups[i]?.conditions?.length || 0;
          }
          targetIndex += condIndex;
          if (conditionItems[targetIndex]) {
            targetElement = conditionItems[targetIndex] as HTMLElement;
          }
        }
      } else {
        // 普通字段，根据 prop 查找
        const formItems = document.querySelectorAll('.el-form-item');
        for (const item of formItems) {
          const propAttr = item.getAttribute('prop');
          if (propAttr === firstErrorField) {
            targetElement = item as HTMLElement;
            break;
          }
        }
      }

      if (targetElement) {
        // 滚动到目标元素
        targetElement.scrollIntoView({ behavior: 'smooth', block: 'center' });
        // 添加高亮效果
        targetElement.classList.add('error-highlight');
        setTimeout(() => {
          targetElement?.classList.remove('error-highlight');
        }, 2000);
      }
    });
  };

  // ==================== 提交逻辑 ====================

  const buildSubmitData = () => {
    const callConditions = {
      relation: 'OR',
      conditions: form.andGroups,
    };
    return {
      id: form.id,
      businessScene: form.businessScene,
      securityLevel: form.securityLevel,
      callConditions: JSON.stringify(callConditions),
      externalAbilities: JSON.stringify(form.externalAbilities),
    };
  };

  const handleCancel = () => {
    dialogVisible.value = false;
    clearAllErrors();
  };

  const handleSave = async () => {
    try {
      if (loading.value) return;

      // 统一校验所有字段
      const { isValid, firstErrorField } = validateForm();

      if (!isValid) {
        // 滚动到第一个错误字段
        scrollToFirstError(firstErrorField);
        return;
      }

      loading.value = true;
      const submitData = buildSubmitData();
      emit('save', submitData);
      dialogVisible.value = false;
      clearAllErrors();
    } catch (error) {
      console.error('保存失败:', error);
    } finally {
      loading.value = false;
    }
  };

  const checkIsShow = (source: string, ability: string) => {
    return form.externalAbilities.some(
      (item: any) => item.source === source && item.ability === ability
    );
  };
</script>

<style lang="scss">
  .el-dialog {
    &.el-dialog-callrule {
      .el-dialog__body {
        max-height: 70vh;
        overflow-y: auto;
      }
    }
  }
</style>

<style lang="scss" scoped>
  .rule-setting-form {
    padding: 0 20px;

    // 错误状态样式
    .is-error {
      :deep(.el-select .el-input__wrapper) {
        border-color: #f56c6c !important;
        box-shadow: 0 0 0 1px #f56c6c inset;
      }
      :deep(.el-checkbox-group) {
        border: 1px solid #f56c6c;
        border-radius: 4px;
        padding: 12px;
      }
    }

    // 错误信息样式
    .el-form-item__error {
      display: none;
    }
  }

  .section-title {
    font-size: 16px;
    font-weight: 600;
    color: #303133;
    margin: 24px 0 16px 0;
  }

  .rule-section {
    margin-bottom: 24px;
    padding: 20px;
    background-color: #f5f7fa;
    border-radius: 4px;
  }

  .and-group-card {
    border: 1px solid #e4e7ed;
    border-radius: 4px;
    padding: 16px;
    margin-bottom: 16px;
    background: #fff;

    .and-group-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 12px;
      font-size: 14px;
      font-weight: 500;
      color: #606266;
      .and-group-del-button {
        margin-left: auto;
      }
    }

    .condition-list {
      display: flex;
      flex-direction: column;
      gap: 12px;
    }

    .condition-item-wrapper {
      .condition-item {
        display: flex;
        align-items: center;
        gap: 8px;

        .condition-selector {
          flex: 1;
        }
      }

      .condition-error {
        color: #f56c6c;
        font-size: 12px;
        line-height: 1.5;
        margin-top: 4px;
        padding-left: 12px;
      }
    }

    .condition-actions {
      padding-left: 4px;
    }
  }

  .add-or-btn {
    width: 100%;
    border: 1px dashed #dcdfe6;
    margin-top: 8px;

    &:hover {
      border-color: #409eff;
      color: #409eff;
    }
  }

  .ability-section {
    padding: 0 20px;
    border-radius: 4px;
  }

  .ability-item {
    display: flex;
    align-items: center;
    gap: 12px;
    .ability-select {
      width: 200px;
    }
  }

  .condition-form-item {
    margin-bottom: 20px;
  }

  // 错误高亮动画
  .error-highlight {
    animation: shakeHighlight 0.5s ease;
  }

  @keyframes shakeHighlight {
    0%,
    100% {
      background-color: transparent;
    }
    25% {
      background-color: rgba(245, 108, 108, 0.15);
    }
    50% {
      background-color: transparent;
    }
    75% {
      background-color: rgba(245, 108, 108, 0.15);
    }
  }
</style>
