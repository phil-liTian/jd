<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="center-box">
          <el-steps :active="active" align-center finish-status="success" v-if="isOrder">
            <el-step title="勾选产品" />
            <el-step title="录入延期信息" />
          </el-steps>
          <el-steps :active="active" align-center finish-status="success" v-else>
            <el-step title="录入试用信息" v-if="isTrial" />
            <el-step title="录入赠送信息" v-else-if="isGiven" />
            <el-step title="录入延期信息" v-else />
            <el-step title="勾选产品" />
          </el-steps>
        </div>
        <template v-if="(isOrder && active === 1) || (isTrial && active === 0) || (isGiven && active === 0)">
          <div class="title-line" v-if="isTrial">录入试用信息</div>
          <div class="title-line" v-else-if="isGiven">录入赠送信息</div>
          <div class="title-line" v-else>录入延期信息</div>
          <div class="el-alert el-alert--error is-light err-tip" v-if="formData.rejectReason">
            <el-icon :size="16">
              <CircleCloseFilled />
            </el-icon>
            <div class="el-alert__content">驳回原因：{{ formData.rejectReason }}</div>
          </div>
          <el-form :model="formData" ref="ruleFormRef" :rules="rules" label-width="156px" :inline="false" size="large" class="order-form">
            <template v-if="isTrial">
              <el-form-item label="选择试用原因分类" prop="otherReasonId">
                <el-select v-model="formData.otherReasonId" placeholder="请选择试用原因分类">
                  <el-option v-for="(item, index) in otherReasonIdOptions" :label="item.name" :value="item.code" :key="index" />
                </el-select>
              </el-form-item>
              <el-form-item label="申请试用周期" prop="week">
                <el-date-picker v-model="formData.week" type="daterange" range-separator="-" start-placeholder="开始时间" end-placeholder="结束时间" value-format="YYYY-MM-DD HH:mm:ss" :default-time="defaultTimeRange" />
              </el-form-item>
              <el-form-item label="备注" prop="remark">
                <el-input v-model="formData.remark" placeholder="请输入备注" type="textarea" clearable maxlength="50" show-word-limit></el-input>
              </el-form-item>
            </template>
            <template v-else-if="isGiven">
              <el-form-item label="选择赠送原因分类" prop="otherReasonId">
                <el-select v-model="formData.otherReasonId" placeholder="请选择赠送原因分类">
                  <el-option v-for="(item, index) in otherReasonIdOptions" :label="item.name" :value="item.code" :key="index" />
                </el-select>
              </el-form-item>
              <el-form-item label="备注" prop="remark">
                <el-input v-model="formData.remark" placeholder="请输入备注" type="textarea" clearable maxlength="50" show-word-limit></el-input>
              </el-form-item>
              <el-form-item label="选择赠送周期" prop="week">
                <el-date-picker v-model="formData.week" type="daterange" range-separator="-" start-placeholder="开始时间" end-placeholder="结束时间" value-format="YYYY-MM-DD HH:mm:ss" :default-time="defaultTimeRange" />
              </el-form-item>
            </template>
            <template v-else>
              <el-form-item label="选择延期原因分类" prop="otherReasonId">
                <el-select v-model="formData.otherReasonId" placeholder="请选择延期原因分类">
                  <el-option v-for="(item, index) in otherReasonIdOptions" :label="item.name" :value="item.code" :key="index" />
                </el-select>
              </el-form-item>
              <el-form-item label="备注" prop="remark">
                <el-input v-model="formData.remark" placeholder="请输入备注" type="textarea" clearable maxlength="50" show-word-limit></el-input>
              </el-form-item>
              <el-form-item label="延期至" prop="contractEnd">
                <el-date-picker v-model="formData.contractEnd" type="datetime" value-format="YYYY-MM-DD HH:mm:ss" :default-time="new Date(2000, 2, 1, 23, 59, 59)" placeholder="请选择延期时长" />
              </el-form-item>
            </template>
            <el-form-item label="" v-if="isTrial">
              <el-button type="primary" @click="next(ruleFormRef)">下一步</el-button>
              <el-button @click="saveHandle(2, ruleFormRef)" :loading="loadingSave" v-if="checkPermission('AddTestOrderManage')" :disabled="isLimit">暂存</el-button>
            </el-form-item>
            <el-form-item label="" v-else-if="isGiven">
              <el-button type="primary" @click="next(ruleFormRef)">下一步</el-button>
              <el-button @click="saveHandle(2, ruleFormRef)" :loading="loadingSave" v-if="checkPermission('AddGiveOrderManage')" :disabled="isLimit">暂存</el-button>
            </el-form-item>
            <el-form-item label="" v-else>
              <el-button type="primary" @click="checkOrder(ruleFormRef)" :loading="loadingSubmit" v-if="checkPermission('AddDelayOrderManage')">提交</el-button>
              <el-button @click="saveHandle(2, ruleFormRef)" :loading="loadingSave" v-if="checkPermission('AddDelayOrderManage')" :disabled="isLimit">暂存</el-button>
              <el-button @click="last">上一步</el-button>
            </el-form-item>
          </el-form>
        </template>
        <template v-if="(isOrder && active === 0) || (isTrial && active === 1) || (isGiven && active === 1)">
          <el-form :model="formData" ref="ruleFormRef" :rules="rules" label-width="156px" :inline="false" size="large" class="order-form">
            <div class="title-line">项目层产品</div>
            <el-form-item label="选择项目" prop="mallList" v-if="formData.contractType !== 1">
              <el-cascader-v2 :options="mallListOptions" v-model="formData.mallList" clearable filterable :props="elcProps" placeholder="选择项目">
              </el-cascader-v2>
            </el-form-item>
            <el-form-item label="选择产品" prop="mallProdList" class="full_el_item">
              <div class="inner_content" v-for="(product, index) in mallProductList" :key="index">
                <div class="">{{ product.catName }}</div>
                <el-checkbox-group v-model="formData.mallProdList" size="default">
                  <template #default>
                    <div class="cus_check_box" v-for="i in product.children" :key="i.id">
                      <el-checkbox :label="i.id">{{ i.prodName }}</el-checkbox>
                      <el-input class="cus_check_box_input" v-if="i.customMade === 1" v-model="i.remark" placeholder="请输入定制说明" clearable maxlength="15" show-word-limit size="default"></el-input>
                    </div>
                  </template>
                </el-checkbox-group>
              </div>
            </el-form-item>
            <div class="title-line">BI项目组产品</div>
            <el-form-item label="选择BI项目组" prop="projectList">
              <el-select-v2 v-model="formData.projectList" multiple placeholder="选择BI项目组" filterable :options="biOptions.biListOptions">
              </el-select-v2>
            </el-form-item>
            <el-form-item label="选择产品" prop="projectProdList" class="full_el_item">
              <div class="inner_content" v-for="(product, index) in biProductList" :key="index">
                <div class="">{{ product.catName }}</div>
                <el-checkbox-group v-model="formData.projectProdList" size="default">
                  <template #default>
                    <div class="cus_check_box" v-for="i in product.children" :key="i.id">
                      <el-checkbox :label="i.id">{{ i.prodName }}</el-checkbox>
                      <el-input class="cus_check_box_input" v-if="i.customMade === 1" v-model="i.remark" placeholder="请输入定制说明" clearable maxlength="15" show-word-limit size="default"></el-input>
                    </div>
                  </template>
                </el-checkbox-group>
              </div>
            </el-form-item>
            <template v-if="true">
              <div class="title-line">集团层产品</div>
              <el-form-item label="选择集团" prop="groupids">
                <el-select-v2 v-model="formData.groupids" multiple placeholder="请选择集团" filterable :options="groupidsOptions">
                </el-select-v2>
              </el-form-item>
              <el-form-item label="选择产品" prop="groupProdList" class="full_el_item">
                <div class="inner_content" v-for="(product, index) in groupProductList" :key="index">
                  <div class="">{{ product.catName }}</div>
                  <el-checkbox-group v-model="formData.groupProdList" size="default">
                    <template #default>
                      <div class="cus_check_box" v-for="i in product.children" :key="i.id">
                        <el-checkbox :label="i.id">{{ i.prodName }}</el-checkbox>
                        <el-input class="cus_check_box_input" v-if="i.customMade === 1" v-model="i.remark" placeholder="请输入定制说明" clearable maxlength="15" show-word-limit size="default"></el-input>
                      </div>
                    </template>
                  </el-checkbox-group>
                </div>
              </el-form-item>
            </template>
            <el-form-item label="" v-if="isTrial">
              <el-button type="primary" @click="checkOrder(ruleFormRef)" :loading="loadingSubmit" v-if="checkPermission('AddTestOrderManage')">提交</el-button>
              <el-button @click="saveHandle(2, ruleFormRef)" :loading="loadingSave" v-if="checkPermission('AddTestOrderManage')" :disabled="isLimit">暂存</el-button>
              <el-button @click="last">上一步</el-button>
            </el-form-item>
            <el-form-item label="" v-else-if="isGiven">
              <el-button type="primary" @click="checkOrder(ruleFormRef)" :loading="loadingSubmit" v-if="checkPermission('AddGiveOrderManage')">提交</el-button>
              <el-button @click="saveHandle(2, ruleFormRef)" :loading="loadingSave" v-if="checkPermission('AddGiveOrderManage')" :disabled="isLimit">暂存</el-button>
              <el-button @click="last">上一步</el-button>
            </el-form-item>
            <el-form-item label="" v-else>
              <el-button type="primary" @click="next(ruleFormRef)">下一步</el-button>
              <el-button @click="saveHandle(2, ruleFormRef)" :loading="loadingSave" v-if="checkPermission('AddDelayOrderManage')" :disabled="isLimit">暂存</el-button>
            </el-form-item>
          </el-form>
        </template>
      </div>
    </div>
  </div>
  <el-dialog v-model="dialogTableVisible" title="产品开通校验">
    <el-table :data="tableData">
      <el-table-column property="prodName" label="产品" />
      <el-table-column property="mallName" label="项目">
        <template #default="{row}">
          <span v-if="row.mallId>0">{{ `[${row.mallId}]${row.mallName}` }}</span>
        </template>
      </el-table-column>
      <el-table-column property="groupName" label="集团" />
      <el-table-column property="projectName" label="BI项目组" />
      <el-table-column property="msg" label="提示" />
    </el-table>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="dialogTableVisible = false">取消</el-button>
        <el-button type="primary" @click="dialogTableVisible = false">
          重新编辑
        </el-button>
        <el-button type="primary" :disabled="isFullNoCheck" @click="activate(ruleFormRef)">
          仅开通未校验拦截产品
        </el-button>
        <el-button type="primary" @click="downloadInterceptList">
          下载拦截清单
        </el-button>
      </span>
    </template>
  </el-dialog>
  <el-dialog v-model="dialogRelationTableVisible" title="产品依赖校验">
    <el-table :data="tableRelationData" max-height="600">
      <el-table-column property="mallName" label="项目">
        <template #default="{ row }">
          <span v-if="row.mallId > 0">{{ `[${row.mallId}]${row.mallName}` }}</span>
        </template>
      </el-table-column>
      <el-table-column property="groupName" label="集团" />
      <el-table-column property="projectName" label="BI项目组" />
      <el-table-column property="prodName" width="120" label="本次开通产品" />
      <el-table-column property="relationName" label="依赖产品" />
    </el-table>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="dialogRelationTableVisible = false">取消</el-button>
        <el-button type="primary" @click="dialogRelationTableVisible = false">
          重新编辑
        </el-button>
        <el-button type="primary" :disabled="isFullNoCheck" @click="saveHandle(1, ruleFormRef, true)">
          仍然开通
        </el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { useRoute, useRouter } from 'vue-router'
