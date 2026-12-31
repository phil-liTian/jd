<template>
  <div class="app-container">
    <div class="mg-box">
      <!-- <div class="mg-tit-bar">{{ route.meta.title }}</div> -->
      <div class="mg-tabcon-box">
        <el-tabs v-model="configType" class="demo-tabs" @tab-click="changeTabs">
          <el-tab-pane label="基础配置" name="first">
            <el-form ref="ruleFormRef" :model="formData" :rules="rules" label-width="140px">
              <el-form-item label="业务名称：" prop="name">
                <div>
                  <el-input maxlength="6" class="wd-320" v-model="formData.name" clearable placeholder="请输入业务名称，最多限制6个字" />
                  <div class="mp-tips">支持项目变更业务名称，仅对C端页面展示生效</div>
                </div>
              </el-form-item>
              <!-- <el-form-item label="集团专用金：" prop="groupFund">
                <div>
                  <el-switch v-model="formData.groupFund" />
                  <div class="mp-tips">开启后创建专用金模板时可关联集团内其他项目的店铺</div>
                </div>
              </el-form-item> -->
              <!-- <el-row>
                <el-span :span="4">

                </el-span>
              </el-row> -->
              <el-form-item label="客服电话：" prop="serviceTel">
                <div>
                  <el-select style="width: 100px" v-model="formData.serviceTelType" placeholder="请选择" @change="handlePhoneChange">
                    <el-option label="手机" :value="2"> </el-option>
                    <el-option label="固话" :value="1"> </el-option>
                  </el-select>
                  <template v-if="formData.serviceTelType == 1">
                    <el-input style="width: 100px" v-model.trim="formData.prefixMobile" placeholder="请输入区号" maxlength="4" clearable type="number"></el-input>&ensp;-&ensp;
                    <el-input style="width: 200px" v-model.trim="formData.suffixMobile" placeholder="请输入固定号码" maxlength="8" clearable type="number"></el-input>
                  </template>
                  <el-input v-else style="width: 200px" v-model.trim="formData.serviceTel" placeholder="请输入手机号" maxlength="11" type="number" clearable></el-input>
                  <div class="mp-tips">仅支持输入国内固定电话和手机号</div>
                </div>
              </el-form-item>
              <el-form-item label="专用金使用须知：" prop="useDesc">
                <div>
                  <el-input v-model="formData.useDesc" maxlength="200" :autosize="{ minRows: 10, maxRows: 15 }" type="textarea" style="width: 320px" placeholder="请输入文本内容" />
                  <div class="mp-tips">限200字</div>
                </div>
              </el-form-item>
              <el-form-item
                label="专用金隐私协议："
                prop="agreement"
                :rules="[
                  {
                    trigger: 'change',
                    validator: validate.agreementValidate,
                  },
                  { required: formData.comLicen, trigger: 'change', message: '请输入隐私协议' },
                ]"
              >
                <mcEditor class="wd-800" v-model="formData.agreement" :init="{ images_upload_url: imgUrl }" />
              </el-form-item>
              <el-form-item label="协议强制授权：" prop="comLicen">
                <div>
                  <el-switch v-model="formData.comLicen" />
                  <div class="mp-tips">开启后本功能仅限同意协议内容的用户访问</div>
                </div>
              </el-form-item>
              <el-form-item label="我的钱包海报：" prop="myWalletPoster">
                <div>
                  <mc-Upload :setting="{ fileList: fileList2, width: 686, height: 320, size: 4, limit: 1 }" @change="handleImage($event, 'fileList2')"></mc-Upload>
                  <p class="mp-tips">建议尺寸：686*320 像素，4M以内，jpg/png格式。最多可上传1张</p>
                </div>
              </el-form-item>
              <el-form-item label="打开内容" label-width="200px">
                <System ref="editSys1" :isPianYi="true" :sysOption="sysOption" :isSelect="false" :sysFuncId="formData.walletSysfunctionResID || ''" :sysRes="sysRes1" :mallID="projectId" @typeHandle="typeHandle" tip=""></System>
              </el-form-item>
              <el-form-item label="我的钱包广告位：">
                <el-button plain type="primary" @click="addPositionBtns">新增广告位</el-button>
              </el-form-item>
              <el-form-item label-width="140px" v-if="formData.sysFunctionModelList?.length">
                <el-table :data="formData.sysFunctionModelList" stripe row-key="orderId">
                  <el-table-column prop="id" label="编号">
                    <template v-slot="scope">
                      <div>{{ scope.$index + 1 }}</div>
                    </template>
                  </el-table-column>
                  <!-- <el-table-column prop="title" label="推荐位名称" width="140"></el-table-column> -->
                  <el-table-column prop="image" label="图片上传">
                    <template v-slot="scope">
                      <el-image v-if="scope.row.image != ''" style="width: 53px; height: 70px" :src="scope.row.image"></el-image>
                      <el-text v-else>/</el-text>
                    </template>
                  </el-table-column>
                  <el-table-column prop="rank" label="权重">
                    <template v-slot="scope">
                      <span>{{ scope.row.rank }}</span>
                      <el-icon @click="tabaleBtnsHandler(scope.$index, 'edit')" style="margin-left: 6px"><EditPen /> </el-icon>
                    </template>
                  </el-table-column>

                  <!-- <el-table-column label="打开内容" width="210">
                    <template v-slot="scope">
                      <div class="systext">{{ scope.row.sysFunctionDesc }}</div>
                    </template>
                  </el-table-column> -->
                  <el-table-column label="操作" width="110">
                    <template v-slot="scope">
                      <div class="opbtns">
                        <el-button type="primary" link @click="tabaleBtnsHandler(scope.$index, 'edit')">编辑</el-button>
                        <el-button type="primary" link @click="tabaleBtnsHandler(scope.$index, 'delete')">删除</el-button>
                      </div>
                    </template>
                  </el-table-column>
                </el-table>
              </el-form-item>
              <el-form-item label="我的钱包宣传页：" prop="myWalletPublicize">
                <mcEditor class="wd-800" v-model="formData.myWalletPublicize" :init="{ images_upload_url: imgUrl }" />
              </el-form-item>
              <el-form-item label="推荐位：" prop="openRecPosition">
                <el-switch v-model="formData.openRecPosition" />
              </el-form-item>
              <template v-if="formData.openRecPosition">
                <el-form-item label="推荐位展示位置：" prop="recPositionIndex">
                  <el-checkbox-group v-model="recPositionIndex">
                    <el-checkbox v-for="(item, index) in recPostionArr" :disabled="item.disabled" :key="index" :value="item.ids" :label="item.name" />
                  </el-checkbox-group>
                </el-form-item>
                <el-form-item>
                  <div>
                    <mc-Upload :setting="{ fileList: fileList1, width: 710, height: 360, size: 4, limit: 1 }" @change="handleImage($event, 'fileList1')"></mc-Upload>
                    <p class="mp-tips">建议尺寸：710*360 像素，4M以内，jpg/png格式。最多可上传1张</p>
                  </div>
                </el-form-item>
                <el-form-item label="打开内容:" label-width="200px">
                  <System ref="editSys" :isPianYi="true" :sysOption="sysOption" :isSelect="false" :sysFuncId="formData.sysfunctionResID || ''" :sysRes="sysRes" :mallID="projectId" @typeHandle="typeHandle" tip="请选择消息跳转地址"></System>
                </el-form-item>
              </template>
              <el-form-item label="充值奖励标签名称："> <el-input style="width: 400px" v-model="formData.tagName" :maxlength="6" placeholder="请输入"></el-input> 限6个字 </el-form-item>
              <el-form-item label="专用金列表：" prop="listurl">
                <el-input style="width: 400px" v-model="formData.listurl" readonly> </el-input>
                <el-button type="primary" style="margin-left: 10px" @click="handleCopy(formData.listurl)">复制链接</el-button>
              </el-form-item>
              <el-form-item label="我的钱包链接：" prop="qianbaourl">
                <el-input style="width: 400px" v-model="formData.qianbaourl" readonly> </el-input>
                <el-button type="primary" style="margin-left: 10px" @click="handleCopy(formData.qianbaourl)">复制链接</el-button>
              </el-form-item>
            </el-form>
            <el-button type="primary" style="margin-top: 30px; margin-left: 220px" @click="handleSubmit(ruleFormRef)">保存</el-button>
          </el-tab-pane>
          <el-tab-pane label="高级配置" name="second" >
            <el-form ref="ruleForm2Ref" :model="formDataAdvance" :rules="rules2" label-width="180px">
              <el-form-item label="专用金核销渠道：" required prop="verifyChannel">
                <el-checkbox-group v-model="formDataAdvance.verifyChannel">
                  <el-checkbox label="支付宝买单项目付" value="hasPayBill" />
                  <el-checkbox label="支付宝NFC设备" value="hasNFC" />
                </el-checkbox-group>
              </el-form-item>
              <el-form-item><el-text link type="primary">该版块所有信息均需在支付宝开放平台申请应用后获取 </el-text></el-form-item>
              <el-form-item label="支付宝商圈ID：" prop="commerceMallId" v-if="formDataAdvance.verifyChannel.includes('hasNFC')">
                <div>
                  <el-input class="wd-320" v-model="formDataAdvance.commerceMallId" clearable />
                  <div class="mp-tips">在支付宝开放平台申请应用后获取</div>
                </div>
              </el-form-item>
              <el-form-item label="支付宝场景钱包APPID：" prop="alipayAppId">
                <div>
                  <el-input class="wd-320" v-model="formDataAdvance.alipayAppId" clearable />
                  <div class="mp-tips">在支付宝开放平台申请应用后获取</div>
                </div>
              </el-form-item>
              <el-form-item label="应用私钥：" prop="alipayPrivateKey">
                <div>
                  <el-input style="width: 420px" v-model="formDataAdvance.alipayPrivateKey" :autosize="{ minRows: 15, maxRows: 20 }" type="textarea" clearable />
                  <div class="mp-tips">在支付宝开放平台申请应用后获取</div>
                </div>
              </el-form-item>
              <el-form-item label="支付宝公钥：" prop="alipayPublicKey">
                <div>
                  <el-input style="width: 420px" v-model="formDataAdvance.alipayPublicKey" :autosize="{ minRows: 10, maxRows: 15 }" type="textarea" clearable />
                  <div class="mp-tips">在支付宝开放平台申请应用后获取</div>
                </div>
              </el-form-item>
              <el-form-item label="商户代充资金账号管理：" prop="acountmanager" v-if="formDataAdvance.agreementId === ''">
                <div>
                  <el-button type="primary" @click="handleAlipaySign">签约授权</el-button>
                  <div class="mp-tips">生成授权二维码，提供给开票服务商扫码进行授权，以便为制卡方开通支付宝子户</div>
                </div>
              </el-form-item>
              <template v-if="formDataAdvance.agreementId !== ''">
                <el-form-item label="商户代充资金账号管理：" prop="acountmanager">
                  <el-button type="primary" :icon="Plus" @click="addNewcountHandler">添加账号</el-button>
                  <el-button type="primary" @click="handleAlipaySign">签约授权</el-button>
                </el-form-item>
                <el-form-item>
                  <el-tabs @tab-click="handleTabaschange" type="card" v-model="formDataAdvance.agreementId">
                    <el-tab-pane v-for="item in zhutiArr" :key="item.id" :label="item.signName" :name="item.id">
                      <template #label>
                        <el-input v-if="item.showInput" v-model="item.signName" @blur="handletabsDBclick('blur', item)"></el-input>
                        <el-button v-else :type="formDataAdvance.agreementId === item.agreementId ? 'primary' : 'default'" @dblclick="handletabsDBclick('btn', item)" link>{{ item.signName }}</el-button>
                      </template>
                      <el-table :data="formDataAdvance.accountdata" style="width: 1300px; margin-top: 20px">
                        <el-table-column label="账号名称" prop="accountName" width="150" />
                        <el-table-column label="户名" prop="bankAccountName" width="200" />
                        <el-table-column label="账号" prop="accountNo" width="200" />
                        <el-table-column label="银行" prop="cardBank" width="200" />
                        <el-table-column label="账户余额（元）" prop="currentBalance" width="160">
                          <template v-slot="scope"> {{ scope.row.currentBalance }}<el-button link type="primary" @click="checkAccountBalance(scope.row)">刷新</el-button> </template>
                        </el-table-column>
                        <el-table-column label="操作" prop="lotteryStartTime" width="100">
                          <template v-slot="scope">
                            <el-button link type="primary" @click="handleAccountTable('editor', scope.row)">编辑</el-button>
                          </template>
                        </el-table-column>
                      </el-table>
                    </el-tab-pane>
                  </el-tabs>
                </el-form-item>
              </template>
            </el-form>
            <el-button type="primary" style="margin-top: 30px; margin-left: 220px" @click="handleSubmit2(ruleForm2Ref)">保存</el-button>
          </el-tab-pane>
        </el-tabs>
      </div>
    </div>
    <el-dialog :title="dialogObj.tit" v-model="dialogObj.show" width="40%">
      <div class="mg-tabcon-box">
        <el-form label-width="100px" ref="dialogRef">
          <el-form-item
            label="账户名称："
            prop="name"
            :rules="{
              required: true,
              trigger: 'blur',
              validator: validate.diaAccountName,
            }"
          >
            <el-input maxlength="20" v-model="dialogObj.accountName" placeholder="请输入自定义账户名称，限20个字" />
          </el-form-item>
        </el-form>
      </div>
      <template #footer>
        <div class="dialog-footer">
          <el-button type="primary" @click="handleSaveAdd">{{ dialogObj.type === 'add' ? '创建' : '编辑' }}</el-button>
          <el-button @click="dialogObj.show = false">取消</el-button>
        </div>
      </template>
    </el-dialog>
    <el-dialog center title="新增广告位" v-model="recommonDialogObj.show">
      <el-form label-width="100px">
        <!-- <el-form-item label="推荐位名称" required>
          <el-input style="width: 180px" v-model="recommonDialogObj.diaform.title" placeholder="请输入" :maxlegth="8" show-word-limit />
          限8个字
        </el-form-item> -->
        <el-form-item label="广告位icon" required>
          <mcCropper :options="recommonDialogObj.iconOptions" @submit="cropimageSubmit" :key="recommonDialogObj.iconOptions.initImgUrl" />
        </el-form-item>
        <el-form-item label="打开内容" required>
          <System
            ref="editSysAd"
            :isPianYi="true"
            :sysOption="sysOption"
            :isSelect="false"
            :sysFuncId="recommonDialogObj.diaform.sysFunctionID || ''"
            :sysRes="recommonDialogObj.resobj"
            :mallID="projectId"
            @typeHandle="typeHandle"
            tip="请选择消息跳转地址"
          ></System>
        </el-form-item>
        <el-form-item label="展示权重">
          <el-input-number style="width: 180px" :precision="0" controls-position="right" :step="1" :min="0" v-model="recommonDialogObj.diaform.rank" placeholder="请输入" maxlegth="8"></el-input-number>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="recommonDialogObj.show = false">取消</el-button>
        <el-button v-loading.fullscreen.lock="fullscreenLoading" type="primary" @click="dialogBtnsHandler">确定</el-button>
      </template>
    </el-dialog>
  </div>
  <el-dialog center title="资金账户签约" v-model="authDia.authObj.show" width="50%">
    <el-form>
      <el-form-item label="资金账号主体名称" required>
        <el-input style="width: 400px" v-model="authDia.authObj.name" :maxlength="20" placeholder="请输入账号主体名称，限20 个字"></el-input>
        <el-col><el-text type="danger">签约时可扫描支付宝签约授权码，需要资金账号主体扫码进行签约</el-text></el-col>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="authDia.authObj.show = false">取消</el-button>
      <el-button v-loading.fullscreen.lock="fullscreenLoading" type="primary" @click="authDiaHandler('auth')">去签约</el-button>
    </template>
  </el-dialog>
  <el-dialog center title="创建商户代充资金账户" v-model="authDia.accountObj.show">
    <el-form label-width="140">
      <el-form-item label="选择资金账号主体" required>
        <el-select style="width: 400px" v-model="authDia.accountObj.zhuti" placeholder="请选择">
          <el-option v-for="item in zhutiArr" :label="item.signName" :value="item.id"> </el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="账户名称" required>
        <el-input style="width: 400px" v-model="authDia.accountObj.name" :maxlength="20" placeholder="请输入账户名称，限20 个字"></el-input>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="authDia.accountObj.show = false">取消</el-button>
      <el-button v-loading.fullscreen.lock="fullscreenLoading" type="primary" @click="authDiaHandler('create')">创建</el-button>
    </template>
  </el-dialog>
