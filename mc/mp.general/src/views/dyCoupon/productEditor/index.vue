<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-operation-box">
        <el-form ref="formDataRef" :model="formData" :rules="formDataRules" label-width="160px" size="large">
          <h4>基本信息：</h4>
          <el-form-item label="商品 ID：" prop="id">
            <el-input style="width: 30%" maxlength="40" show-word-limit v-model.trim="formData.id" clearable placeholder="按规则自动生成" :disabled="true"> </el-input>
          </el-form-item>
          <el-form-item label="商品名称：" prop="name">
            <el-input style="width: 30%" maxlength="40" show-word-limit v-model.trim="formData.name" clearable placeholder="40个字以内"> </el-input>
          </el-form-item>
          <h4>商场配置：</h4>
          <el-form-item label="可核销项目：" prop="mallId">
            <el-select style="width: 30%" v-model="formData.mallId" clearable filterable :reserve-keyword="false" placeholder="请选择可核销商场" @change="handleMallSelect" :disabled="activeID !== '' && formData.dyOnlineStatus != 99">
              <el-option v-for="(item, index) in mallIDList" :key="index" :label="item.name" :value="item.id" />
            </el-select>
          </el-form-item>
          <el-form-item label="抖音商家ID：" prop="dyAccountId">
            <div style="width: 30%">
              <el-input show-word-limit v-model.trim="formData.dyAccountId" clearable placeholder="抖音商家ID" :disabled="activeID !== ''"> </el-input>
            </div>
          </el-form-item>
          <el-form-item label="抖音门店ID：" prop="dyMdId">
            <div style="width: 30%">
              <el-input show-word-limit v-model.trim="formData.dyMdId" clearable placeholder="抖音门店ID" :disabled="activeID !== ''"> </el-input>
              <div class="el-form-item--help">该商场在抖音来客侧的抖音门店的ID</div>
            </div>
          </el-form-item>
          <el-form-item label="核销方：" prop="verification">
            <el-radio-group v-model="formData.verification">
              <div>
                <el-radio :value="2">商场核销</el-radio>
                <div>
                  <el-radio :value="3">商户核销</el-radio><span class="el-form-item-blue" @click="handleChooseShops">已选择{{ shopchooseDialog.shopData?.length }}家商户,点击修改</span>
                </div>
              </div>
            </el-radio-group>
          </el-form-item>
          <el-form-item label="结算价：" prop="settlePrice">
            <div style="width: 30%">
              <el-input type="number" show-word-limit v-model.trim="formData.settlePrice" clearable placeholder="结算价" @change="handleBlur"> </el-input>
              <div class="el-form-item--help">向核销方结算时的金额。不填则不展示</div>
            </div>
          </el-form-item>
          <el-form-item label="备注信息：" prop="desc">
            <div style="width: 30%">
              <el-col>
                <el-input rows="10" v-model="formData.desc" maxlength="50" show-word-limit type="textarea" placeholder="请输入备注信息" />
              </el-col>
              <div class="el-form-item--help">核销确认时会展示,券详情也会展示,不超过50字。不填则不展示</div>
            </div>
          </el-form-item>
          <el-form-item>
            <el-button size="default" type="primary" style="margin-right: 15px" @click="submitForm(formDataRef)">保存</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
    <el-dialog title="选择商户" v-model="showShopDialog" width="1200px">
      <iframe id="iframeID" style="width: 100%; min-height: 500px; border: 0 none; overflow-y: auto" :src="iframeURL" :key="formData.mallId" @load="loadHandle"></iframe>
    </el-dialog>
  </div>
