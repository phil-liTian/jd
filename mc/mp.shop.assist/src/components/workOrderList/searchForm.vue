<template>
  <el-form v-model="form" :label-width="form.pageType==='chat'?'100px':'190px'">
    <template v-if="form.pageType !== 'chat'">
      <template v-if="isAssistantFrame">
        <el-row :gutter="24">
          <el-col :span="8"><el-form-item label="单号：" label-width="100px"><el-input v-model="form.workOrderId"
                placeholder="请输入工单编号" /></el-form-item></el-col>
          <el-col :span="8">
            <el-form-item label="问题类型：" label-width="100px">
              <el-select v-model="form.complaintType" placeholder="请选择" class="wd-400" clearable>
                <el-option v-for="item in questionTypeList" :key="item.customerComplainConfigId"
                  :label="item.customerComplaintType" :value="item.customerComplainConfigId" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8"><el-form-item label="工单进度：" label-width="100px"><el-select v-model="form.workOrderStatus" clearable>
                <el-option v-for="item in workOrderStatusArray" :key="item.value" :label="item.label"
                  :value="item.value"></el-option>
              </el-select> </el-form-item></el-col>
        </el-row>
        <el-row>
          <el-col :span="8"><el-form-item label="用户手机号：" label-width="100px"> <el-input v-model="form.userPhone"
            placeholder="请输入用户手机号" /></el-form-item></el-col>
        </el-row>
      </template>
      <template v-else>
        <el-row :gutter="24">
          <el-col :span="8"><el-form-item label="工单编号："><el-input v-model="form.workOrderId"
                placeholder="请输入工单编号" /></el-form-item></el-col>
          <el-col :span="8"><el-form-item label="状态："><el-select v-model="form.workOrderStatus" clearable>
                <el-option v-for="item in workOrderStatusArray" :key="item.value" :label="item.label"
                  :value="item.value"></el-option>
              </el-select> </el-form-item></el-col>
          <el-col :span="8"><el-form-item label="来源业务：">
              <el-select v-model="form.sourceBusiness" clearable>
                <el-option v-for="item in sourceBusinessArray" :key="item.value" :label="item.label"
                  :value="item.value"></el-option>
              </el-select> </el-form-item></el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="工单创建时间：">
              <el-date-picker v-model="createTimeRange" type="daterange" range-separator="至" start-placeholder="开始时间"
                end-placeholder="结束时间" value-format="YYYY-MM-DD HH:mm:ss"
                :default-time="[new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)]"
                @change="handleCreateTimeChange" />
            </el-form-item>
          </el-col>
          <el-col :span="8"><el-form-item label="用户称呼："> <el-input v-model="form.userTitle"
                placeholder="请输入用户称呼" /></el-form-item></el-col>
          <el-col :span="8"><el-form-item label="用户联系电话："> <el-input v-model="form.contactMobile"
                placeholder="请输入用户联系电话" /></el-form-item></el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8"><el-form-item label="用户联系邮箱："><el-input v-model="form.userEmail" placeholder="请输入用户联系邮箱" />
            </el-form-item></el-col>
          <el-col :span="8">
            <el-form-item label="问题类型：">
              <el-select v-model="form.complaintType" placeholder="请选择" class="wd-400" clearable>
                <el-option v-for="item in questionTypeList" :key="item.customerComplainConfigId"
                  :label="item.customerComplaintType" :value="item.customerComplainConfigId" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8"><el-form-item label="紧急程度：">
              <el-select v-model="form.urgencyLevel" clearable>
                <el-option v-for="item in urgencyLevelArray" :key="item.value" :label="item.label"
                  :value="item.value"></el-option>
              </el-select> </el-form-item></el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8"><el-form-item label="用户问题描述关键词："> <el-input v-model="form.description"
                placeholder="请输入用户问题描述关键词" /> </el-form-item></el-col>
          <el-col :span="8"><el-form-item label="用户接受反馈方式："><el-select v-model="form.supportFeedbackChannels" clearable>
                <el-option v-for="item in supportFeedbackChannelsArray" :key="item.value" :label="item.label"
                  :value="item.value"></el-option>
              </el-select> </el-form-item></el-col>
        </el-row>
      </template>
      
      <div v-if="showMoreForm">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="当前处理人：">
              <el-select v-model="form.currentHandleId" clearable filterable placeholder="请选择当前处理人"
                :remote-method="remoteMethod">
                <el-option v-for="item in userListData" :key="item.id" :label="item.displayName" :value="item.id" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="实际反馈处理时间：">
              <el-date-picker v-model="userFeedBackTimeRange" type="daterange" range-separator="至"
                start-placeholder="开始时间" end-placeholder="结束时间" value-format="YYYY-MM-DD HH:mm:ss"
                :default-time="[new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 1, 1, 23, 59, 59)]"
                @change="handleUserFeedBackTimeChange" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="反馈最终处理人：">
              <el-select v-model="form.actualFeedBackId" clearable filterable placeholder="请选择反馈最终处理人"
                :remote-method="remoteMethod">
                <el-option v-for="item in userListData" :key="item.id" :label="item.displayName" :value="item.id" />
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8"><el-form-item label="处理结果描述关键词："><el-input v-model="form.handleResultKeyWord"
                placeholder="请输入处理结果描述关键词" /> </el-form-item></el-col>
          <el-col :span="8"><el-form-item label="实际反馈方式："><el-select v-model="form.actualFeedbackChannel" clearable>
                <el-option v-for="item in actualFeedbackChannelArray" :key="item.value" :label="item.label"
                  :value="item.value"></el-option>
              </el-select> </el-form-item></el-col>
          <el-col :span="8"><el-form-item label="游客ID："> <el-input v-model="form.uuid"
                placeholder="请输入游客ID" /></el-form-item></el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8"><el-form-item label="用户ID："><el-input v-model="form.userId" placeholder="请输入用户ID" />
            </el-form-item></el-col>
          <el-col :span="8"><el-form-item label="用户昵称："><el-input v-model="form.userNickName" placeholder="请输入用户昵称" />
            </el-form-item></el-col>
          <el-col :span="8"><el-form-item label="用户手机号："> <el-input v-model="form.userPhone"
                placeholder="请输入用户手机号" /></el-form-item></el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="会员等级：">
              <el-select v-model="form.membershipCardLevel" filterable placeholder="请选择会员等级">
                <el-option v-for="item in cardLevel" :key="item" :label="item" :value="item" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8"><el-form-item label="会员卡号："> <el-input v-model="form.membershipCardNo"
                placeholder="请输入会员卡号" /></el-form-item></el-col>
          <el-col :span="8"><el-form-item label="工单创建人：">
              <el-select v-model="form.workOrderCreateId" clearable filterable placeholder="请输入工单创建人"
                :remote-method="remoteMethod">
                <el-option v-for="item in userListData" :key="item.id" :label="item.displayName" :value="item.id" />
              </el-select>
            </el-form-item></el-col>
        </el-row>
      </div>
      <div class="btn" v-if="!isAssistantFrame">
        <el-button v-if="!showMoreForm" @click="showMoreForm = true"><el-icon>
            <ArrowDownBold />
          </el-icon>更多高级查询条件</el-button>
        <el-button v-if="showMoreForm" @click="showMoreForm = false">
          <el-icon>
            <ArrowUpBold />
          </el-icon>收起
        </el-button>
      </div>
    </template>
    <template v-else>
      <el-row :gutter="24">
        <el-col :span="12"><el-form-item label="工单编号："><el-input v-model="form.workOrderId"
              placeholder="请输入工单编号" /></el-form-item></el-col>
        <el-col :span="12"><el-form-item label="状态："><el-select v-model="form.workOrderStatus" clearable>
              <el-option v-for="item in workOrderStatusArray" :key="item.value" :label="item.label"
                :value="item.value"></el-option>
            </el-select> </el-form-item></el-col>
        <el-col :span="12">
          <el-form-item label="问题类型：">
            <el-select v-model="form.complaintType" placeholder="请选择" class="wd-400" clearable>
              <el-option v-for="item in questionTypeList" :key="item.customerComplainConfigId"
                :label="item.customerComplaintType" :value="item.customerComplainConfigId" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="12"><el-form-item label="用户手机号："> <el-input v-model="form.userPhone"
              placeholder="请输入用户手机号" /></el-form-item></el-col>
      </el-row>
    </template>
    <div>
      <el-form-item label="">
        <el-button type="primary" plain @click="search" icon="Search">查询</el-button>
        <el-button v-if="form.pageType !== 'chat' && !isAssistantFrame" @click="reset">重置</el-button>
      </el-form-item>
    </div>
    <el-divider></el-divider>
  </el-form>
