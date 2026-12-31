<!--坐席列表-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">礼品列表查询</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="170px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="创建日期：" prop="StartTime">
                <custom-date-time ref="orderTime" v-model="searchForm" beginKey="StartTime" endKey="EndTime" :useTime="false"></custom-date-time>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="状态：" prop="Status">
                <el-select v-model="searchForm.Status" placeholder="全部" size="large" style="width: 240px">
                  <el-option label="全部" value="" />
                  <el-option label="可兑换" value="1" />
                  <el-option label="冻结中" value="0" />
                  <el-option label="已过期" value="2" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="关键字：" prop="Keyword">
                <el-input v-model="searchForm.Keyword" style="width: 240px" placeholder="礼品名称，编号" />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="支付方式：" prop="PayType">
                <el-select v-model="searchForm.PayType" size="large" style="width: 240px">
                  <el-option label="全部" value="" />
                  <el-option label="全积分支付" :value="0" />
                  <el-option label="混合支付" :value="1" />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="分类名称：" prop="CateName">
                <el-input v-model="searchForm.CateName" style="width: 240px" placeholder="分类名称" />
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="客服台礼品：" prop="IsMPGift">
                <el-select v-model="searchForm.IsMPGift" size="large" style="width: 240px">
                  <el-option label="全部" value="" />
                  <el-option label="是" :value="true" />
                  <el-option label="否" :value="false" />
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="8">
              <el-form-item class="el-form-item--custom" label="库存来源：" prop="GiftType">
                <el-select v-model="searchForm.GiftType" size="large" style="width: 240px">
                  <el-option label="全部" value="" />
                  <el-option label="Mallcoo CRM礼品" :value="1" />
                  <el-option label="第三方CRM礼品" :value="2" />
                  <el-option label="同步库存礼品" :value="3" />
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="default" plain type="primary" @click="submitForm">
              <el-icon><Search /></el-icon>&nbsp;&nbsp;查询</el-button
            >
            <!-- <el-button size="default" plain type="default" @click="resetForm(searchFormRef)">重置</el-button> -->
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box">
        <el-button plain type="primary" @click="updateGift(0)" v-if="checkPermission('GiftEdit')"
          ><el-icon><Plus /></el-icon>&nbsp;&nbsp;新增</el-button
        >
        <el-button plain type="primary" @click="refreshData"
          ><el-icon><Refresh /></el-icon>&nbsp;&nbsp;刷新</el-button
        >
        <el-button plain type="primary" @click="exportData()" v-if="checkPermission('GiftEdit')"
          ><el-icon><Download /></el-icon>&nbsp;&nbsp;导出</el-button
        >
        <el-button plain type="primary" @click="batchUpdateStatusData(1)" v-if="checkPermission('GiftEdit')"
          ><el-icon><MagicStick /></el-icon>&nbsp;&nbsp;批量启用</el-button
        >
        <el-button plain type="primary" @click="batchUpdateStatusData(0)" v-if="checkPermission('GiftEdit')"
          ><el-icon><MagicStick /></el-icon>&nbsp;&nbsp;批量冻结</el-button
        >
      </div>
      <div class="mg-result-box">
        <el-table
          :data="tableData.data"
          ref="multipleTable"
          stripe
          @sort-change="handleSortChange"
          v-loading="tableData.loading"
          @selection-change="handleSelectionChange"
        >
          <el-table-column label="编号" width="80" prop="ID" type="selection"></el-table-column>
          <el-table-column label="编号" width="80" prop="ID"></el-table-column>
          <el-table-column label="礼品名称" prop="Name" :width="nameMaxWidth"></el-table-column>
          <el-table-column label="排序权重" width="120" prop="OrderRank" sortable="custom">
            <template v-slot="scope">
              <el-link type="primary" @click="changeRank(scope.row)" v-if="checkPermission('GiftEdit')">
                <el-icon> <Edit /></el-icon>{{ scope.row.OrderRank }}</el-link
              >
            </template>
          </el-table-column>
          <el-table-column label="归属分类" width="120" prop="GiftCategoryName"></el-table-column>
          <el-table-column label="列表展示" width="80" prop="IsNotShowInGiftList">
            <template v-slot="scope">
              {{ scope.row.IsNotShowInGiftList ? '隐藏' : '展示' }}
            </template>
          </el-table-column>
          <el-table-column label="客服台兑礼" width="100" prop="IsMPGift">
            <template v-slot="scope">
              {{ scope.row.IsMPGift ? '是' : '否' }}
            </template>
          </el-table-column>
          <el-table-column label="剩余库存数" width="100" prop="CouponCount">
            <template v-slot="scope">
              <el-link type="primary" @click="changeStock(scope.row)" v-if="checkPermission('GiftEdit')">
                <el-icon> <Edit /></el-icon>{{ scope.row.CouponCount }}</el-link
              >
            </template>
          </el-table-column>
          <el-table-column label="库存来源" width="180" prop="GiftTypeName"></el-table-column>
          <el-table-column label="支付方式" width="100" prop="PayTypeName"></el-table-column>
          <el-table-column label="所需积分" width="120" prop="Bonus" sortable="custom">
            <template v-slot="scope">
              <el-link type="primary" v-if="scope.row.Status == 0 && scope.row.GiftType == 1 && checkPermission('GiftEdit')" @click="changeBonus(scope.row)">
                <el-icon> <Edit /></el-icon>{{ scope.row.Bonus }}</el-link
              >
              <span v-else>{{ scope.row.Bonus }}</span>
            </template>
          </el-table-column>
          <el-table-column label="需支付金额" width="100" prop="PayMoney">
            <template v-slot="scope">
              <template v-if="scope.row.PayType == 0">
                <span>--</span>
              </template>
              <template v-else>
                <el-link
                  type="primary"
                  v-if="scope.row.Status == 0 && scope.row.GiftType == 1 && checkPermission('GiftEdit')"
                  @click="changePayMoney(scope.row)"
                >
                  <el-icon> <Edit /></el-icon>{{ scope.row.PayMoney }}</el-link
                >
                <span v-else>{{ scope.row.PayMoney }}</span>
              </template>
            </template>
          </el-table-column>
          <el-table-column label="物流方式" width="80" prop="ExpressTypeName"></el-table-column>
          <el-table-column label="状态" width="80" prop="StatusName" fixed="right">
            <template v-slot="scope">
              <el-tag :class="getStatusExtCss(scope.row.StatusExt)" style="color: #fff; border-style: none">{{ scope.row.StatusName }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column fixed="right" label="操作" min-width="200" v-if="checkPermission('GiftEdit')">
            <template v-slot="scope">
              <el-button link type="primary" size="small" @click="updateGift(scope.row.ID)"
                ><el-icon><Edit /></el-icon>&nbsp;&nbsp;编辑</el-button
              >
              <template v-if="scope.row.Status == 0">
                <el-button link type="primary" size="small" @click="doUpdateStatus(scope.row, 1)"
                  ><el-icon><Check /></el-icon>&nbsp;&nbsp;启用</el-button
                >
                <el-button link type="primary" size="small" @click="doUpdateStatus(scope.row, -1)" v-if="scope.row.Status == 0"
                  ><el-icon><Delete /></el-icon>&nbsp;&nbsp;删除</el-button
                >
              </template>
              <template
                v-else-if="
                  $moment(scope.row.OfflineTime).isAfter($moment(scope.row.CurrentTime)) &&
                  $moment(scope.row.OnlineTime).isBefore($moment(scope.row.CurrentTime))
                "
              >
                <el-button link type="primary" size="small" @click="doUpdateStatus(scope.row, 0)"
                  ><el-icon><Close /></el-icon>&nbsp;&nbsp;冻结</el-button
                >
              </template>
              <template v-else>
                <el-button link type="primary" size="small" @click="doUpdateStatus(scope.row, 0)"
                  ><el-icon><Close /></el-icon>&nbsp;&nbsp;冻结</el-button
                >
                <el-button link type="primary" size="small" @click="doUpdateStatus(scope.row, -1)"
                  ><el-icon><Delete /></el-icon>&nbsp;&nbsp;删除</el-button
                >
              </template>

              <el-button link type="primary" size="small" @click="goRecord(scope.row)"
                ><el-icon><View /></el-icon>&nbsp;&nbsp;兑换记录</el-button
              >
              <el-button link type="primary" size="small" @click="copyData(scope.row)"
                ><el-icon><CopyDocument /></el-icon>&nbsp;&nbsp;复制礼品</el-button
              >
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </div>
      <!--修改权重-->
      <el-dialog v-model="IsShowChangeRank" title="修改权重" width="800px" @close="resetForm(changeRankFormDataRef)">
        <el-form ref="formDataRef" :model="changeRankFormData" label-width="100px">
          <el-form-item label="礼品名称：" prop="Name">
            {{ changeRankFormData.Name }}
          </el-form-item>
          <el-form-item label="调整权重：" prop="OrderRank">
            <el-input-number v-model="changeRankFormData.OrderRank" :min="0" style="width: 300px" :precision="0" />
          </el-form-item>
        </el-form>
        <template #footer>
          <span class="dialog-footer">
            <el-button type="primary" plain @click="IsShowChangeRank = !IsShowChangeRank">取消</el-button>
            <el-button type="primary" @click="doChangeRank(changeRankFormDataRef)">确认</el-button>
          </span>
        </template>
      </el-dialog>

      <!--修改库存-->
      <el-dialog v-model="IsShowChangeStock" title="修改库存" width="800px" @close="resetForm(changeStockFormDataRef)">
        <el-form ref="formDataRef" :model="changeStockFormData" label-width="100px">
          <el-form-item label="礼品名称：" prop="Name">
            {{ changeStockFormData.Name }}
          </el-form-item>
          <el-form-item label="当前库存：" prop="CouponCount">
            {{ changeStockFormData.CouponCount }}
          </el-form-item>
          <el-form-item label="调整库存：" prop="CouponCount">
            <el-input-number
              v-model="changeStockFormData.UpdateCouponCount"
              :min="-(changeStockFormData.CouponCount ?? 0)"
              style="width: 300px"
              placeholder="正数为增加数量,负数为减少数量"
              :precision="0"
            />
          </el-form-item>
        </el-form>
        <template #footer>
          <span class="dialog-footer">
            <el-button type="primary" plain @click="IsShowChangeStock = !IsShowChangeStock">取消</el-button>
            <el-button type="primary" @click="doChangeStock(changeStockFormDataRef)">确认</el-button>
          </span>
        </template>
      </el-dialog>

      <!--修改积分-->
      <el-dialog v-model="IsShowChangeBonus" title="修改积分" width="800px" @close="resetForm(changeBonusFormDataRef)">
        <el-form ref="formDataRef" :model="changeBonusFormData" label-width="100px">
          <el-form-item label="礼品名称：" prop="Name">
            {{ changeBonusFormData.Name }}
          </el-form-item>
          <el-form-item label="当前积分：" prop="Bonus">
            {{ changeBonusFormData.Bonus }}
          </el-form-item>
          <el-form-item label="修改为：" prop="UpdateBonus">
            <el-input-number v-model="changeBonusFormData.UpdateBonus" :min="0" style="width: 300px" placeholder="输入积分" :precision="0" />
          </el-form-item>
        </el-form>
        <template #footer>
          <span class="dialog-footer">
            <el-button type="primary" plain @click="IsShowChangeBonus = !IsShowChangeBonus">取消</el-button>
            <el-button type="primary" @click="doChangeBonus(changeBonusFormDataRef)">确认</el-button>
          </span>
        </template>
      </el-dialog>
      <!--修改金额-->
      <el-dialog v-model="IsShowChangePayMoney" title="修改金额" width="800px" @close="resetForm(changePayMoneyFormDataRef)">
        <el-form ref="formDataRef" :model="changePayMoneyFormData" label-width="100px">
          <el-form-item label="礼品名称：" prop="Name">
            {{ changePayMoneyFormData.Name }}
          </el-form-item>
          <el-form-item label="当前金额：" prop="PayMoney">
            {{ changePayMoneyFormData.PayMoney }}
          </el-form-item>
          <el-form-item label="修改为：" prop="UpdatePayMoney">
            <el-input-number v-model="changePayMoneyFormData.UpdatePayMoney" :min="0.01" style="width: 300px" placeholder="输入金额" :precision="2" />
          </el-form-item>
        </el-form>
        <template #footer>
          <span class="dialog-footer">
            <el-button type="primary" plain @click="IsShowChangePayMoney = !IsShowChangePayMoney">取消</el-button>
            <el-button type="primary" @click="doChangePayMoney(changePayMoneyFormDataRef)">确认</el-button>
          </span>
        </template>
      </el-dialog>
      <!--新增礼品-->
      <el-dialog v-model="IsShowAddGift" title="选择礼品类型" width="800px">
        <el-form ref="formDataRef" :model="addGiftData" label-width="100px">
          <el-form-item label="支付方式：" prop="PayType">
            <el-radio-group v-model="addGiftData.PayType">
              <el-radio :value="0">全积分支付</el-radio>
              <el-radio :value="1" v-if="payType == 1">混合支付</el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item label="物流方式：" prop="ExpressType" v-if="isSupportExpress">
            <el-radio-group v-model="addGiftData.ExpressType">
              <el-radio :value="0">自 提</el-radio>
              <el-radio :value="1" v-if="isSupportExpress">快 递</el-radio>
            </el-radio-group>
          </el-form-item>
          <span class="help-inline" style="color: red">提示：混合支付或快递方式只支持使用猫酷CRM商品库存。</span>
        </el-form>
        <template #footer>
          <span class="dialog-footer">
            <el-button type="primary" plain @click="IsShowAddGift = !IsShowAddGift">取消</el-button>
            <el-button type="primary" @click="doAddGift">确认</el-button>
          </span>
        </template>
      </el-dialog>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getGiftPageList, updateGiftRank, updateGiftStock, updateGiftBonus, updateGiftMoney, updateStatus, getConfig, batchUpdateStatus } from '@/api/gift'
