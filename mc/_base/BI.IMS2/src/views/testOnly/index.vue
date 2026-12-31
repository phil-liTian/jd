<template>
  <el-container>
    <el-main>
      <el-form label-width="auto">
        <el-form-item label="实时营销事件数据">
          <div>
            <div style="margin-bottom: 15px">
              <el-input type="textarea" v-model="crmEventData" rows="20" style="width: 1024px; max-width: 100%; margin-right: 10px"></el-input>
            </div>
            <div>
              <el-select v-model="selectedEvent" clearable filterable placeholder="请选择事件" style="width: 300px; margin-right: 10px">
                <el-option v-for="(item, index) in allEvents" :key="item.code" :label="item.name" :value="item.code" />
              </el-select>
              <el-button type="primary" @click="exeEvent">触发事件</el-button>
            </div>
          </div>
        </el-form-item>
        <el-form-item>
          <template #label>
            <span>
              定时/主动营销补发
              <el-tooltip content="请确认计划是否禁用/是否过期/是否立刻补发">
                <el-icon><QuestionFilled /></el-icon>
              </el-tooltip>
            </span>
          </template>
          <div>
            <div style="margin-bottom: 15px">
              <el-input v-model.number="planID" v-input.int rows="5" style="width: 320px; margin-right: 10px" placeholder="请输入planID" clearable></el-input>
              <el-button type="primary" @click="reissuePlan">补发定时/主动营销</el-button>
            </div>
          </div>
        </el-form-item>

        <el-form-item label="接口地址" style="margin-bottom: 15px">
          <el-input v-model="requestData.url" style="width: 500px" placeholder="请输入请求地址，例如：/api/ims/v3/home/getProjectList"></el-input>
        </el-form-item>
        <el-form-item label="请求数据" style="margin-bottom: 15px">
          <div>
            <el-input type="textarea" v-model="requestData.data" rows="20" style="width: 500px" placeholder="请输入请求数据"></el-input><br />
            <el-button type="primary" plain size="small" @click="handleFormat">格式化请求数据</el-button>
          </div>
          <div style="margin-left: 20px; margin-bottom: auto">
            <el-input type="textarea" v-model="requestData.result" rows="20" style="width: 500px" placeholder="接口请求结果"></el-input>
          </div>
        </el-form-item>
        <el-form-item label="请求方式" style="margin-bottom: 15px">
          <el-radio-group v-model="requestData.method">
            <el-radio label="POST" value="post"></el-radio>
            <el-radio label="GET" value="get"></el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label=" ">
          <el-button type="primary" @click="handleSearch" :loading="isLoading">{{ isLoading ? '请求中' : '发送请求' }}</el-button>
        </el-form-item>
      </el-form>

      <div class="pageManage" v-if="false">
        <template v-if="false">
          <br />
          <div v-if="testOnly == '99'">更新计划</div>
          <div v-if="testOnly == '99'" class="step-item">
            <div class="step-l">
              <textarea v-model="planJsonData" rows="5" style="width: 800px; height: 200px; margin-right: 10px"></textarea>
            </div>
            <el-button class="addBtn" type="primary" @click="updatePlanJsonData">更新计划</el-button>
          </div>
          <br />
          <div>更新计划</div>
          <div v-if="testOnly == '99'">isDelete：1|删除 0|不删除</div>
          <div v-if="testOnly == '99'">
            主动mplan.status：0 未提交 1 待发送 2 发送中 3 已发送 4 发送失败 5 发送失败可重新推送；自动aplan.status：1 启用 2 禁用
          </div>
          <div v-if="testOnly == '99'">aplan.sendTimeType：0|固定 1|相对</div>
          <div class="step-item">
            <span>planID</span> <el-input v-model="planID" placeholder="planID" style="width: 100px; margin-right: 5px" />
            <span>isDelete</span>
            <el-input v-model="isDelete" placeholder="isDelete 1|删除" style="width: 130px; margin-right: 5px" />
            <span v-if="testOnly == '99'">status</span>
            <el-input v-if="testOnly == '99'" v-model="status" placeholder="status" style="width: 100px; margin-right: 5px" />
            <span v-if="testOnly == '99'">sendTimeType</span>
            <el-input v-if="testOnly == '99'" v-model="sendTimeType" placeholder="aplan.sendTimeType" style="width: 160px; margin-right: 5px" />
            <el-button class="addBtn" type="primary" @click="updateMarketingPlan">更新计划</el-button>
          </div>
          <div>
            <el-button class="addBtn" type="primary" @click="getPlan">查询计划</el-button>
          </div>
          <div style="margin-top: 10px">
            <div style="width: 800px; height: 400px; overflow-y: auto; margin-right: 10px; border: 1px solid #ddd">
              <pre>{{ planInfo }}</pre>
            </div>
          </div>
          <br />
          <div>发布消息</div>
          <div class="step-item">
            <el-input v-model="exchange" placeholder="exchange" style="width: 200px; margin-right: 5px" />
            <el-input v-model="routingKey" placeholder="routingKey" style="width: 200px; margin-right: 5px" />
            <el-input v-model="jsondata" placeholder="jsondata" style="width: 400px; margin-right: 5px" />
            <el-button class="addBtn" type="primary" @click="pubMessage">发布消息</el-button>
          </div>
          <br />
          <div>新增事件</div>
          <div class="step-item">
            <el-input v-model="eventCode" placeholder="事件代码" style="width: 200px; margin-right: 5px" />
            <el-button class="addBtn" type="primary" @click="pubEvent">发布事件</el-button>
            <el-button class="addBtn" type="primary" @click="onLineEvent">上线事件</el-button>
          </div>
        </template>
      </div>
    </el-main>
  </el-container>
