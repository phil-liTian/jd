<template>
  <el-card style="margin: 0 12px">
    <h3>创建制卡单</h3>
    <el-divider />
    <el-form label-width="220px" ref="ruleFormRef" :disabled="pgtype === 'see' || (pgtype === 'edit' && [0,3].includes(formData.value?.cardGenerateStatus))" :model="formData" :rules="rules">
      <el-form-item>
        <el-text type="primary"> 友情提示：制卡单剩余可投放总额不等于资金账户余额，因为可能存在使用相同资金账户的其他制卡单待提交制卡 </el-text>
      </el-form-item>
      <el-form-item label="制卡单描述" prop="description">
        <el-input class="wd-320" v-model="formData.description" clearable :maxlength="10" placeholder="请输入制卡单描述" />
        <el-text type="info">不涉及C端展示，仅用于后台制卡单备注时使用</el-text>
      </el-form-item>
      <el-form-item label="资金池账户选择：" prop="rechargeAccountNo" required>
        <el-tree-select v-model="formData.rechargeAccountNo" :data="rechargeAccountList" :render-after-expand="false" style="width: 240px" />
        &ensp;&ensp;&ensp; 账户ID：{{ formData.rechargeAccountNo }}&ensp;&ensp;&ensp; &ensp;&ensp;&ensp; &ensp;&ensp;&ensp; 资金账户余额：{{ formData.accountCurrentBalance }}元&ensp;&ensp;&ensp;<el-button
          :disabled="pgtype === 'see'"
          type="primary"
          v-if="formData.rechargeAccountNo !== ''"
          link
          primary
          @click="checkAccountBalance"
          >查询</el-button
        >
      </el-form-item>
      <el-form-item v-if="pgtype !== 'see'" label="本资金账户剩余可投放总额:">{{ formData.moneyOverPool }}元</el-form-item>
      <template v-if="formData.rechargeAccountNo != ''">
        <el-form-item label="专用金面值：" required>
          <el-input-number style="width: 150px" controls-position="right" :precision="0" :min="1" v-model="formData.faceValue" clearable @change="inputFacevalueHandler" />&ensp;元 &ensp;&ensp;&ensp;制卡数量&ensp;&ensp;
          <el-input-number style="width: 150px" controls-position="right" :precision="0" :min="0" v-model="formData.count" clearable />&ensp;件 &ensp;&ensp;&ensp; 投放总额{{ formData.faceValue * formData.count }}元 &ensp;&ensp;&ensp;
        </el-form-item>
        <el-form-item v-if="pgtype !== 'see'" label="剩余可投放余额：" prop="moneyPool"> {{ overCanUse }}元 </el-form-item>
      </template>
      <el-form-item label="单人领取上限："> <el-input-number style="width: 150px" controls-position="right" :precision="0" v-model="formData.perUserLimit" clearable :min="1" />&ensp;份 &ensp;&ensp;&ensp;&ensp; </el-form-item>
      <el-form-item label="定向人群投放：" prop="putinForTarget">
        <el-switch v-model="formData.putinForTarget" />
        &ensp;&ensp;
        <el-text type="info">开启后仅限后台上传的投放名单中用户可领取专用金</el-text>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="handleBtns('save')">保 存</el-button>
        <el-button @click="handleBtns('cancel')">取消</el-button>
      </el-form-item>
    </el-form>
  </el-card>
</template>

<script lang="ts" setup>
const route = useRoute()
const router = useRouter()
const ruleFormRef = ref<FormInstance>()
const isDisabled = ref(false)
const tpid = ref(route.query.tpid)
const generateId = ref(route.query.gid || '')
const projectId = ref(route.query.mallID)
const groupId = ref(route.query.mgroupID || '')
const pgtype = ref(route.query.pgtype)
const formData = ref<any>({
  moneyActivateEndTime: '',
  description: '',
  rechargeId: '',
  perUserLimit: 1,
  putinForTarget: false,
  moneyPool: 0,
  moneyOverPool: 0,
  accountCurrentBalance: 0,
  hasSubmitCardGenerate: false,
  groupId: groupId.value,
  agreementId: '',
  count: 0,
  faceValue: 0,
  mallId: projectId.value,
  templateNo: tpid.value,
  rechargeAccountNo: '',
})

