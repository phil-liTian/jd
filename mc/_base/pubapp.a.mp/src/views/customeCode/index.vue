<template>
  <el-card style="margin: 0">
    <h3>{{ route.meta.title }}</h3>
    <el-divider />
    <el-form ref="formHeadersRef" :model="formHeaders" label-width="100">
      <el-row>
        <el-col :span="6">
          <el-form-item label="项目 ID:" prop="MallID">
            <el-select filterable clearable v-model="formHeaders.MallID" placeholder="请选择">
              <el-option v-for="(item, index) in mallList" :key="item.id" :value="item.id"
                :label="item.nameN"></el-option>
            </el-select>
          </el-form-item>
        </el-col>
        <!-- <el-col :span="6">
          <el-form-item label="AOOID:" prop="appId">
            <el-input v-model="formHeaders.appId" placeholder="请输入"></el-input>
          </el-form-item>
        </el-col> -->
      </el-row>
      <el-form-item>
        <el-space :size="24">
          <el-button round plain icon="Search" type="primary" @click="handleSearch">搜索</el-button>
          <el-button round plain icon="RefreshLeft" type="primary" @click="handleReset">重置</el-button>
        </el-space>
      </el-form-item>
      <el-divider />
      <el-form-item>
        <el-space :size="24">
          <el-button plain icon="Plus" type="primary" @click="handleAddBtn">新增</el-button>
        </el-space>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table :data="tableData.Data" stripe highlight-current-row>
          <el-table-column label="ID" property="ID" />
          <el-table-column label="项目 ID" property="MallID" />
          <el-table-column label="微信 APPID" property="WxMiniAppId" />
          <el-table-column label="支付宝 APPID" property="AliMiniAppId" />
          <!-- <el-table-column label="抖音 APPID" property="douyinAppID" /> -->
          <!-- <el-table-column label="创建时间" property="createTime" /> -->
          <!-- <el-table-column label="修改时间" property="updateTime" /> -->
          <el-table-column label="操作" width="200" fixed="right">
            <template v-slot="scope">
              <el-space wrap :size="16">
                <!-- <el-button icon="Setting" size="small" link type="primary" @click="handleSetting(scope.row)">设置</el-button> -->
                <!-- <el-button icon="Edit" size="small" link type="primary" @click="handleEdit(scope.row)">编辑</el-button> -->
                <el-button icon="Delete" size="small" link type="primary"
                  @click="handleDelete(scope.row)">删除</el-button>
                <el-button icon="Edit" size="small" link type="primary" @click="handleCode(scope.row)">生成二维码</el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <pagination v-model:page="tableData.PageIndex" v-model:limit="tableData.PageSize" :total="tableData.TotalCount"
          @pagination="doPagination" />
      </el-form-item>
    </el-form>

    <el-dialog center v-model="dialogVisible" title="新增配置" width="40%">
      <el-divider />
      <el-form style="width: 80%" :model="form" :rules="rules" ref="formRef" label-width="150px">
        <el-form-item label="选择项目" prop="MallID">
          <el-select filterable v-model="form.mallDesc" placeholder="请选择">
            <el-option v-for="(item, index) in mallList" :key="item.id" :value="item.nameN"
              :label="item.nameN"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="绑定微信小程序" prop="WxMiniAppId">
          <el-radio-group v-model="form.WxMiniAppId">
            <el-radio :value="item.AppID" v-for="item in appIDArr.WxMiniApps" :key="item.Id">{{ item.Name }}</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="绑定支付宝小程序" prop="AliMiniAppId">
          <el-radio-group v-model="form.AliMiniAppId">
            <el-radio :value="item.AppID" v-for="item in appIDArr.AliMiniApps" :key="item.Id">{{ item.Name }}</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item required label="绑定抖音小程序" prop="douyinAppID" v-if="appIDArr?.DouyinMiniApps?.length">
          <el-radio-group v-model="form.douyinAppID">
            <el-radio :value="item.AppID" v-for="item in appIDArr.DouyinMiniApps" :key="item.Id">{{ item.Name
            }}</el-radio>
          </el-radio-group>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="handleConfirm">确定</el-button>
      </template>
    </el-dialog>
  </el-card>

  <el-dialog v-model="codeDialogVisible" title="生成二维码" width="50%" center>
    <el-divider />

    <el-form label-width="120" :model="codeForm">
      <el-form-item label="选择项目 ID:" prop="MallID" required>
        <el-select style="width: 400px" filterable clearable v-model="codeForm.MallID" placeholder="请选择">
          <el-option v-for="(item, index) in mallList" :key="item.id" :value="item.id" :label="item.nameN"></el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="选择URL">
        <el-select style="width: 400px" filterable clearable v-model="codeForm.selectedUrl" placeholder="请选择URL">
          <el-option v-for="(item, index) in urlArr[0]" :key="index" :label="item.name" :value="item.value"></el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="填写URL">
        <el-input style="width: 400px" v-model="codeForm.codeInput" placeholder="请输入URL链接"></el-input>
      </el-form-item>
      <el-form-item label-width="0">
        <el-text type="warning">请选择常用功能 URL链接或者自己填写，自己填写格式为{{ baseRUL }}/v/home/index,若两者同时存在以填写的为准</el-text>
      </el-form-item>
    </el-form>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="codeDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="handleCodeConfirm">确定</el-button>
      </span>
    </template>
  </el-dialog>
  <el-dialog title="普通二维码" v-model="qrCodeDia.show" center style="width:320px;">
    <div class="diaimg">
      <el-image :src="qrCodeDia.img" class="codeimg"></el-image>
    </div>
    <el-form>
      <el-form-item label="二维码地址">
        <el-input readonly v-model="qrCodeDia.url">
          <template #append>
            <el-button type="primary" link @click="urlCopyHandler(qrCodeDia.url)">复制链接</el-button>
          </template>
        </el-input>
      </el-form-item>
    </el-form>

  </el-dialog>
