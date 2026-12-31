<template>
  <el-card >
    <h3>会员权益管理</h3>
    <el-divider />
    <el-form ref="formRef" :model="searchForm" label-width="100px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="活动名称" prop="name">
            <el-input v-model="searchForm.name" placeholder="请输入活动名称" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="活动时间" prop="dateRange">
            <el-date-picker v-model="dateRange" type="daterange" range-separator="至" start-placeholder="开始时间"
              end-placeholder="结束时间" value-format="YYYY-MM-DD HH:mm:ss" :default-time="defaultTime" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="状态" prop="isOnLine">
            <el-select v-model="searchForm.isOnLine" placeholder="请选择状态" clearable>
              <el-option label="全部" value="" />
              <el-option label="上线" value="true" />
              <el-option label="下线" value="false" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button type="primary" plain round icon="Search" @click="handleSearch">查询</el-button>
        <el-button icon="RefreshLeft" plain round @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider />
      <el-form-item label-width="0">
        <el-space wrap>
          <el-button v-if="checkPermission('MemberPromotion')" type="primary" icon="Plus" @click="handleAdd('member')">
            新增
          </el-button>
          <el-button v-if="!checkPermission('MemberPromotion')" type="primary" icon="Plus" @click="handleAdd('medal')">
            新增
          </el-button>
          <el-button type="primary" icon="Refresh" @click="handleRefresh">刷新</el-button>
          <el-button type="primary" icon="Download" @click="handleExport">导出Excel</el-button>
        </el-space>
      </el-form-item>
      <el-form-item label-width="0">
        <el-tabs v-model="tabType" @tab-change="handleTabChange">
          <el-tab-pane v-if="checkPermission('MemberPromotion')" label="会员权益优惠" name="2" />
          <el-tab-pane :label="checkPermission('MemberPromotion') ? '勋章优惠' : '勋章优惠'"
            :name="checkPermission('MemberPromotion') ? '1' : '2'" />
        </el-tabs>
        <el-table v-if="tabType === '1'" :data="tableData.data" stripe style="width: 100%" v-loading="loading">
          <el-table-column prop="Name" label="活动名称" width="150" align="center" />
          <el-table-column label="活动有效期" width="200" align="center">
            <template #default="{ row }">
              {{ formatTime(row.BeginTime) }}-{{ formatTime(row.EndTime) }}
            </template>
          </el-table-column>
          <el-table-column label="勋章专享" min-width="200" align="center">
            <template #default="{ row }">
              <span v-for="it in row.RuleDtos" :key="it.id">
                <span v-if="row.RuleType === 1 || row.RuleType === 3" v-for="(t, index) in it.ConditionList"
                  :key="index">
                  {{ t.Name
                  }}<span v-if="index !== it.ConditionList.length - 1">+</span><span
                    v-if="index === it.ConditionList.length - 1">;</span>
                </span>
              </span>
            </template>
          </el-table-column>
          <el-table-column label="勋章优惠" min-width="200" align="center">
            <template #default="{ row }">
              <span v-for="it in row.RuleDtos" :key="it.id">
                <span v-if="row.RuleType === 2 || row.RuleType === 3">
                  <span v-for="(t, index) in it.ConditionList" :key="index">
                    {{ t.Name
                    }}<span v-if="index !== it.ConditionList.length - 1">+</span>
                  </span>
                  <span>
                    <span v-if="it.ConditionPrice > 0"><span
                        v-if="it.PromotionLimit > 0 && it.PromotionType === 1 && it.Promotion < it.PromotionLimit">每</span>满{{
                          it.ConditionPrice }}元</span>
                    <span v-if="it.PromotionType === 1"><span
                        v-if="it.ConditionPrice === 0 || it.Promotion === it.PromotionLimit">立</span>减{{ it.Promotion
                      }}元<span v-if="it.ConditionPrice === 0">(无门槛)</span>
                    </span>
                    <span v-if="it.PromotionType === 2">打{{ it.Promotion }}折</span><span
                      v-if="it.PromotionLimit > 0 && (it.PromotionLimit > it.Promotion || it.PromotionType === 2)">
                      ，最高优惠{{ it.PromotionLimit }}元</span>
                  </span>；<br />
                </span>
              </span>
            </template>
          </el-table-column>
          <el-table-column label="当前状态" width="100" align="center">
            <template #default="{ row }">
              {{ row.IsOnline ? '已上线' : '已下线' }}
            </template>
          </el-table-column>
          <el-table-column label="操作" width="200" align="center">
            <template #default="{ row }">
              <el-space wrap style="margin: 12px 0;">
                <el-button v-if="row.IsOnline" type="primary" plain size="small" :icon="View" @click="handleView(row.ID, 'medal')">
                  查看
                </el-button>
                <el-button v-if="row.IsOnline" plain size="small" type="warning" :icon="Bottom" @click="handleOnline(row.ID, false)">
                  下线
                </el-button>
                <el-button v-if="!row.IsOnline" plain size="small" type="success" :icon="Top" @click="handleOnline(row.ID, true)">
                  上线
                </el-button>
                <el-button v-if="!row.IsOnline" type="primary" plain size="small" :icon="Edit" @click="handleEdit(row.ID, 'medal')">
                  编辑
                </el-button>
                <el-button plain size="small" type="danger" :icon="Delete" @click="handleDelete(row.ID)">
                  删除
                </el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
        <el-table v-if="tabType === '2'" :data="tableData.data" stripe style="width: 100%" v-loading="loading">
          <el-table-column prop="Name" label="活动名称" width="150" align="center" />
          <el-table-column label="活动有效期" width="200" align="center">
            <template #default="{ row }">
              {{ formatTime(row.BeginTime) }}-{{ formatTime(row.EndTime) }}
            </template>
          </el-table-column>
          <el-table-column label="会员权益优惠" min-width="200" align="center">
            <template #default="{ row }">
              <span v-for="it in row.RuleDtos" :key="it.id">
                <span v-for="t in it.RuleList" :key="t.id">
                  <span v-for="(c, index) in t.ConditionList" :key="index">
                    {{ c.Name
                    }}<span v-if="index !== t.ConditionList.length - 1">、</span>
                  </span>
                  消费
                  <span v-if="t.ConditionPrice > 0"><span v-if="row.RuleType === 5">每</span>满{{ t.ConditionPrice
                    }}元</span>
                  <span v-if="t.PromotionType === 1">立减{{ t.Promotion }}元<span
                      v-if="t.ConditionPrice === 0">(无门槛)</span>
                  </span>
                  <span v-if="t.PromotionType === 2">打{{ t.Promotion }}折</span><span
                    v-if="t.PromotionLimit > 0 && t.PromotionLimit > t.Promotion">
                    ，最高优惠{{ t.PromotionLimit }}元</span>
                  ；<br />
                </span>
              </span>
            </template>
          </el-table-column>
          <el-table-column label="剩余预算/活动总预算（元）" min-width="200" align="center">
            <template #default="{ row }">
              <span v-if="row.OpenBudget"> {{ row.RemainBudget / 100.0 }}/{{ row.TotalBudget / 100.0 }} </span>
              <span v-else>--</span>
            </template>
          </el-table-column>
          <el-table-column label="当前状态" width="100" align="center">
            <template #default="{ row }">
              {{ row.IsOnline ? '已上线' : '已下线' }}
            </template>
          </el-table-column>
          <el-table-column label="操作" width="200" align="center">
            <template #default="{ row }">
              <el-space wrap style="margin: 12px 0;">
                <el-button v-if="row.IsOnline" type="primary" plain size="small" :icon="View" @click="handleView(row.ID, 'member')">
                  查看
                </el-button>
                <el-button v-if="row.IsOnline" plain size="small" type="warning" :icon="Bottom" @click="handleOnline(row.ID, false)">
                  下线
                </el-button>
                <el-button v-if="!row.IsOnline" plain size="small" type="success" :icon="Top" @click="handleOnline(row.ID, true)">
                  上线
                </el-button>
                <el-button v-if="!row.IsOnline" type="primary" plain size="small" :icon="Edit" @click="handleEdit(row.ID, 'member')">
                  编辑
                </el-button>
                <el-button plain size="small" type="danger" :icon="Delete" @click="handleDelete(row.ID)">
                  删除
                </el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <pagination v-model:page="searchForm.pageIndex" v-model:limit="searchForm.pageSize" :total="tableData.total"
          @pagination="handlePagination" />
      </el-form-item>
    </el-form>
  </el-card>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { View, Edit, Delete, Top, Bottom } from '@element-plus/icons-vue'