</template>
<script lang="ts" setup>
import dayjs from 'dayjs'
import System from '@/components/System/index.vue'
import { ElMessage } from 'element-plus'
import clipboard3 from 'vue-clipboard3'
import { Plus, EditPen } from '@element-plus/icons-vue'
import { mcEditor } from 'mc_editor_v3'
import { mcCropper } from 'mc_cropper_v3'
const imgUrl = ref(config.upload)
const loadingObj = ref<any>(null)
const fullscreenLoading = ref(false)
const recommonDialogObj = ref<any>({
  show: false,
  tableData: [],
  diaform: {
    image: '',
    rank: '',
    sysFunctionDesc: '',
    sysFunctionID: '',
    sysFunctionUrl: '',
    title: '',
    saveTime: '',
  },
  type: 'edit', //add
  index: 0,
  iconOptions: {
    uploadType: 'topBottom',
    content: '建议尺寸：为212*280px,1MB以内，jpg/png格式。最多可上传1张',
    maxSize: 2,
    autoCrop: true,
    autoCropWidth: 212,
    autoCropHeight: 280,
    fixedNumber: [212, 280],
    initImgUrl: '',
  },
  resobj: {},
})
const recPositionIndex = ref([1])
const recPostionArr = ref<any>([
  {
    ids: 1,
    name: '支付结果页',
    disabled: true,
  },
])
const sysOption: any = reactive([
  { value: 0, text: '无', show: true },
  { value: 1, text: '系统功能', show: true },
  { value: 2, text: '自定义链接', show: true },
])
let sysRes: any = ref(null)
let sysRes1: any = ref(null)
let editSys: any = ref<InstanceType<typeof System> | null>(null)
let editSys1: any = ref<InstanceType<typeof System> | null>(null)
let editSysAd: any = ref<InstanceType<typeof System> | null>(null)
const { toClipboard } = clipboard3()
let fileList1 = ref<UploadUserFile[]>([])
let fileList2 = ref<UploadUserFile[]>([{ url: 'https://i1-crm.joycity.mobi//mc/8e1d8615-33f8-4d36-b166-4209a02b3062_800x1_3_0_0.png', name: '' }])
const route = useRoute()
const router = useRouter()
const projectId = ref(route.query.mallID || 0)
const groupId = ref(route.query.mgroupID || 0)
const ruleFormRef = ref<FormInstance>()
const ruleForm2Ref = ref<FormInstance>()
const dialogRef = ref<any>()
const configType = ref<any>('second')
const authDia = ref<any>({
  authObj: {
    show: false,
    name: '',
  },
  accountObj: {
    show: false,
    zhuti: '',
    name: '',
    type: '',
    id: '',
  },
})
const zhutiArr = ref<any>([
  // { signName: '大悦城', id: '1', showInput: false,agreementId:'1' },
  // { signName: '朝阳大悦城', id: '2', showInput: false,agreementId:'2' },
  // { signName: '西安大悦城', id: '3', showInput: false ,agreementId:'3'},
])
const formData = ref<any>({
  id: 0,
  mallId: projectId.value,
  name: '专用金',
  groupFund: false,
  serviceTel: '',
  prefixMobile: '',
  suffixMobile: '',
  serviceTelType: 2,
  useDesc: '',
  agreement: '',
  comLicen: false,
  listPoster: '',
  walletSysfunctionResID: '',
  myWalletPoster: 'https://i1-crm.joycity.mobi//mc/8e1d8615-33f8-4d36-b166-4209a02b3062_800x1_3_0_0.png',
  listurl: `${config.mdomain}/a/alipayfund/${projectId.value}/fundlist`,
  qianbaourl: `${config.mdomain}/a/alipayfund/${projectId.value}/mywallet`,
  openRecPosition: false,
  recPositionImage: '',
  recPositionIndex: [],
  sysfunctionResID: '',
  myWalletPublicize: '',
  tagName: '转入有礼',
  sysFunctionModelList: [],
})
const formDataAdvance = ref<any>({
  alipayAppId: '',
  alipayPrivateKey: '',
  alipayPublicKey: '',
  mallId: projectId.value,
  id: 0,
  accountdata: [],
  agreementId: '',
  hasNFC: false,
  hasPayBill: false,
  verifyChannel: [],
  commerceMallId: '',
})
const dialogObj = ref({
  tit: '',
  show: false,
  type: 'add', //editor
  accountName: '',
  id: '',
})

