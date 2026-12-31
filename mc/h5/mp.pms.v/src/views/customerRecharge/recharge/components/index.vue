<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box pm-con">
        <div class="mg-search-box">
          <el-form ref="searchDataRef" :model="searchData" label-width="150px" size="large" class="search-form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="产品">
                  <el-select v-model="searchData.prodId" style="width: 80%" clearable filterable placeholder="请选择">
                    <el-option v-for="item in productBirList" :key="item.id" :value="item.id" :label="item.prodName"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="充值时间">
                  <el-date-picker
                    v-model="chargeTime"
                    @change="onDatePick"
                    type="daterange"
                    range-separator="至"
                    style="width: 80%"
                    value-format="YYYY-MM-DD"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="产品子订单编号">
                  <el-input v-model="searchData.orderItemNo" style="width: 80%" placeholder="请输入子订单编号" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24" v-if="!customerid">
              <el-col :span="8">
                <el-form-item label="客户">
                  <el-select-v2 v-model="searchData.customerId" :options="cmsUserList" clearable filterable placeholder="请选择" style="width: 80%" />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="项目使用环境">
                  <el-select v-model="searchData.customerEntType" style="width: 80%" clearable placeholder="请选择">
                    <el-option :value="1" label="正式"></el-option>
                    <el-option :value="2" label="测试"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="search" round @click="searchFuc">查询</el-button>
              <el-button size="small" round @click="resetSearchData">重置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button
            plain
            size="small"
            type="primary"
            v-if="
              table.pageData.length &&
              ((checkPermission('GetChargeProductOrderListExport') && !customerid) || (checkPermission('Customer_ChargeProductOrderListExport') && customerid))
            "
            @click="listExport"
            >导出数据</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData" @selection-change="handleSelectionChange">
            <el-table-column type="selection" width="55"> </el-table-column>
            <el-table-column prop="customerId" width="100" label="客户ID" v-if="!customerid" />
            <el-table-column prop="customerName" width="180" label="客户名称" v-if="!customerid" />
            <el-table-column width="120" label="客户使用环境" v-if="!customerid">
              <template v-slot="scope">
                <span v-if="scope.row.customerEntType == 1">正式</span>
                <span v-else-if="scope.row.customerEntType == 2">测试</span>
              </template>
            </el-table-column>
            <el-table-column prop="prodId" width="100" label="产品ID" />
            <el-table-column prop="prodName" width="180" label="产品名称" />
            <el-table-column min-width="160" label="产品抵扣模式">
              <template v-slot="scope">
                <span v-if="scope.row.deductionAttribute == 0">实时抵扣</span>
                <span v-else-if="scope.row.deductionAttribute == 3">记账抵扣</span>
              </template>
            </el-table-column>
            <el-table-column min-width="160" label="充值状态">
              <template v-slot="scope">
                <span v-if="scope.row.chargeStatus == 1">待充值</span>
                <span v-else-if="scope.row.chargeStatus == 2">已充值</span>
              </template>
            </el-table-column>
            <el-table-column prop="chargeAmount" min-width="160" label="含税充值金额（元）">
              <template v-slot="scope">
                <span>{{ scope.row.chargeAmount > 0 ? scope.row.chargeAmount : '' }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="effectAmount" min-width="180" label="实际充值含税金额（元）">
              <template v-slot="scope">
                <span v-if="scope.row.effectAmount > 0">{{ scope.row.chargeStatus == 1 ? '预计' : '' }}{{ scope.row.effectAmount }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="creditRepaymentAmount" min-width="200" label="信用还款金额（元）">
              <template v-slot="scope">
                <span v-if="scope.row.creditRepaymentAmount > 0">{{ scope.row.chargeStatus == 1 ? '预计' : '' }}{{ scope.row.creditRepaymentAmount }}</span>
              </template>
            </el-table-column>
            <!-- <el-table-column prop="orderItemId" width="200" label="关联产品子订单ID" /> -->
            <el-table-column prop="orderItemNo" min-width="200" label="关联产品子订单编号" />
            <el-table-column prop="creator" min-width="200" label="充值人" v-if="!customerid" />
            <el-table-column prop="createTime" min-width="200" label="充值时间" v-if="!customerid" />
            <el-table-column prop="reviewer" min-width="200" label="确收人" v-if="!customerid" />
            <el-table-column prop="receivePaymentTime" min-width="160" label="确收时间" />
            <el-table-column label="操作" width="100" fixed="right" v-if="!customerid">
              <template v-slot="scope">
                <template v-for="(item, index) in scope.row.operate" :key="item.type">
                  <el-button v-if="index < 2" type="text" size="small" @click="operate(item.name, scope)">{{ item.name }}</el-button>
                </template>
                <el-popover placement="bottom-end" :width="150" trigger="hover" v-if="scope.row.operate.length > 2">
                  <div class="popover-bts">
                    <template v-for="(item, index) in scope.row.operate" :key="item.type">
                      <el-button v-if="index >= 2" type="text" size="small" @click="operate(item.name, scope)">{{ item.name }}</el-button>
                    </template>
                  </div>
                  <template #reference>
                    <el-button type="text" size="small"
                      >更多<el-icon class="el-icon--right"> <ArrowDown /> </el-icon
                    ></el-button>
                  </template>
                </el-popover>
              </template>
            </el-table-column>
          </el-table>
          <EmptyArea v-if="table.emptyShow" />
        </div>
        <div class="mg-pagination-box">
          <Pagination
            v-if="table.total > 0"
            :total="table.total"
            :autoScroll="false"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFuncOrder"
          />
        </div>
      </div>
    </div>
    <el-dialog v-model="updateDialogVisible" title="确认收款" width="35%" @close="updateDialogCancel">
      <el-form :model="updateForm" ref="updateRuleRef" :rules="updateRules" class="order-form">
        <el-form-item label="上传凭证" prop="fileList" label-width="220px">
          <template v-slot="scope">
            <div class="inner_content">
              <el-upload
                class="upload-demo"
                action="#"
                multiple
                :before-upload="hanldeBeforeContractFiles"
                :http-request="($event) => handleSuccessContractFiles($event)"
                :show-file-list="false"
              >
                <el-button :icon="Upload" size="default">上传文件</el-button>
                <template #tip>
                  <div class="row_list">
                    <div class="row_list_tip">仅支持上传{{ uploadContractFileLimit.types }}文件，且不可超过{{ uploadContractFileLimit.size }}MB</div>
                  </div>
                  <ul class="el-upload-list el-upload-list--text">
                    <li class="el-upload-list__item is-success" v-for="(item, index) in updateForm.fileList" :key="index" :tabindex="index">
                      <a class="el-upload-list__item-name"
                        ><el-icon> <Document /> </el-icon>{{ item.fileName }}</a
                      >
                      <label class="el-upload-list__item-status-label"
                        ><el-icon class="el-icon--upload-success el-icon--circle-check" style="margin-top: 3px"> <CircleCheck /> </el-icon
                      ></label>
                      <el-icon class="el-icon--close" @click="handleRemoveContractFiles(index)">
                        <Close />
                      </el-icon>
                    </li>
                  </ul>
                </template>
              </el-upload>
            </div>
          </template>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="updateDialogCancel">取消</el-button>
          <el-button type="primary" :disabled="btDisable" @click="update(updateRuleRef)">确定</el-button>
        </span>
      </template>
    </el-dialog>
    <el-dialog title="查看凭证" v-model="dialogVoucherVisible" width="20%" @close="dialogVoucherVisible = false">
      <el-table :data="voucherTable.fileList">
        <el-table-column type="index" label="编号" width="150" />
        <el-table-column width="200" label="附件">
          <template v-slot="scope">
            <el-button type="text" link v-if="scope.row" @click="downloadFiles(scope.row)">下载</el-button>
          </template>
        </el-table-column>
      </el-table>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="dialogVoucherVisible = false">取消</el-button>
          <el-button type="primary" @click="dialogVoucherVisible = false">确定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import Pagination from '@/components/Pagination/index.vue'
import EmptyArea from '@/components/MP/empty.vue'
import { GetChargeOrderList, GetCustomerBirList, ConfirmReceive, GetReceiveFile } from '@/api/customer'
import { getProductBirList } from '@/api/order/product'
import { uploadFile } from '@/utils/index'
import { onMounted, ref, reactive, onActivated } from 'vue'
import { ElMessage } from 'element-plus'
import { useRoute } from 'vue-router'
import { Upload } from '@element-plus/icons-vue'
import { downloadFile } from '@/utils/download'
import checkPermission from '@/utils/permission'

const router = useRoute()
const customerid = router.query.customerid //项目层

const multipleSelection = ref([])
const chargeTime = ref('')
const productBirList = reactive([])
const cmsUserList = reactive([])
const updateRuleRef = ref()
const updateDialogVisible = ref(false)
const dialogVoucherVisible = ref(false)
const btDisable = ref(false)
const searchData = reactive({
  customerId: '',
  chargeTime1: '',
  chargeTime2: '',
  mallId: '',
  prodId: '',
  customerEntType: '',
  orderItemNo: '',
})

const table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  listLoading: false,
  emptyShow: false,
})
const voucherTable = reactive({
  id: '',
  fileList: [],
})
const uploadContractFileLimit = {
  types: 'docx/pdf/jpg/png/bmp/jpeg/zip/rar',
  size: 100,
}
const updateForm = reactive({
  id: '',
  fileList: [],
})

