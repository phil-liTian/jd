<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-operation-box">
        <el-form ref="formDataRef" :model="formData" :rules="formDataRules" label-width="160px" size="large">
          <h4>基础配置：</h4>
          <el-form-item label="SKU ID：" prop="jdSkuId">
            <el-input style="width: 30%" maxlength="20" show-word-limit v-model.trim="formData.jdSkuId" clearable placeholder="20个字以内">
              <template #append> <el-button :icon="Search" @click="handleSearchSKUID" /> </template
            ></el-input>
          </el-form-item>
          <template v-for="item in SKUIDArr" :key="item.id">
            <el-form-item :label="`${item.label}:`" :prop="item.prop">{{ item.value }}</el-form-item>
          </template>
          <h4>商场配置：</h4>
          <el-form-item label="可核销商场：" prop="mallId">
            <el-select style="width: 30%" v-model="formData.mallId" clearable filterable :reserve-keyword="false" placeholder="请选择可核销商场" @change="handleMallSelect" :disabled="sendOrder && activeID != ''">
              <el-option v-for="(item, index) in mallIDList" :key="index" :label="item.nameN" :value="item.id" />
            </el-select>
          </el-form-item>
          <el-form-item label="京东门店ID：" prop="jdShopId">
            <div style="width: 30%">
              <el-input show-word-limit v-model.trim="formData.jdShopId" clearable placeholder="京东门店ID"> </el-input>
              <div class="el-form-item--help">该商场在京东侧的京东门店的ID</div>
            </div>
          </el-form-item>
          <el-form-item label="券码：">
            <el-radio-group v-model="formData.vcodeType" :disabled="activeID != ''">
              <div>
                <el-radio :value="1">系统自动生成</el-radio>
                <div>
                  <el-radio :value="2">第三方券码</el-radio
                  ><span class="el-form-item-blue" @click="handleChooseCoupon">{{
                    formData.importTpVCodeCount > 0 ? `已导入${formData.importTpVCodeCount}个券码,（未使用券码数：${formData.unUseTpVCodeCount}）点击新增导入` : '导入第三方券码'
                  }}</span>
                </div>
                <div class="el-form-item--help">后续不支持修改模式，仅可新导入券码，且注意不要导入超过京东后台设置库存数量的券码,券码猫酷全局不得重复！</div>
              </div>
            </el-radio-group>
          </el-form-item>
          <el-form-item label="核销方：" prop="verification">
            <el-radio-group v-model="formData.verification">
              <div>
                <el-radio :value="2">商场核销</el-radio>
                <div>
                  <el-radio :value="3">商户核销</el-radio><span class="el-form-item-blue" @click="handleChooseShops">已选择{{ shopchooseDialog.shopData.length }}家商户,点击修改</span>
                </div>
              </div>
            </el-radio-group>
          </el-form-item>
          <el-form-item label="结算价：" prop="settlePrice">
            <div style="width: 30%">
              <el-input type="number" show-word-limit v-model.trim="formData.settlePrice" clearable placeholder="结算价"> </el-input>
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
  <el-dialog v-model="couponChooseDialog.show" :show-close="false">
    <template #header>
      <el-row justify="space-between">
        <el-row>第三方券码导入</el-row>
        <el-row>
          <el-button type="primary" @click="handleSaveCoupon">保存</el-button>
          <el-button @click="couponChooseDialog.show = false">关闭</el-button>
        </el-row>
      </el-row>
      <el-divider />
    </template>
    <el-row class="marbtm24">1.仅支持xls、xlsx、csv格式表格，猫酷全局不得重复。 </el-row>
    <el-row class="marbtm24">2.表格A2格开始，每行一个券码 </el-row>
    <el-row class="marbtm24">3.券码数字+英文字母，不能含有特殊符号，券码长度不超过32位 </el-row>
    <el-row class="marbtm24">4.上传后将检查券码，只在检查通过后才能将券码入库 </el-row>
    <el-divider class="marbtm24" />
    <el-row v-if="couponChooseDialog.uploadPreCheckStatus == 2" class="marbtm24"><el-button link type="danger">检查未通过，以下券码存在格式不对或者重复导入，请调整表格后重新上传</el-button></el-row>
    <el-upload
      key="userupload"
      action="#"
      :limit="1"
      :file-list="couponChooseDialog.fileList"
      :http-request="
        (res) => {
          uploadFileHandle(res)
        }
      "
      ref="uploadEl"
      accept=".xls,.xlsx,.csv"
    >
      <el-button type="primary" :icon="Upload">{{ couponChooseDialog.uploadBtnText }}</el-button>
    </el-upload>
    <el-row v-if="couponChooseDialog.uploadPreCheckStatus == 1" class="marbtm24"
      ><el-button link type="success">检查通过，共计{{ couponChooseDialog.successData?.length }}个券码，点击保存确认导入</el-button></el-row
    >
    <el-scrollbar height="200px" v-if="couponChooseDialog.uploadPreCheckStatus == 2">
      <template v-if="couponChooseDialog.successData?.length > 0">
        <el-row class="marbtm24"><el-button link type="danger">已被导入并应用券码</el-button></el-row>
        <el-row class="mrgtl" v-for="(item, index) in couponChooseDialog.successData" :key="index"
          ><el-button link>{{ item }}</el-button></el-row
        >
      </template>
      <template v-if="couponChooseDialog.errorData?.length > 0">
        <el-row class="marbtm24"><el-button link type="danger">格式错误券码</el-button></el-row>
        <el-row class="mrgtl" v-for="(item, index) in couponChooseDialog.errorData" :key="index"
          ><el-button link>{{ item.vcode }}({{ item.message }})</el-button></el-row
        >
      </template>
    </el-scrollbar>
  </el-dialog>