</template>

<script lang="ts" setup>
import clipboard3 from 'vue-clipboard3'
import config from '@/utils/config'
const route = useRoute()
const { toClipboard } = clipboard3()
const appIDArr = ref<any>([])
const formHeadersRef = ref<FormInstance | null>(null)
const formRef = ref<FormInstance | null>(null)
const codeDialogVisible = ref(false)
const baseRUL = ref(config.mpBase)
const codeForm = ref({
  codeInput: '',
  selectedUrl: '',
  MallID: '',
  currentItemId: null,
})
const qrCodeDia = ref({
  show: false,
  img: '',
  url: '',
})
const urlArr = ref<any>([
  [
    { value: `${config.mLocal}/v/coupon/mycoupon/index`, name: '券包' },
    { value: `${config.mLocal}/v/home/index/index`, name: '首页' },
    { value: `${config.mLocal}/v/home/shopping/index`, name: '电商首页' },
    { value: `${config.mLocal}/v/park/index/index`, name: '车场' },
    { value: `${config.mLocal}/v/home/user/index`, name: '个人中心' },
    { value: `${config.mLocal}/v/user/point/list/index`, name: '积分' },
    { value: `${config.mLocal}/v/home/payvip/index`, name: '付费会员' },
    { value: `${config.mLocal}/v/lottery/list/index`, name: '抽奖' },
    { value: `${config.mLocal}/v/user/message/index/index`, name: '消息中心' },
    { value: `${config.mLocal}/v/marketing/gift/index`, name: '积分换礼' },
    { value: `${config.mLocal}/v/marketing/tuan/index`, name: '团购' },
    { value: `${config.mLocal}/v/marketing/promotion/index?t=1`, name: '活动' },
    { value: `${config.mLocal}/v/marketing/promotion/index?t=2`, name: '优惠' },
    { value: `${config.mLocal}/v/shop/index`, name: '商户' },
  ],
])
const formHeaders = ref({
  MallID: undefined,
  // appId: '',
  PageIndex: 1,
  PageSize: 10,
})

const form = ref({
  MallID: '',
  mallDesc: '',
  mallName: '',
  WxMiniAppId: '',
  AliMiniAppId: '',
  douyinAppID: '',
})
watch(
  () => form.value.mallDesc,
  async (newvalue) => {
    if (!isNullOrEmpty(newvalue)) {
      form.value.MallID = newvalue.match(/\((.*?)\)/)[1] || ''
      form.value.mallName = newvalue.replace(/\(.*?\)/, '') || ''
      const res: any = await customeGetMiniAppsAPI({ MallID: form.value.MallID })
      if (res?.m === 1 && res?.d) {
        appIDArr.value = res.d
      }
    } else {
      form.value.MallID = ''
      form.value.mallName = ''
    }
    //选择项目后请求接口获取 appid
  }
)
const rules = ref({
  MallID: [{ required: true, message: '请选择项目', trigger: 'blur' }],
  // WxMiniAppId: [{ required: true, message: '请选择要绑定的微信小程序', trigger: 'blur' }],
  // AliMiniAppId: [{ required: true, message: '请选择要绑定的支付宝小程序', trigger: 'blur' }],
  // douyinAppID: [{ required: true, message: '请选择要绑定的抖音小程序', trigger: 'blur' }],
})

const dialogVisible = ref(false)

const mallList = ref<any>([])

const tableData = ref({
  Data: [],
  PageIndex: 1,
  PageSize: 10,
  TotalCount: 0,
})
const handleSearch = () => {
  // 处理查询逻辑\ listHeaders.value.pageIndex = 1
  tableData.value = {
    Data: [],
    PageIndex: 1,
    PageSize: 10,
    TotalCount: 0,
  }
  getList()
}

const handleReset = () => {
  formHeadersRef?.value.resetFields()
  handleSearch()
}