const getSysData = async (type: string) => {
  if (type === 'AdsysFucntionID') {
    let result = {}
    try {
      const res1: any = await getSysfunctionResListApi({ resIDList: [recommonDialogObj.value.diaform.sysFunctionID] })
      if (res1.m === 1 && res1.d) {
        result = res1.d[0] || {}
      }
    } catch (e) {}
    recommonDialogObj.value.resobj = result
  } else {
    if (formData.value[type]) {
      let result = {}
      try {
        const res1: any = await getSysfunctionResListApi({ resIDList: [formData.value[type]] })
        if (res1.m === 1 && res1.d) {
          result = res1.d[0] || {}
        }
      } catch (e) {}
      type === 'sysfunctionResID' ? (sysRes.value = result) : (sysRes1.value = result)
    }
  }
}
// 监听外部配置值
watch(
  [() => formData.value.sysfunctionResID, () => formData.value.walletSysfunctionResID],
  (newValues, oldValues) => {
    if (newValues[0] !== oldValues[0]) {
      console.log('sysfunctionResID 发生了变化')
      // sysfunctionResID 发生变化时的处理逻辑
      getSysData('sysfunctionResID')
    }
    if (newValues[1] !== oldValues[1]) {
      console.log('anotherProperty 发生了变化')
      // anotherProperty 发生变化时的处理逻辑
      getSysData('walletSysfunctionResID')
    }
  },
  {
    immediate: true,
    // deep: true,
  }
)
watch([() => formData.value.prefixMobile, () => formData.value.suffixMobile], (newValues, oldValues) => {
  formData.value.serviceTel = formData.value.serviceTelType == 1 ? `${formData.value.prefixMobile}-${formData.value.suffixMobile}` : formData.value.serviceTel
})