import customDateTime from '@/components/customDateTime/index.vue'
import config from '@/utils/config'
import store from '@/store'
const components = {
  customDateTime,
}
const route = useRoute()
const use_Router = useRouter()
const changeRankFormDataRef = ref<FormInstance>()
const changeStockFormDataRef = ref<FormInstance>()
const changeBonusFormDataRef = ref<FormInstance>()
const changePayMoneyFormDataRef = ref<FormInstance>()
let mallId: number = store.getters.mallId
const optionsReception = ref([])
let IsShowChangeRank = ref(false)
let IsShowChangeStock = ref(false)
let IsShowChangeBonus = ref(false)
let IsShowChangePayMoney = ref(false)
let IsShowAddGift = ref(false)
const searchForm = reactive({
  StartTime: '', // 或者null
  EndTime: '', // 或者null
  SortBy: '',
  SortDirection: '',
  GiftType: '',
  PayType: '',
  Keyword: '',
  CateName: '',
  Status: '',
  IsMPGift: '',
})
let changeRankFormData = reactive({
  Name: '', // 或者null
  OrderRank: undefined,
})

let changeStockFormData = reactive({
  Name: '', // 或者null
  CouponCount: undefined, // 或者null
  UpdateCouponCount: undefined,
})

let changeBonusFormData = reactive({
  Name: '', // 或者null
  Bonus: undefined, // 或者null
  UpdateBonus: undefined,
})

