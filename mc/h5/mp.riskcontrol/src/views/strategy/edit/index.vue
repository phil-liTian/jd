<template>
  <div v-if="pageVisible" class="page-container">
    <!-- 页面标题 -->
    <div class="page-header">
      <div class="page-title">{{ isEdit ? '编辑策略' : '新增策略' }}</div>
    </div>

    <div class="page-body">
      <el-form ref="formRef" :model="form" :rules="rules" label-width="140px" class="strategy-form">
        <div class="section-title">策略信息</div>

        <!-- 策略信息 -->
        <div class="rule-group-list">
          <div class="rule-group-item rule-group-item--nobolder">
            <el-form-item label="策略名称" prop="strategyName">
              <el-input
                v-model="form.strategyName"
                placeholder="请输入策略名称"
                style="width: 320px"
                clearable
                maxlength="30"
                show-word-limit
              />
            </el-form-item>
            <el-form-item label="策略描述" prop="description">
              <el-input
                v-model="form.description"
                type="textarea"
                :rows="3"
                placeholder="请输入策略描述"
                style="width: 320px"
                clearable
              />
            </el-form-item>
          </div>
        </div>

        <!-- 策略规则与风险得分 -->
        <div class="section-title">
          策略规则与风险得分
          <span class="section-desc">命中多个规则组，取最高风险得分为最终得分</span>
        </div>

        <!-- 规则组列表（外层：或条件） -->
        <div class="rule-group-list">
          <div v-for="(group, groupIndex) in form.groups" :key="groupIndex" class="rule-group-item">
            <div class="rule-group-header">
              <el-form-item
                label="策略规则名称"
                :prop="`groups.${groupIndex}.groupName`"
                :rules="[
                  { required: true, message: '请输入策略规则名称', trigger: 'blur' },
                  { max: 10, message: '策略规则名称长度不能超过 10 个字符', trigger: 'blur' },
                ]"
              >
                <el-input
                  v-model="group.groupName"
                  placeholder="请输入策略规则名称"
                  style="width: 320px"
                  maxlength="10"
                  show-word-limit
                  clearable
                />
              </el-form-item>
              <div class="rule-group-actions">
                <el-button link @click="handleCopyGroup(groupIndex)">
                  <el-icon size="16"><CopyDocument></CopyDocument></el-icon>
                </el-button>
                <el-button link @click="handleDeleteGroup(groupIndex)">
                  <el-icon size="16"><Delete></Delete></el-icon>
                </el-button>
              </div>
            </div>

            <!-- 策略规则 -->
            <el-form-item label="配置策略规则" required>
              <div class="rule-card-group">
                <div
                  class="rule-card"
                  v-for="(andGroup, andIndex) in group.children"
                  :key="andIndex"
                >
                  <div class="rule-card-header" v-if="group.children.length > 1">
                    <el-button
                      class="rule-card-del-button"
                      link
                      @click="handleDeleteAndGroup(groupIndex, andIndex)"
                    >
                      <el-icon size="16"><Delete></Delete></el-icon>
                    </el-button>
                  </div>
                  <el-form-item
                    v-for="(rule, ruleIndex) in andGroup.children"
                    :key="ruleIndex"
                    :prop="`groups.${groupIndex}.children.${andIndex}.children.${ruleIndex}`"
                    :rules="getRuleConditionRules(groupIndex, andIndex, ruleIndex)"
                    class="condition-form-item"
                  >
                    <div class="condition-item">
                      <RuleItem
                        v-if="metricOptions.length"
                        :model-value="rule"
                        :metric-options="metricOptions"
                        @update:model-value="
                          val => handleRuleValueChange(groupIndex, andIndex, ruleIndex, val)
                        "
                        class="condition-selector"
                      />
                      <el-button link @click="handleDeleteRule(groupIndex, andIndex, ruleIndex)">
                        <el-icon size="18"><Close></Close></el-icon>
                      </el-button>
                    </div>
                  </el-form-item>
                  <div class="condition-actions">
                    <el-button
                      type="primary"
                      link
                      @click="handleAddRule(groupIndex, andIndex)"
                      :icon="Plus"
                    >
                      并且
                    </el-button>
                  </div>
                </div>
                <div class="condition-actions">
                  <el-button
                    type="primary"
                    link
                    @click="handleAddAndGroup(groupIndex)"
                    :icon="Plus"
                  >
                    或者
                  </el-button>
                </div>
              </div>
            </el-form-item>

            <!-- 风险得分配置 -->
            <div class="risk-config">
              <el-form-item
                label="策略风险得分"
                :prop="`groups.${groupIndex}.riskScore`"
                :rules="[{ required: true, message: '请选择风险得分', trigger: 'change' }]"
              >
                <el-select
                  v-model="group.riskScore"
                  placeholder="请选择风险得分"
                  class="score-select"
                >
                  <template #label="{ label, value }">
                    <div class="el-select--risk-select">
                      <el-tag class="el-tag--risk-option" :color="getColors(value)" size="small">{{
                        value
                      }}</el-tag>
                      <span>{{ label }}</span>
                    </div>
                  </template>
                  <el-option
                    v-for="score in scoreOptions"
                    :key="score.value"
                    :label="score.label"
                    :value="score.value"
                  >
                    <div class="flex items-center">
                      <el-tag class="el-tag--risk-option" :color="score.bgColor" size="small">{{
                        score.value
                      }}</el-tag>
                      <span>{{ score.label }}</span>
                    </div></el-option
                  >
                </el-select>
              </el-form-item>
              <el-form-item label="风险得分衰减">
                <el-radio-group v-model="group.decayType">
                  <el-radio :value="0">不衰减</el-radio>
                  <el-radio :value="1">按时间衰减</el-radio>
                </el-radio-group>
                &nbsp;
                <el-form-item
                  :prop="`groups.${groupIndex}.decayPeriod`"
                  :rules="[
                    { required: group.decayType === 1, message: '请选择时间', trigger: 'change' },
                  ]"
                >
                  <el-select
                    v-model="group.decayPeriod"
                    placeholder="请选择天数"
                    class="days-select"
                    v-if="group.decayType === 1"
                  >
                    <el-option
                      v-for="day in dayOptions"
                      :key="day"
                      :label="`${day}天`"
                      :value="day"
                    />
                  </el-select>
                  &nbsp;
                  <span v-if="group.decayType === 1"> 内未再次命中此策略，则清空风险得分 </span>
                </el-form-item>
              </el-form-item>
            </div>
          </div>
        </div>

        <el-form-item label="" label-width="0">
          <!-- 新增规则组 -->
          <el-button
            type="default"
            plain
            class="add-group-btn"
            @click="handleAddGroup"
            :icon="Plus"
          >
            新增规则组
          </el-button>
        </el-form-item>

        <el-form-item
          v-if="
            checkPermission([
              {
                appId: '5',
                permissions: [qyPermisstion.PrjStrategyAdd, qyPermisstion.PrjStrategyEdit],
              },
              { appId: '4', permission: null, validate: hasPermission },
            ])
          "
          label=" "
          style="margin-left: 16px"
        >
          <el-button type="primary" @click="handleSave" round :loading="loading">保存</el-button>
          <el-button @click="handleBack" round>取消</el-button>
        </el-form-item>
      </el-form>
    </div>
  </div>
