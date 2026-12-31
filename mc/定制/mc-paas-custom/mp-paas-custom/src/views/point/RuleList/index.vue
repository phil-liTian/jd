<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ route.meta.title }}</h1>
      </div>

      <customTable ref="customTabRef" :model-value="searchData" :ResetFun="resetFun" :SearchFun="getIntegralDeductionRuleList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="规则ID">
                  <el-input placeholder="规则ID" v-model="searchData.ruleID" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="规则名称">
                  <el-input placeholder="规则名称" v-model="searchData.activityName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="规则状态">
                  <el-select v-model="searchData.status" clearable placeholder="规则状态" style="width: 100%">
                    <el-option v-for="item in statusTypes" :key="item.value" :label="item.label" :value="item.value">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain @click="gotoEdit()" type="primary">新增规则</el-button>
          <el-button plain @click="gotoConfig()" type="primary">全局配置</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="id" width="80" label="规则ID"></el-table-column>
          <el-table-column prop="activityName" label="规则名称"></el-table-column>
          <el-table-column prop="activityBegin" width="160" label="活动时间">
            <template #default="{ row }">
              <span>{{ row.activityBegin }}<br />{{ row.activityEnd }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="activityTotalAmount" width="170" label="活动金额/笔数">
            <template #default="{ row }">
              <span>{{ row.activityTotalAmount === 0 ? "不限" : row.activityTotalAmount }}/{{ row.activitiesTotalNumber === 0
                ? "不限" : row.activitiesTotalNumber }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="singeTotalAmountLimit" width="160" label="单日限额/笔数">
            <template #default="{ row }">
              <span>{{ row.hasSingeTotalAmountLimit === false ? "不限" : row.singeTotalAmountLimit }}/{{
                row.hasSingeTotalNumberLimit === false ? "不限" : row.singeTotalNumberLimit }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="maxAmount" width="160" label="今日剩余金额/笔数">
            <template #default="{ row }">
              <span>{{ row.hasSingeTotalAmountLimit === false ? "不限" : row.singeTotalAmountLimit - row.singeTotalAmount
              }}/{{
  row.hasSingeTotalNumberLimit === false ? "不限" : row.singeTotalNumberLimit - row.singeTotalCount }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="orderDeductionRatio" width="90" label="整单比率"></el-table-column>
          <el-table-column prop="status" width="90" label="状态">
            <template #default="{ row }">
              <el-tag :type="orderStatusCssInit(row.status)">{{
                orderStatusStrInit(row.status)
              }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="createTime" width="150" label="创建时间/创建人">
            <template #default="{ row }">
              <span>{{ row.createTime }}<br />{{ row.creator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="updateTime" width="150" label="修改时间/修改人">
            <template #default="{ row }">
              <span>{{ row.updateTime }}<br />{{ row.updator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="operation" width="180" label="操作">
            <template #default="{ row }">
              <el-button type="text" size="small" @click="gotoDetail(row.id)">查看 </el-button>
              <el-button v-if="row.status !== 1" type="text" size="small" @click="changeStatus(row.id, 1)">启用
              </el-button>
              <el-button v-if="row.status !== 1" type="text" size="small" @click="gotoEdit(row.id)">编辑 </el-button>
              <el-button v-if="row.status !== 1" type="text" size="small" @click="changeStatus(row.id, -1)">删除
              </el-button>
              <el-button v-if="row.status === 1" type="text" size="small" @click="changeStatus(row.id, 0)">冻结
              </el-button>
              <el-button type="text" size="small" @click="gotoRecord(row.id)">抵扣明细列表
              </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useStore } from 'vuex'
import { ElMessage, ElMessageBox } from 'element-plus'
import customTable from "@/components/customTableV2/index.vue"
import { GetIntegralDeductionRuleList, UpdateIntegralDeductionRuleStatus } from "@/api/point-api"

// 定义组件名称
defineOptions({
  name: 'RuleList'
})

const router = useRouter()
const route = useRoute()
const store = useStore()

// 响应式引用
const customTabRef = ref(null)

// 响应式数据
const statusTypes = ref([
  {
    value: 0,
    label: "冻结"
  },
  {
    value: 1,
    label: "正常"
  }
])

const searchData = reactive({
  ruleID: null,
  activityName: null,
  status: null,
})

// 计算属性
const mallId = computed(() => store.getters.mallId)

// 方法
const getIntegralDeductionRuleList = GetIntegralDeductionRuleList

const resetFun = () => {
  searchData.ruleID = null
  searchData.activityName = null
  searchData.status = null
  // 重置后重新加载数据
  customTabRef.value?.getList()
}

const orderStatusCssInit = (status) => {
  if (status === 1) return "success"
  else if (status === 0) return "danger"
  else return "info"
}

const orderStatusStrInit = (status) => {
  if (status === 1) return "正常"
  else if (status === 0) return "冻结"
  else return "未知"
}

const changeStatus = (rid, status) => {
  let message = ""
  if (status === 1) message = "启用"
  else if (status === 0) message = "冻结"
  else message = "删除"

  ElMessageBox.confirm(
    `此操作将会${message}该积分抵现规则, 是否确认?`,
    "提示",
    {
      confirmButtonText: "确定",
      cancelButtonText: "取消",
      type: "warning"
    }
  )
    .then(() => {
      UpdateIntegralDeductionRuleStatus({ id: rid, status: status }).then(response => {
        if (response.m === 1) {
          if (response.d.bizCode === 1 && response.d.data) {
            const result = response.d.data
            if (result.success) {
              ElMessage({
                message: `${message}成功`,
                type: "success",
                onClose: () => {
                  customTabRef.value.getList()
                }
              })
            } else {
              ElMessageBox.confirm(
                `${result.message}；卡等级：${result.cardTitles}；商户名称：${result.shopNames} 产生规则冲突`,
                "提示",
                {
                  type: "warning"
                }
              )
                .then(() => { })
                .catch(() => { })
            }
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

const gotoEdit = (id) => {
  if (id) {
    router.push(`RuleEdit?mallId=${mallId.value}&id=${id}`)
  } else {
    router.push(`RuleEdit?mallId=${mallId.value}`)
  }
}

const gotoDetail = (id) => {
  router.push(`RuleDetail?mallId=${mallId.value}&id=${id}`)
}

const gotoConfig = () => {
  router.push(`GlobalConfig?mallId=${mallId.value}`)
}

const gotoRecord = (id) => {
  if (id) {
    router.push(`PointDeductionList?mallId=${mallId.value}&id=${id}`)
  }
}
</script>

<style lang="scss" scoped></style>