let changePayMoneyFormData = reactive({
  Name: '', // 或者null
  PayMoney: undefined, // 或者null
  UpdatePayMoney: undefined,
})

let addGiftData = reactive({
  PayType: 0, // 或者null
  ExpressType: 0, // 或者null
})
const showModel = ref(false)
const rowId: any = ref('')

let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  loading: true,
})
const nameMaxWidth = ref(100)
//刷新
const refreshData = () => {
  Object.assign(tableData, {
    pageIndex: 1,
    pageSize: 10,
  })
  getData()
}
//获取坐席列表
const getData = async () => {
  Object.assign(tableData, {
    loading: true,
  })
  const res: any = await getGiftPageList({
    MallID: mallId,
    PageIndex: tableData.pageIndex,
    PageSize: tableData.pageSize,
    ...searchForm,
  })
  if (res.m === 1) {
    const result = res.d ? res.d : []
    Object.assign(tableData, {
      data: result,
      totalCount: res.c ? res.c : 0,
      loading: false,
    })
    batchIds.value = []

    getNameMaxWidth()
  } else {
    Object.assign(tableData, {
      data: [],
      totalCount: 0,
      loading: false,
    })
    batchIds.value = []
  }
}

const getNameMaxWidth = () => {
  const tempElement = document.createElement('span')
  tempElement.style.position = 'absolute'
  tempElement.style.visibility = 'hidden'
  tempElement.style.whiteSpace = 'nowrap'
  document.body.appendChild(tempElement)

  const findItem = tableData.data.reduce((longest, current) => {
    tempElement.textContent = current.Name
    const currentWidth = tempElement.offsetWidth
    tempElement.textContent = longest.Name
    const longestWidth = tempElement.offsetWidth
    return currentWidth > longestWidth ? current : longest
  })

  tempElement.textContent = findItem.Name
  nameMaxWidth.value = tempElement.offsetWidth + 30

  document.body.removeChild(tempElement)
}