import { reactive, ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import {
  GetCategory,
  GetSimList,
  GetMallBriList,
  GetProjectBriList,
  addOrder,
  GetBasicData,
  GetByOrderId,
  GetByOrder,
  GetDetail,
  Update,
  GetGroupList,
  Exportcheck,
  CheckOrder,
} from '@/api/applys'
import elCascaderV2 from '@/components/cascaderV2/index.vue'

const route = useRoute()
const router = useRouter()
const isTrial = route.query.d === 'trial' // 试用下单
const isGiven = route.query.d === 'given' // 赠送下单
const isOrder = !route.query.d
const isLimit = route.query.f === '1'

const active = ref(0)

const mallTypeOptions = {
  1: '正式',
  2: '测试',
}

const elcProps = {
  multiple: true,
}

const defaultTimeRange = ref([new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 2, 1, 23, 59, 59)])

const ruleFormRef = ref()
const formData: any = reactive({
  rejectReason: '',
  otherReasonId: '',
  otherReason: '',
  giveStart: '',
  giveEnd: '',
  week: [],
  contractEnd: '',
  contractList: [],
  groupids: [],
  mallList: [],
  mallProdList: [],
  projectList: [],
  projectProdList: [],
  groupList: [],
  groupProdList: [],
  tempStorage: 1,
  orderType: 3,
})
if (isTrial) {
  formData.orderType = 4
}
if (isGiven) {
  formData.orderType = 5
}
const rules = reactive({
  otherReasonId: [{ required: true, trigger: 'change', message: '请选择原因分类' }],
  remark: [{ required: true, trigger: 'blur', message: '请输入备注' }],
  contractEnd: [{ required: true, trigger: 'change', message: '请选择延期时长' }],
  week: [{ required: true, trigger: 'change', message: '请选择周期' }],
})
const dialogTableVisible = ref(false)
const dialogRelationTableVisible = ref(false)
const isFullNoCheck = ref(false)
const tableData = ref([])
const tableRelationData = ref([])