const typeHandle = (CmsType: any) => {
  console.log(CmsType, 'typeHandle')
}
onMounted(() => {
  getAdvanceConfigData()
  if (route.query.sign) {
    getNotify()
  }
})
const getNotify = async () => {
  const url = window.location.href.split('?')[1]
  const res: any = await alipayAgreementSignNotifyAPI({ mallId: projectId.value, urlContent: url })
}
function changeTabs(tab: any, event: Event) {
  configType.value = tab.props.name || ''
  if (tab.props.name == 'first') {
    getConfigData()
  } else {
    getAdvanceConfigData()
  }
}
async function handleCopy(params: string) {
  try {
    await toClipboard(params)
    ElMessage.success('复制成功')
  } catch {
    ElMessage.error('复制失败')
  }
}
async function getConfigData() {
  const res: any = await getBasicConfigAPI({ mallId: projectId.value })
  if (res?.bizCode === 1 && res?.data) {
    if (res.data.serviceTelType == 1) {
      //固定电话时候处理
      formData.value.prefixMobile = res.data.serviceTel?.split('-')[0]
      formData.value.suffixMobile = res.data.serviceTel?.split('-')[1]
    }
    fileList1.value = res.data.recPositionImage ? [{ url: formatImgUrl(res.data.recPositionImage, '710', '360', 1, 90, '_raw'), name: '' }] : []
    fileList2.value = res.data.myWalletPoster ? [{ url: res.data.myWalletPoster?.indexOf('config.picdomain') > -1 ? res.data.myWalletPoster : formatImgUrl(res.data.myWalletPoster, '636', '320', 1, 90, '_raw'), name: '' }] : []
    formData.value = { ...formData.value, ...res.data }
  }
}
// 获取商户账号
const getAccountList = async () => {
  const res: any = await getConfigRechargeAccountAPI({ agreementId: formDataAdvance.value.agreementId, mallId: projectId.value, groupId: groupId.value })
  if (res.bizCode == 1 && res?.data) {
    formDataAdvance.value.accountdata = res.data
  } else {
    formDataAdvance.value.accountdata = []
  }
}
async function getAdvanceConfigData() {
  const res: any = await getAdvanceConfigAPI({ mallId: projectId.value })
  if (res?.bizCode === 1 && res?.data) {
    if (res.data.hasGroup) {
      ElMessageBox({
        title: '提示',
        message: '此页面配置权限已由集团统一接管',
        showClose: false,
        confirmButtonText: '关闭',
        center: true,
        type: 'warning',
        callback: () => {
          router.push({
            name: 'alipayfund-tempList',
            query: { mallID: projectId.value },
          })
        },
      })
      return
    }
    const { hasNFC, hasPayBill } = res.data
    let channelArr = []
    if (hasNFC) {
      channelArr.push('hasNFC')
    }
    if (hasPayBill) {
      channelArr.push('hasPayBill')
    }
    res.data.verifyChannel = channelArr
    for (const [key, value] of Object.entries(res.data)) {
      // 如果属性值不为null，则赋值给a中的对应属性
      // 否则，赋值为空字符串
      if (value !== null) {
        formDataAdvance.value[key] = value
      }
    }
    console.log(formDataAdvance.value)
    // formDataAdvance.value = { ...res.data }
  }
  getAuthorizedList()
}

