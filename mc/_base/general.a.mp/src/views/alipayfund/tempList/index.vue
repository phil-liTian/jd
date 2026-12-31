<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>专用金模板管理</h1>
      </div>
      <div class="mg-tabcon-box">
        <div class="mg-search-box">
          <el-form ref="searchFormRef" label-width="120px" :model="listHeaders">
            <el-row>
              <el-col :span="6">
                <el-form-item label="模板名称" prop="name">
                  <el-input v-model="listHeaders.name" placeholder="模板名称" clearable />
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="模板ID" prop="id">
                  <el-input type="number" v-model="listHeaders.id" clearable placeholder="模板ID" />
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="状态" prop="tempStatus">
                  <el-select v-model="listHeaders.tempStatus" clearable placeholder="请选择状态">
                    <el-option v-for="item in tempStatusArr" :key="item.id" :value="item.id"
                      :label="item.name"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="6" v-if="activeName === 'ctc'">
                <el-form-item label="专用金分类" prop="categoryId">
                  <el-select v-model="listHeaders.categoryId" style="max-width: 100%" clearable placeholder="请选择专用金分类">
                    <el-option v-for="item in categoryList" :key="item.id" :value="item.id"
                      :label="item.name"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="支付宝钱包ID" prop="walletTemplateId">
                  <el-input v-model="listHeaders.walletTemplateId" clearable placeholder="支付宝钱包ID" />
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="适用范围" prop="verifiType">
                  <el-select v-model="listHeaders.verifiType" style="width: 100%" clearable placeholder="请选择适用范围">
                    <el-option v-for="item in verifyArr" :key="item.id" :value="item.id" :label="item.name"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="充值奖励" prop="payBonus">
                  <el-select v-model="listHeaders.payBonus" style="width: 100%" clearable placeholder="请选择充值奖励">
                    <el-option :value="-1" label="全部"></el-option>
                    <el-option :value="1" label="已开启"></el-option>
                    <el-option :value="0" label="未开启"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="专用金额度" prop="maxPayMoneyCeil" v-if="activeName === 'ctc'">
                  <el-input style="width: 200px" v-model="listHeaders.minPayMoneyCeil" placeholder="额度" number
                    clearable /> --
                  <el-input style="width: 200px" v-model="listHeaders.maxPayMoneyCeil" placeholder="额度" number
                    clearable />
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="default" type="primary" plain icon="Search" round @click="handleSearch">查询</el-button>
              <el-button size="default" type="primary" plain icon="RefreshLeft" round
                @click="handleReset(searchFormRef)">重置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <template v-if="!groupConfig">
            <el-button style="margin-right: 15px" type="primary" @click="hanleAdd">新增专用金模板</el-button>
            <el-button v-if="checkPermission('Category')" style="margin-right: 15px" type="primary"
              @click="handleCategrate">分类管理</el-button>
          </template>
          <template v-else>
            <el-button style="margin-right: 15px" type="primary" @click="importGroupTemplate">导入集团专用金模板</el-button>
          </template>
          <el-button v-if="advanceConfigObj?.hasNFC && checkPermission('NFCShop')" style="margin-right: 15px" type="primary"
            @click="NFCHnadler">NFC设备商户列表</el-button>
        </div>
        <div class="mg-result-box">
          <el-tabs v-model="activeName" class="demo-tabs">
            <el-tab-pane label="用户直充" name="ctc" />
            <el-tab-pane label="商户代充" name="btc" />
          </el-tabs>
          <el-table v-if="activeName === 'ctc'" :data="listTable.data" ref="multipleTable" stripe highlight-current-row>
            <el-table-column label="模板名称" width="180" prop="name">
              <template v-slot="scope">
                <span>{{ scope.row.name }}</span>
                <!-- <el-button link :disabled="scope.row.groupTemplate" icon="EditPen" @click="handleTemplateEditor(scope.row, 'editor', 'name')" style="margin-left: 6px"> </el-button> -->
              </template>
            </el-table-column>
            <el-table-column label="模板ID" width="180" prop="id"> </el-table-column>
            <el-table-column label="支付宝钱包ID" width="250" prop="walletTemplateId" />
            <el-table-column label="专用金分类" width="180" prop="categoryName" />
            <el-table-column label="服务模式" width="180" prop="serviceType">
              <template v-slot="scope">
                <span>{{ scope.row.serviceType === 1 ? '用户直充' : '商户代充' }}</span>
              </template>
            </el-table-column>
            <el-table-column label="专用金额度（元）" width="180" prop="payMoneyCeil"></el-table-column>
            <el-table-column label="充值奖励" width="180" prop="payBonus">
              <template v-slot="scope">
                <span>{{ scope.row.payBonus ? '已配置' : '未配置' }}</span>
              </template>
            </el-table-column>
            <el-table-column label="已开通总数" width="180" prop="openCount"> </el-table-column>
            <el-table-column label="已充值总数" width="180" prop="payCount"> </el-table-column>
            <el-table-column label="适用范围" width="180" prop="verifiType">
              <template v-slot="scope">
                <span>{{verifyArr.find((item: any) => item.id === scope.row.verifiType)?.name}}</span>
              </template>
            </el-table-column>
            <el-table-column label="权重" width="110" prop="weight">
              <template v-slot="scope">
                <span>{{ scope.row.weight }}</span>
                <el-button link :disabled="scope.row.groupTemplate" icon="EditPen"
                  @click="handleTemplateEditor(scope.row, 'editor', 'weight')" style="margin-left: 6px"> </el-button>
              </template>
            </el-table-column>
            <el-table-column label="更新时间" width="180" prop="updateTime"> </el-table-column>
            <el-table-column label="操作人" width="150" prop="updator"> </el-table-column>
            <el-table-column label="状态" width="110" prop="tempStatus">
              <template v-slot="scope">
                <span>{{tempStatusArr.find((item: any) => item.id === scope.row.tempStatus)?.name}}</span>
              </template>
            </el-table-column>
            <el-table-column fixed="right" min-width="180" label="操作">
              <template v-slot="scope">
                <el-space wrap>
                  <el-button type="primary" link primary
                    @click="hanleStatus(scope.row.tempStatus, scope.row, item, scope.row.serviceType)"
                    v-for="(item, index) in handleGroupItem(statusObj[`${scope.row.tempStatus}${listHeaders.serviceType}`], scope.row)"
                    :key="index">{{ item }}
                  </el-button>
                  <el-button type="primary" v-if="checkPermission('ResetPerUserLimit')" link
                    @click="hanleStatus(scope.row.tempStatus, scope.row, 'resetWard', scope.row.serviceType)">奖励重置</el-button>
                </el-space>
              </template>
            </el-table-column>
          </el-table>
          <el-table v-else :data="listTable.data" ref="multipleTable" stripe highlight-current-row>
            <el-table-column label="模板名称" width="180" prop="name">
              <template v-slot="scope">
                <span>{{ scope.row.name }}</span>
                <!-- <el-icon @click="handleTemplateEditor(scope.row, 'editor', 'name')" style="margin-left: 6px">
                  <EditPen />
                </el-icon> -->
              </template>
            </el-table-column>
            <el-table-column label="模板ID" width="180" prop="id"> </el-table-column>
            <!-- <el-table-column label="支付宝钱包ID" width="250" prop="walletTemplateId" />
            <el-table-column label="服务模式" width="180" prop="serviceType">
              <template v-slot="scope">
                <span>{{ scope.row.serviceType === 1 ? '用户直充' : '商户代充' }}</span>
              </template>
            </el-table-column> -->
            <el-table-column label="累计投放库存" width="180" prop="totalCount" />
            <el-table-column label="累计投放总额（元）" width="180" prop="moneyPool" />
            <el-table-column label="累计制卡总数" width="180" prop="totalDeployed" />
            <!-- <el-table-column v-if="!groupConfig" label="账户余额（元）" width="180" prop="accountCurrentBalance" />
            <el-table-column v-if="!groupConfig" label="资金池账户名称" width="180" prop="rechargeAccountName" />
            <el-table-column v-if="!groupConfig" label="资金池账户ID" width="180" prop="rechargeAccountNo" /> -->
            <!-- <el-table-column label="总投放库存" width="180" prop="totalCount" /> -->
            <!-- <el-table-column label="可用库存" width="180" prop="leftTotalCount">
              <template v-slot="scope">
                <el-button link @click="handleShowDialogStore(scope.row)">
                  {{ scope.row.leftTotalCount
                  }}<el-icon>
                    <EditPen />
                  </el-icon>
                </el-button>
              </template>
            </el-table-column> -->
            <!-- <el-table-column label="专用金激活截止时间" width="180" prop="moneyActivateEndTime" /> -->
            <el-table-column label="适用范围" width="180" prop="verifiType">
              <template v-slot="scope">
                <span>{{verifyArr.find((item: any) => item.id === scope.row.verifiType)?.name}}</span>
              </template>
            </el-table-column>
            <el-table-column label="更新时间" width="180" prop="updateTime" />
            <el-table-column label="操作人" width="150" prop="updator" />
            <el-table-column label="状态" width="110" prop="tempStatus">
              <template v-slot="scope">
                <span>{{tempStatusArr.find((item: any) => item.id === scope.row.tempStatus)?.name}}</span>
              </template>
            </el-table-column>
            <el-table-column fixed="right" min-width="180" label="操作">
              <template v-slot="scope">
                <el-space wrap>
                  <el-button type="primary" link
                    @click="hanleStatus(scope.row.tempStatus, scope.row, item, scope.row.serviceType)"
                    v-for="(item, index) in handlefilterItem(scope.row)" :key="index">{{ item }} </el-button>
                </el-space>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination v-model:page="listTable.pageIndex" v-model:limit="listTable.pageSize"
            :total="listTable.totalCount" @pagination="doPagination" />
        </div>
      </div>
    </div>
  </div>
  <el-dialog title="投放" v-model="dialogFormShow" width="30%">
    <el-row>
      <el-col :span="6">
        <el-upload key="userupload" action="#" :limit="1" :file-list="fileList" :http-request="(res) => {
            uploadFileHandle(res)
          }
          " ref="uploadEl">
          <el-button type="primary" :icon="Upload">点击上传</el-button>
        </el-upload>
      </el-col>
      <el-col :span="6">
        <a href="/a/general/template/投放名单模板.xlsx" download="投放名单模板.xlsx">
          <el-button type="success" :icon="Download"> 模板下载 </el-button>
        </a>
      </el-col>
      <el-col :span="6">
        <el-button type="info" :icon="Notebook" @click="toPutIn">投放记录</el-button>
      </el-col>
    </el-row>
    <template #footer>
      <div class="dialog-footer">
        <el-button @click="dialogFormShow = false">取消</el-button>
        <el-button type="primary" @click="putInClick" :loading="isPuting">保 存</el-button>
      </div>
    </template>
  </el-dialog>
  <el-dialog title="编辑" v-model="dialogObj.show" width="40%">
    <div class="mg-tabcon-box">
      <el-form :model="addheaders" label-width="100px" ref="ruleFormRef">
        <el-form-item label="分类名称：" required prop="name" :rules="{
          message: '请输入分类名称',
        }" v-if="dialogObj.etype === 'name'">
          <el-input maxlength="8" v-model="addheaders.name" placeholder="请输入分类名称，限8个字" />
        </el-form-item>
        <el-form-item label="权重：" prop="weight" v-if="dialogObj.etype === 'weight'">
          <el-input type="number" v-model="addheaders.weight" />
        </el-form-item>
      </el-form>
    </div>
    <template #footer>
      <div class="dialog-footer">
        <el-button @click="dialogObj.show = false">取消</el-button>
        <el-button type="primary" @click="handleSaveAdd">保 存</el-button>
      </div>
    </template>
  </el-dialog>
  <el-dialog v-model="dialogCard.show" width="70%" center title="制卡单列表">
    <el-space direction="vertical">
      <el-button type="primary" link>提示：提交制卡单后，需要至支付宝后台操作确认制卡和下载卡密 </el-button>
      <el-table :data="dialogCard.data" style="width: 900px">
        <el-table-column label="制卡单编号" prop="generateNo" width="220" />
        <el-table-column label="卡面值" prop="faceValue" />
        <el-table-column width="130" label="卡数量（张）" prop="count" />
        <el-table-column width="160" label="用户绑卡截止时间" prop="moneyActivateEndTime" />
        <el-table-column width="170" label="卡密生成状态" prop="">
          <template v-slot="scope">
            <el-button :type="[3, 5].includes(scope.row.cardGenerateStatus) ? 'danger' : ''" link>{{
              scope.row.cardGenerateStatusStr }}</el-button>
          </template>
        </el-table-column>
        <el-table-column label="操作" prop="">
          <template v-slot="scope">
            <el-button type="primary" link @click="handlerCardStatusBtn(scope.row)">{{
              cardStatusHandler[scope.row.cardGenerateStatus] }}</el-button>
          </template>
        </el-table-column>
      </el-table>
      <!-- <div class="mg-pagination-box"> -->
      <!-- <pagination v-model:page="dialogCard.pageIndex" v-model:limit="dialogCard.pageSize" :total="dialogCard.totalCount" @pagination="doCardPagination" /> -->
      <!-- </div> -->
    </el-space>
    <template #footer>
      <el-button type="primary" @click="dialogCard.show = false">关闭</el-button>
    </template>
  </el-dialog>
  <el-dialog width="50%" v-model="dialogStore.show" :show-close="false">
    <el-form>
      <el-form-item>
        <el-row>
          <el-col :span="16">
            <el-button link> 当前已投放总额：{{ dialogStore.moneyPool }}元 </el-button>
          </el-col>
          <el-col :span="6">
            <el-button link type="primary"> 资金账户余额：{{ dialogStore.moneyPoolLeft }}元 </el-button>
          </el-col>
        </el-row>
      </el-form-item>
      <el-scrollbar height="300px">
        <template v-for="(item, index) in dialogStore.moneyFaceValues" :key="item.id">
          <el-form-item style="background-color: #eee; width: 100%" label-width="10">
            <el-row>专用金面值{{ index + 1 }}：{{ item.faceValue }}元，总投放库存：{{ item.count }}，可用库存：{{ item.leftCount }}
            </el-row>
          </el-form-item>
          <el-form-item label-width="20">
            <el-radio-group v-model="item.radioType">
              <el-radio :value="1">增加库存 <el-input-number v-model="item.addCount" controls-position="right"
                  size="default" :step="1" :min="0" /></el-radio>
              <el-radio :value="2" :disabled="item.candown">减少库存
                <el-input-number v-model="item.reduceCount" :disabled="item.candown" controls-position="right"
                  size="default" :step="1" :min="0" :max="item.count" />
              </el-radio>
            </el-radio-group>
          </el-form-item>
        </template>
      </el-scrollbar>
    </el-form>
    <template #footer>
      <div class="dialog-footer">
        <el-button type="primary" @click="handleSaveStore">保 存</el-button>
        <el-button @click="dialogStore.show = false">取消</el-button>
      </div>
    </template>
  </el-dialog>
  <el-dialog width="40%" v-model="urlDialog.show" title="领卡链接" center>
    <el-input v-model="urlDialog.url" readonly>
      <template #append><el-button type="primary" @click="handleCopy(urlDialog.url)" link>复制</el-button> </template>
    </el-input>
    <template #footer>
      <div class="dialog-footer">
        <el-button @click="urlDialog.show = false" type="primary">关闭</el-button>
      </div>
    </template>
  </el-dialog>
  <el-dialog width="50%" v-model="cardDialog.show" title="" center>
    <el-form label-width="220">
      <el-form-item v-if="cardDialog.type === 'time'" label="专用金激活截止时间：" label-width="220px">
        <el-date-picker v-model="cardDialog.date" type="date" placeholder="请选择" format="YYYY-MM-DD HH:mm:ss"
          value-format="YYYY-MM-DD HH:mm:ss" />&ensp;&ensp;前激活有效
      </el-form-item>
      <template v-if="cardDialog.type === 'confirm'">
        <el-form-item label-width="300"><el-text>专用金激活截止时间：</el-text></el-form-item>
        <el-form-item><el-text style="font-size: 24px">{{ cardDialog.date }}前激活有效</el-text></el-form-item>
      </template>
      <el-form-item>
        <el-text style="font-size: 12px" link type="danger">{{ cardDialog.tips }}</el-text>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="cardDialog.show = false">取消</el-button>
      <el-button @click="handleCardDiaBtns" type="primary">{{ cardDialog.footerText }}</el-button>
    </template>
  </el-dialog>
