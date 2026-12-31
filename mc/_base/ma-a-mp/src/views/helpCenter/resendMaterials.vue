<template>
  <el-container>
    <el-main>
      <el-form label-width="auto">
        <el-form-item> 自动化营销计划因故未触达消费者，如用户未收到券，可在该页面为用户补发营销资源。 </el-form-item>
        <el-form-item>
          <div class="step-container">STEP 1: 查找用户</div>
          <el-divider style="margin-top: -1px" />
        </el-form-item>
        <el-form-item label="选择用户：">
          <el-radio-group v-model="formHeader.type">
            <el-radio :value="1">用户ID</el-radio>
            <el-radio :value="2">手机号</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label=" ">
          <el-input
            v-model="formHeader.keyWords"
            clearable
            :placeholder="formHeader.type === 1 ? '请输入用户ID' : '请输入手机号'"
            style="width: 220px"
          /><el-button type="primary" @click="searchHandler('user')" style="margin-left: 15px">搜索</el-button>
        </el-form-item>
        <el-form-item :label="item.label" v-for="item in formHeader.userDataList" :key="item.ID">{{ item.value }}</el-form-item>
        <el-form-item>
          <div class="step-container">STEP 2: 推送营销资源</div>
          <el-divider style="margin-top: -1px" />
        </el-form-item>
        <el-form-item label="营销计划ID：">
          <el-input v-model="formHeader.planId" clearable placeholder="自动化营销计划ID" style="width: 220px" /><el-button
            type="primary"
            @click="searchHandler('marketing')"
            style="margin-left: 15px"
            >搜索</el-button
          >
        </el-form-item>
        <el-form-item label="营销节点：" v-if="formHeader.resourceList?.length > 1">
          <el-select v-model="formHeader.guid" placeholder="请选择" style="width: 220px">
            <el-option v-for="item in formHeader.guidList" :key="item.label" :label="item.label" :value="item.value" />
          </el-select>
        </el-form-item>
        <el-form-item v-for="item in formHeader.resourceList" :key="item.ID" :label="item.label">
          <el-button type="primary" v-if="item.button" round>{{ item.value }}</el-button>
          <div v-if="!item.button">{{ item.value }}</div>
        </el-form-item>
        <el-form-item v-if="checkPermission(15)" label=" ">
          <el-button type="primary" :disabled="isDisabled" @click="searchbtn">补发</el-button>
        </el-form-item>
      </el-form>
    </el-main>
  </el-container>
</template>
<script lang="ts" setup>
import { storeToRefs } from 'pinia'
import useGlobalStore from '@/stores/global'
const globalStore = useGlobalStore()
const { mallID } = storeToRefs(globalStore)

const route = useRoute()
const formHeader = reactive({
  type: 1,
  keyWords: '',
  planId: '',
  guid: '',
  userDataList: [] as any[],
  resourceList: [] as any[],
  guidList: [] as any[],
})
const uid = ref<any>(0)
const planInfo = ref<any>({})
const isDisabled = computed(() => {
  const { status, startTime, endTime } = planInfo.value
  let isValidTime = false
  let currentTime = Date.now()
  if (startTime && endTime) {
    isValidTime = currentTime >= new Date(startTime.replace(/-/g, '/')).getTime() && currentTime <= new Date(endTime.replace(/-/g, '/')).getTime()
  } else if (startTime) {
    isValidTime = currentTime >= new Date(startTime.replace(/-/g, '/')).getTime()
  }
  return !(uid.value && status == '启用' && isValidTime)
})

const searchHandler = async (type: string) => {
  if (type === 'user') {
    if (formHeader.keyWords === '') {
      ElMessage.error('查询值不能为空')
      return
    }
    const res: any = await getUserInforBaseonMobileOrUIDAPI({
      mallID: mallID.value,
      type: formHeader.type,
      keyWords: formHeader.keyWords,
    })
    if (res?.bizCode === 1) {
      const result = res.data
      uid.value = result.UID
      formHeader.userDataList = [
        {
          label: '用户ID：',
          value: result.UID,
        },
        {
          label: '会员卡号：',
          value: result.CardNo,
        },
        {
          label: '手机号码：',
          value: result.Mobile,
        },
        {
          label: '会员等级：',
          value: result.CardTitle,
        },
        {
          label: '开卡时间：',
          value: result.MallCardApplyTime,
        },
        {
          label: '姓名：',
          value: result.NickName,
        },
        {
          label: '性别：',
          value: { 1: '男', 2: '女' }[result.Gender],
        },
        {
          label: '状态：',
          value: '正常',
        },
      ]
    } else {
      uid.value = 0
      formHeader.userDataList = []
      ElMessage.error(res?.msg || '查询失败，请重试')
    }
  } else {
    if (formHeader.planId === '') {
      ElMessage.error('查询值不能为空')
      return
    }
    const res: any = await getMarketingInforBaseonMarketingIDAPI({ projectID: route.query.projectID, planID: formHeader.planId, guid: '' })
    if (res.bizCode === 1) {
      const result = res?.data
      planInfo.value = result
      formHeader.resourceList = [
        {
          label: '计划名称：',
          value: result.name,
          button: false,
        },
        {
          label: '营销对象：',
          value: result.targetType,
          button: true,
        },
        {
          label: '发放权益：',
          value: result.selectedResources,
          button: false,
        },
        {
          label: '推送消息：',
          value: result.sendMessage || '-',
          button: false,
        },
        {
          label: '有效期：',
          value: `${result.startTime} - ${result.endTime}`,
          button: false,
        },
        {
          label: '状态：',
          value: result.status,
          button: false,
        },
      ]
      getPlanBriefInfo()
    } else {
      planInfo.value = {}
      formHeader.resourceList = []
      formHeader.guid = ''
      formHeader.guidList = []
      ElMessage.error(res?.msg || '查询失败，请重试')
    }
  }
}

const searchbtn = async () => {
  if (isDisabled.value) return
  const param = {
    planID: formHeader.planId,
    guid: formHeader.guid,
    userID: uid.value,
  }
  const res: any = await marketingResourceReissue(param)
  if (res?.bizCode === 1) {
    ElMessage.success('补发成功')
  } else {
    ElMessage.error(res?.msg || '补发失败，请重试')
  }
}

const getPlanBriefInfo = async () => {
  const res: any = await getMarketingPlanGroupgetPlanBriefInfoList({
    categoryID: 0,
    guid: route.query.guid,
    logID: '',
    planID: formHeader.planId,
    projectID: route.query.projectID,
    updateType: '',
    gutype: 7,
  })
  if (res.bizCode === 1) {
    let result = res.data.guMap
    result = result.map((obj: any) => {
      let key = Object.keys(obj)[0]
      let value = `${obj[key]}  (${key})`
      return { value: key, label: value }
    })
    formHeader.guid = result[0].value
    formHeader.guidList = result
  }
}
</script>
<style lang="scss" scoped>
.step-container {
  display: inline-block;
  height: 30px;
  line-height: 30px;
  font-size: 14px;
  text-align: center;
  color: #333;
  font-weight: 400;
  padding-right: 30px;
  padding-left: 10px;
  background: url('@/assets/images/stepbg.png') no-repeat;
  background-size: 100% 100%;
}
</style>