const validate = {
  validateMolibe: (rule, value, callback) => {
    // 手机号正则
    debugger
    let regExp = /^1[3-9]\d{9}$/
    //固定电话区号正则
    let regionExp = /^0\d{2,3}$/
    //固定电话尾号正则
    let telpExp = /^\d{7,8}$/
    if (formData.value.serviceTelType == 2) {
      if (isNullOrEmpty(formData.value.serviceTel)) {
        callback(new Error('请填写客服电话'))
      }
      if (!regExp.test(formData.value.serviceTel + '')) {
        callback(new Error('请填写正确的客服电话'))
      }
    } else {
      if (isNullOrEmpty(formData.value.prefixMobile)) {
        callback(new Error('请填写区号'))
      }
      if (isNullOrEmpty(formData.value.suffixMobile)) {
        callback(new Error('请填写固定电话'))
      }
      if (!regionExp.test(formData.value.prefixMobile + '')) {
        callback(new Error('请填写正确的区号'))
      }
      if (!telpExp.test(formData.value.suffixMobile + '')) {
        callback(new Error('请填写正确的固定电话'))
      }
    }
    callback()
  },
  agreementValidate: (rule, value, callback) => {
    if (formData.value.comLicen && value.length < 8) {
      callback(new Error('请输入隐私协议'))
      return
    }
    callback()
  },
  diaAccountName: (rule, value, callback) => {
    if (dialogObj.value.accountName.length < 1) {
      callback(new Error('请输入自定义账户名称'))
      return
    }
    callback()
  },
}
function handlePhoneChange(e) {
  ruleFormRef.value?.clearValidate()
  // rules.serviceTel
}
const rules2 = reactive<FormRules>({
  commerceMallId: [{ required: true, trigger: 'blur', message: '请输入支付宝商圈ID' }],
  verifyChannel: [{ required: true, trigger: 'change', message: '请至少选择一个专用金核销渠道' }],
  alipayAppId: [{ required: true, trigger: 'blur', message: '请输入支付宝场景钱包APPID' }],
  alipayPrivateKey: [{ required: true, trigger: 'blur', message: '请输入应用私钥' }],
  alipayPublicKey: [{ required: true, trigger: 'blur', message: '请输入支付宝公钥' }],
})
const rules = reactive<FormRules>({
  name: [{ required: true, trigger: 'blur', message: '请输入业务名称' }],
  serviceTel: [
    { required: formData.value.serviceTelType == 2, trigger: 'blur', message: '请输入客服号码' },
    { trigger: 'blur', validator: validate.validateMolibe },
  ],
  // serviceTelType: [
  //   { required: true, trigger: 'change', message: '请输入' },
  //   { trigger: 'change', validator: validate.validateMolibe },
  // ],
  agreement: [{ trigger: 'change', validator: validate.agreementValidate }],
})
function handleImage(e: any, type: string) {
  if (type === 'fileList1') {
    fileList1.value = e
    formData.value.recPositionImage = e[0]?.filePath
  } else {
    fileList2.value = e
    formData.value.myWalletPoster = e[0]?.filePath
  }
}
const editSysValidate = async (type: any) => {
  const formEL: any = type
  return new Promise((resolve) => {
    formEL?.getRefForm().validate((valid, fields) => {
      if (valid) {
        let data = formEL.getData()
        return resolve(data)
      } else {
        return resolve('')
      }
    })
  })
}