let otherReasonIdOptions = reactive([])
const getBasicData = async () => {
  let code = 24
  if (isTrial) code = 30
  if (isGiven) code = 31
  const res: any = await GetBasicData({ code })
  if (res.m === 1 && res.d) {
    const list = res.d?.data || []
    list.forEach((f: any) => {
      f.code = Number(f.code)
      otherReasonIdOptions.push(f)
    })
  }
}

const isRuleForm = ref(true)
const next = (ruleFormRef: any) => {
  if (active.value === 0) {
    active.value++
  }
  if (!ruleFormRef) return
  ruleFormRef.validate((valid) => {
    isRuleForm.value = valid
  })
}

const last = () => {
  if (active.value === 1) {
    active.value--
  }
}

let mallProductList = reactive([])
let biProductList = reactive([])
let groupProductList = reactive([])
const choosedProds = ref([])
let groupidsOptions = reactive([])
const getGroupList = async () => {
  const res: any = await GetGroupList()
  if (res.m === 1 && res.d) {
    res.d.data.forEach((f: any) => {
      f.value = f.id
      f.label = `[${f.id}]${f.name}`
      groupidsOptions.push(f)
    })
  }
}
const setProdList = (category, list, type) => {
  category = JSON.parse(JSON.stringify(category))
  list = JSON.parse(JSON.stringify(list))
  return category
    .map((f: any) => {
      let children = list
        .filter((i) => i.categoryId === f.id && i.prodLabel === type)
        .map((m) => {
          const obj = JSON.parse(JSON.stringify(m))
          obj.checked = false
          obj.remark = ''
          return obj
        })
      f.children = children
      return f
    })
    .filter((f: any) => f.children.length)
}
let groupContractProducts = reactive([])
let groupContractOrders = reactive([])
const getCategoryList = async () => {
  const res: any = await GetCategory()
  let category = []
  if (res.m === 1 && res.d) {
    const d = res.d?.data || []
    category = d.sort((a: any, b: any) => a.ranks - b.ranks)
  }
  let prodIdList: any = []
  if (formData.contractType === 2 && formData.orderRelate === 1) {
    prodIdList = groupContractProducts.map((m: any) => m.id)
  }
  const sim: any = await GetSimList({ prodIdList, pricingModel: 1 })
  if (sim.m === 1 && sim.d) {
    let list = sim.d?.data || []
    if (isTrial) {
      list = list.filter((f) => f.isProbation === 1)
    }
    const _mallProductList = setProdList(category, list, 1)
    const _groupProductList = setProdList(category, list, 2)
    const _biProductList = setProdList(category, list, 3)
    _mallProductList.forEach((f: any) => {
      mallProductList.push(f)
    })
    _groupProductList.forEach((f: any) => {
      groupProductList.push(f)
    })
    _biProductList.forEach((f: any) => {
      biProductList.push(f)
    })
    findProdList()
  }
}