const rechargeAccountList = ref<any>([])
const rules = reactive<FormRules>({
  description: [{ required: true, message: '请输入制卡单描述', trigger: 'blur' }],
  rechargeId: [{ required: true, message: '请选择资金池账户', trigger: 'change' }],
})
const overCanUse = computed(() => {
  let overValue = formData.value.accountCurrentBalance - formData.value.faceValue * formData.value.count
  if (overValue < 0) {
    ElMessage.error('可投放余额不足')
    return 0
  }
  return overValue
})
const checkAccountBalance = async () => {
  const loading = ElLoading.service({
    lock: true,
    text: 'Loading',
    background: 'rgba(0, 0, 0, 0.7)',
  })
  if (isDisabled.value) {
    ElMessage.success('刷新成功')
    loading.close()
    return
  }
  // 禁用按钮
  isDisabled.value = true
  let allChildren = rechargeAccountList.value.flatMap((item: any) => item.children || [])
  let childObj = allChildren.find((child: any) => child.accountNo === formData.value.rechargeAccountNo)
  const res: any = await getConfigAccountBalaceAPI({ id: childObj?.id, mallId: projectId.value, groupId: groupId.value })
  if (res.bizCode === 1) {
    ElMessage.success('刷新成功')
    formData.value.accountCurrentBalance = res.data
  }
  loading.close()
  // 10秒后重新启用按钮
  setTimeout(() => {
    isDisabled.value = false
  }, 10000)
}

const inputFacevalueHandler = (e: any) => {
  moneyfacerepetHandler()
}
const moneyfacerepetHandler = () => {
  let nameMap = new Map()
  formData.value.moneyFaceValues.forEach((item: any, index: number) => {
    if (item.faceValue !== undefined) {
      if (nameMap.has(item.faceValue)) {
        nameMap.get(item.faceValue).push(index + 1)
      } else {
        nameMap.set(item.faceValue, [index + 1])
      }
    }
  })
}

watch(
  () => formData.value.rechargeAccountNo,
  (newValue) => {
    if (isNullOrEmpty(newValue)) return
    let allChildren = rechargeAccountList.value.flatMap((item: any) => item.children || [])
    let childObj = allChildren.find((child: any) => child.accountNo === newValue)
    formData.value.rechargeId = childObj?.id || ''
    formData.value.agreementId = childObj?.agreementId || ''
    // formData.value.moneyFaceValues = formData.value.moneyFaceValues || [{ faceValue: 0, count: 1, generateCount: 0 }]
    getAccountCurrentBalance()
  }
)
/**
 * 获取当前模板余额
 */
const getAccountCurrentBalance = async () => {
  const res: any = await alipaygetAccountCurrentBalanceAPI({
    accountId: formData.value.rechargeId,
    mallId: route.query.mallID,
    groupId: groupId.value,
    templateId: tpid.value,
    generateRecordId: 0,
  })
  if (res?.bizCode === 1) {
    formData.value.accountCurrentBalance = res.data?.accountCurrentBalance
    formData.value.moneyOverPool = res.data?.moneyOverPool
  }
}
const handleBtns = async (type: any) => {
  if (type === 'cancel') {
    router.back()
  } else if (type === 'save') {
    if (!ruleFormRef.value) return
    const loadingObj = ElLoading.service({
      lock: true,
      text: 'Loading',
      background: 'rgba(0, 0, 0, 0.7)',
    })
    await ruleFormRef.value.validate((valid: any, fields: any) => {
      if (valid) {
        ElMessageBox({
          title: '确认',
          message: '确认此操作？',
          showCancelButton: true,
          confirmButtonText: '确定',
          cancelButtonText: '取消',
        }).then(async(Action: any) => {
          if (Action === 'confirm') {
            const res: any = await createCardGenerateAPI(formData.value)
            if (res.bizCode === 1) {
              ElMessage.success(pgtype.value==='edit'?'编辑成功':'创建成功')
              router.back()
            }
          }
        })
      } else {
        ElMessage.error('输入字段有误，请修改后重新提交')
      }
      loadingObj?.close()
    })
  }
}
onMounted(() => {
  if (!isNullOrEmpty(generateId.value)) {
    getGeneralDetail()
  } else {
    getAuthorizedList()
  }
})
const getGeneralDetail = async () => {
  const res: any = await alipayFundTemplateGetGenerateCardAPI({ mallid: projectId.value, groupId: groupId.value, id: generateId.value })
  if (res.bizCode === 1) {
    formData.value = { ...formData.value, ...res.data }
  }
  getAuthorizedList()
}
const getAuthorizedList = async () => {
  const res: any = await alipayGetAuthorizedListAPI({ mallId: projectId.value, groupId: groupId.value })
  if (res.bizCode === 1 && res.data?.length) {
    const arr: any = []
    await Promise.all(res.data.map((item: any) => getAccountList(item, arr)))
    rechargeAccountList.value = arr
    formData.value.rechargeAccountNo = formData.value.accountNo
  }
}
// 获取商户账号
const getAccountList = async (item: any, arr: any) => {
  const res: any = await getConfigRechargeAccountAPI({ agreementId: item.agreementId, mallId: projectId.value, groupId: groupId.value })
  if (res.bizCode == 1) {
    res.data
    arr.push({
      ...item,
      label: item.signName,
      value: item.agreementId,
      children: res.data.map((items: any) => {
        return { label: items.accountName, value: items.accountNo, ...items, agreementId: item.agreementId }
      }),
    })
  }
}
// const filterMethod = (value:any)=>{
//   console.log(value,data,'filterMethod')
// }
// 其他需要的方法和计算属性
</script>

<style lang="scss" scoped></style>