const handleEditSys = async (sysValue: any) => {
  const d: any = await editSysValidate(sysValue)
  if (d) {
    try {
      const res: any = await updateSysfunctionResApi({
        updateList: [
          {
            MallID: projectId.value,
            ...d,
          },
        ],
      })
      if (res.m === 1 && res.d) {
        let [sysFuncId] = res.d || []
        return sysFuncId
      }
    } catch (e) {
      return ''
    }
  }
}
const handleSubmit = useDebounce(async (formEl: FormInstance | undefined) => {
  console.log(editSys1.value, 'editSys1')

  loadingObj.value = ElLoading.service({
    lock: true,
    text: 'Loading',
    background: 'rgba(0, 0, 0, 0.7)',
  })
  if (!formEl) {
    loadingObj.value?.close()
    return
  }
  if (formData.value.openRecPosition && isNullOrEmpty(formData.value.recPositionImage)) {
    loadingObj.value?.close()
    ElMessage.error('请配置推荐位图片')
    return
  }
  formData.value.recPositionIndex = recPositionIndex.value
  await formEl.validate(async (valid: any, fields: any) => {
    if (valid) {
      if (editSys.value) {
        formData.value.sysfunctionResID = await handleEditSys(editSys.value)
      }
      if (editSys1.value) {
        formData.value.walletSysfunctionResID = await handleEditSys(editSys1.value)
      }
      submitData()
      // }
    } else {
      loadingObj.value?.close()
      ElMessage.error('输入字段有误，请修改后重新提交')
    }
  })
})
const handleSubmit2 = useDebounce(async (formEl: FormInstance | undefined) => {
  loadingObj.value = ElLoading.service({
    lock: true,
    text: 'Loading',
    background: 'rgba(0, 0, 0, 0.7)',
  })
  if (!formEl) return
  await formEl.validate((valid: any, fields: any) => {
    if (valid) {
      submitData2()
    } else {
      loadingObj.value?.close()
      ElMessage.error('输入字段有误，请修改后重新提交')
    }
  })
})
async function submitData() {
  // formData.value.serviceTel = formData.value.serviceTelType == 1 ? `${formData.value.prefixMobile}-${formData.value.suffixMobile}` : formData.value.serviceTel
  const res: any = await basicConfigFixAPI(formData.value)
  if (res?.bizCode === 1) {
    ElMessage.success('提交成功')
  }
  loadingObj.value?.close()
}
async function submitData2() {
  let { verifyChannel, hasNFC, hasPayBill } = formDataAdvance.value
  hasNFC = verifyChannel.includes('hasNFC')
  hasPayBill = verifyChannel.includes('hasPayBill')
  const res: any = await advanceConfigFixAPI({ ...formDataAdvance.value, hasNFC, hasPayBill })
  if (res?.bizCode === 1) {
    ElMessage.success('提交成功')
  }
  loadingObj.value?.close()
}
async function handleAccountTable(type: string, item: any) {
  if (type === 'del') {
    ElMessageBox({
      title: '',
      message: '当前账户关联的专用金模板已上线，请先下线专用金模板后再操作',
      showCancelButton: true,
      confirmButtonText: '去操作',
      cancelButtonText: '取消',
    }).then((Action: any) => {
      if (Action === 'confirm') {
      }
    })
  } else if (type === 'editor') {
    dialogObj.value.show = true
    dialogObj.value.tit = '编辑商户代充资金账户'
    dialogObj.value.type = 'editor'
    dialogObj.value.accountName = item.accountName
    dialogObj.value.id = item.id
    dialogRef.value.clearValidate()
  }
}
const isDisabled = ref(false)
//查询账号余额  10s内只允许调用一次接口
const checkAccountBalance = async (item: any) => {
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
  isDisabled.value = true
  const res: any = await getConfigAccountBalaceAPI({ id: item.id, mallId: projectId.value })
  if (res.bizCode === 1) {
    ElMessage.success('刷新成功')
    item.currentBalance = res.data
  }
  loading.close()
  setTimeout(() => {
    isDisabled.value = false
  }, 10000)
}
/**
 * 添加新账号
 */
