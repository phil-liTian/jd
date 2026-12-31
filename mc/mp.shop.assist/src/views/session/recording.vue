<!--会话记录-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar" v-if="!isAssistantFrame">
        <h1>{{ $route.meta.title }}</h1>
      </div>

      <!--搜索条-->
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="sessionForm" label-width="170px" size="large">
          <el-row :gutter="24" v-if="!isAssistantFrame">
            <el-col :span="8">
              <el-form-item label="应用场景：" prop="useview">
                <el-select v-model="sessionForm.scene" class="wd-320" style="max-width: 100%" placeholder="请选择应用类型">
                  <el-option v-for="(item, index) in optionsScene" :key="item.id" :value="item.id" :label="item.name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="会话ID：" prop="sessionId">
                <el-input class="wd-320" v-model="sessionForm.sessionId" clearable placeholder="请输入会话组ID" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="是否客服接入：" prop="useview">
                <el-select v-model="sessionForm.chatWithKf" class="wd-320" style="max-width: 100%" placeholder="全部" clearable>
                  <el-option :value="true" label="是"></el-option>
                  <el-option :value="false" label="否"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8" v-if="!isAssistantFrame">
              <el-form-item label="坐席名称：" prop="kfId">
                <el-select class="wd-320" v-model="sessionForm.kfId" clearable filterable placeholder="请选择">
                  <el-option v-for="(item, index) in optionsReception" :key="item.id" :value="item.id" :label="item.name"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="isAssistantFrame ? 12 : 8">
              <el-form-item label="用户ID：" prop="userId">
                <el-input class="wd-320" v-model="sessionForm.userId" clearable placeholder="请输入用户ID" />
              </el-form-item>
            </el-col>
            <el-col :span="isAssistantFrame ? 12 : 8">
              <el-form-item label="会员卡号：" prop="memberCardNo">
                <el-input class="wd-320" v-model="sessionForm.memberCardNo" clearable placeholder="请输入会员ID" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="isAssistantFrame ? 12 : 8">
              <el-form-item label="手机号：" prop="mobile">
                <el-input class="wd-320" v-model="sessionForm.mobile" clearable placeholder="手机号" />
              </el-form-item>
            </el-col>
            <el-col :span="8"  v-if="!isAssistantFrame" >
              <el-form-item label="会话时段：">
                <el-date-picker  class="wd-100" v-model="addTimeValue" type="daterange" range-separator="-" start-placeholder="开始时间" end-placeholder="结束时间" />
              </el-form-item>
            </el-col>
            <!-- <el-col :span="8">
              <el-form-item label="关键词：" prop="keywords">
                <el-input class="wd-320" v-model="sessionForm.keywords" clearable placeholder="会话关键字" />
              </el-form-item>
            </el-col> -->
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" @click="submitForm" :icon="Search">查询</el-button>
            <el-button v-if="!isAssistantFrame" size="default" plain type="default" @click="resetForm(searchFormRef)">重置</el-button>
            <el-button v-if="!isAssistantFrame" size="default" plain type="default" @click="exportData">导出记录</el-button>
          </el-form-item>
        </el-form>
      </div>

      <!--会话内容-->
      <component ref="childRef" :is="renderDynamicComponent" :sessionForm="sessionForm" />
    </div>
  </div>
</template>
<script lang="ts" setup>
import { useRouter, useRoute } from 'vue-router'
import { onMounted, ref, reactive } from 'vue'
import { Search } from '@element-plus/icons-vue'
import cardlist from './components/cardlist.vue'
import { dayjs } from 'element-plus'
import configs from '@/utils/config'
const route = useRoute()
const mallID = ref(route.query.mallID || '0')
const searchFormRef = ref<FormInstance>()
// 渲染的动态组件
const renderDynamicComponent = shallowRef(cardlist) as Ref<any>
const childRef = ref<any>()
const sessionForm = ref({
  kfId: '',
  userId: '',
  memberCardNo: '',
  scene: 1,
  mallId: mallID.value,
  beginTime: '',
  endTime: '',
  keywords: '',
  mobile: '',
  chatWithKf: '',
  sessionId: null,
})