</template>

<script setup lang="ts">
  import { ref, reactive, onMounted, computed, nextTick } from 'vue';
  import { useRouter, useRoute } from 'vue-router';
  import { ElMessage, type FormRules } from 'element-plus';
  import { Plus, CopyDocument, Delete, Close } from '@element-plus/icons-vue';
  import { doStrategyCreateApi, doStrategyUpdateApi, getStrategyDetailApi } from '@/apis/risk';
  import RuleItem from './components/RuleItem.vue';
  import { fetchMetricTreeData, type CascaderOption } from '@/utils/metricDataTransform';
  import { useUserStoreWithOut } from '@s/modules/user';

  // 规则条件类型定义
  interface RuleCondition {
    field: string;
    operator: string;
    value: any;
  }

  // RuleItem 值类型
  interface RuleItemValue {
    field: string;
    operator: string;
    value: any;
  }

  // AND规则组类型定义
  interface AndGroup {
    logic: 'AND';
    children: RuleCondition[];
  }

  // 规则组类型定义
  interface RuleGroup {
    groupId: string | number;
    groupName: string;
    children: AndGroup[];
    description: string;
    riskScore: number | '';
    decayType: 0 | 1;
    decayPeriod: number | '';
    isEditing: boolean;
  }

  // 表单类型定义
  interface Form {
    strategyId: string | number;
    strategyName: string;
    scopeType: string;
    scopeId: any;
    description: string;
    groups: RuleGroup[];
  }

  const router = useRouter();
  const route = useRoute();
  const loading = ref(false);
  const isEdit = ref(false);
  const metricOptions = ref<CascaderOption[]>([]);
  const { appId: _appId, validateOpUserName } = useUserStoreWithOut();
  const formRef = ref();

  // 通过账号来控制是否可编辑
  const hasPermission = computed(() => {
    return validateOpUserName();
  });

  const scoreOptions = reactive([
    {
      label: '高风险',
      value: 5,
      bgColor: '#FF4D4F',
    },
    {
      label: '中高风险',
      value: 4,
      bgColor: '#FA7F14',
    },
    {
      label: '中风险',
      value: 3,
      bgColor: '#FDCC44',
    },
    {
      label: '中低风险',
      value: 2,
      bgColor: '#46AAFF',
    },
    // {
    //   label: '低风险',
    //   value: 1,
    //   bgColor: '#1EC79D',
    // },
  ]);

  // 创建空规则条件
  const createEmptyRuleCondition = (): RuleCondition => ({
    field: '',
    operator: '',
    value: '',
  });

  // 创建空AND规则组
  const createEmptyAndGroup = (): AndGroup => ({
    logic: 'AND',
    children: [createEmptyRuleCondition()],
  });

  // 创建空规则组
  const createEmptyGroup = (): RuleGroup => ({
    groupId: 0,
    groupName: '',
    children: [createEmptyAndGroup()],
    description: '',
    riskScore: 2,
    decayType: 0,
    decayPeriod: '',
    isEditing: false,
  });

  const dayOptions = [7, 15, 30, 60, 90, 180];

  // 表单校验规则
  const rules = reactive<FormRules>({
    strategyName: [
      { required: true, message: '请输入策略名称', trigger: 'blur' },
      { max: 30, message: '策略名称长度不能超过 30 个字符', trigger: 'blur' },
    ],
  });

  // 动态获取规则条件校验规则
  const getRuleConditionRules = (groupIndex: number, andIndex: number, ruleIndex: number) => {
    return [
      {
        validator: (rule: any, value: any, callback: any) => {
          const ruleCondition = form.groups[groupIndex]?.children[andIndex]?.children[ruleIndex];
          if (!ruleCondition) {
            callback(new Error('规则条件数据不存在'));
            return;
          }

          // 校验字段是否选择
          if (!ruleCondition.field) {
            callback(new Error('请选择指标字段'));
            return;
          }

          // 校验操作符是否选择
          if (!ruleCondition.operator) {
            callback(new Error('请选择操作符'));
            return;
          }

          // 校验值是否填写
          const isEmpty =
            (['IN', 'NIN'].includes(ruleCondition.operator) &&
              (!ruleCondition.value || ruleCondition.value.length === 0)) ||
            (!['IN', 'NIN'].includes(ruleCondition.operator) &&
              (ruleCondition.value === '' ||
                ruleCondition.value === null ||
                ruleCondition.value === undefined));

          if (isEmpty) {
            callback(new Error('请输入值'));
            return;
          }

          callback();
        },
        trigger: 'change',
      },
    ];
  };

  const copyStrategyId = ref<any>(0);
  const pageVisible = ref(false);
  const appId = ref(_appId);

  const getScopeData = function () {
    if (route.query.mgroupID) {
      return {
        // 集团层
        scopeType: 'GROUP',
        scropeId: route.query.mgroupID,
      };
    } else if (route.query.mallID) {
      // 项目层
      return {
        scopeType: 'PROJECT',
        scropeId: route.query.mallID,
      };
    } else {
      // 运营层
      return {
        scopeType: 'PLATFORM',
        scropeId: null,
      };
    }
  };

  // 初始表单数据
  const initialForm: Form = {
    strategyId: 0,
    strategyName: '',
    scopeType: getScopeData().scopeType,
    scopeId: getScopeData().scropeId,
    description: '',
    groups: [{ ...createEmptyGroup(), groupName: '规则组1' }],
  };

  // 响应式表单
  const form = reactive<Form>({ ...initialForm });

  const getColors = (value: number) => {
    return scoreOptions.find(item => item.value === value)?.bgColor || '';
  };

  // 处理规则值变化
  const handleRuleValueChange = (
    groupIndex: number,
    andIndex: number,
    ruleIndex: number,
    value: RuleItemValue
  ) => {
    form.groups[groupIndex].children[andIndex].children[ruleIndex] = value;

    // 触发字段校验
    nextTick(() => {
      const fieldPath = `groups.${groupIndex}.children.${andIndex}.children.${ruleIndex}`;
      formRef.value?.validateField(fieldPath);
    });
  };

  // 返回列表页
  const handleBack = () => {
    let queryParams: any = {};
    if (route.query.mgroupID) {
      // 集团层
      queryParams = {
        mgroupID: route.query.mgroupID,
      };
    } else if (route.query.mallID) {
      // 项目层
      queryParams = {
        mallID: route.query.mallID,
      };
    }
    router.push({
      path: '/strategy/list',
      query: {
        ...queryParams,
      },
    });
  };

  // 生成新的规则组名称：规则组 + 最大序号+1
  const getNextGroupName = () => {
    if (!form.groups.length) return '规则组1';

    // 提取所有已存在的 规则组X 中的数字
    const numbers = form.groups
      .map(item => {
        const match = item.groupName?.match(/规则组(\d+)/);
        return match ? Number(match[1]) : 0;
      })
      .filter(num => num > 0);

    const maxNum = numbers.length ? Math.max(...numbers) : 0;
    return `规则组${maxNum + 1}`;
  };

  // 新增规则组（或条件）
  const handleAddGroup = () => {
    form.groups.push({ ...createEmptyGroup(), groupName: getNextGroupName() });
  };

  // 复制规则组
  const handleCopyGroup = (index: number) => {
    const copyGroup = JSON.parse(JSON.stringify(form.groups[index]));
    copyGroup.groupId = 0;
    form.groups.splice(index + 1, 0, copyGroup);
    ElMessage.success('复制规则组成功');
  };

  // 删除规则组
  const handleDeleteGroup = (index: number) => {
    form.groups.splice(index, 1);
    ElMessage.success('删除规则组成功');
  };

  // 新增AND规则组（或关系）
  const handleAddAndGroup = (groupIndex: number) => {
    form.groups[groupIndex].children.push(createEmptyAndGroup());
  };

  // 删除AND规则组
  const handleDeleteAndGroup = (groupIndex: number, andIndex: number) => {
    form.groups[groupIndex].children.splice(andIndex, 1);
  };

  // 新增规则条件
  const handleAddRule = (groupIndex: number, andIndex: number) => {
    form.groups[groupIndex].children[andIndex].children.push(createEmptyRuleCondition());
  };

  // 删除规则条件
  const handleDeleteRule = (groupIndex: number, andIndex: number, ruleIndex: number) => {
    form.groups[groupIndex].children[andIndex].children.splice(ruleIndex, 1);
  };

  // 构造提交数据
  const buildSubmitData = () => {
    return {
      strategyId: form.strategyId,
      strategyName: form.strategyName,
      scopeType: form.scopeType,
      scopeId: form.scopeId,
      description: form.description,
      groups: form.groups.map(group => ({
        groupId: group.groupId,
        groupName: group.groupName,
        groupConfig: JSON.stringify({
          logic: 'OR',
          children: group.children.map(andGroup => ({
            logic: 'AND',
            children: andGroup.children.map(condition => ({
              field: condition.field,
              operator: condition.operator,
              value: condition.value,
            })),
          })),
        }),
        riskScore: group.riskScore,
        decayType: group.decayType,
        decayPeriod: group.decayPeriod || undefined,
      })),
    };
  };

  // 获取策略详情
  const fetchStrategyDetail = async (strategyId: string) => {
    try {
      loading.value = true;
      const res = await getStrategyDetailApi({ strategyId });
      if (res?.bizCode === 1 && res?.data) {
        // 解析 groupConfig
        const groups = (res.data.groups || []).map((group: any) => {
          let parsedConfig = {
            logic: 'OR',
            children: [],
          };
          try {
            parsedConfig = JSON.parse(group.groupConfig);
          } catch (e) {
            console.error('解析 groupConfig 失败:', e);
          }

          // 从解析后的配置中提取规则
          const children = parsedConfig.children?.map((andGroup: any) => ({
            logic: 'AND',
            children: andGroup.children?.length ? andGroup.children : [createEmptyRuleCondition()],
          })) || [createEmptyAndGroup()];

          return {
            ...group,
            children,
            isEditing: false,
          };
        });

        // 填充数据
        Object.assign(form, {
          strategyId: res.data.strategyId,
          strategyName: res.data.strategyName,
          scopeType: res.data.scopeType,
          scopeId: res.data.scopeId,
          description: res.data.description,
          groups,
        });
      }
    } catch (error) {
      console.error('获取策略详情失败:', error);
      ElMessage.error('获取策略详情失败');
    } finally {
      loading.value = false;
    }
  };

  // 保存
  const handleSave = async () => {
    if (loading.value) return;

    try {
      // 表单校验
      const valid = await formRef.value?.validate();
      if (!valid) return;

      if (form.groups?.length === 0) {
        ElMessage.error('规则组列表不能为空');
        return;
      }

      loading.value = true;
      const submitData = buildSubmitData();

      // 是否是编辑模式
      const editMode = !!form.strategyId && !copyStrategyId.value;
      // 非编辑模式提交时strategyId重置为0
      if (!editMode) {
        submitData.strategyId = 0;
      }

      // 调用创建或更新接口
      const res = editMode
        ? await doStrategyUpdateApi(submitData)
        : await doStrategyCreateApi(submitData);

      if (res?.bizCode === 1) {
        ElMessage.success(editMode ? '更新成功' : '创建成功');
        handleBack();
      } else {
        ElMessage.error(res?.bizMsg || '保存失败');
      }
    } catch (error) {
      console.error('保存失败:', error);
    } finally {
      loading.value = false;
    }
  };

  // 获取指标选项数据
  const fetchMetricOptions = async () => {
    try {
      let scopeType = -1;
      if (appId.value == '4') {
        scopeType = 0;
      } else if (appId.value == '5') {
        scopeType = 1;
      }
      const data = await fetchMetricTreeData({
        type: 3,
        scopeType,
      });
      metricOptions.value = data;
    } catch (error) {
      console.error('获取指标选项失败:', error);
    }
  };

  onMounted(() => {
    if (appId.value == '4' && !hasPermission.value) {
      ElMessage.error('无访问权限');
      return;
    }

    pageVisible.value = true;

    const strategyId = route.query.strategyId;
    if (route.query.copyStrategyId) {
      copyStrategyId.value = route.query.copyStrategyId;
    }
    if (strategyId || copyStrategyId.value) {
      fetchStrategyDetail(strategyId || copyStrategyId.value);
    }
    if (strategyId) {
      isEdit.value = true;
    } else {
      isEdit.value = false;
    }

    fetchMetricOptions();
  });