const handleDelete = async (row: any) => {
  // 处理删除逻辑
  ElMessageBox({
    title: '确定删除',
    message: '确定删除该条数据吗？若已投放物料或已经投入使用，请谨慎删除！',
    showCancelButton: true,
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
    center: true,
  }).then(async (action) => {
    if (action === 'confirm') {
      const res: any = await customeDelUniversalCodeAPI({ id: row.ID })
      if (res?.m === 1) {
        ElMessage.success('删除成功')
        getList()
      } else {
        ElMessage.error(res?.e || '操作失败，请重试')
      }
    }
  })
}

const handleConfirm = () => {
  formRef.value?.validate((valid: boolean) => {
    if (valid) {
      // 处理确认逻辑
      // if (appIDArr.value?.WxMiniApps?.length && isNullOrEmpty(form.value.WxMiniAppId)) {
      //   ElMessage.error('请选择要绑定的微信小程序')
      //   return
      // }
      // if (appIDArr.value?.AliMiniApps?.length && isNullOrEmpty(form.value.AliMiniAppId)) {
      //   ElMessage.error('请选择要绑定的支付宝小程序')
      //   return
      // }
      // if (appIDArr.value?.DouyinMiniApps?.length && isNullOrEmpty(form.value.douyinAppID)) {
      //   ElMessage.error('请选择要绑定的抖音小程序')
      //   return
      // }
      if (isNullOrEmpty(form.value.WxMiniAppId) && isNullOrEmpty(form.value.AliMiniAppId)) {
        ElMessage.error('请至少选择一个要绑定的微信小程序或支付宝小程序')
        return
      }
      addHandler()
    } else {
      ElMessage.error('请填写完整信息')
    }
  })
}
const addHandler = async () => {
  const res: any = await customeUpdateMiniAppCodeAPI({
    MallID: form.value.MallID,
    MallName: form.value.mallName,
    WxMiniAppId: form.value.WxMiniAppId,
    AliMiniAppId: form.value.AliMiniAppId,
  })
  if (res.m === 1) {
    ElMessage.success('新增成功')
    dialogVisible.value = false
    getList()
  } else {
    ElMessage.error(res?.e || '操作失败，请重试')
  }
}
const doPagination = (e: any) => {
  formHeaders.value.PageIndex = e.page
  formHeaders.value.PageSize = e.limit
  // 获取列表数据
}

onMounted(() => {
  getList()
  getMallList()
})

const getList = async () => {
  // 获取列表数据

  const res: any = await customeGetUniversalCodeListAPI(formHeaders.value)
  if (res?.m === 1) {
    tableData.value = res.d
    // tableData.value.TotalCount = res.d.TotalCount
  }
}
//获取项目 ID
async function getMallList() {
  let res: any = await getMallListAPI({})
  if (res?.d?.bizCode === 1 && res?.d?.data) {
    mallList.value = res.d.data.map((item: any) => ({
      nameN: `(${item.id})${item.name}`,
      ...item,
    }))
    // mallList.value.unshift({ nameN: '全部', id: '0' })
  }
}
const handleAddBtn = () => {
  formRef.value?.resetFields()
  appIDArr.value = []
  form.value = {
    MallID: '',
    mallDesc: '',
    mallName: '',
    WxMiniAppId: '',
    AliMiniAppId: '',
    douyinAppID: '',
  }
  dialogVisible.value = true
}
const handleCode = (item: any) => {
  codeDialogVisible.value = true
  codeForm.value.currentItemId = item.ID
}

const handleCodeConfirm = async () => {
  if (isNullOrEmpty(codeForm.value.MallID)) {
    ElMessage.error('请选择项目')
    return
  }
  if (!codeForm.value.codeInput && !codeForm.value.selectedUrl) {
    ElMessage.error('请输入二维码内容或选择URL')
    return
  }
  let url = codeForm.value.codeInput || codeForm.value.selectedUrl
  if (url.indexOf("mid") < 0) {
    //没有mid 拼接一个 有的直接不拼接
    url = `${url}${url.indexOf('?') > -1 ? '&' : '?'}mid=${codeForm.value.MallID}`
  }
  const res: any = await customeGetUniversalUrlAPI({ OrignUrl: url, MallID: codeForm.value.MallID, UniversalCodeId: codeForm.value.currentItemId, })
  if (res.m === 1 && res?.d) {

    codeDialogVisible.value = false
    codeForm.value.codeInput = ''
    const codeURL = res.d //`${config.mLocal}/a/code/v2/${codeForm.value.currentItemId}/${res.d}/codeForm.value.MallID}`
    console.log(codeURL, 'codeURL')
    qrCodeDia.value.url = codeURL
    qrCodeDia.value.img = `${config.mpBase}/service/QrCode?qr=${encodeURIComponent(codeURL)}&w=440&h=440`
    qrCodeDia.value.show = true

  }
}
async function urlCopyHandler(params: string) {
  try {
    await toClipboard(params)
    ElMessage.success('复制成功')
  } catch {
    ElMessage.error('复制失败')
  }
}
</script>

<style lang="scss"></style>