const updateRules = reactive({
  fileList: [{ required: true, trigger: 'blur', message: '请上传凭证' }],
})
const handleRemoveContractFiles = (index) => {
  const uploadFile = updateForm.fileList[index]
  const i = updateForm.fileList.findIndex((item) => item.uid === uploadFile.uid)
  if (i > -1) {
    updateForm.fileList.splice(i, 1)
  }
}
const hanldeBeforeContractFiles = (uploadFile) => {
  const { size, name } = uploadFile
  if (size > uploadContractFileLimit.size * 1024 * 1024) {
    ElMessage.error(`上传文件的大小不能超过${uploadContractFileLimit.size}MB!`)
    return false
  }
  const names = name.split('.')
  const type = names[names.length - 1]
  if (!uploadContractFileLimit.types.split('/').includes(type)) {
    ElMessage.error(`请上传${uploadContractFileLimit.types}格式!`)
    return false
  }
}
const downloadFiles = (files) => {
  const { url, fileName } = files
  downloadFile(url, fileName)
}
const handleSuccessContractFiles = async (options) => {
  const {
    file: { uid },
  } = options
  const res = await uploadFile(options)
  if (res.code === 1) {
    const { fileName, fileType, fullPath } = res
    updateForm.fileList.push({
      fileName: `${fileName}.${fileType}`,
      name: `${fileName}.${fileType}`,
      url: fullPath,
      uid,
    })
  }
}
const onDatePick = (data: string[]) => {
  searchData.chargeTime1 = data ? data[0] + ' 00:00:00' : ''
  searchData.chargeTime2 = data ? data[1] + ' 23:59:59' : ''
}

