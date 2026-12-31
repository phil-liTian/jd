<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          <h1>{{ route.meta.title }}</h1>
        </h1>
      </div>
      <customTable ref="customTabRef" v-model="searchData" :SearchFun="getIntegralDeductionRecordList" :ResetFun="resetFun">
        <template #SearchContent>
          <el-form ref="formRef" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="抵现时间：">
                  <custom-date-time ref="custombeginEndRef" v-model="searchData" beginKey="startTime"
                    endKey="endTime" @update:modelValue="handleDateTimeUpdate"></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="用户手机号：">
                  <el-input placeholder="用户手机号" v-model="searchData.mobile" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="会员卡号：">
                  <el-input placeholder="会员卡号" v-model="searchData.cardNo" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="商户名称：">
                  <el-input placeholder="商户名称" v-model="searchData.shopName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="会员卡级：" prop="mallCardTypeID">
                  <el-select v-model="searchData.mallCardTypeID" clearable placeholder="请选择会员卡级" style="width: 100%">
                    <el-option v-for="item in memberCardList" :key="item.id" :label="item.title" :value="item.id">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="抵扣状态">
                  <el-select v-model="searchData.status" clearable placeholder="抵扣状态" style="width: 100%">
                    <el-option v-for="item in statusTypes" :key="item.value" :label="item.label" :value="item.value">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>

            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="handleExport()" type="primary">导出</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="orderNo" width="160" label="抵扣编号"></el-table-column>
          <el-table-column prop="ruleName" width="120" label="规则名称"></el-table-column>
          <el-table-column prop="ruleID" width="80" label="规则ID"></el-table-column>
          <el-table-column prop="mallCardTitle" width="150" label="会员等级"></el-table-column>
          <el-table-column prop="cardNo" width="150" label="会员卡号"></el-table-column>
          <el-table-column prop="nickName" width="120" label="昵称"></el-table-column>
          <el-table-column prop="mobile" width="120" label="手机号"></el-table-column>
          <el-table-column prop="shopID" width="100" label="店铺ID"></el-table-column>
          <el-table-column prop="shopCode" width="120" label="店铺Code"></el-table-column>
          <el-table-column prop="shopName" width="150" label="店铺"></el-table-column>
          <el-table-column prop="amount" width="90" label="消费金额"></el-table-column>
          <el-table-column prop="deductionAmount" width="90" label="抵扣金额"></el-table-column>
          <el-table-column prop="useBonus" width="90" label="抵扣积分"></el-table-column>
          <!-- <el-table-column prop="imageList" width="100" label="消费小票">
            <template slot-scope="{ row }">
              <el-image v-if="row.imageList!=null && row.imageList.length > 0" style="width: 100px; height: 100px" :src="formatImgUrl(row.imageList[0], 200, 200)"
                  fit="fill" :preview-src-list="
                      formatImgUrlList(row.imageList)"></el-image>
            </template>
          </el-table-column> -->
          <el-table-column prop="status" width="100" label="状态">
            <template #default="{ row }">
              <el-tag :type="orderStatusCssInit(row.status)">{{ orderStatusInit(row.status) }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="createTime" width="150" label="抵扣时间"></el-table-column>
          <el-table-column prop="operation" width="160" label="操作">
            <template #default="{ row }">
              <el-button type="text" size="small" @click="showLogs(row.id)">查看日志 </el-button>
              <!-- <el-button type="text" size="small" v-if="row.status === 1 || row.status === 3"
                @click="storeFall(row.id, row.deductionAmount, row.cashInRatio)">撤销
              </el-button> -->
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <el-dialog title="日志记录" v-model="dialogLogVisible">
      <el-table :data="logsData">
        <el-table-column property="operatorTime" label="操作时间" width="200">
          <template #default="{ row }">
            {{ proxy.$moment(row.operatorTime).format("YYYY-MM-DD HH:mm:ss") }}
          </template>
        </el-table-column>
        <el-table-column property="operatorName" label="操作人" width="200"></el-table-column>
        <el-table-column property="remarks" label="操作内容"></el-table-column>
      </el-table>
    </el-dialog>


    <el-dialog title="抵扣撤销" v-model="isShowEditDialog" width="60%" v-if="isShowEditDialog">
      <el-form :model="dialogFormData" label-width="180px" ref="dialogFormDataRef" :rules="rules">
        <el-form-item label="撤销类型：">
          <el-radio-group v-model="dialogFormData.refundType">
            <el-radio :label="2">整单撤销</el-radio>
            <el-radio :label="3">部分撤销</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="撤销金额：" v-if="dialogFormData.refundType === 3" prop="refundAmount">
          <el-input type="Number" placeholder="请填写撤销金额" v-model="dialogFormData.refundAmount">
          </el-input>
        </el-form-item>
        <el-form-item label="退回积分：" v-if="dialogFormData.refundType === 3">
          <span>{{ Number(dialogFormData.refundAmount * dialogFormData.cashInRatio) }}</span>
        </el-form-item>
      </el-form>
      <template #footer>
        <div class="dialog-footer">
          <el-button @click="isShowEditDialog = false">取 消</el-button>
          <el-button type="primary" @click="submitForm()">确定撤销</el-button>
        </div>
      </template>
    </el-dialog>

  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted, getCurrentInstance, toRefs } from 'vue'
import { useRoute } from 'vue-router'
import { useStore } from 'vuex'
import { ElMessage, ElMessageBox } from 'element-plus'
import _ from 'lodash'
import customTable from "@/components/customTableV2/index.vue"
import customDateTime from "@/components/customDateTimeV2/index.vue"
import { formatImgUrl } from '@/utils/img'
import {
  GetIntegralDeductionRecordList,
  GetIntegralDeductionRecordLogs,
  RollbackIntegralByAdmin,
  GetMemberCardConfig
} from "@/api/point-api"