</script>

<style lang="scss" scoped>
  .strategy-form {
    width: 100%;
    max-width: 1000px;
    .section-title {
      font-size: 16px;
      color: #303133;
      font-weight: 500;
      margin: 0 0 15px;
    }
    .section-desc {
      font-size: 12px;
      color: #909399;
      margin-left: 8px;
    }
    .rule-group-list {
      .rule-group-item {
        border: 1px solid #ebeef5;
        border-radius: 4px;
        margin-bottom: 16px;
        padding: 16px;
        &--nobolder {
          border: 0;
        }
        .rule-group-header {
          display: flex;
          justify-content: space-between;
          align-items: center;
          margin-bottom: 16px;
          .rule-group-actions {
            margin-left: auto;
            display: flex;
            margin-bottom: 18px;
          }
        }
        .rule-card-header {
          display: flex;
          font-size: 14px;
          font-weight: 500;
          margin-bottom: 12px;
          color: #666;
          .rule-card-del-button {
            margin-left: auto;
          }
        }
        .rule-card-group {
          flex: 1;
        }
        .rule-card {
          border: 1px solid #f5f7fa;
          border-radius: 4px;
          padding: 16px;
          margin-bottom: 16px;
          background: #fafafa;

          .condition-item {
            display: flex;
            align-items: center;
            gap: 8px;
            .condition-select {
              width: 200px;
            }
          }
        }
        .condition-form-item {
          margin-bottom: 20px;
        }
        .risk-config {
          .score-select {
            width: 320px;
          }
          .days-select {
            width: 120px;
          }
        }
      }
    }
    .add-group-btn {
      justify-content: flex-start;
      width: 100%;
      margin-bottom: 15px;
    }
  }

  .el-tag--risk-option {
    color: #fff;
    width: 20px;
    height: 20px;
    margin-right: 8px;
    padding: 0;
    border: 0;
  }
  .el-select--risk-select {
    display: flex;
    align-items: center;
  }
</style>