let mallListOptions: any = ref([])
let mallIdsAll: any = []
let choosedMallids: any = []
const getMallBriList = async () => {
  let groupIdList: any = []
  if (formData.contractType === 2 && formData.orderRelate === 1) {
    groupIdList = groupContractOrders.map((m: any) => m.groupId)
  }
  const res: any = await GetMallBriList({ groupIdList })
  if (res.m === 1 && res.d) {
    const list = res.d?.data || []
    mallIdsAll = list
    const groupIds = [...new Set(list.map((m) => m.groupID))]
    const arr = []
    groupIds.forEach((f: any) => {
      let obj: any = {}
      obj.value = f
      obj.groupID = f
      obj.children = list
        .filter((l) => l.groupID === f)
        .map((m) => {
          obj.groupName = m.groupName
          obj.label = `[${m.groupID}]${m.groupName}`
          m.value = `${m.id}_${m.name}`
          m.label = `[${m.id}]${m.name}-${mallTypeOptions[m.mallType]}`
          return m
        })
      if (isOrder) {
        obj.children = obj.children.filter((f) => f.mallType === 1)
      }
      arr.push(obj)
    })
    mallListOptions.value = arr
    findMallList()
  }
}

const biOptions = reactive({
  biListOptions: [],
  singleBiListOptions: [],
  groupBiListOptions: [],
})
const getProjectBriList = async () => {
  const res: any = await GetProjectBriList()
  if (res.m === 1 && res.d) {
    const list = (res.d?.data || []).map((m) => ({
      value: m.id,
      label: `[${m.id}]${m.name}`,
      id: m.id,
      name: m.name,
      singleType: m.type,
    }))
    biOptions.biListOptions = list
  }
}