const paginationFuncOrder = (e: { page: number; limit: number }) => {
  table.pageIndex = e.page
  table.pageSize = e.limit
  getList()
}

const searchFuc = () => {
  table.pageIndex = 1
  getList()
}

const resetSearchData = () => {
  Object.assign(searchData, {
    customerId: '',
    chargeTime1: '',
    chargeTime2: '',
    mallId: '',
    prodId: '',
    customerEntType: '',
    orderItemNo: '',
  })
  chargeTime.value = ''
  searchFuc()
}

// 获取产品下拉列表
const getProductBirData = async () => {
  const res: any = await getProductBirList({
    pricingModel: 2,
    deductionAttribute: 3,
  })
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      productBirList.push({
        id: item.id + '',
        prodCode: item.prodCode,
        prodName: item.prodName,
      })
    })
  }
}

// 获取客户下拉列表
const getCmsList = async () => {
  const res: any = await GetCustomerBirList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      cmsUserList.push({
        value: item.id + '',
        label: `[${item.id}]${item.customerName}`,
      })
    })
  }
}

const update = async (updateRuleRef: any) => {
  await updateRuleRef.validate(async (valid: boolean, fields: any) => {
    if (valid) {
      btDisable.value = true
      const res: any = await ConfirmReceive(updateForm)
      if (res.m === 1 && res.d.bizCode === 1) {
        getList()
        updateDialogCancel()
      } else {
        ElMessage.error(res.d.msg)
      }
      btDisable.value = false
    } else {
      console.log('error submit!', fields)
    }
  })
}