</template>

<script setup lang="ts">
import { sendRequest } from '@/api/testOnly'
import { QuestionFilled } from '@element-plus/icons-vue'

const route = useRoute()
const testOnly = route.query.testOnly || ''

let crmEventData = ref('')
let selectedEvent = ref('')
let exchange = ref('')
let routingKey = ref('')
let jsondata = ref('')
let eventCode = ref('')
const allEvents = ref([])
let planInfo = ref('')

let planID = ref('')
let projectID = ref(Number(route.query.projectID) || 0)
let status = ref(-1)
let isDelete = ref(-1)
let sendTimeType = ref(-1)
const planJsonData = ref(null)

const requestData = reactive({
  url: '',
  data: '',
  method: 'post',
  result: '',
})

const isLoading = ref(false)

const handleSearch = async () => {
  let queryData = {}
  if (requestData.url === '') {
    ElMessage.error('请输入接口地址')
    return
  }
  if (requestData.data === '') {
    queryData = {}
  } else {
    try {
      queryData = JSON.parse(requestData.data)
    } catch (e) {
      queryData = requestData.data
    }
  }
  requestData.result = ''
  isLoading.value = true
  try {
    const res: any = await sendRequest({ url: requestData.url, data: queryData })
    requestData.result = JSON.stringify(res, null, 4)
    // const res: any = await executeApi({
    //   url: requestData.url,
    //   method: requestData.method,
    //   data: queryData,
    // })
  } catch (e) {}
  isLoading.value = false
}

const handleFormat = () => {
  try {
    const d = JSON.stringify(JSON.parse(requestData.data), null, 4)
    requestData.data = d
  } catch (e) {
    if (requestData.data !== '') {
      ElMessage.error('请求数据格式错误')
    }
  }
}

//事件选项列表
const getEventsSelect = async () => {
  const res: any = await getMarketingEventData()
  if (res.bizCode === 1 && res.data) {
    var data = res.data.marketingEvents
    data.push({ code: 'ConsumeRefund', name: '会员消费退款' })
    allEvents.value = data
  }
}