</template>
<script lang="ts" setup>
import axios from 'axios'
import type { FormInstance, FormRules } from 'element-plus'
import { Search, Upload } from '@element-plus/icons-vue'
const route = useRoute()
const use_Router = useRouter()
const formDataRef = ref<FormInstance>()
const activeID = ref(route.query.id || '') //编辑 时候有id，新增无
const sendOrder = ref(false)
const jdStatus: any = ref([
  {
    id: 1,
    name: '上架',
  },
  {
    id: 2,
    name: '已下架',
  },
  {
    id: 3,
    name: '已删除',
  },
])
const showShopDialog = ref(false)
const shopchooseDialog = ref<any>({
  shopData: [],
})
const couponChooseDialog = ref<any>({
  uploadBtnText: '文件上传',
  successData: [],
  errorData: [],
  show: false,
  uploadPreCheckStatus: 0, //上传前的检查 0 未上传 1，检查通过，2，检查不通过
})
const iframeURL = computed(() => {
  return `${config.local}/a/commpage/shop?mallId=${formData.value.mallId}&status=1&lng=${shopchooseDialog.value.shopData?.length}`
})
const formData = ref({
  jdShopId: '',
  jdSkuId: '',
  mallId: '',
  mallName: '',
  verification: 2,
  vcodeType: 1, // 1.系统自动生成 2.第三方券码
  importTpVCodeCount: 0,
  desc: '',
  joinShops: [],
  settlePrice: '',
  vcodeList: [],
  unUseTpVCodeCount: 0,
})