// 定义组件名称
defineOptions({
  name: 'PointDeductionList'
})

// 获取全局实例
const { proxy } = getCurrentInstance()

// 路由和store
const route = useRoute()
const store = useStore()

// 响应式数据
const customTabRef = ref(null)
const formRef = ref(null)
const custombeginEndRef = ref(null)
const dialogFormDataRef = ref(null)

const statusTypes = ref([
  {
    value: 0,
    label: "抵扣失败"
  },
  {
    value: 1,
    label: "抵扣成功"
  },
  {
    value: 2,
    label: "已撤销"
  },
  {
    value: 3,
    label: "部分撤销"
  }
])

const memberCardList = ref([])
const formData = ref({})
const dialogLogVisible = ref(false)
const logsData = ref([])
const isShowEditDialog = ref(false)
const dialogFormData = ref({})

const searchData = ref({
  ruleID: null,
  mallCardTypeID: null,
  status: null,
  cardNo: "",
  mobile: "",
  shopName: "",
  startTime: "",
  endTime: ""
})

// 表单验证规则
const validatorNumber = (rule, value, callback) => {
  // 包含小数的数字
  let reg = /^[+-]?(0|([1-9]\d*))(\.\d+)?$/g

  if (value === "") {
    callback(new Error())
  } else if (!reg.test(value)) {
    callback(new Error())
  } else {
    callback()
  }
}

const rules = reactive({
  refundAmount: [
    {
      required: true,
      validator: validatorNumber,
      message: "请填写撤销金额",
      trigger: "blur"
    }
  ]
})

// 计算属性
const mallId = computed(() => store.getters.mallId)

// 方法
const handleExport = () => {
  const data = {
    ...searchData.value,
    MallID: mallId.value
  }
  
  const dataList = Object.entries(data)
  const params = dataList
    .filter(([key, value]) => value !== null && value !== "" && value !== undefined)
    .map(([key, value]) => `${encodeURIComponent(key)}=${encodeURIComponent(value)}`)
    .join("&")
    
  const url = `${import.meta.env.VITE_local}api/paas-custom/point/downloadOffRecord?${params}`
  window.open(url, '_blank')
}

const orderStatusInit = (status) => {
  if (status === 0) return "抵扣失败"
  else if (status === 1) return "抵扣成功"
  else if (status === 2) return "已撤销"
  else if (status === 3) return "部分撤销"
  return ""
}

const orderStatusCssInit = (status) => {
  if (status === 1) return "success"
  else if (status === 0) return "info"
  else if (status === 2) return "danger"
  else if (status === 3) return "warning"
  else return "info"
}

const getMemberCardConfig = () => {
  GetMemberCardConfig({ MallID: mallId.value })
    .then(response => {
      if (response.m === 1 && response.d.bizCode === 1 && response.d.data != null) {
        memberCardList.value = response.d.data
      }
    })
    .catch(() => { })
}

const showLogs = (oid) => {
  GetIntegralDeductionRecordLogs({ id: oid }).then(response => {
    if (response.m === 1 && response.d) {
      if (response.d.bizCode === 1) {
        logsData.value = response.d.data
        dialogLogVisible.value = true
      } else {
        ElMessage.error(response.d.msg || "网络异常，请稍后重试")
      }
    } else {
      ElMessage.error(response.e || "网络异常，请稍后重试")
    }
  })
}

const storeFall = (oid, amount, ratio) => {
  dialogFormData.value = _.cloneDeep({
    id: oid,
    status: 2,
    refundAmount: amount,
    cashInRatio: ratio
  })
  isShowEditDialog.value = true
}

const submitForm = () => {
  dialogFormDataRef.value.validate(valid => {
    if (valid) {
      ElMessageBox.confirm("此操作将会对该订单进行撤销, 是否确认?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          dialogFormData.value.MallID = mallId.value
          isShowEditDialog.value = false

          RollbackIntegralByAdmin(dialogFormData.value).then(response => {
            if (response.m === 1) {
              if (response.d.bizCode === 1 && response.d.data) {
                ElMessage({
                  message: "抵扣撤销成功",
                  type: "success",
                  onClose: () => {
                    customTabRef.value.getList()
                  }
                })
              } else {
                ElMessage.error(response.d.msg)
              }
            } else {
              ElMessage.error(response.e)
            }
          })
        })
        .catch(() => { })
    }
  })
}

const resetFun = () => {
  Object.assign(searchData.value, {
    mallCardTypeID: null,
    status: null,
    cardNo: "",
    mobile: "",
    shopName: "",
    startTime: "",
    endTime: ""
  })
  searchData.value.ruleID = route.query.id || null
  
  // 重置日期时间组件
  if (custombeginEndRef.value) {
    custombeginEndRef.value.setVal(null)
  }
  
  // 重置后重新加载数据
  customTabRef.value?.getList()
}

const formatImgUrlList = (list) => {
  const temp = []
  for (const item of list) {
    temp.push(formatImgUrl(item))
  }
  return temp
}

// 生命周期
onMounted(() => {
  searchData.value.ruleID = route.query.id || null
  getMemberCardConfig()
})

// 定义接口调用函数
const getIntegralDeductionRecordList = GetIntegralDeductionRecordList

// 处理日期时间更新
const handleDateTimeUpdate = (newValue) => {
  if (newValue.startTime !== undefined) {
    searchData.value.startTime = newValue.startTime
  }
  if (newValue.endTime !== undefined) {
    searchData.value.endTime = newValue.endTime
  }
}
</script>

<style lang="scss" scoped></style>