</template>
<script setup lang="ts">
import { workOrderStatusArray, sourceBusinessArray, supportFeedbackChannelsArray, actualFeedbackChannelArray, urgencyLevelArray } from './data'
const $route = useRoute()
interface FormData {
  time: string;
  workOrderId?: string;
  workOrderStatus?: string;
  sourceBusiness?: string;
  createStartTime?: string;
  createEndTime?: string;
  userTitle?: string;
  contactMobile?: string;
  userPhone?: string;
  userEmail?: string;
  complaintType?: string;
  urgencyLevel?: string;
  description?: string;
  supportFeedbackChannels?: string;
  currentHandleId?: string | number;
  actualFeedBackStartTime?: string;
  actualFeedBackEndTime?: string;
  actualFeedBackId?: string | number;
  handleResultKeyWord?: string;
  actualFeedbackChannel?: string;
  uuid?: string;
  userId?: string;
  userNickName?: string;
  membershipCardLevel?: string;
  membershipCardNo?: string;
  workOrderCreateId?: string | number;
  pageType: string,
}

const emit = defineEmits<{
  (e: 'search'): void;
}>();

const form = defineModel<FormData>({ required: true });

const showMoreForm = ref(false);
const createTimeRange = ref<[string, string] | undefined>(undefined);
const userFeedBackTimeRange = ref<[string, string] | undefined>(undefined);
const cardLevel = ref<string[]>([])
  const isAssistantFrame = computed(() => window.isAssistantFrame)