</template>
<script lang="ts" setup>
const route = useRoute()
const use_Router = useRouter()
const formDataRef = ref<FormInstance>()
const activeID = ref(route.query.id || '') //编辑 时候有id，新增无
const showShopDialog = ref(false)
const shopchooseDialog = ref<any>({
  shopData: [],
})
const iframeURL = computed(() => {
  return `${config.local}/a/commpage/shop?mallId=${formData.value.mallId}&status=1&lng=${shopchooseDialog.value.shopData?.length}`
})
const formData = ref<any>({
  dyMdId: '',
  dyAccountId: '',
  mallId: '',
  mallName: '',
  verification: 2,
  desc: '',
  joinShops: [],
  settlePrice: '',
  productId: '',
  name: '',
})
function handleBlur(value: any) {
  if (Number(value) < 0) {
    formData.value.settlePrice = 0
  }
}
const formDataRules = reactive<FormRules>({
  nmae: [{ required: true, message: '请输入商品名称', trigger: 'blur' }],
  dyAccountId: [{ required: true, message: '请输入商家ID', trigger: 'blur' }],
  mallId: [{ required: true, message: '请选择可核销商场', trigger: 'change' }],
  dyMdId: [{ required: true, message: '请输入门店ID', trigger: 'blur' }],
  verification: [{ required: true, message: '请选择核销方', trigger: 'change' }],
})
const submitForm = useDebounce(async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      submitFormData()
    } else {
      console.log('error submit!', fields)
    }
  })
})
function handleMallSelect(e: any) {
  mallIDList.value.forEach((item: any) => {
    if (item.id == e) {
      formData.value.mallName = item?.name
    }
  })
  //选中项目后获取抖音门店id 商家id
  getDyInfoByMallID(e)
}
async function submitFormData() {
  if (shopchooseDialog.value.shopData?.length < 1 && formData.value.verification == 3) {
    ElMessage({
      message: '请至少选择一个商户',
      type: 'error',
    })
    return
  }
  formData.value.joinShops = shopchooseDialog.value.shopData?.map((item: any) => {
    return { shopId: item.ID, shopName: item.Name }
  })
  if (formData.value.verification == 2) {
    formData.value.joinShops = []
  }
  const res: any = await adddySKUAPI({
    id: activeID.value === '' ? '' : activeID.value,
    ...formData.value,
  })
  if (res.bizCode === 1) {
    ElMessage({
      message: '保存成功',
      type: 'success',
    })
    // 返回列表
    goBack()
  } else {
    ElMessage({
      message: res?.msg || '保存失败，请重试！',
      type: 'error',
    })
  }
}
const goBack = () => {
  use_Router.push({
    name: `dyCoupon-productList`,
    query: {},
  })
}
onMounted(() => {
  getMallList()
  if (activeID.value !== '') {
    getSKUDetail()
  }
})
const mallIDList: any = ref([])
async function getMallList() {
  let res: any = await getMallListAPI({})
  if (res?.bizCode === 1 && res?.data) {
    mallIDList.value = res.data
  }
}
async function getSKUDetail() {
  let res: any = await getdySKUDetailsAPI({ id: activeID.value })
  if (res?.bizCode === 1 && res?.data) {
    res.data.settlePrice = res.data.settlePrice > 0 ? res.data.settlePrice : ''
    formData.value = res.data
    shopchooseDialog.value.shopData = res.data.joinShops?.map((item: any) => {
      return { ID: item.shopId, Name: item.shopName }
    })
    handleMallSelect(res.data.mallId)
    //根据商场id 获取门店id商家id
    getDyInfoByMallID(res.data.mallId)
  }
}
async function getDyInfoByMallID(id: any) {
  const res: any = await getDyInfoByMallIDAPI({ mallId: id })
  if (res?.bizCode === 1 && res?.data) {
    formData.value.dyAccountId = res.data.dyAccountId
    formData.value.dyMdId = res.data.dyMdId
  } else {
    formData.value.dyAccountId = ''
    formData.value.dyMdId = ''
  }
}
function handleChooseShops() {
  if (formData.value.mallId == '') {
    ElMessage({
      message: '请先选择商场',
      type: 'error',
    })
    return
  }
  showShopDialog.value = true
}
function loadHandle() {
  const _iframe = document.getElementById('iframeID')?.contentWindow
  const postData = JSON.parse(
    JSON.stringify({
      type: 'mp-pagemessage',
      fromSource: {
        searchData: shopchooseDialog.value.shopData?.map((item: any) => item.ID),
      },
    })
  )
  // 附初始值
  _iframe.postMessage(postData, '*')

  // 监听选中值
  window.addEventListener('message', (e) => {
    const { type, fromSource } = e.data
    if (type == 'mp-shopinfomessage') {
      shopchooseDialog.value.shopData = fromSource
      showShopDialog.value = false
    }
  })
}
</script>
<style lang="scss">
.el-form-item-blue {
  color: #3d95e1;
  font-size: 14px;
  cursor: pointer;
}
</style>