//点击查询
const submitForm = () => {
  getData()
}

//排序
const handleSortChange = (data: any) => {
  var prop = data.prop
  var order = data.order
  if (order == 'descending') {
    order = 'desc'
  } else if (order == 'ascending') {
    order = 'asc'
  }
  ;(searchForm.SortBy = prop), (searchForm.SortDirection = order), (tableData.pageIndex = 1)
  tableData.pageSize = 10
  getData()
}

// 翻页
const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
}

const resetForm = (formEl: any) => {
  if (!formEl) return
  formEl.resetFields()
}
//获取状态的样式
const getStatusExtCss = (statusExt: number) => {
  if (statusExt == 0) {
    return 'label-warning'
  } else if (statusExt > 0) {
    return 'label-success'
  } else {
    return 'label-danger'
  }
}
//变更权重
const changeRank = (row: any) => {
  Object.assign(changeRankFormData, { ...row })
  IsShowChangeRank.value = true
}

const doChangeRank = async (row: any) => {
  ElMessageBox.confirm('确认要修改该礼品信息吗？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  }).then(async () => {
    //updateGiftRank, updateGiftStock, updateGiftBonus, updateGiftMoney
    let res: any = await updateGiftRank({ ...changeRankFormData, Count: changeRankFormData.OrderRank })
    if (res.m == 1) {
      getData()
      IsShowChangeRank.value = false
    } else {
      ElMessage.error(res.e || '网络异常，请稍后重试')
    }
  })
}