const search = () => {
  emit('search');
};

const reset = () => {
  Object.keys(form.value).forEach(key => {
    if (key === 'createStartTime' || key === 'createEndTime' || key === 'actualFeedBackStartTime' || key === 'actualFeedBackEndTime') {
      form.value[key as keyof FormData] = undefined;
    } else {
      (form.value[key as keyof FormData] as any) = '';
    }
  });
  createTimeRange.value = null;
  userFeedBackTimeRange.value = null;
  emit('search');
};

const handleUserFeedBackTimeChange = (value: [string, string] | undefined) => {
  if (value) {
    form.value.actualFeedBackStartTime = value[0];
    form.value.actualFeedBackEndTime = value[1];
  } else {
    form.value.actualFeedBackStartTime = undefined;
    form.value.actualFeedBackEndTime = undefined;
  }
};

const handleCreateTimeChange = (value: [string, string] | undefined) => {
  if (value) {
    form.value.createStartTime = value[0];
    form.value.createEndTime = value[1];
  } else {
    form.value.createStartTime = undefined;
    form.value.createEndTime = undefined;
  }
};

// 获取客服列表
const userListData = ref<UserData[]>([])
const allUserList = ref<UserData[]>([])
const loading = ref(false)
const questionTypeList = ref<Array<{ customerComplainConfigId: string | number; customerComplaintType: string }>>([])

const getquestionTypeData = async () => {
  try {
    const resData = await getCustomerComplaintApi({ mallId: $route.query.mallID })
    if (resData.bizCode === 1) {
      const result = resData?.data ? resData.data : {}
      questionTypeList.value = result
    } else {
      throw new Error('Invalid response data')
    }
  } catch (error) {
    console.error('获取问题类型数据失败:', error)
  }
}

//获取会员等级
const getcardlevels = async () => {
  try {
    const resData = await getCardLevelApi({ mallId: $route.query.mallID })
    if (resData.bizCode === 1) {
      const result = resData?.data ? resData.data : {}
      cardLevel.value = result
    } else {
      throw new Error('Invalid response data')
    }
  } catch (error) {
    console.error('获取会员等级数据失败:', error)
  }
}

// 远程搜索方法
const remoteMethod = (query: string) => {
  if (query) {
    loading.value = true
    setTimeout(() => {
      loading.value = false
      userListData.value = allUserList.value.filter(item => {
        return item.userName.toLowerCase().includes(query.toLowerCase())
      })
    }, 200)
  } else {
    userListData.value = allUserList.value
  }
}

interface UserData {
  id: string | number;
  displayName: string;
  userName: string;
}

const getUserListByMid = async () => {
  loading.value = true
  try {
    const resData = await getUserListByMidApi({
      mallId: $route.query.mallID,
    })
    if (resData.bizCode === 1) {
      const result = resData?.data ? resData.data : {}
      userListData.value = result.map(item => ({
        id: item.id,
        displayName: item.displayName,
        userName: item.userName
      }))
      allUserList.value = [...userListData.value]
    } else {
      throw new Error('Invalid response data')
    }
  } catch (error) {
    console.error('获取客服列表失败:', error)
    ElMessage.error('获取客服列表失败，请刷新页面重试')
    userListData.value = []
    allUserList.value = []
  } finally {
    loading.value = false
  }
}

// 在组件挂载时获取客服列表
onMounted(() => {
  getUserListByMid()
  getquestionTypeData()
  getcardlevels()
})

// 在组件挂载后添加日志
console.log('组件定义完成')
</script>
<style lang="scss" scoped>
.btn {
  display: flex;
  justify-content: center;
}
</style>