const formDataRules = reactive<FormRules>({
  jdSkuId: [{ required: true, message: '请输入SKUID', trigger: 'blur' }],
  mallId: [{ required: true, message: '请选择可核销商场', trigger: 'change' }],
  jdShopId: [{ required: true, message: '请输入京东门ID', trigger: 'blur' }],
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
function handleMallSelect(e) {
  mallIDList.value.forEach((item: any) => {
    if (item.id == e) {
      formData.value.mallName = item?.name
    }
  })
}
async function submitFormData() {
  if (shopchooseDialog.value.shopData.length < 1 && formData.value.verification == 3) {
    ElMessage({
      message: '请至少选择一个商户',
      type: 'error',
    })
    return
  }
  //新增的时候判断 编辑时候不判断
  if (activeID.value === '' && formData.value.vcodeType == 2 && formData.value.importTpVCodeCount < 1) {
    ElMessage.error('请上传券码')
    return
  }
  formData.value.joinShops = shopchooseDialog.value.shopData.map((item: any) => {
    return { shopId: item.ID, shopName: item.Name }
  })
  if (formData.value.verification == 2) {
    formData.value.joinShops = []
  }
  formData.value.vcodeList = couponChooseDialog.value.successData || formData.value.vcodeList
  const res: any = await addSKUAPI({
    id: activeID.value === '' ? 0 : activeID.value,
    ...formData.value,
  })
  if (res.bizCode === 1) {
    ElMessage({
      message: res?.msg || '保存成功',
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
    name: `jdCoupon-productList`,
    query: {},
  })
}
onMounted(() => {
  getMallList()
  if (activeID.value !== '') {
    getJDSKUDetail()
  }
})
const mallIDList: any = ref([])
async function getMallList() {
  let res: any = await getMallListAPI({})
  if (res?.bizCode === 1 && res?.data) {
    mallIDList.value = res.data.map((item: any) => ({
      nameN: `[${item.id}]${item.name}`,
      ...item,
    }))
  }
}
const SKUIDArr: any = ref([])
async function handleSearchSKUID() {
  if (formData.value.jdSkuId === '') {
    ElMessage({
      message: '请输SKU ID',
      type: 'error',
    })
    return
  }
  let res: any = await getJDSKUDetailsAPI({ jdSkuId: formData.value.jdSkuId })
  if (res?.bizCode === 1 && res?.data) {
    handleSkuArr(res.data)
  } else {
    ElMessage({
      message: res?.msg || '未成功查询到改 SKUID,请确认后重试',
      type: 'error',
    })
  }
}
async function getJDSKUDetail() {
  let res: any = await getSKUDetailsAPI({ id: activeID.value })
  if (res?.bizCode === 1 && res?.data) {
    res.data.settlePrice = res.data.settlePrice > 0 ? res.data.settlePrice : ''
    formData.value = res.data
    sendOrder.value = res.data.sendOrder
    shopchooseDialog.value.shopData = res.data.joinShops.map((item: any) => {
      return { ID: item.shopId, Name: item.shopName }
    })
    handleMallSelect(res.data.mallId)
    handleSkuArr(res.data)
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
        searchData: shopchooseDialog.value.shopData.map((item) => item.ID),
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
function handleSkuArr(result: any) {
  SKUIDArr.value = [
    {
      label: 'SKU名称',
      prop: 'jdSkuName',
      value: result.jdSkuName,
    },
    {
      label: '商品状态',
      prop: 'jdStatus',
      value: jdStatus.value.find((item: any) => item.id === result.jdStatus)?.name,
    },
    {
      label: '商品ID',
      prop: 'jdWareId',
      value: result.jdWareId,
    },
    {
      label: '商品名称',
      prop: 'jdWareTitle',
      value: result.jdWareTitle,
    },
    {
      label: '京东价格',
      prop: 'jdPrice',
      value: result.jdPrice,
    },
    {
      label: '总库存数',
      prop: 'jdStockNum',
      value: result.jdStockNum,
    },
    {
      label: '创建时间',
      prop: 'jdCreateTime',
      value: result.jdCreateTime,
    },
  ]
}
/**
 * 选择券码
 */
const handleChooseCoupon = () => {
  couponChooseDialog.value.show = true
}
const handleSaveCoupon = async () => {
  if (couponChooseDialog.value.successData?.length < 1) {
    ElMessage.error('请上传券码')
    return
  }
  if (couponChooseDialog.value.uploadPreCheckStatus != 1) {
    ElMessage.error('校验不通过，无法保存，请修改后重试')
    return
  }
  couponChooseDialog.value.show = false

  // const res: any = await jdimportThirdVCodeAPI({ skuRuleId: activeID.value, vcodeList: couponChooseDialog.value.successData })
  // if (res?.bizCode === 1) {
  //   ElMessage.success('保存成功')
  // }
}
/**
 * 上传文件
 */
const uploadFileHandle = useDebounce(async (obj: any) => {
  console.log(obj, 'obj')
  couponChooseDialog.value.fileList = []
  const formData = new FormData()
  formData.append('file', obj.file)
  formData.append('folder', 'sp_mall')
  formData.append('UpLoadFileType', '1')
  await UpFile1(formData)
})
function UpFile1(data: any) {
  axios
    .post(`/api/jdshop/skurule/getThirdVCodes`, data, {
      headers: {
        'Content-Type': 'multipart/form-data',
        SSOCookie: document.cookie,
      },
    })
    .then((res: any) => {
      const result1 = res.data
      console.log(res, 'dddddddd')
      if (result1?.d?.bizCode === 1) {
        const result = result1?.d?.data
        if (result?.failCount < 1 && result.successCount < 1) {
          couponChooseDialog.value.uploadPreCheckStatus = 0
          couponChooseDialog.value.uploadBtnText = '上传文件'
        } else if (result?.failCount > 0) {
          //未校验通过
          couponChooseDialog.value.uploadPreCheckStatus = 2
          couponChooseDialog.value.uploadBtnText = '重新上传'
          couponChooseDialog.value.successData = result.successVCodeList
          couponChooseDialog.value.errorData = result.failVCodeList
        } else if (result.successCount > 0) {
          //校验通过
          formData.value.importTpVCodeCount = activeID.value != '' ? formData.value.importTpVCodeCount + result.successCount : result.successCount
          couponChooseDialog.value.uploadPreCheckStatus = 1
          couponChooseDialog.value.successData = result.successVCodeList
          couponChooseDialog.value.uploadBtnText = '重新上传' // result?.failCount > 0 ? '重新上传' : ''
        }
      } else {
        ElMessage.error(result1?.e)
      }
    })
    .catch((error) => {
      ElMessage.error(error.e)
    })
}
</script>
<style lang="scss">
.el-form-item-blue {
  color: #3d95e1;
  font-size: 14px;
  cursor: pointer;
}
.mrgtl {
  margin: 0 0 12px 12px;
}
</style>