</template>
<script lang="ts" setup>
import clipboard3 from 'vue-clipboard3'
import { Search, EditPen, Upload, Download, Notebook } from '@element-plus/icons-vue'
import checkPermission from '@/utils/permission'
const route = useRoute()
const use_Router = useRouter()
const { toClipboard } = clipboard3()
const mallId = ref(route.query.mallID || 0)
const groupConfig = ref<any>() //获取是否集团配置
const searchFormRef = ref<FormInstance>()
const ruleFormRef = ref<FormInstance>()
const activeName = ref('ctc')
const dialogObj = ref({
  show: false,
  type: 'add',
  etype: '',
})
const urlDialog = ref({
  show: false,
  url: `${config.mdomain}/a/alipayfund/${mallId.value}/getcard?templateId&cardNo=`,
})
const dialogStore = ref<any>({
  show: false,
  moneyPoolLeft: 0, //账户余额
  moneyPool: 0, // 投放总额
  moneyFaceValues: [],
})
const dialogCard = ref({
  show: false,
  templateNo: '',
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})
const cardDialog = ref<any>({
  show: false,
  type: 'time', //confim
  date: '',
  tips: '',
  data: null,
  footerText: '确定',
})
const cardStatusHandler = ref<any>({
  0: '确认提交', // '待提交', // '待制卡',
  1: '去处理', // '已提交', // '已受理',
  2: '去处理', // '已提交', // '处理中',
  3: '重新提交', // '制卡异常', // '待重试', //处理失败，有异常
  4: '去处理', // '已生成', //'已完成',
  5: '', // '已取消', // '已取消',
})
const verifyArr = ref([
  { id: 0, name: '全部' },
  { id: 1, name: '全场通用（单项目）' },
  { id: 2, name: '按商户（单项目）' },
  { id: 3, name: '全场通用（集团）' },
  { id: 4, name: '按商户（集团）' },
])
const tempStatusArr = ref([
  { id: 0, name: '全部' },
  { id: 1, name: '草稿' },
  { id: 2, name: '已上线' },
  { id: 3, name: '已下线' },
])
const statusObj = ref<any>({
  11: ['编辑', '删除'], //草稿
  12: ['编辑', '删除'],
  21: ['下线', '查看', '编辑'], //上线
  22: ['下线', '查看', '投放名单', '制卡单管理', '导出领卡二维码'],
  31: ['上线', '编辑', '删除'], //下线
  32: ['上线', '编辑', '删除'], //下线
})
const dialogFormShow = ref(false)
const fileList = ref([])
const putInForm = ref({ url: '', id: 0, mallId: mallId.value })
const isPuting = ref(false)
const uploadFileHandle = useDebounce(async (obj: any) => {
  let res = await uploadFile(obj)
  putInForm.value.url = res.fullPath
})
function toPutIn() {
  use_Router.push({
    name: 'alipayfund-putinrecord',
    query: {
      mallID: mallId.value,
    },
  })
}