import dayjs from 'dayjs'
import store from '@/store'
import checkPermission from '@/utils/permission'
import {
  getMedalList,
  getMemberList,
  onlineMedal,
  onlineMember,
  deleteMedal,
  deleteMember,
  exportMedal,
  exportMember,
} from './api'
import type { SearchForm, TableData } from './etypes'

const router = useRouter()
const route = useRoute()
const formRef = ref()
const loading = ref(false)
const tabType = ref('2')
const dateRange = ref<[string, string]>([])
const defaultTime: [Date, Date] = [
  new Date(2000, 1, 1, 0, 0, 0),
  new Date(2000, 2, 1, 23, 59, 59),
]

const searchForm = reactive<SearchForm>({
  name: '',
  activityType: 1,
  beginTime: '',
  endTime: '',
  isOnLine: '',
  pageIndex: 1,
  pageSize: 10,
})

const tableData = reactive<TableData>({
  total: 0,
  data: [],
})

const formatTime = (time: string) => {
  if (!time) return ''
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

const handleTabChange = (name: string) => {
  searchForm.activityType = Number(name)
  searchForm.pageIndex = 1
  getList()
}

const getList = async () => {
  loading.value = true
  searchForm.beginTime = dateRange.value[0] || ''
  searchForm.endTime = dateRange.value[1] || ''
  searchForm.activityType = Number(tabType.value)

  try {
    const data = {
      MallId: store.getters.mallId,
      Name: searchForm.name || undefined,
      BeginTime: searchForm.beginTime || undefined,
      EndTime: searchForm.endTime || undefined,
      IsOnLine: searchForm.isOnLine === '' ? undefined : searchForm.isOnLine === 'true',
      PageIndex: searchForm.pageIndex,
      PageSize: searchForm.pageSize,
      ActivityType: searchForm.activityType,
    }

    let res
    if (searchForm.activityType === 1) {
      res = await getMedalList(data)
    } else {
      res = await getMemberList(data)
    }

    if (res?.Code === 1) {
      tableData.data = res.Data || []
      tableData.total = res.Count || 0
    } else {
      ElMessage.error(res?.Message || '获取列表失败')
    }
  } catch (error) {
    ElMessage.error('获取列表失败')
  } finally {
    loading.value = false
  }
}

const handleSearch = () => {
  searchForm.pageIndex = 1
  getList()
}

const handleReset = () => {
  formRef.value?.resetFields()
  dateRange.value = []
  searchForm.name = ''
  searchForm.isOnLine = ''
  searchForm.pageIndex = 1
  getList()
}

const handleRefresh = () => {
  getList()
}

const handleAdd = (type: string) => {
  // if (type === 'medal') {
    router.push({
      name: 'MemberActivity-Medal',
      query: { mallId: store.getters.mallId },
    })
  // } else {
  //   router.push({
  //     name: 'MemberActivity-Member',
  //     query: { mallId: store.getters.mallId },
  //   })
  // }
}

const handleView = (id: number, type: string) => {
  router.push({
      name: 'MemberActivity-Medal',
      query: { mallId: store.getters.mallId, id, activityType: type === 'medal' ? 1 : 2, readonly: 'true' },
    })
}

const handleEdit = (id: number, type: string) => {
  router.push({
      name: 'MemberActivity-Medal',
      query: { mallId: store.getters.mallId, id, activityType: type === 'medal' ? 1 : 2 },
    })
}

const handleOnline = async (id: number, isOnline: boolean) => {
  const message = isOnline ? '是否确认上线？' : '是否确认下线？'
  try {
    await ElMessageBox.confirm(message, '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })

    const data = {
      MallId: store.getters.mallId,
      ActivityId: id,
      IsOnline: isOnline,
    }

    let res
    if (searchForm.activityType === 1) {
      res = await onlineMedal(data)
    } else {
      res = await onlineMember(data)
    }

    if (res?.Code === 1) {
      ElMessage.success('操作成功')
      getList()
    } else {
      ElMessage.error(res?.Message || '操作失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error('操作失败')
    }
  }
}

const handleDelete = async (id: number) => {
  try {
    await ElMessageBox.confirm('是否确认删除？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })

    const data = {
      MallId: store.getters.mallId,
      ActivityId: id,
    }

    let res
    if (searchForm.activityType === 1) {
      res = await deleteMedal(data)
    } else {
      res = await deleteMember(data)
    }

    if (res?.Code === 1) {
      ElMessage.success('删除成功')
      getList()
    } else {
      ElMessage.error(res?.Message || '删除失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error('删除失败')
    }
  }
}

const handleExport = async () => {
  const data = {
    MallId: store.getters.mallId,
    Name: searchForm.name || undefined,
    BeginTime: dateRange.value[0] || undefined,
    EndTime: dateRange.value[1] || undefined,
    IsOnLine: searchForm.isOnLine === '' ? undefined : searchForm.isOnLine === 'true',
    PageIndex: 1,
    PageSize: 10,
    ActivityType: searchForm.activityType,
  }
  let res: any
  if (searchForm.activityType === 1) {
    res = await exportMedal(data)
  } else {
    res = await exportMember(data)
  }
  handlerExportCommon(res)
}

const handlePagination = () => {
  getList()
}

onMounted(() => {
  // 如果没有会员权益权限，默认显示勋章优惠
  if (!checkPermission('MemberPromotion')) {
    tabType.value = '1'
  }
  getList()
})
</script>

<style scoped lang="scss"></style>