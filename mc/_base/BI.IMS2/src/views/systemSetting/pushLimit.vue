<template>
  <el-container>
    <el-main>
      <div class="tips-box">
        1）全局推送限制仅适用于事件触发的营销计划，单次执行、周期执行的营销计划均不参与全局推送限制；<br />
        2）同一个营销计划不能同时添加到多组全局推送限制规则中。
      </div>

      <el-row v-if="!readonly" justify="end" style="margin-bottom: 15px">
        <el-button type="primary" link @click="handleGoLog">查看修改日志</el-button>
      </el-row>

      <div v-loading="isLoading" style="margin-bottom: 15px">
        <push-limit-template ref="templateFormRef" v-model="templateList" :readonly="readonly"></push-limit-template>
      </div>

      <template v-if="!isLoading && !readonly">
        <div style="margin-bottom: 15px">
          <el-button type="primary" :icon="Plus" :disabled="readonly" link @click="handleAddTemplate">全局推送设置</el-button>
        </div>
        <el-button v-if="checkPermission(17)" type="primary" round :disabled="readonly" @click="saveConfigHandler">保存</el-button>
      </template>
    </el-main>
  </el-container>
</template>
<script lang="ts" setup>
import dayjs from 'dayjs'
import pushLimitTemplate from './components/pushLimitTemplate.vue'
import { Plus } from '@element-plus/icons-vue'
import { type FormInstance, type FormRules } from 'element-plus'
const route = useRoute()
const router = useRouter()
const templateFormRef = ref<FormInstance>()
const templateList = ref<any>([])
const projectID = ref(route.query.projectID)
const logId = ref(route.query.logId || '')
const isLoading = ref(false)
const readonly = computed(() => logId.value !== '')

onMounted(() => {
  getList()
})
const getList = async () => {
  if (isLoading.value) return
  isLoading.value = true
  try {
    const res: any = await getGlobalLimitManagementListAPI({
      projectId: projectID.value,
      logID: logId.value,
    })
    if (res.bizCode === 1 && res?.data) {
      const result = res.data
      result.forEach((item: any) => {
        item.times = [item.startTime, item.endTime]
        if (!item.couponGlobalLimit) {
          item.couponGlobalLimit = {
            limitCycle: '',
            limitNumber: 0,
            open: false,
          }
        }
      })
      templateList.value = result
    }
  } catch (e) {}
  isLoading.value = false
}
const handleAddTemplate = () => {
  templateList.value.push({
    endTime: dayjs().add(6, 'day').format('YYYY-MM-DD 23:59:59'),
    startTime: dayjs().format('YYYY-MM-DD 00:00:00'),
    times: [dayjs().format('YYYY-MM-DD 00:00:00'), dayjs().add(6, 'day').format('YYYY-MM-DD 23:59:59')],
    excludePlans: false, //是否互斥
    limitContent: 0, //限制内容
    limitCycle: 'day',
    limitNumber: 0,
    limitStatus: 0,
    globalLimitID: '',
    limitPlan: '', //限制计划id
    mallGroupID: '',
    mallID: '',
    projectID: projectID.value,
    plans: [],
    couponGlobalLimit: {
      limitCycle: '',
      limitNumber: 0,
      open: false,
    },
  })
}

const saveConfigHandler = async () => {
  try {
    await (templateFormRef.value as any).validateForm()
    if (templateList.value?.length < 1) {
      ElMessage({
        message: '至少一条推送限制规则',
        type: 'fail',
      })
      return
    }
    // 继续处理提交逻辑
    templateList.value.forEach((item: any) => {
      item.limitPlan = item.plans.map((items: any) => items.planID)
      item.startTime = dayjs(item.times[0]).format('YYYY-MM-DD 00:00:00')
      item.endTime = dayjs(item.times[1]).format('YYYY-MM-DD 23:59:59')
    })
    const res: any = await saveGlobalLimitManagementAPI(templateList.value)
    if (res?.bizCode === 1) {
      ElMessage({
        message: '操作成功',
        type: 'success',
      })
      getList()
    }
  } catch (error) {
    ElMessage({ message: '验证失败', type: 'fail' })
    console.error('验证失败', error)
  }
}
//跳转查看修改日志
const handleGoLog = () => {
  const routeData = router.resolve({
    name: 'pushLimitLogs',
    query: {
      projectID: projectID.value,
    },
  })
  window.open(routeData.href, '_blank')
}
</script>
<style lang="scss" scoped>
.tips-box {
  background: rgba(245, 108, 108, 0.08);
  border-radius: 4px;
  padding: 10px;
  margin-bottom: 15px;
  font-size: var(--el-font-size-base);
  color: var(--el-color-danger);
  line-height: 1.8;
}
</style>