const optionsReception = ref([])
const isAssistantFrame = computed(() => window.isAssistantFrame)
const optionsScene = reactive([
  {
    id: 1,
    name: '消费助手',
  },
  {
    id: 2,
    name: '客服助手',
  },
])

const addTimeValue: any = computed({
  get() {
    if (sessionForm.value.beginTime && sessionForm.value.endTime) {
      return [sessionForm.value.beginTime, sessionForm.value.endTime]
    } else {
      return []
    }
  },
  set(value: any) {
    if (value?.length) {
      sessionForm.value.beginTime = dayjs(value[0]).format('YYYY-MM-DD 00:00:00')
      sessionForm.value.endTime = dayjs(value[1]).format('YYYY-MM-DD 23:59:59')
    } else {
      sessionForm.value.beginTime = ''
      sessionForm.value.endTime = ''
    }
  },
})

// 获取时间范围
const getPreMonthDay = () => {
  const currentDate = dayjs().format('YYYY-MM-DD 23:59:59')
  const oneMonthAgoDate = dayjs().subtract(1, 'month').add(1, 'day').format('YYYY-MM-DD 00:00:00')
  sessionForm.value.addTimeValue = [oneMonthAgoDate, currentDate]
  sessionForm.value.beginTime = oneMonthAgoDate
  sessionForm.value.endTime = currentDate
}

//监听场景值
watch(
  () => sessionForm.value.scene,
  async (value) => {
    await nextTick()
    sessionForm.value.kfId = ''
    getUserListByMid()
  },
  {
    immediate: true,
    deep: true,
  }
)

//获取关联账号/接待员
const getUserListByMid = async () => {
  const res: any = await getSeatListApi({
    mallId: mallID.value,
    scene: sessionForm.value.scene,
    pageIndex: 1,
    pageSize: 5000,
  })
  if (res.bizCode === 1) {
    const result = res?.data ? res.data.data : []
    optionsReception.value = result
  }
}

//查询
const submitForm = () => {
  childRef.value.getCustomerList(true)
}

const exportData = async () => {
  const postData = {
    beginTime: sessionForm.value.beginTime,
    endTime: sessionForm.value.endTime,
    mallCardNo: sessionForm.value.memberCardNo,
    mobile: sessionForm.value.mobile,
    scene: sessionForm.value.scene,
    sessionId: sessionForm.value.sessionId || null,
    userId: sessionForm.value.userId,
    mallId: mallID.value,
  }
  const res: any = await exportSessionList(postData)
  if (res) {
    ElMessageBox.confirm('任务生成成功, 是否前往下载中心?', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'success',
    }).then(
      () => {
        let url = `${configs.baseUrl}/a/home/export/list`
        if (mallID.value) {
          url = `${configs.baseUrl}/a/home/export/mlist?mallID=${mallID.value}&groupID=6`
        }
        window.open(url)
      },
      () => {}
    )
  }
}

// 重置
const resetForm = (formEl: any) => {
  if (!formEl) return
  formEl.resetFields()
  getPreMonthDay()
  childRef.value.getCustomerList(true)
}

window.addEventListener('message', (e) => {
  if (e.origin === 'https://f.mp-t.mallcoo.cn:8083') {
    const { type, userId } = e.data
    if ( type === 'changeUser' ) {
      sessionForm.value.userId = userId
      submitForm()
    }
  }
})

onMounted(() => {
  getUserListByMid()
  getPreMonthDay()
  childRef.value.getCustomerList(true)
})
</script>
<style lang="scss" scoped>
.el-input,
.el-select,
.el-date-editor.el-input,
.el-date-editor.el-input__inner {
  width: 100% !important;
}
</style>