async function putInClick() {
  if (!putInForm.value.url) {
    ElMessage.error('请上传文件')
  }
  if (isPuting.value) {
    ElMessage.error('请勿重复点击')
    return
  }
  isPuting.value = true
  const res: any = await putintargetuserputInAPI(putInForm.value)
  if (res?.bizCode == 1) {
    ElMessage.success('投放成功')
    dialogFormShow.value = false
  }
  isPuting.value = false
}
//新增分类字段
const addheaders = ref<any>({
  name: '',
  weight: 0,
  id: 0,
  mallId: mallId.value,
})
//列表
let listTable = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
  listLoading: true,
})
//查询条件
let listHeaders = ref<any>({
  pageIndex: 1,
  pageSize: 10,
  mallId: mallId.value,
  name: '',
  id: '',
  payBonus: '',
  categoryId: '',
  tempStatus: '',
  verifiType: '',
  minPayMoneyCeil: '',
  maxPayMoneyCeil: '',
  serviceType: 1,
  walletTemplateId: '',
})
const advanceConfigObj = ref<any>()
//分类列表
const categoryHeaders = ref<any>({
  bizStatus: 0,
  mallId: mallId.value,
  pageIndex: 1,
  pageSize: 1000,
})
onMounted(() => {
  getGroupTempConfig()
  getList()
  getCategoryList()
  getAdvanceConfigData()
})
const getAdvanceConfigData = async () => {
  const res: any = await getAdvanceConfigAPI({ mallId: mallId.value })
  if (res?.bizCode === 1 && res?.data) {
    advanceConfigObj.value = res.data
  }

}
const getGroupTempConfig = async () => {
  const res: any = await alipayGetGroupTemplateIsEnabledAPI({ mallId: mallId.value })
  if (res?.bizCode === 1) {
    groupConfig.value = res.data
  }
}
//获取模板列表
async function getList() {
  const res: any = await getTemplateListAPI(listHeaders.value)
  if (res?.bizCode === 1) {
    listTable.value = res.data
  }
}
//获取分类列表
const categoryList = ref<any>([])
async function getCategoryList() {
  const res: any = await getCategoryListAPI(categoryHeaders.value)
  if (res?.bizCode === 1) {
    categoryList.value = res.data.data
  }
}
function handleSearch() {
  listHeaders.value.pageIndex = 1
  listTable.value = {
    data: [],
    pageIndex: 1,
    pageSize: 10,
    totalCount: 0,
    totalPage: 0,
    listLoading: true,
  }
  getList()
}
async function handleReset(formEl: FormInstance | undefined) {
  if (!formEl) return
  formEl.resetFields()
  handleSearch()
}
//新增
function hanleAdd() {
  use_Router.push({
    name: 'alipayfund-addTemplate',
    query: {
      mallID: mallId.value,
      pgtype: 'add',
      pt: activeName.value === 'ctc' ? 1 : 2,
    },
  })
}
function handleCategrate() {
  use_Router.push({
    name: 'alipayfund-classification',
    query: {
      mallID: mallId.value,
    },
  })
}
const NFCHnadler = () => {
  use_Router.push({
    name: 'alipayfund-nfcShopList',
    query: {
      mallID: mallId.value,
    },
  })
}
const doPagination = (e: any) => {
  listHeaders.value.pageIndex = e.page
  listHeaders.value.pageSize = e.limit
  getList()
}
const doCardPagination = (e: any) => {
  dialogCard.value.pageIndex = e.page
  dialogCard.value.pageSize = e.limit
  getGenerateCardList(false)
}
function handleTemplateEditor(rowData: any, type: string, etype: string) {
  dialogObj.value.show = true
  dialogObj.value.type = type
  dialogObj.value.etype = etype
  addheaders.value.name = rowData.name
  addheaders.value.weight = rowData.weight
  addheaders.value.id = rowData.id
  nextTick(() => {
    ruleFormRef.value?.clearValidate()
  })
}
watch(
  () => activeName.value,
  (newvalue) => {
    listHeaders.value.pageIndex = 1
    listHeaders.value.serviceType = activeName.value === 'btc' ? 2 : 1
    handleSearch()
  }
)
// const handleClick = (tab: TabsPaneContext, event: Event) => {
//   console.log(tab, event)
//   activeName.value = tab.props.name