//触发事件
const exeEvent = async () => {
  if (!selectedEvent.value) {
    ElMessage.error('请选择事件')
    return
  }
  let searchParam = {
    eventCode: selectedEvent.value,
    data: crmEventData.value,
  }
  const res: any = await exeCRMEvent(searchParam)
  if (res.bizCode === 1) {
    ElMessage.success('触发成功！')
  }
}
//发布消息
const pubMessage = async () => {
  let searchParam = {
    eventCode: '',
    exchange: exchange.value,
    routingKey: routingKey.value,
    data: jsondata.value,
  }
  const res: any = await exeCRMEvent(searchParam)
  if (res.bizCode === 1) {
    ElMessage.success('触发成功！')
  }
}
//发布事件
const pubEvent = async () => {
  let searchParam = {
    eventCode: eventCode.value,
    pub: 1,
  }
  const res: any = await exeCRMEvent(searchParam)
  if (res.bizCode === 1) {
    ElMessage.success('触发成功！')
  }
}
//上线事件
const onLineEvent = async () => {
  let searchParam = {
    eventCode: eventCode.value,
    pub: 2,
  }
  const res: any = await exeCRMEvent(searchParam)
  if (res.bizCode === 1) {
    ElMessage.success('触发成功！')
  }
}
//定时/主动营销补发
const reissuePlan = async () => {
  if (planID.value === '') {
    ElMessage.error('请输入planID')
    return
  }
  let searchParam = {
    planID: planID.value,
  }
  const res: any = await reissueTimingMarketing(searchParam)
  if (res.bizCode === 1) {
    ElMessage.success('触发成功！')
  } else {
    ElMessage.error('触发失败！')
  }
}
//更新计划
const updatePlanJsonData = () => {
  ElMessageBox.confirm('确定保存计划', '提示', {
    confirmButtonText: '保 存',
    cancelButtonText: '取 消',
    roundButton: true,
    type: 'warning',
  }).then(async () => {
    let searchParam = JSON.parse(planJsonData.value)
    const res: any = await updatePlanData(searchParam)
    if (res.bizCode === 1) {
      ElMessage.success('触发成功！')
    }
  })
}

const updateMarketingPlan = () => {
  ElMessageBox.confirm('确定保存计划', '提示', {
    confirmButtonText: '保 存',
    cancelButtonText: '取 消',
    roundButton: true,
    type: 'warning',
  }).then(async () => {
    let searchParam = {
      planID: planID.value,
      status: status.value,
      isDelete: isDelete.value,
      sendTimeType: sendTimeType.value,
    }
    const res: any = await updatePlan(searchParam)
    if (res.bizCode === 1) {
      ElMessage.success('触发成功！')
    }
  })
}
const getPlan = async () => {
  planInfo.value = ''
  let searchParam = {
    projectID: projectID.value,
    planID: planID.value,
  }
  const res: any = await getPlanGroupDetail(searchParam)
  if (res.bizCode === 1) {
    planInfo.value = JSON.stringify(res.data, null, 2)
  }
}

onMounted(() => {
  getEventsSelect()
})
</script>

<style lang="scss" scoped>
// 列表页面css
.pageManage {
  height: 100%;
  overflow: auto;
  > .addBtn {
    margin-bottom: 10px;
  }
  .page-table {
    margin-top: 10px;
  }
  .page-search {
    margin-bottom: 10px;
    display: flex;
    .search-l {
      flex: 1;
      display: flex;
      flex-wrap: wrap;
      align-items: center;
      label {
        font-size: 14px;
        color: var(--el-text-color-regular);
      }
      > .el-input {
        flex-shrink: 0;
        width: 150px;
        margin-right: 10px;
      }
      > .el-select {
        flex-shrink: 0;
        width: 150px;
        margin-right: 10px;
      }
      > .el-date-editor {
        flex-shrink: 0;
        width: 260px;
        margin-right: 10px;
        flex-grow: initial;
      }
    }
    .search-keyword {
      flex-shrink: 0;
      width: 180px;
    }
  }
}

.step-item {
  display: flex;
  margin-bottom: 10px;
  > label {
    flex-shrink: 0;
    width: 120px;
    text-align: right;
    font-size: 14px;
    color: var(--el-text-color-primary);
    margin-right: 20px;
    line-height: 32px;
    i {
      color: red;
      font-style: normal;
      margin-right: 3px;
    }
  }
  > .el-input {
    width: 300px;
  }
  > .el-date-editor {
    width: 220px;
  }
  .step-r {
    flex: 1;
    &.showqie {
      margin-left: 40px;
      .el-radio-group {
        margin-left: -40px;
      }
    }
    .el-radio-group {
      display: block;
      margin-bottom: 5px;
      i {
        font-size: 14px;
        color: var(--el-text-color-secondary);
      }
    }
  }
}
</style>