//变更库存
const changeStock = (row: any) => {
  Object.assign(changeStockFormData, { ...row, UpdateCouponCount: undefined })
  IsShowChangeStock.value = true
}

const doChangeStock = async (row: any) => {
  ElMessageBox.confirm('确认要修改该礼品信息吗？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  }).then(async () => {
    let res: any = await updateGiftStock({ ...changeStockFormData, Count: changeStockFormData.UpdateCouponCount })
    if (res.m == 1) {
      getData()
      IsShowChangeStock.value = false
    } else {
      ElMessage.error(res.e || '网络异常，请稍后重试')
    }
  })
}

//变更积分
const changeBonus = (row: any) => {
  Object.assign(changeBonusFormData, { ...row, UpdateBonus: undefined })
  IsShowChangeBonus.value = true
}

const doChangeBonus = async (row: any) => {
  ElMessageBox.confirm('确认要修改该礼品信息吗？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  }).then(async () => {
    let res: any = await updateGiftBonus({ ...changeBonusFormData, Bonus: changeBonusFormData.UpdateBonus })
    if (res.m == 1) {
      getData()
      IsShowChangeBonus.value = false
    } else {
      ElMessage.error(res.e || '网络异常，请稍后重试')
    }
  })
}

//变更积分
const changePayMoney = (row: any) => {
  console.log(row)
  Object.assign(changePayMoneyFormData, { ...row, UpdatePayMoney: undefined })
  IsShowChangePayMoney.value = true
}

const doChangePayMoney = async (row: any) => {
  ElMessageBox.confirm('确认要修改该礼品金额吗？', '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  }).then(async () => {
    let res: any = await updateGiftMoney({ ...changePayMoneyFormData, Money: changePayMoneyFormData.UpdatePayMoney })
    if (res.m == 1) {
      getData()
      IsShowChangePayMoney.value = false
    } else {
      ElMessage.error(res.e || '网络异常，请稍后重试')
    }
  })
}