let loadingSubmit = ref(false)
let loadingSave = ref(false)
const checkOrder = async (ruleFormRef: any) => {
  if (!isRuleForm.value) {
    ElMessage.error('请补全必填信息！')
    return
  }
  formData.tempStorage = 1
  if (!ruleFormRef) return
  await ruleFormRef.validate(async (valid) => {
    if (valid) {
      const _data = JSON.parse(JSON.stringify(formData))
      if (isGiven) {
        _data.giveStart = _data.week[0]
        _data.giveEnd = _data.week[1]
      }
      if (isTrial) {
        _data.contractStart = _data.week[0]
        _data.contractEnd = _data.week[1]
      }
      if (_data.otherReasonId) {
        _data.otherReason = otherReasonIdOptions.find((f) => f.code === _data.otherReasonId)?.name || ''
      }
      if (_data.groupids?.length) {
        _data.groupList = _data.groupids.map((m) => ({ id: m, name: groupidsOptions.find((f) => f.id === m).name }))
        _data.groupids = _data.groupids.join(',')
      } else {
        _data.groupids = ''
        _data.groupList = []
      }
      if (_data.mallList.length) {
        _data.mallList = _data.mallList.map((m) => ({ id: m[1].split('_')[0], name: m[1].split('_')[1] }))
      }
      if (_data.projectList.length) {
        _data.projectList = _data.projectList.map((m) => biOptions.biListOptions.find((f) => f.id === m)).map((i) => ({ id: i.id, name: i.name }))
      }
      if (_data.mallProdList.length) {
        const list = mallProductList.reduce((a, b) => b.children.concat(a), [])
        _data.mallProdList = _data.mallProdList.map((m) => list.find((f) => f.id === m)).map((i) => ({ id: i.id, name: i.prodName }))
      }
      if (_data.projectProdList.length) {
        const list = biProductList.reduce((a, b) => b.children.concat(a), [])
        _data.projectProdList = _data.projectProdList.map((m) => list.find((f) => f.id === m)).map((i) => ({ id: i.id, name: i.prodName }))
      }
      if (_data.groupProdList.length) {
        const list = groupProductList.reduce((a, b) => b.children.concat(a), [])
        _data.groupProdList = _data.groupProdList.map((m) => list.find((f) => f.id === m)).map((i) => ({ id: i.id, name: i.prodName }))
      }

      let res: any = {}
      loadingSubmit.value = true
      res = await CheckOrder(_data)
      loadingSubmit.value = false
      if (res.m === 1 && res.d.bizCode === 1) {
        saveHandle(1, ruleFormRef)
      } else {
        if (res.d.data) {
          if (res.d.data.checkOrderItemResults) {
            tableData.value = res.d.data.checkOrderItemResults
            dialogTableVisible.value = true
            // 计算实际订单项总数
            let totalOrderItems = 0
            // 项目层产品：产品数 × 项目数
            totalOrderItems += _data.mallProdList.length * _data.mallList.length
            // BI项目组产品：产品数 × 项目组数
            totalOrderItems += _data.projectProdList.length * _data.projectList.length
            // 集团层产品：产品数 × 集团数
            totalOrderItems += _data.groupProdList.length * _data.groupids.length
            console.log('实际订单项总数:', totalOrderItems)
            isFullNoCheck.value = tableData.value.length === totalOrderItems
          }
          if (res.d.data.checkProductRelationResults) {
            tableRelationData.value = res.d.data.checkProductRelationResults
            if (!res.d.data.checkOrderItemResults) {
              dialogRelationTableVisible.value = true
            }
          }
        } else {
          ElMessage.error(res.d.msg)
        }
      }
    }
  })
}
const saveHandle = async (tempStorage: number, ruleFormRef: any, isCheck = false) => {
  if (!isRuleForm.value) {
    ElMessage.error('请补全必填信息！')
    return
  }
  formData.tempStorage = tempStorage
  if (!ruleFormRef) return
  await ruleFormRef.validate(async (valid) => {
    if (valid) {
      const _data = JSON.parse(JSON.stringify(formData))
      if (isGiven) {
        _data.giveStart = _data.week[0]
        _data.giveEnd = _data.week[1]
      }
      if (isTrial) {
        _data.contractStart = _data.week[0]
        _data.contractEnd = _data.week[1]
      }
      if (_data.otherReasonId) {
        _data.otherReason = otherReasonIdOptions.find((f) => f.code === _data.otherReasonId)?.name || ''
      }
      if (_data.groupids?.length) {
        _data.groupList = _data.groupids.map((m) => ({ id: m, name: groupidsOptions.find((f) => f.id === m).name }))
        _data.groupids = _data.groupids.join(',')
      } else {
        _data.groupids = ''
        _data.groupList = []
      }
      if (_data.mallList.length) {
        _data.mallList = _data.mallList.map((m) => ({ id: m[1].split('_')[0], name: m[1].split('_')[1] }))
      }
      if (_data.projectList.length) {
        _data.projectList = _data.projectList.map((m) => biOptions.biListOptions.find((f) => f.id === m)).map((i) => ({ id: i.id, name: i.name }))
      }
      if (_data.mallProdList.length) {
        const list = mallProductList.reduce((a, b) => b.children.concat(a), [])
        _data.mallProdList = _data.mallProdList.map((m) => list.find((f) => f.id === m)).map((i) => ({ id: i.id, name: i.prodName }))
      }
      if (_data.projectProdList.length) {
        const list = biProductList.reduce((a, b) => b.children.concat(a), [])
        _data.projectProdList = _data.projectProdList.map((m) => list.find((f) => f.id === m)).map((i) => ({ id: i.id, name: i.prodName }))
      }
      if (_data.groupProdList.length) {
        const list = groupProductList.reduce((a, b) => b.children.concat(a), [])
        _data.groupProdList = _data.groupProdList.map((m) => list.find((f) => f.id === m)).map((i) => ({ id: i.id, name: i.prodName }))
      }
      if (isCheck) {
        _data.checkData = {
          checkOrderItemResults: tableData.value,
        }
      }
      let res: any = {}
      if (tempStorage === 1) {
        loadingSubmit.value = true
      } else {
        loadingSave.value = true
      }
      if (_data.id) {
        res = await Update(_data)
      } else {
        res = await addOrder(_data)
      }
      loadingSubmit.value = false
      loadingSave.value = false
      if (res.m === 1 && res.d.bizCode === 1) {
        ElMessage.success(res.d.msg)
        router.go(-1)
      } else {
        if (res.d.data && res.d.data.checkOrderItemResults) {
          // tableData.value = res.d.data.checkOrderItemResults
          // dialogTableVisible.value = true
          // isFullNoCheck.value = tableData.value.length === _data.mallProdList.length + _data.projectProdList.length + _data.groupProdList.length
        } else {
          ElMessage.error(res.d.msg)
        }
      }
    }
  })
}

