<template>
  <teleport v-if="planName" to="#teleportRemark">
    <span class="text-color-secondary" style="font-size: 13px;">（{{ planName }}）</span>
  </teleport>
  <el-container>
    <el-main>
      <div v-if="Object.keys(planDetail).length">
        <div v-if="globalStore.baseInfo?.groupModel && activeName === 'pushMessage'" style="margin-bottom: 10px">
          <el-button
            v-for="(item, index) in globalStore.baseInfo.groupModel.subProjs"
            :key="index"
            :type="currMallID === item.mallID ? 'primary' : ''"
            @click="currMallID = item.mallID"
            >{{ item.mallName }}</el-button
          >
        </div>
        <el-tabs v-model="activeName">
          <el-tab-pane v-if="planDetail.sendMessages" label="消息推送记录" name="pushMessage">
            <search-bar :planDetail="planDetail" @filterchange="pushMessageFilterchange" />
          </el-tab-pane>
          <el-tab-pane v-if="planDetail.sendBenifits" label="权益发放记录" name="equitySend">
            <search-bar :planDetail="planDetail" @filterchange="equitySendFilterchange" />
          </el-tab-pane>
          <el-tab-pane v-if="planDetail.sendBenifits && planDetail.planGroup.type == 2" label="衍生消费记录" name="extendConsum">
            <search-bar :planDetail="planDetail" @filterchange="extendConsumFilterchange" />
          </el-tab-pane>
        </el-tabs>
        <div class="page-table" style="margin-top: 20px">
          <!-- 消息推送记录 -->
          <template v-if="planDetail.sendMessages && activeName === 'pushMessage'">
            <div class="eq-content">
              <push-message-table
                :maxHeight="330"
                :projectID="projectID"
                :mallID="currMallID"
                :planID="planID"
                :planDetail="planDetail"
                :searchQuery="pushMessageSearchQuery"
                @exportHandle="exportHandle"
              />
            </div>
          </template>
          <!-- 权益发放记录 -->
          <template v-if="planDetail.sendBenifits && activeName === 'equitySend'">
            <div class="eq-content">
              <equity-send-table
                :maxHeight="330"
                :projectID="projectID"
                :mallID="currMallID"
                :planID="planID"
                :planDetail="planDetail"
                :searchQuery="equitySendSearchQuery"
                @exportHandle="exportHandle"
              />
              <coupon-table
                :maxHeight="330"
                :projectID="projectID"
                :mallID="currMallID"
                :planID="planID"
                :planDetail="planDetail"
                :searchQuery="equitySendSearchQuery"
                @exportHandle="exportHandle"
              ></coupon-table>
            </div>
          </template>
          <!-- 衍生消费记录 -->
          <template v-if="planDetail.sendBenifits && activeName === 'extendConsum'">
            <div class="eq-content">
              <extend-consum-table
                :maxHeight="330"
                :projectID="projectID"
                :mallID="currMallID"
                :planID="planID"
                :planDetail="planDetail"
                :searchQuery="extendConsumSearchQuery"
                @exportHandle="exportHandle"
              />
            </div>
          </template>
        </div>
      </div>
    </el-main>
  </el-container>
</template>
<script setup lang="ts">
import { storeToRefs } from 'pinia'
import useGlobalStore from '@/stores/global'
import searchBar from './components/searchBar.vue'
import pushMessageTable from './components/pushMessageTable.vue'
import equitySendTable from './components/equitySendTable.vue'
import extendConsumTable from './components/extendConsumTable.vue'
import couponTable from './components/couponTable.vue'

const instance = getCurrentInstance()
const { $commonJS } = instance?.appContext.config.globalProperties

const route = useRoute()
const globalStore = useGlobalStore()
const { mallID, subProject, isGroupProject } = storeToRefs(globalStore)

const projectID = ref(Number(route.query.projectID) || 0)
const planID = ref(Number(route.query.planID) || 0)

const guid = ref(route.query.guid)
// 营销计划详细信息
const planDetail: any = ref({})
const planName = ref('')

// 当前选中项目
const currMallID = ref(isGroupProject.value ? (subProject.value.length ? subProject.value[0].mallID : 0) : mallID.value)

// 当前选中TAB
const activeName = ref('')

// 查询条件
const pushMessageSearchQuery: any = ref({})
const equitySendSearchQuery: any = ref({})
const extendConsumSearchQuery: any = ref({})

// 头部筛选
const pushMessageFilterchange = (item: any) => {
  pushMessageSearchQuery.value = item
}
const equitySendFilterchange = (item: any) => {
  equitySendSearchQuery.value = item
}
const extendConsumFilterchange = (item: any) => {
  extendConsumSearchQuery.value = item
}

/**
 * 获取营销计划详情
 */
const typesplan = ref<any>({
  3: 'cyclePlan',
  2: 'eventPlan',
})
const getPlanDetail = async () => {
  const para: any = {
    planID: route.query.planID,
    projectID: route.query.projectID,
    gutype: 7,
  }
  const res: any = await getMarketingPlanGroupgetPlanBriefInfoList(para)
  // 确定默认TAB
  if (res.bizCode === 1 && res.data) {
    let result = res.data.guMap
    result = result.map((obj: any) => {
      let key = Object.keys(obj)[0]
      let value = `${obj[key]}`
      return { value: key, label: value }
    })
    result.unshift({ label: '全部节点', value: '-1' })
    res.data.guidList = result
    if (res.data.planGroup.type != 1) {
      res.data.planGroup.aplan = res.data.planGroup[typesplan.value[res.data.planGroup.type]]
    }
    res.data.guid = guid.value
    planDetail.value = res.data
    planName.value = res.data.planGroup.name
    activeName.value = res.data.sendBenifits ? 'equitySend' : 'pushMessage'
  }
}

const exportHandle = async (data: any) => {
  let res: any = await exportSendRights(data)
  if (res?.bizCode == 1) {
    ElMessageBox.confirm('任务生成成功, 是否前往下载中心?', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      roundButton: true,
      type: 'success',
    }).then(() => {
      window.open($commonJS.getDownLoadUrl(), '_blank')
    })
  } else {
    ElMessage.error(res.msg || '下载失败，请稍后重试！')
  }
}

onMounted(() => {
  getPlanDetail()
})
</script>

<style lang="scss" scoped>
:deep(.el-main) {
  background: var(--el-bg-color-page) !important;
  padding: 0 !important;
}
:deep(.el-tabs) {
  background: #fff;
  padding: 0 20px;
  border-radius: 6px;
}
:deep(.eq-content) {
  display: flex;
  flex-wrap: wrap;
  justify-content: space-between;
  .eq-box {
    width: calc(50% - 8px);
    margin-bottom: 16px;
    padding: 20px;
    background: #fff;
    border-radius: 6px;
  }
  .eq-head {
    display: flex;
    align-items: center;
    justify-content: space-between;
    margin-bottom: 10px;
    span {
      font-size: 16px;
      font-weight: 700;
      color: #333;
    }
    .el-icon {
      cursor: pointer;
      color: #999;
    }
  }
  .eq-body {
    height: 330px;
  }
}

// 平板
@media screen and (max-width: 1024px) {
  :deep(.eq-content) {
    .eq-box {
      width: 100%;
    }
  }
}
</style>
