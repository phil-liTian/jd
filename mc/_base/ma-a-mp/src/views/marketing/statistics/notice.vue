<template>
  <teleport v-if="planName" to="#teleportRemark">
    <span class="text-color-secondary" style="font-size: 13px;">（{{ planName }}）</span>
  </teleport>
  <el-container>
    <el-main>
      <div v-if="planDetail">
        <div v-if="globalStore.baseInfo?.groupModel" style="margin-bottom: 10px">
          <el-button
            v-for="(item, index) in globalStore.baseInfo.groupModel.subProjs"
            :key="index"
            :type="currMallID === item.mallID ? 'primary' : ''"
            @click="currMallID = item.mallID"
            >{{ item.mallName }}</el-button
          >
        </div>
        <el-tabs v-model="activeName">
          <el-tab-pane label="推送消息数据" name="pushMessage">
            <search-bar :planDetail="planDetail" @filterchange="pushMessageFilterchange" />
          </el-tab-pane>
        </el-tabs>
        <div class="page-table">
          <!-- 推送消息数据 -->
          <div class="eq-content">
            <push-message-table
              :maxHeight="330"
              :projectID="projectID"
              :mallID="currMallID"
              :noticeID="noticeID"
              :planDetail="planDetail"
              :searchQuery="pushMessageSearchQuery"
              :download="false"
              @exportHandle="exportHandle"
            />
          </div>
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

const route = useRoute()

const projectID = ref(Number(route.query.projectID) || 0)
const noticeID = ref(Number(route.query.noticeID) || 0)

const instance = getCurrentInstance()
const { $commonJS } = instance?.appContext.config.globalProperties

const globalStore = useGlobalStore()
const { mallID, subProject, isGroupProject } = storeToRefs(globalStore)

// 营销计划详细信息
const planDetail: any = ref(null)
const planName = ref('')

// 当前选中商场
const currMallID = ref(isGroupProject.value ? (subProject.value.length ? subProject.value[0].mallID : 0) : mallID.value)

// 当前选中TAB
const activeName = ref('pushMessage')

// 查询条件
const pushMessageSearchQuery: any = ref({})

// 头部筛选
const pushMessageFilterchange = (item: any) => {
  pushMessageSearchQuery.value = item
}
/**
 * 获取营销计划详情
 */
const getPlanDetail = async () => {
  let param = { projectID: projectID.value, noticeID: noticeID.value }
  let notice = {}
  let guidList = []

  const res: any = await getNoticeDetail(param)
  if (res.bizCode === 1 && res.data) {
    const item = res.data.noticeGroups.find((item) => item.root)
    notice = item.eventNotice ? { ...item.eventNotice } : {}
    planName.value = item?.name || ''
  }

  const res1: any = await getNoticeBriefInfo({
    ...param,
    gutype: 7,
  })

  if (res1.bizCode === 1 && res1.data) {
    let result = res1.data.guMap || []
    result = result.map((obj: any) => {
      let key = Object.keys(obj)[0]
      let value = `${obj[key]}`
      return { value: key, label: value }
    })
    result.unshift({ label: '全部节点', value: '-1' })
    guidList = result
  }

  planDetail.value = {
    guidList,
    planGroup: {
      aplan: notice,
      type: 2,
    },
    msgVersion: 1,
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
</style>