const activate = (ruleFormRef: any) => {
  if (tableRelationData.value.length) {
    dialogRelationTableVisible.value = true
    dialogTableVisible.value = false
    return
  }
  saveHandle(1, ruleFormRef, true)
}

const downloadInterceptList = async () => {
  const res: any = await Exportcheck({ checkOrderItemResults: tableData.value })
  let url: any = window.URL.createObjectURL(new Blob([res], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;charset=utf-8' }))
  let link = document.createElement('a')
  link.style.display = 'none'
  link.href = url
  link.download = '拦截清单'
  document.body.appendChild(link)
  link.click()
  document.body.removeChild(link)
}

const getDetail = async () => {
  const id = route.query.id
  if (!id) return
  const res: any = await GetDetail({ id })
  if (res.m === 1 && res.d) {
    const _data: any = res.d?.data || {}
    if (_data.groupids) {
      _data.groupids = _data.groupids.split(',').map((m) => Number(m))
    } else {
      _data.groupids = []
    }
    if (isGiven && _data.giveStart && _data.giveEnd) {
      _data.week = [_data.giveStart, _data.giveEnd]
    }
    if (isTrial && _data.contractStart && _data.contractEnd) {
      _data.week = [_data.contractStart, _data.contractEnd]
    }
    if (_data.contractType === 0) {
      _data.contractType = ''
    }
    Object.assign(formData, _data)
    getByOrderId(_data.id)
    getByOrder(_data.id)
  }
}

const getByOrderId = async (orderId: string) => {
  const res: any = await GetByOrderId({ orderId })
  if (res.m === 1 && res.d) {
    const _list = res.d?.data || []
    formData.contractList = JSON.parse(JSON.stringify(_list))
    _list.forEach((f: any, i: number) => {
      if (f.fileList && f.fileList.length) {
        formData.contractList[i].fileList.length = 0
        f.fileList.forEach((_f) => {
          formData.contractList[i].fileList.push(_f)
        })
      }
    })
  }
}

const getByOrder = async (orderId: string) => {
  const res: any = await GetByOrder({ orderId, pageSize: 9999 })
  if (res.m === 1 && res.d) {
    const _list = res.d?.data?.data || []
    const prodIds = [...new Set(_list.map((m) => m.prodId))]
    choosedProds.value = prodIds.map((m) => _list.find((f) => f.prodId === m))
    formData.projectList = [...new Set(_list.filter((f) => f.projectId).map((m) => m.projectId))]
    const mallIds = [...new Set(_list.filter((f) => f.mallId).map((m) => m.mallId))]
    choosedMallids = mallIds
    findMallList()
    findProdList()
  }
}

const findMallList = () => {
  formData.mallList = choosedMallids.map((m) => {
    const obj = mallIdsAll.find((f) => f.id === m)
    return obj ? [obj.groupID, `${obj.id}_${obj.name}`] : []
  })
}

const findProdList = () => {
  if (!choosedProds.value.length) return
  if (!mallProductList.length || !biProductList.length || !groupProductList.length) return
  const prods = choosedProds.value.map((m) => m.prodId)
  formData.mallProdList.length = 0
  mallProductList.forEach((f) => {
    const _is = f.children.filter((c) => prods.includes(c.id))
    _is.forEach((s) => {
      const _i = f.children.findIndex((c) => c.id === s.id)
      if (_i > -1) {
        f.children[_i].checked = true
        f.children[_i].remark = choosedProds.value.find((c) => c.prodId === f.children[_i].id).customMadeRemark
        f.children[_i].disabled = isLimit
        formData.mallProdList.push(f.children[_i].id)
      }
    })
  })
  formData.projectProdList.length = 0
  biProductList.forEach((f) => {
    const _is = f.children.filter((c) => prods.includes(c.id))
    _is.forEach((s) => {
      const _i = f.children.findIndex((c) => c.id === s.id)
      if (_i > -1) {
        f.children[_i].checked = true
        f.children[_i].remark = choosedProds.value.find((c) => c.prodId === f.children[_i].id).customMadeRemark
        f.children[_i].disabled = isLimit
        formData.projectProdList.push(f.children[_i].id)
      }
    })
  })
  formData.groupProdList.length = 0
  groupProductList.forEach((f) => {
    const _is = f.children.filter((c) => prods.includes(c.id))
    _is.forEach((s) => {
      const _i = f.children.findIndex((c) => c.id === s.id)
      if (_i > -1) {
        f.children[_i].checked = true
        f.children[_i].remark = choosedProds.value.find((c) => c.prodId === f.children[_i].id).customMadeRemark
        f.children[_i].disabled = isLimit
        formData.groupProdList.push(f.children[_i].id)
      }
    })
  })
}

onMounted(() => {
  getGroupList()
  getBasicData()
  getCategoryList()
  getMallBriList()
  getProjectBriList()
  getDetail()
})
</script>

<style lang="scss">
@import './components/applys.scss';
</style>