// }
async function handleSaveAdd() {
  dialogObj.value.show = false

  const res: any = await fixTemplatePropsAPI(addheaders.value)
  if (res?.bizCode === 1) {
    ElMessage.success('修改成功')
    getList()
  }
}
//修改状态
async function hanleStatus(status: number, item: any, ptype: string, type: number) {
  if (ptype === '编辑' || ptype === '查看') {
    use_Router.push({
      name: 'alipayfund-addTemplate',
      query: {
        mallID: mallId.value,
        pgtype: ptype === '编辑' ? 'editor' : 'see',
        isGroup: item.groupTemplate && groupConfig.value,
        pt: type, //商户代充，用户直充
        id: item.id,
      },
    })
  } else if (ptype === '删除') {
    //删除
    ElMessageBox.confirm('确定要删除模板？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '再想想',
      type: 'warning',
    })
      .then(async () => {
        //点击确认
        const res: any = await deleteTemplateAPI({ bizStatus: status, id: item.id, mallId: mallId.value })
        if (res?.bizCode === 1) {
          ElMessage.success('修改成功')
          getList()
        }
      })
      .catch((action: Action) => {
        //关闭弹框ation ==='cancel' 或者点击x关闭
      })
  } else if (ptype === '下线') {
    //下线
    ElMessageBox.confirm('确定要下线模板？', 'Confirm', {
      confirmButtonText: '确定',
      cancelButtonText: '再想想',
      type: 'warning',
    })
      .then(async () => {
        //点击确认
        const res: any = await fixTemplateStatusAPI({ tempStatus: 3, id: item.id, mallId: mallId.value })
        if (res?.bizCode === 1) {
          ElMessage.success('修改成功')
          getList()
        }
      })
      .catch((action: Action) => {
        //关闭弹框ation ==='cancel' 或者点击x关闭
      })
  } else if (ptype == '上线') {
    //上线
    const res: any = await fixTemplateStatusAPI({ tempStatus: 2, id: item.id, mallId: mallId.value })
    if (res?.bizCode === 1) {
      ElMessage.success('修改成功')
      getList()
    }
  } else if (ptype === 'resetWard') {
    //重置奖励
    ElMessageBox({
      title: '重置奖励',
      message: '此功能将重置所有用户已发放的奖励领取次数，请谨慎操作。',
      type: 'warning',
      showCancelButton: true,
      confirmButtonText: '确定重置',
      cancelButtonText: '再想想',
      center: true,
      callback: async (action: any) => {
        if (action === 'confirm') {
          //点击确认
          const res: any = await resetRewardAPI({
            id: item.id,
            mallID: mallId.value,
          })
          if (res?.bizCode === 1) {
            ElMessage.success('修改成功')
            getList()
          }
        }
      },
    })
  } else if (ptype == '制卡单管理') {
    use_Router.push({
      name: 'alipayfund-generatecard-list',
      query: {
        mallID: mallId.value,
        mgroupID: 0,
        canAdd: groupConfig.value ? item.groupTemplate : true,
        templateNo: item.templateNo,
      },
    })
    //提交制卡单弹框
    // dialogCard.value = {
    //   show: false,
    //   templateNo: String(item.templateNo),
    //   data: [],
    //   pageIndex: 1,
    //   pageSize: 10,
    //   totalCount: 0,
    // }
    // getGenerateCardList(true)
  } else if (ptype == '投放名单') {
    //投放名单
    dialogFormShow.value = true
    putInForm.value.id = item.id
  } else if (ptype === '导出领卡二维码') {
    window.open(`${config.local}/api/alipaypvc/fundTemplate/downloadQRCdoe?mallId=${mallId.value}&id=${item.id}`)
  }
}
const getGenerateCardList = async (isDia: boolean) => {
  const res: any = await getGenerateCardListAPI({ templateNo: dialogCard.value.templateNo, mallId: mallId.value, pageIndex: dialogCard.value.pageIndex, pageSize: dialogCard.value.pageSize })
  if (res?.bizCode === 1 && res?.data) {
    dialogCard.value.data = res.data
    // dialogCard.value.totalCount = res.data.totalCount
    if (isDia) {
      dialogCard.value.show = true
    }
  }
}
//保存库存修改
const handleSaveStore = useDebounce(async () => {
  let comvalue = 0 //增加以及减少的总额
  const comArr = dialogStore.value.moneyFaceValues.map((item: any) => {
    const count = item.radioType === 1 ? `+${item.addCount}` : `-${item.reduceCount}`
    comvalue += Number(count)
    return { count, faceValue: item.faceValue, faceValueId: item.id }
  })

  const res: any = await alipayupdateBToCPutInAPI({
    mallId: mallId.value,
    moneyPoolOpValue: comvalue,
    updateFaceCountModels: comArr,
    id: dialogStore.value.templateId,
  })
  if (res?.bizCode == 1) {
    getList()
    dialogStore.value.show = false
    ElMessage.success('保存成功')
  }
})
//修改库存
const handleShowDialogStore = useDebounce(async (item: any) => {
  const res: any = await alipayGetFaceValueInfoAPI({ mallId: mallId.value, id: item.id })
  if (res?.bizCode === 1 && res?.data) {
    const result = res.data
    dialogStore.value = {
      show: true,
      templateId: item.id,
      moneyPoolLeft: result.currentBalance, //账户余额
      moneyPool: result.moneyPool, // 投放总额
      moneyFaceValues: res?.data.moneyFaceValues.map((items: any) => {
        return { ...items, addCount: 0, reduceCount: 0, radioType: 1, candown: res?.data.hasSubmitCardGenerate } //hasSubmitCardGenerate是否可减少
      }),
    }
  }
}, 100)
//制卡单状态处理
const handlerCardStatusBtn = useDebounce(async (item: any) => {
  if ([0, 3].includes(item.cardGenerateStatus)) {
    //提交制卡
    cardDialog.value = {
      show: true,
      type: 'time',
      date: '',
      tips: '提交制卡前请先配置激活截止时间',
      data: item,
      footerText: '确定',
    }
  } else {
    //去处理 打开支付宝页面
    window.open('https://fundapplication.alipay.com/employment/welcome', 'blank')
  }
})
//没有开启定向投放的需要筛选到投放名单
const handlefilterItem = (items: any) => {
  const farr = statusObj.value[`${items.tempStatus}${listHeaders.value.serviceType}`]
  let filterarr = farr
  if (!items?.putinForTarget) {
    filterarr = farr.filter((item: any) => {
      return item !== '投放名单'
    })
  }
  return handleGroupItem(filterarr, items)
  // return filterarr
}
//复制
async function handleCopy(params: string) {
  try {
    await toClipboard(params)
    ElMessage.success('复制成功')
  } catch {
    ElMessage.error('复制失败')
  }
}
const handleCardDiaBtns = async () => {
  if (cardDialog.value.type === 'confirm') {
    const item = cardDialog.value.data
    //点击确认
    const res: any = await submitCardGenerateAPI({ mallId: mallId.value, faceValueNo: item.faceValueNo, generateNo: item.generateNo, templateNo: item.templateNo, moneyActivateEndTime: cardDialog.value.date })
    if (res?.bizCode === 1) {
      ElMessage.success('操作成功')
      cardDialog.value.show = false
      getGenerateCardList(false)
    }
  } else if (cardDialog.value.type === 'time') {
    if (isNullOrEmpty(cardDialog.value.date)) {
      ElMessage.error('请选择激活截止时间')
      return
    }
    cardDialog.value.type = 'confirm'
    cardDialog.value.footerText = '确认提交制卡'
    cardDialog.value.tips = '请确认专用金激活有效期，一旦完成制卡将无法修改'
  }
}
const importGroupTemplate = () => {
  getList()
}
const handleGroupItem = (item: any, scopedata: any) => {
  if (scopedata.groupTemplate) {
    item = item.filter((el: any) => {
      return el === '编辑' || el == '查看' || el == '制卡单管理' || el === '导出领卡二维码'
    })
  } else {
    if (groupConfig.value) {
      //如果不是集团版本并且开启了集团配置
      let replaced = item.map((itemr: any) => (itemr === '上线' || itemr === '下线' ? '查看' : itemr))

      let result = replaced.filter((itemg: any, idx: number) => itemg !== '查看' || replaced.indexOf('查看') === idx)
      item = result.filter((el: any) => {
        return el == '查看' || el == '制卡单管理' || el == '删除' || el === '导出领卡二维码'
      })
    }
  }
  return item
}
</script>
<style lang="scss" scoped></style>