const updateDialogCancel = () => {
  updateDialogVisible.value = false
  updateForm.fileList = []
  updateForm.id = ''
  btDisable.value = false
}

const getReceiveFile = async () => {
  let data = {
    id: voucherTable.id,
  }
  const res: any = await GetReceiveFile(data)
  if (res.m === 1 && res.d.bizCode === 1) {
    voucherTable.fileList = res.d.data
  }
  dialogVoucherVisible.value = true
}

const handleSelectionChange = (val: { id: number }[]) => {
  multipleSelection.value = val
}

// 导出
const listExport = async () => {
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }
  location.href = `${process.env.VUE_APP_PMSAPI_PROXY}/customerChargeOrder/getChargeOrderListExport${obj2Param(req)}`
}

// 把参数拼接成url
const obj2Param = (obj) => {
  var url = ''
  for (var key in obj) {
    if (obj[key] != null) {
      url += '&' + key + '=' + obj[key]
    }
  }
  if (url != '') {
    url.slice(0, 1)
    url = '?' + url
  }
  return url
}

//查询主订单列表
const getList = async () => {
  table.emptyShow = false
  table.listLoading = true
  searchData.customerId = customerid ? customerid : searchData.customerId
  var req = {
    ...searchData,
    ...{ pageSize: table.pageSize, pageIndex: table.pageIndex },
  }

  var res: any = await GetChargeOrderList(req)
  table.listLoading = false
  if (res.m === 1 && res.d.bizCode === 1) {
    var orderList = res.d.data.data
    for (let index = 0; index < orderList.length; index++) {
      const element = orderList[index]
      element.operate = []
      if (element.chargeStatus == 1 && checkPermission('ChargeProductOrderReceive') && !customerid) {
        element.operate.push({
          name: '确认收款',
        })
      }
      if (element.chargeStatus == 2 && !customerid) {
        element.operate.push({
          name: '查看凭证',
        })
      }
    }
    table.pageData = orderList
    table.total = res.d.data.totalCount
  }
  table.emptyShow = !table.pageData.length
}
const operate = (name: string, scope: { row: any }) => {
  switch (name) {
    case '确认收款':
      updateForm.id = scope.row.id
      updateDialogVisible.value = true
      break
    case '查看凭证':
      voucherTable.id = scope.row.id
      getReceiveFile()
      break
  }
}
onMounted(() => {
  // 初始进入后加载数据
  getProductBirData()
  getCmsList()
})
onActivated(() => {
  searchData.orderItemNo = router.query.orderNo ? router.query.orderNo : searchData.orderItemNo
  getList()
})
</script>
<style lang="scss" scoped>
.popover-bts {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
}
.table-colum-longtxt {
  display: inline-block;
  white-space: nowrap;
  width: 100%;
  overflow: hidden;
  text-overflow: ellipsis;
}
.pm-con {
  padding: 0 20px;
}
</style>