const doUpdateStatus = (row: any, status: number) => {
  var message = ''
  switch (status) {
    case -1:
      message = '确认要删除此礼品吗？'
      break
    case 0:
      message = '确认要冻结此礼品吗？'
      break
    case 1:
      message = '确认要启用该礼品吗？'
      break
    default:
      break
  }
  if (!message) {
    ElMessage.error('参数异常')
    return
  }
  ElMessageBox.confirm(message, '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  })
    .then(async () => {
      let res: any = await updateStatus({ ...row, Status: status })
      if (res.m == 1) {
        getData()
      } else {
        ElMessage.error(res.e || '网络异常，请稍后重试')
      }
    })
    .catch(() => {})
}

const updateGift = (id: Number) => {
  if (id) {
    const url = use_Router.resolve({
      path: '/a/gift/Gift/Edit',
      query: {
        mallId: mallId,
        giftId: `${id || 0}`,
      },
    }).href
    window.open(url, '_blank')
  } else {
    if (payType.value == 0 && !isSupportExpress.value) {
      const url = use_Router.resolve({
        path: '/a/gift/Gift/Edit',
        query: {
          mallId: mallId,
          expressType: `${addGiftData.ExpressType || 0}`,
          payType: `${addGiftData.PayType || 0}`,
        },
      }).href
      window.open(url, '_blank')
    } else {
      if (payType.value != 1 && !isSupportExpress) {
        const url = use_Router.resolve({
          path: '/a/gift/Gift/Edit',
          query: {
            mallId: mallId,
            expressType: 0,
            payType: 0,
          },
        }).href
        window.open(url, '_blank')
        return
      } else {
        let addGiftData = reactive({
          PayType: 0, // 或者null
          ExpressType: 0, // 或者null
        })
        IsShowAddGift.value = true
      }
    }
  }
}
const copyData = (row: any) => {
  const url = use_Router.resolve({
    path: '/a/gift/Gift/Edit',
    query: {
      mallId: mallId,
      giftId: `${row.ID || 0}`,
      isCopy: true,
    },
  }).href
  window.open(url, '_blank')
}
const goRecord = (row: any) => {
  const url = use_Router.resolve({
    path: '/a/gift/GiftOrder/List',
    query: {
      mallId: mallId,
      giftId: `${row.ID || 0}`,
    },
  }).href
  window.open(url, '_blank')
}
const doAddGift = () => {
  const url = use_Router.resolve({
    path: '/a/gift/Gift/Edit',
    query: {
      mallId: mallId,
      expressType: `${addGiftData.ExpressType || 0}`,
      payType: `${addGiftData.PayType || 0}`,
    },
  }).href
  window.open(url, '_blank')
  IsShowAddGift.value = false
}
//导出
const exportData = () => {
  let obj: any = {
    MallID: mallId,
    PageIndex: tableData.pageIndex,
    PageSize: tableData.pageSize,
    ...searchForm,
  }
  const searchParams = new URLSearchParams()
  for (const key in obj) {
    if (obj.hasOwnProperty(key)) {
      searchParams.append(key, obj[key])
    }
  }
  window.open(`${config.baseUrl}/api/gift/gift/ExportList?${searchParams.toString()}`, '_blank')
}
let batchIds = ref([])
const handleSelectionChange = (val: any) => {
  console.log(val)
  batchIds.value = val.map((item: any) => {
    return { ID: item.ID, Name: item.Name }
  })
  console.log(batchIds.value)
}
const batchUpdateStatusData = (status: number) => {
  if (batchIds.value && batchIds.value.length > 0) {
    var message = ''
    if (status == 1) {
      message = '确认要启用当前选中礼品吗?'
    } else if (status == 0) {
      message = '确认要冻结当前选中礼品吗?'
    }

    if (!message) {
      ElMessage.error('参数异常')
      return
    }
    ElMessageBox.confirm(message, '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })
      .then(async () => {
        let res: any = await batchUpdateStatus({ MallID: mallId, Gifts: batchIds.value, Status: status })
        if (res.m == 1) {
          ElMessage.success('操作成功')
          getData()
        } else {
          getData()
          ElMessage.error({
            duration: 3000,
            message: res.e || '网络异常，请稍后重试',
            dangerouslyUseHTMLString: true,
          })
        }
      })
      .catch(() => {})
  } else {
    ElMessage.error('请选择礼品')
  }
}
let payType = ref(0)
let isSupportExpress = ref(false)
onMounted(async () => {
  getData()
  let configRes: any = await getConfig({ MallID: mallId })
  if (configRes.d) {
    payType.value = configRes.d.PayType
    isSupportExpress.value = configRes.d.IsSupportExpress
  }
})
</script>
<style lang="scss" scoped>
.label-info {
  background-color: #5bc0de;
}
.label-warning {
  background-color: #f0ad4e;
}
.label-danger {
  background-color: #dfba49;
}
.label-success {
  background-color: #5cb85c;
}
.help-inline {
  font-size: 13px;
  color: #737373;
  display: inline-block;
  padding-left: 5px;
  background-color: #ffffff;
}
</style>
