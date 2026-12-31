<template>
  <el-card shadow="never" style="border: none">
    <h3>基本信息</h3>
    <el-divider />
    <el-form label-width="150" ref="formRef" :model="formData" :rules="rules">
      <!-- 单行文本 -->
      <el-form-item label="活动名称：" prop="name">
        <el-input
          :maxlength="50"
          style="width: 400px"
          placeholder="请输入活动名称"
          v-model="formData.name"
          clearable
        />
        <el-col><el-text type="info"> 不超过50个字 </el-text></el-col>
      </el-form-item>

      <!-- 日期范围 -->
      <el-form-item label="活动时间：" prop="enableBeginTime">
        <el-date-picker
          v-model="dateRange.activeDate"
          value-format="YYYY-MM-DD HH:mm:ss"
          format="YYYY-MM-DD HH:mm:ss"
          type="datetimerange"
          range-separator="至"
          start-placeholder="开始时间"
          end-placeholder="结束时间"
          style="max-width: 400px"
        />
      </el-form-item>

      <!-- 多选 — el-select multiple（蓝色 tag 样式） -->
      <el-form-item label="参与项目：" prop="projects">
        <el-select
          v-model="formData.projects"
          multiple
          placeholder="请选择参与项目"
          style="width: 400px"
          clearable
          collapse-tags
          collapse-tags-tooltip
        >
          <el-option
            v-for="item in PROJECT_OPTIONS"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </el-form-item>

      <!-- 数字输入 -->
      <el-form-item label="排序权重：" prop="sort">
        <el-input-number
          :precision="0"
          :min="0"
          :max="10000"
          style="width: 200px"
          controls-position="right"
          v-model="formData.sort"
          placeholder="填写排序权重"
        />
        <el-col>
          <el-text type="info">数字越大，展示越靠前，不填则默认为0</el-text>
        </el-col>
      </el-form-item>

      <h3>规则设置</h3>
      <el-divider />

      <!-- 单选 radio -->
      <el-form-item label="计算规则：" required prop="calcRule">
        <el-radio-group v-model="formData.calcRule">
          <el-radio :value="1">活动期间累计消费</el-radio>
          <el-radio :value="2">每日累计消费</el-radio>
          <el-radio :value="3">单笔消费</el-radio>
        </el-radio-group>
      </el-form-item>

      <!-- 多选 checkbox -->
      <el-form-item label="参与时段：">
        <el-checkbox-group v-model="formData.weekdays">
          <el-checkbox v-for="item in WEEKDAY_OPTIONS" :key="item.value" :value="item.value">
            {{ item.label }}
          </el-checkbox>
        </el-checkbox-group>
      </el-form-item>

      <!-- 开关 + 条件字段 -->
      <el-form-item label="支持额外机会：">
        <el-switch v-model="formData.isExtraChance" />
        <el-col>
          <el-text type="info">开关打开后，支持给用户增加额外参与次数</el-text>
        </el-col>
      </el-form-item>
      <el-form-item v-if="formData.isExtraChance" label="额外机会说明：">
        <el-input
          v-model="formData.extraChanceExplain"
          type="textarea"
          maxlength="300"
          style="width: 400px"
          :rows="3"
          placeholder="请输入额外参与机会获得方式"
        />
      </el-form-item>

      <!-- 下拉单选 -->
      <el-form-item label="规划层级：" prop="ruleLevel">
        <el-select style="width: 400px" v-model="formData.ruleLevel" placeholder="请选择">
          <el-option
            v-for="item in RULE_LEVEL_OPTIONS"
            :key="item.value"
            :label="item.label"
            :value="item.value"
          />
        </el-select>
      </el-form-item>

      <!-- 动态时段列表 -->
      <template v-if="formData.isSetTimeList">
        <el-form-item v-for="(item, index) in formData.timeList" :key="index" label-width="170px">
          <el-time-picker
            v-model="item.time"
            is-range
            range-separator="至"
            start-placeholder="开始时间"
            end-placeholder="结束时间"
            style="max-width: 400px"
            format="HH:mm:ss"
          />
          <el-button type="primary" @click="removeTime(index)">删除</el-button>
        </el-form-item>
        <el-form-item label-width="170px">
          <el-button type="primary" @click="addTime">新增</el-button>
        </el-form-item>
      </template>

      <!-- 内嵌表格 -->
      <el-form-item label="规则内容：">
        <el-button type="primary" @click="addRule">新增</el-button>
      </el-form-item>
      <el-form-item label-width="150px">
        <el-table :data="formData.ruleList" stripe style="width: 800px">
          <el-table-column width="180" label="规则名称" prop="name" />
          <el-table-column width="180" label="满赠要求" prop="requirement" />
          <el-table-column width="180" label="权重" prop="rank" />
          <el-table-column width="200" label="操作">
            <template #default="{ $index }">
              <el-button type="primary" link @click="removeRule($index)">删除</el-button>
            </template>
          </el-table-column>
        </el-table>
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
  import { computed, onMounted, reactive, ref } from 'vue';
  import { useRoute, useRouter } from 'vue-router';
  import { ElMessage } from 'element-plus';
  import type { FormInstance, FormRules } from 'element-plus';
  import { createActivity, getActivityDetail, updateActivity } from '@a/activity';
  import { PROJECT_OPTIONS, RULE_LEVEL_OPTIONS, WEEKDAY_OPTIONS } from './constants';
  import type { ActivityFormData } from './types';

  defineOptions({ name: 'ActivityForm' });

  definePage({
    name: 'ActivityForm',
    meta: { title: '活动表单' },
  });

  const route = useRoute();
  const router = useRouter();
  const formRef = ref<FormInstance>();
  const submitting = ref(false);
  const isEdit = computed(() => !!route.query.id);

  // 日期范围独立管理
  const dateRange = ref<{ activeDate: string[] }>({
    activeDate: [],
  });

  // 表单数据
  const formData = ref<ActivityFormData>({
    name: '',
    enableBeginTime: '',
    enableEndTime: '',
    projects: [],
    sort: 0,
    calcRule: 1,
    weekdays: [],
    isExtraChance: false,
    extraChanceExplain: '',
    ruleLevel: '',
    isSetTimeList: false,
    timeList: [],
    ruleList: [],
  });

  // 校验规则
  const rules = reactive<FormRules>({
    name: [{ required: true, trigger: 'blur', message: '请输入活动名称' }],
    enableBeginTime: [{ required: true, trigger: 'change', message: '请选择活动时间' }],
    projects: [{ required: true, trigger: 'change', message: '请选择参与项目', type: 'array' }],
    calcRule: [{ required: true, trigger: 'change', message: '请选择计算规则' }],
  });

  // 监听日期范围变化
  watch(
    () => dateRange.value.activeDate,
    val => {
      formData.value.enableBeginTime = val?.[0] ?? '';
      formData.value.enableEndTime = val?.[1] ?? '';
    }
  );

  // 动态时段操作
  function addTime() {
    if (formData.value.timeList.length >= 2) {
      ElMessage.error('最多只能添加2个时段');
      return;
    }
    formData.value.timeList.push({ time: [] });
  }

  function removeTime(index: number) {
    formData.value.timeList.splice(index, 1);
  }

  // 规则列表操作
  function addRule() {
    formData.value.ruleList.push({ name: '', requirement: '', rank: 0 });
  }

  function removeRule(index: number) {
    formData.value.ruleList.splice(index, 1);
  }

  // 提交表单
  async function handleSubmit() {
    const valid = await formRef.value?.validate().catch(() => false);
    if (!valid) return;
    submitting.value = true;
    try {
      if (isEdit.value) {
        await updateActivity(formData.value);
      } else {
        await createActivity(formData.value);
      }
      ElMessage.success(isEdit.value ? '编辑成功' : '创建成功');
      router.back();
    } catch {
      ElMessage.error('提交失败');
    } finally {
      submitting.value = false;
    }
  }

  function handleCancel() {
    router.back();
  }

  // 编辑模式数据回填
  onMounted(async () => {
    if (isEdit.value) {
      const detail = await getActivityDetail(route.query.id as string);
      Object.assign(formData.value, detail);
      if (detail.enableBeginTime && detail.enableEndTime) {
        dateRange.value.activeDate = [detail.enableBeginTime, detail.enableEndTime];
      }
    }
  });
</script>

<style scoped lang="scss">
  :deep(.el-select) {
    .el-tag {
      background-color: #ecf5ff;
      border-color: #409eff;
      color: #409eff;

      .el-tag__close {
        color: #409eff;

        &:hover {
          background-color: #409eff;
          color: #fff;
        }
      }
    }
  }
</style>
