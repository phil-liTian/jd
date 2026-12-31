<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { fetchFaults, deprecateFault } from '../api'
import { FAULT_CATEGORY_OPTIONS, faultIconLabel, faultTagType } from '../utils/faultCategory'
import { useBusinessOptions } from '../composables/useBusinessOptions'

const { options: businessOptions, load: loadBusinessOptions } = useBusinessOptions()

const faults = ref<unknown[]>([])
const total = ref(0)
const loading = ref(false)
const page = ref(1)
const pageSize = ref(20)
const keyword = ref('')
const businessTag = ref('')
const faultCategory = ref('')
const includeDeprecated = ref(false)

onMounted(() => { load(); loadBusinessOptions() })

async function load() {
  loading.value = true
  try {
    const res = await fetchFaults({
      keyword: keyword.value || undefined,
      businessTag: businessTag.value || undefined,
      faultCategory: faultCategory.value || undefined,
      includeDeprecated: includeDeprecated.value,
      page: page.value - 1, size: pageSize.value,
    })
    faults.value = res.data.items ?? []
    total.value = res.data.total ?? 0
  } finally {
    loading.value = false
  }
}

async function doDeprecate(id: string, title: string) {
  await ElMessageBox.confirm(`确认标记废弃：「${title}」？`, '确认废弃', { type: 'warning' })
  await deprecateFault(id)
  ElMessage.success('已标记为废弃')
  load()
}

</script>

<template>
  <div>
    <el-card style="margin-bottom:16px">
      <el-form inline>
        <el-form-item label="关键词">
          <el-input v-model="keyword" placeholder="搜索故障标题/特征..." clearable style="width:240px" />
        </el-form-item>
        <el-form-item label="业务">
          <el-select v-model="businessTag" clearable filterable placeholder="全部" style="width:160px">
            <el-option v-for="b in businessOptions" :key="b.businessCode"
                       :label="b.businessName !== b.businessCode ? `${b.businessName} (${b.businessCode})` : b.businessCode"
                       :value="b.businessCode" />
          </el-select>
        </el-form-item>
        <el-form-item label="故障类型">
          <el-select v-model="faultCategory" clearable placeholder="全部" style="width:130px">
            <el-option v-for="c in FAULT_CATEGORY_OPTIONS" :key="c.value" :label="c.label" :value="c.value" />
          </el-select>
        </el-form-item>
        <el-form-item label="包含废弃">
          <el-switch v-model="includeDeprecated" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="page=1;load()">搜索</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <div v-loading="loading">
      <el-card v-for="fault in faults" :key="(fault as any).id" style="margin-bottom:12px" shadow="hover">
        <div style="display:flex;justify-content:space-between;align-items:flex-start">
          <div style="flex:1">
            <div style="display:flex;align-items:center;gap:8px;margin-bottom:8px">
              <el-tag :type="faultTagType((fault as any).faultCategory)">{{ faultIconLabel((fault as any).faultCategory) }}</el-tag>
              <el-tag v-for="t in (fault as any).businessTags" :key="t" size="small" type="info">{{ t }}</el-tag>
              <el-tag size="small" type="success">置信度 {{ (fault as any).confidenceScore }}%</el-tag>
              <el-tag v-if="(fault as any).isDeprecated" type="info" size="small">已废弃</el-tag>
            </div>
            <div style="font-weight:600;font-size:15px;margin-bottom:6px">{{ (fault as any).faultTitle }}</div>
            <div v-if="(fault as any).faultFeatures" style="font-size:13px;color:var(--el-text-color-regular);margin-bottom:6px">
              特征: {{ Array.isArray((fault as any).faultFeatures) ? (fault as any).faultFeatures.join('; ') : (fault as any).faultFeatures }}
            </div>
            <div v-if="(fault as any).rootCause" style="font-size:13px;color:var(--el-text-color-regular);margin-bottom:6px">
              根因: {{ (fault as any).rootCause }}
            </div>
            <div v-if="(fault as any).solutionPlan" style="font-size:13px;color:var(--el-text-color-secondary);background:var(--el-fill-color-light);padding:8px;border-radius:4px">
              处置方案: {{ (fault as any).solutionPlan?.substring(0, 200) }}{{ (fault as any).solutionPlan?.length > 200 ? '...' : '' }}
            </div>
          </div>
          <div style="margin-left:16px">
            <el-button
              v-if="!(fault as any).isDeprecated"
              size="small" type="danger" plain
              @click="doDeprecate((fault as any).id, (fault as any).faultTitle)"
            >标记废弃</el-button>
          </div>
        </div>
      </el-card>
      <el-empty v-if="!loading && !faults.length" description="暂无故障案例" />
    </div>

    <el-pagination
      v-if="total > 0"
      v-model:current-page="page" v-model:page-size="pageSize"
      :total="total" layout="total, prev, pager, next"
      style="margin-top:16px" @change="load"
    />
  </div>
</template>