const addNewcountHandler = () => {
    authDia.value.accountObj.show = true

  // dialogObj.value.show = true
  // dialogObj.value.tit = '创建商户代充资金账户'
  // dialogObj.value.type = 'add'
  // dialogObj.value.accountName = ''
  // dialogRef.value?.clearValidate()
}
//新增/编辑账号
const handleSaveAdd = async () => {
  const res: any = await addOrEditorRechargeAccountAPI({ accountName: dialogObj.value.accountName, id: formDataAdvance.value.agreementId, mallId: projectId.value })
  if (res.bizCode === 1) {
    ElMessage.success(dialogObj.value.type === 'add' ? '创建成功' : '修改成功')
    dialogObj.value.show = false
    getAccountList()
  } else {
    ElMessage.error(res?.msg || '操作失败，请重试')
  }
}
//授权生成二维码
const handleAlipaySign = async () => {
    authDia.value.authObj.show = true

}
//图片裁剪组件确定
const cropimageSubmit = (e: any) => {
  recommonDialogObj.value.diaform.image = e.fullPath
  recommonDialogObj.value.iconOptions.initImgUrl = e.fullPath
}
//保存广告位
const dialogBtnsHandler = async () => {
  // if (recommonDialogObj.value.diaform.title === '') {
  //   ElMessage.error('请输入推荐位名称')
  //   return
  // } else if (recommonDialogObj.value.diaform.title?.length > 6) {
  //   ElMessage.error('推荐位名称最多输入6个字')
  //   return
  // }

  if (isNullOrEmpty(recommonDialogObj.value.diaform.image)) {
    ElMessage.error('请上传广告位图片')
    return
  }
  const { ResDesc, CmsType, Url } = editSysAd.value?.result
  let sysDesc = ResDesc
  if (CmsType === 2) {
    sysDesc = Url
    recommonDialogObj.value.diaform.sysFunctionUrl = Url
  }
  recommonDialogObj.value.diaform.sysFunctionDesc = sysDesc
  if (isNullOrEmpty(recommonDialogObj.value.diaform.sysFunctionDesc) && CmsType != 0) {
    ElMessage.error('请选择打开内容')
    return
  }
  fullscreenLoading.value = true
  recommonDialogObj.value.diaform.saveTime = dayjs().valueOf()
  if (editSysAd.value) {
    recommonDialogObj.value.diaform.sysFunctionID = await handleEditSys(editSysAd.value)
    if (isNullOrEmpty(formData.value.sysFunctionModelList) || formData.value.sysFunctionModelList?.length < 1) {
      formData.value.sysFunctionModelList = []
      formData.value.sysFunctionModelList.push({
        ...recommonDialogObj.value.diaform,
      })
    } else {
      if (recommonDialogObj.value.type === 'add') {
        formData.value.sysFunctionModelList.push({
          ...recommonDialogObj.value.diaform,
        })
      } else {
        formData.value.sysFunctionModelList[recommonDialogObj.value.index] = recommonDialogObj.value.diaform
      }
    }
    fullscreenLoading.value = false
    recommonDialogObj.value.show = false
  }
}
//操作按钮
const tabaleBtnsHandler = async (index: number, type: string) => {
  if (type === 'edit') {
    //编辑
    recommonDialogObj.value.type = 'edit'
    recommonDialogObj.value.index = index
    recommonDialogObj.value.iconOptions.initImgUrl = formData.value.sysFunctionModelList[index].image
    recommonDialogObj.value.diaform = formData.value.sysFunctionModelList[index]
    await getSysData('AdsysFucntionID')
    recommonDialogObj.value.show = true
  } else if (type === 'delete') {
    //删除
    ElMessageBox({
      title: '提示',
      type: 'warning',
      message: '确定删除此广告位吗？,',
    }).then((Action: any) => {
      if (Action === 'confirm') {
        formData.value.sysFunctionModelList.splice(index, 1)
      }
    })
  }
}
const addPositionBtns = () => {
  if (formData.value.sysFunctionModelList?.length >= 10) {
    ElMessage.error('最多添加10个推荐广告位')
    return
  }
  recommonDialogObj.value.resobj = {}
  recommonDialogObj.value.iconOptions.initImgUrl = ''
  recommonDialogObj.value.type = 'add'
  recommonDialogObj.value.diaform = {
    title: '',
    image: '',
    rank: 0,
    sysFunctionDesc: '',
    sysFunctionID: '',
    sysFunctionUrl: '',
  }
  recommonDialogObj.value.show = true
}
const getAuthorizedList = async () => {
  const res: any = await alipayGetAuthorizedListAPI({ mallId: projectId.value, groupId: groupId.value })
  if (res.bizCode === 1 && res.data?.length) {
    zhutiArr.value = res.data.map((item: any) => {
      return { ...item, showInput: false }
    })
    formDataAdvance.value.agreementId = res.data[0].agreementId
    getAccountList()
  }
}
const authDiaHandler = async (type: string, item?: any) => {
  if (type === 'auth') {
    //授权弹框
    if (!authDia.value.authObj.name) {
      ElMessage.error('请输入授权名称')
      return
    }
    const res: any = await userAgreementSignCreateQRCodeAPI({ mallId: projectId.value, groupId: groupId.value, signName: authDia.value.authObj.name })
    if (res?.bizCode === 1) {
      window.open(res.data, 'blank')
    }
  } else if (type === 'create') {
    //添加账号
    if (!authDia.value.accountObj.name) {
      ElMessage.error('请输入账户名称')
      return
    }
    if (isNullOrEmpty(authDia.value.accountObj.zhuti)) {
      ElMessage.error('请选择主体')
      return
    }
    const res: any = await addOrEditorRechargeAccountAPI({ accountName: authDia.value.accountObj.name, id: dialogObj.value.id, agreementId: authDia.value.accountObj.zhuti, mallId: projectId.value, groupId: groupId.value })
    if (res.bizCode === 1) {
      ElMessage.success(authDia.value.accountObj.type === 'editor' ? '编辑成功' : '创建成功')
      authDia.value.accountObj.show = false
      getAccountList()
    } else {
      ElMessage.error(res?.msg || '操作失败，请重试')
    }
  } else if (type === 'editor') {
    //编辑
    authDia.value.accountObj.show = true
    authDia.value.accountObj.name = item.accountName
    authDia.value.accountObj.zhuti = formDataAdvance.value.agreementId
    authDia.value.accountObj.type = 'editor'
    authDia.value.accountObj.id = item.id
  }
}
const handletabsDBclick = async (type: string, data: any) => {
  console.log(data, 'data双击了')
  if (type === 'btn') {
    data.showInput = true
  } else {
    data.showInput = false
    //
    const res: any = await alipayupdateAuthorizedNameAPI({ groupId: groupId.value, mallId: projectId.value, id: data.id, name: data.signName })
    if (res.bizCode === 1) {
      ElMessage.success('修改成功')
    }
  }
}
//账号管理切换后需要重新根据当前id 拉取数据
const handleTabaschange = (tab: any, event: any) => {
  // console.log(tab,event,'tab')
  formDataAdvance.value.agreementId = tab.props.name
  getAccountList()
}
</script>
<style lang="scss">
.mp-tips {
  color: #c0c4cc;
  font-size: 12px;
  line-height: 20px;
}
</style>
