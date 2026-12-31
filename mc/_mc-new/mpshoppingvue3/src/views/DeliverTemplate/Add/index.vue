<template>
    <el-card style="margin:0 12px;">
      <template #header>
        <span>新增运费模板</span>
      </template>
      <el-form ref="formRef" :model="form" :rules="formRules" label-width="150px">
        <el-form-item label="运费模板名称" prop="Name">
          <el-input v-model="form.Name" placeholder="模板自定义名称，同一商户下不能存在相同的运费模板" maxlength="50" clearable style="width: 400px" />
        </el-form-item>

        <el-form-item label="宝贝地址">
          <el-select v-model="form.ProvinceID" placeholder="请选择" clearable filterable @change="handleProvinceChange" style="width: 400px">
            <el-option v-for="province in provinceList" :key="province.ID" :label="province.Name" :value="province.ID" />
          </el-select>
          <el-select v-if="form.ProvinceID" v-model="form.CityID" placeholder="请选择" clearable filterable @change="handleCityChange" style="width: 400px; margin-top: 8px;">
            <el-option v-for="city in cityList" :key="city.ID" :label="city.Name" :value="city.ID" />
          </el-select>
          <el-select v-if="form.CityID" v-model="form.DistrictID" placeholder="请选择" clearable filterable style="width: 400px; margin-top: 8px;">
            <el-option v-for="district in districtList" :key="district.ID" :label="district.Name" :value="district.ID" />
          </el-select>
        </el-form-item>

        <el-form-item label="计价方式">
          <el-select v-model="form.DeliverTemplateType" disabled style="width: 400px">
            <el-option label="按件" :value="0" />
          </el-select>
        </el-form-item>

        <el-form-item label="是否包邮" prop="ShoulderFreightType">
          <el-select v-model="form.ShoulderFreightType" @change="handleShippingChange" style="width: 400px">
            <el-option label="自定义运费" :value="1" />
            <el-option label="卖家承担运费" :value="2" />
          </el-select>
        </el-form-item>

        <el-form-item v-if="form.ShoulderFreightType === 1" label="满额包邮方式">
          <el-radio-group v-model="form.SatisfyPinkageType">
            <el-radio :label="1">按销售价</el-radio>
            <el-radio :label="2">按实付金额（优惠减免后）</el-radio>
          </el-radio-group>
        </el-form-item>

        <el-form-item label="运送方式">
          <el-checkbox-group v-model="form.TransportFormTypeList" @change="handleTransportFormTypeChange">
            <el-checkbox :label="1">快递</el-checkbox>
            <el-checkbox :label="2">EMS</el-checkbox>
            <el-checkbox :label="3">平邮</el-checkbox>
            <el-checkbox v-if="showJDSend" :label="4">京东速配</el-checkbox>
            <el-checkbox v-if="showJDProduct" :label="5">京东自营</el-checkbox>
          </el-checkbox-group>
        </el-form-item>

        <!-- 快递运费设置 -->
        <div v-if="form.TransportFormTypeList.includes(1)" class="freight-setting">
          <el-divider content-position="left">快递运费设置</el-divider>
          <el-table :data="expressDetailList" border>
            <el-table-column label="配送区域" min-width="300">
              <template #default="{ row, $index }">
                <div v-if="row.AreaIds.length === 0">全国默认地区</div>
                <div style="margin:12px 0;" v-else>
                  <el-text type="info">指定地区</el-text>
                  <el-button type="primary" plain size="small" style="margin-left: 8px;" @click="handleEditArea('express', $index)">编辑</el-button>
                  <el-button type="danger" plain size="small" :icon="Delete" @click="removeExpressDetail($index)">删除</el-button>
                  <div style="margin-top: 4px;">{{ row.AreaNames }}</div>
                </div>
              </template>
            </el-table-column>
            <el-table-column label="首件" width="120">
              <template #default="{ row }">
                <el-input-number v-model="row.FirstNumber" :min="1" :max="999" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
            <el-table-column label="运费(元)默认0" width="150">
              <template #default="{ row }">
                <el-input-number v-model="row.FirstAmount" :min="0" :max="99999" :precision="2" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
            <el-table-column label="续件" width="120">
              <template #default="{ row }">
                <el-input-number v-model="row.NextNumber" :min="1" :max="999" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
            <el-table-column label="运费(元)默认0" width="150">
              <template #default="{ row }">
                <el-input-number v-model="row.NextAmount" :min="0" :max="99999" :precision="2" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
            <el-table-column label="满XX包邮(元)(选填)" width="150">
              <template #default="{ row }">
                <el-input-number v-model="row.SatisfyPinkage" :min="0" :max="99999" :precision="2" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
          </el-table>
          <el-button v-if="form.ShoulderFreightType === 1" type="primary" :icon="Plus" @click="addExpressDetail" style="margin-top: 12px;">为指定地区城市设置运费</el-button>
        </div>

        <!-- EMS运费设置 -->
        <div v-if="form.TransportFormTypeList.includes(2)" class="freight-setting">
          <el-divider content-position="left">EMS运费设置</el-divider>
          <el-table :data="emsDetailList" border>
            <el-table-column label="运送到" min-width="300">
              <template #default="{ row, $index }">
                <div v-if="row.AreaIds.length === 0">全国默认地区</div>
                <div style="margin:12px 0;" v-else>
                  <el-text type="info">指定地区</el-text>
                  <el-button type="primary" plain size="small" style="margin-left: 8px;" @click="handleEditArea('ems', $index)">编辑</el-button>
                  <el-button type="danger" plain size="small" :icon="Delete" @click="removeEMSDetail($index)">删除</el-button>
                  <div style="margin-top: 4px;">{{ row.AreaNames }}</div>
                </div>
              </template>
            </el-table-column>
            <el-table-column label="首件" width="120">
              <template #default="{ row }">
                <el-input-number v-model="row.FirstNumber" :min="1" :max="999" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
            <el-table-column label="运费(元)默认0" width="150">
              <template #default="{ row }">
                <el-input-number v-model="row.FirstAmount" :min="0" :max="99999" :precision="2" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
            <el-table-column label="续件" width="120">
              <template #default="{ row }">
                <el-input-number v-model="row.NextNumber" :min="1" :max="999" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
            <el-table-column label="续费(元)默认0" width="150">
              <template #default="{ row }">
                <el-input-number v-model="row.NextAmount" :min="0" :max="99999" :precision="2" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
            <el-table-column label="满XX包邮(元)(选填)" width="150">
              <template #default="{ row }">
                <el-input-number v-model="row.SatisfyPinkage" :min="0" :max="99999" :precision="2" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
          </el-table>
          <el-button v-if="form.ShoulderFreightType === 1" type="primary" :icon="Plus" @click="addEMSDetail" style="margin-top: 12px;">为指定地区城市设置运费</el-button>
        </div>

        <!-- 平邮运费设置 -->
        <div v-if="form.TransportFormTypeList.includes(3)" class="freight-setting">
          <el-divider content-position="left">平邮运费设置</el-divider>
          <el-table :data="pingYouDetailList" border>
            <el-table-column label="运送到" min-width="300">
              <template #default="{ row, $index }">
                <div v-if="row.AreaIds.length === 0">全国默认地区</div>
                <div style="margin:12px 0;" v-else>
                  <el-text type="info">指定地区</el-text>
                  <el-button type="primary" plain size="small" style="margin-left: 8px;" @click="handleEditArea('pingyou', $index)">编辑</el-button>
                  <el-button type="danger" plain size="small" :icon="Delete" @click="removePingYouDetail($index)">删除</el-button>
                  <div style="margin-top: 4px;">{{ row.AreaNames }}</div>
                </div>
              </template>
            </el-table-column>
            <el-table-column label="首件" width="120">
              <template #default="{ row }">
                <el-input-number v-model="row.FirstNumber" :min="1" :max="999" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
            <el-table-column label="运费(元)默认0" width="150">
              <template #default="{ row }">
                <el-input-number v-model="row.FirstAmount" :min="0" :max="99999" :precision="2" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
            <el-table-column label="续件" width="120">
              <template #default="{ row }">
                <el-input-number v-model="row.NextNumber" :min="1" :max="999" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
            <el-table-column label="续费(元)默认0" width="150">
              <template #default="{ row }">
                <el-input-number v-model="row.NextAmount" :min="0" :max="99999" :precision="2" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
            <el-table-column label="满XX包邮(元)(选填)" width="150">
              <template #default="{ row }">
                <el-input-number v-model="row.SatisfyPinkage" :min="0" :max="99999" :precision="2" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
          </el-table>
          <el-button v-if="form.ShoulderFreightType === 1" type="primary" :icon="Plus" @click="addPingYouDetail" style="margin-top: 12px;">为指定地区城市设置运费</el-button>
        </div>

        <!-- 京东速配运费设置 -->
        <div v-if="form.TransportFormTypeList.includes(4)" class="freight-setting">
          <el-divider content-position="left">京东速配运费设置</el-divider>
          <el-table :data="jdSendDetailList" border>
            <el-table-column label="运送到" min-width="300">
              <template #default="{ row, $index }">
                <div v-if="row.AreaIds.length === 0">全国默认地区</div>
                <div style="margin:12px 0;" v-else>
                  <el-text type="info">指定地区</el-text>
                  <el-button type="primary" plain size="small" style="margin-left: 8px;" @click="handleEditArea('jdsend', $index)">编辑</el-button>
                  <el-button type="danger" plain size="small" :icon="Delete" @click="removeJDSendDetail($index)">删除</el-button>
                  <div style="margin-top: 4px;">{{ row.AreaNames }}</div>
                </div>
              </template>
            </el-table-column>
            <el-table-column label="首件" width="120">
              <template #default="{ row }">
                <el-input-number v-model="row.FirstNumber" :min="1" :max="999" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
            <el-table-column label="运费(元)默认0" width="150">
              <template #default="{ row }">
                <el-input-number v-model="row.FirstAmount" :min="0" :max="99999" :precision="2" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
            <el-table-column label="续件" width="120">
              <template #default="{ row }">
                <el-input-number v-model="row.NextNumber" :min="1" :max="999" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
            <el-table-column label="续费(元)默认0" width="150">
              <template #default="{ row }">
                <el-input-number v-model="row.NextAmount" :min="0" :max="99999" :precision="2" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
            <el-table-column label="满XX包邮(元)(选填)" width="150">
              <template #default="{ row }">
                <el-input-number v-model="row.SatisfyPinkage" :min="0" :max="99999" :precision="2" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
          </el-table>
          <el-button v-if="form.ShoulderFreightType === 1" type="primary" :icon="Plus" @click="addJDSendDetail" style="margin-top: 12px;">为指定地区城市设置运费</el-button>
        </div>

        <!-- 京东自营运费设置 -->
        <div v-if="form.TransportFormTypeList.includes(5)" class="freight-setting">
          <el-divider content-position="left">京东自营运费设置</el-divider>
          <el-table :data="jdProductDetailList" border>
            <el-table-column label="运送到" min-width="300">
              <template #default="{ row, $index }">
                <div v-if="row.AreaIds.length === 0">全国默认地区</div>
                <div style="margin:12px 0;" v-else>
                  <el-text type="info">指定地区</el-text>
                  <el-button type="primary" plain size="small" style="margin-left: 8px;" @click="handleEditArea('jdproduct', $index)">编辑</el-button>
                  <el-button type="danger" plain size="small" :icon="Delete" @click="removeJDProductDetail($index)">删除</el-button>
                  <div style="margin-top: 4px;">{{ row.AreaNames }}</div>
                </div>
              </template>
            </el-table-column>
            <el-table-column label="首件" width="120">
              <template #default="{ row }">
                <el-input-number v-model="row.FirstNumber" :min="1" :max="999" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
            <el-table-column label="运费(元)默认0" width="150">
              <template #default="{ row }">
                <el-input-number v-model="row.FirstAmount" :min="0" :max="99999" :precision="2" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
            <el-table-column label="续件" width="120">
              <template #default="{ row }">
                <el-input-number v-model="row.NextNumber" :min="1" :max="999" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
            <el-table-column label="续费(元)默认0" width="150">
              <template #default="{ row }">
                <el-input-number v-model="row.NextAmount" :min="0" :max="99999" :precision="2" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
            <el-table-column label="满XX包邮(元)(选填)" width="150">
              <template #default="{ row }">
                <el-input-number v-model="row.SatisfyPinkage" :min="0" :max="99999" :precision="2" controls-position="right" style="width: 100%;" />
              </template>
            </el-table-column>
          </el-table>
          <el-button v-if="form.ShoulderFreightType === 1" type="primary" :icon="Plus" @click="addJDProductDetail" style="margin-top: 12px;">为指定地区城市设置运费</el-button>
        </div>

        <el-form-item style="margin-top: 24px;">
          <el-button type="primary" :loading="loading" @click="handleSubmit">提交</el-button>
          <el-button @click="handleCancel">取消</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <!-- 配送区域选择弹框 -->
    <AreaSelectDialog v-model="areaDialogVisible" :initial-area-ids="initialAreaIds" @confirm="handleAreaConfirm" />
</template>

<script setup lang="ts">

import { ref, reactive, computed, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Plus, Delete } from '@element-plus/icons-vue'
import * as API from '../api'
import type { DeliverTemplateForm, DeliverTemplateDetail, Province, City, District } from '../etypes'
import store from '@/store'
import { RegionGetProvincesAPI } from '@/api/general'
import checkPermission from '@/utils/permission'
import AreaSelectDialog from '../components/AreaSelectDialog.vue'
const router = useRouter()
const route = useRoute()

const formRef = ref()
const loading = ref(false)

// 配送区域选择弹框
const areaDialogVisible = ref(false)
const initialAreaIds = ref<{shen: number, shi: number[], xian?: number[]}>({shen: 0, shi: []})
const currentEditType = ref<'express' | 'ems' | 'pingyou' | 'jdsend' | 'jdproduct'>('express')
const currentEditIndex = ref(0)

const showJDSend = computed(() => {
  return store.getters.groupId === 0 && checkPermission('IsJDSendDeliverTemplate')
})
const isPCL = computed(() => route.query.ispcl === '1')

const showJDProduct = computed(() => {
  return store.getters.groupId === 0 && isPCL.value
})

// 是否为 PCL 模式

const form = reactive<DeliverTemplateForm>({
  ID: 0,
  Name: '',
  ProvinceID: undefined,
  CityID: undefined,
  DistrictID: undefined,
  SendTime: 0,
  DeliverTemplateType: 0,
  ShoulderFreightType: 1,
  SatisfyPinkageType: 1,
  Status: 1,
  MallID: isPCL.value ? 0 : store.getters.mallId,
  ShopID: store.getters.shopId || 0,
  GroupID: store.getters.groupId,
  TierType: isPCL.value ? 2 : 1, // PCL=公共(2), 标准=自有(1)
  TransportFormTypeList: [],
  DetailList: []
})

const formRules = {
  Name: [{ required: true, message: '请输入运费模板名称', trigger: 'blur' }],
  ShoulderFreightType: [{ required: true, message: '请选择是否包邮', trigger: 'change' }]
}

// 省市区列表
const provinceList = ref<Province[]>([])
const cityList = ref<City[]>([])
const districtList = ref<District[]>([])

// 各运送方式的运费详情列表
const expressDetailList = ref<DeliverTemplateDetail[]>([
  {
    ID: 0,
    DeliverTemplateID: 0,
    AreaIds: [],
    AreaNames: '',
    TransportFormType: 1,
    FirstNumber: 1,
    FirstAmount: 0,
    NextNumber: 1,
    NextAmount: 0,
    SatisfyPinkage: undefined
  }
])
const emsDetailList = ref<DeliverTemplateDetail[]>([
  {
    ID: 0,
    DeliverTemplateID: 0,
    AreaIds: [],
    AreaNames: '',
    TransportFormType: 2,
    FirstNumber: 1,
    FirstAmount: 0,
    NextNumber: 1,
    NextAmount: 0,
    SatisfyPinkage: undefined
  }
])
const pingYouDetailList = ref<DeliverTemplateDetail[]>([
  {
    ID: 0,
    DeliverTemplateID: 0,
    AreaIds: [],
    AreaNames: '',
    TransportFormType: 3,
    FirstNumber: 1,
    FirstAmount: 0,
    NextNumber: 1,
    NextAmount: 0,
    SatisfyPinkage: undefined
  }
])
const jdSendDetailList = ref<DeliverTemplateDetail[]>([
  {
    ID: 0,
    DeliverTemplateID: 0,
    AreaIds: [],
    AreaNames: '',
    TransportFormType: 4,
    FirstNumber: 1,
    FirstAmount: 0,
    NextNumber: 1,
    NextAmount: 0,
    SatisfyPinkage: undefined
  }
])
const jdProductDetailList = ref<DeliverTemplateDetail[]>([
  {
    ID: 0,
    DeliverTemplateID: 0,
    AreaIds: [],
    AreaNames: '',
    TransportFormType: 5,
    FirstNumber: 1,
    FirstAmount: 0,
    NextNumber: 1,
    NextAmount: 0,
    SatisfyPinkage: undefined
  }
])

// 获取省列表
const getProvinceList = async () => {
  try {
    const res: any = await RegionGetProvincesAPI({depth:1,parentID:'-1'})
    if (res.Code === 1) {
      provinceList.value = res.Data?.Shens || []
    } else {
      ElMessage.error(res.Message || '获取省份列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取省份列表失败')
  }
}

// 省份改变
const handleProvinceChange = async (provinceID: number, type?: string) => {
  if (type !== 'api') {
    form.CityID = undefined
    form.DistrictID = undefined
    cityList.value = []
    districtList.value = []
  }
  
  if (provinceID) {
    try {
      const res: any = await RegionGetProvincesAPI({depth:2,parentID:provinceID})
      if (res.Code === 1) {
        cityList.value = res.Data?.Shens || []
      } else {
        ElMessage.error(res.Message || '获取城市列表失败')
      }
    } catch (error: any) {
      ElMessage.error(error?.message || '获取城市列表失败')
    }
  }
}

// 城市改变
const handleCityChange = async (cityID: number, type?: string) => {
  if (type !== 'api') {
    form.DistrictID = undefined
    districtList.value = []
  }
  
  if (cityID) {
    try {
      const res: any = await RegionGetProvincesAPI({depth:3,parentID:cityID})
      if (res.Code === 1) {
        districtList.value = res.Data?.Qus || []
      } else {
        ElMessage.error(res.Message || '获取区县列表失败')
      }
    } catch (error: any) {
      ElMessage.error(error?.message || '获取区县列表失败')
    }
  }
}

// 是否包邮改变
const handleShippingChange = () => {
  if (form.ShoulderFreightType === 2) {
    // 卖家包邮，保留全国默认运费设置
    expressDetailList.value = [expressDetailList.value[0]]
    emsDetailList.value = [emsDetailList.value[0]]
    pingYouDetailList.value = [pingYouDetailList.value[0]]
    jdSendDetailList.value = [jdSendDetailList.value[0]]
    jdProductDetailList.value = [jdProductDetailList.value[0]]
  }
}

// 运送方式改变
const handleTransportFormTypeChange = (value: number[]) => {
  // 快递 (value: 1)
  if (value.includes(1)) {
    if (expressDetailList.value.length === 0) {
      expressDetailList.value.push({
        ID: 0,
        DeliverTemplateID: 0,
        AreaIds: [],
        AreaNames: '',
        TransportFormType: 1,
        FirstNumber: 1,
        FirstAmount: 0,
        NextNumber: 1,
        NextAmount: 0,
        SatisfyPinkage: undefined
      })
    }
  } else {
    expressDetailList.value = []
  }

  // EMS (value: 2)
  if (value.includes(2)) {
    if (emsDetailList.value.length === 0) {
      emsDetailList.value.push({
        ID: 0,
        DeliverTemplateID: 0,
        AreaIds: [],
        AreaNames: '',
        TransportFormType: 2,
        FirstNumber: 1,
        FirstAmount: 0,
        NextNumber: 1,
        NextAmount: 0,
        SatisfyPinkage: undefined
      })
    }
  } else {
    emsDetailList.value = []
  }

  // 平邮 (value: 3)
  if (value.includes(3)) {
    if (pingYouDetailList.value.length === 0) {
      pingYouDetailList.value.push({
        ID: 0,
        DeliverTemplateID: 0,
        AreaIds: [],
        AreaNames: '',
        TransportFormType: 3,
        FirstNumber: 1,
        FirstAmount: 0,
        NextNumber: 1,
        NextAmount: 0,
        SatisfyPinkage: undefined
      })
    }
  } else {
    pingYouDetailList.value = []
  }

  // 京东速配 (value: 4)
  if (value.includes(4)) {
    if (jdSendDetailList.value.length === 0) {
      jdSendDetailList.value.push({
        ID: 0,
        DeliverTemplateID: 0,
        AreaIds: [],
        AreaNames: '',
        TransportFormType: 4,
        FirstNumber: 0,
        FirstAmount: 0,
        NextNumber: 0,
        NextAmount: 0,
        SatisfyPinkage: undefined
      })
    }
  } else {
    jdSendDetailList.value = []
  }

  // 京东自营 (value: 5)
  if (value.includes(5)) {
    if (jdProductDetailList.value.length === 0) {
      jdProductDetailList.value.push({
        ID: 0,
        DeliverTemplateID: 0,
        AreaIds: [],
        AreaNames: '',
        TransportFormType: 5,
        FirstNumber: 0,
        FirstAmount: 0,
        NextNumber: 0,
        NextAmount: 0,
        SatisfyPinkage: undefined
      })
    }
  } else {
    jdProductDetailList.value = []
  }
}

// 添加快递运费详情
const addExpressDetail = () => {
  currentEditType.value = 'express'
  currentEditIndex.value = expressDetailList.value.length
  initialAreaIds.value = {shen: 0, shi: []}
  areaDialogVisible.value = true
}

// 删除快递运费详情
const removeExpressDetail = (index: number) => {
  expressDetailList.value.splice(index, 1)
}

// 添加EMS运费详情
const addEMSDetail = () => {
  currentEditType.value = 'ems'
  currentEditIndex.value = emsDetailList.value.length
  initialAreaIds.value = {shen: 0, shi: []}
  areaDialogVisible.value = true
}

// 删除EMS运费详情
const removeEMSDetail = (index: number) => {
  emsDetailList.value.splice(index, 1)
}

// 添加平邮运费详情
const addPingYouDetail = () => {
  currentEditType.value = 'pingyou'
  currentEditIndex.value = pingYouDetailList.value.length
  initialAreaIds.value = {shen: 0, shi: []}
  areaDialogVisible.value = true
}

// 删除平邮运费详情
const removePingYouDetail = (index: number) => {
  pingYouDetailList.value.splice(index, 1)
}

// 添加京东速配运费详情
const addJDSendDetail = () => {
  currentEditType.value = 'jdsend'
  currentEditIndex.value = jdSendDetailList.value.length
  initialAreaIds.value = {shen: 0, shi: []}
  areaDialogVisible.value = true
}

// 删除京东速配运费详情
const removeJDSendDetail = (index: number) => {
  jdSendDetailList.value.splice(index, 1)
}

// 添加京东自营运费详情
const addJDProductDetail = () => {
  currentEditType.value = 'jdproduct'
  currentEditIndex.value = jdProductDetailList.value.length
  initialAreaIds.value = {shen: 0, shi: []}
  areaDialogVisible.value = true
}

// 删除京东自营运费详情
const removeJDProductDetail = (index: number) => {
  jdProductDetailList.value.splice(index, 1)
}

// 编辑配送区域
const handleEditArea = (type: 'express' | 'ems' | 'pingyou' | 'jdsend' | 'jdproduct', index: number) => {
  currentEditType.value = type
  currentEditIndex.value = index

  // 获取当前编辑的区域ID列表
  let currentAreaIds: number[] = []
  let currentCityIds: number[] = []
  let currentDistrictIds: number[] = []

  switch (type) {
    case 'express':
      currentAreaIds = expressDetailList.value[index]?.AreaIds || []
      currentCityIds = expressDetailList.value[index]?.CityIds || []
      currentDistrictIds = expressDetailList.value[index]?.DistrictIds || []
      break
    case 'ems':
      currentAreaIds = emsDetailList.value[index]?.AreaIds || []
      currentCityIds = emsDetailList.value[index]?.CityIds || []
      currentDistrictIds = emsDetailList.value[index]?.DistrictIds || []
      break
    case 'pingyou':
      currentAreaIds = pingYouDetailList.value[index]?.AreaIds || []
      currentCityIds = pingYouDetailList.value[index]?.CityIds || []
      currentDistrictIds = pingYouDetailList.value[index]?.DistrictIds || []
      break
    case 'jdsend':
      currentAreaIds = jdSendDetailList.value[index]?.AreaIds || []
      currentCityIds = jdSendDetailList.value[index]?.CityIds || []
      currentDistrictIds = jdSendDetailList.value[index]?.DistrictIds || []
      break
    case 'jdproduct':
      currentAreaIds = jdProductDetailList.value[index]?.AreaIds || []
      currentCityIds = jdProductDetailList.value[index]?.CityIds || []
      currentDistrictIds = jdProductDetailList.value[index]?.DistrictIds || []
      break
  }

  // 将AreaIds转换为 {shen: number, shi: number[], xian?: number[]} 格式
  if (currentAreaIds.length > 0) {
    const provinceId = currentAreaIds[0]

    // 使用保存的城市ID和区县ID
    initialAreaIds.value = {
      shen: provinceId,
      shi: currentCityIds,
      xian: currentDistrictIds
    }
  } else {
    initialAreaIds.value = {shen: 0, shi: []}
  }

  areaDialogVisible.value = true
}

// 配送区域确认
const handleAreaConfirm = (areaIds: number[], areaNames: string) => {
  // 将选中的区域ID数组转换为保存格式：[省份ID, 城市ID1, 城市ID2, ...]
  const savedAreaIds = [initialAreaIds.value.shen, ...areaIds]

  // 解析城市ID和区县ID
  // 根据 AreaNames 中是否包含 "-" 来判断是城市还是区县
  const areaNameList = areaNames.split(',')
  const cityIds: number[] = []
  const districtIds: number[] = []

  areaNameList.forEach((name, index) => {
    if (name.includes('-')) {
      // 格式为 "城市-区县"，说明是区县
      districtIds.push(areaIds[index])
    } else {
      // 纯城市名称，说明是城市
      cityIds.push(areaIds[index])
    }
  })

  const createDetail = (transportFormType: number) => ({
    ID: 0,
    DeliverTemplateID: 0,
    AreaIds: savedAreaIds,
    AreaNames: areaNames,
    CityIds: cityIds,
    DistrictIds: districtIds,
    TransportFormType: transportFormType,
    FirstNumber: 1,
    FirstAmount: 0,
    NextNumber: 1,
    NextAmount: 0,
    SatisfyPinkage: undefined
  })

  switch (currentEditType.value) {
    case 'express':
      if (currentEditIndex.value >= expressDetailList.value.length) {
        expressDetailList.value.push(createDetail(1))
      } else {
        expressDetailList.value[currentEditIndex.value].AreaIds = savedAreaIds
        expressDetailList.value[currentEditIndex.value].AreaNames = areaNames
        expressDetailList.value[currentEditIndex.value].CityIds = cityIds
        expressDetailList.value[currentEditIndex.value].DistrictIds = districtIds
      }
      break
    case 'ems':
      if (currentEditIndex.value >= emsDetailList.value.length) {
        emsDetailList.value.push(createDetail(2))
      } else {
        emsDetailList.value[currentEditIndex.value].AreaIds = savedAreaIds
        emsDetailList.value[currentEditIndex.value].AreaNames = areaNames
        emsDetailList.value[currentEditIndex.value].CityIds = cityIds
        emsDetailList.value[currentEditIndex.value].DistrictIds = districtIds
      }
      break
    case 'pingyou':
      if (currentEditIndex.value >= pingYouDetailList.value.length) {
        pingYouDetailList.value.push(createDetail(3))
      } else {
        pingYouDetailList.value[currentEditIndex.value].AreaIds = savedAreaIds
        pingYouDetailList.value[currentEditIndex.value].AreaNames = areaNames
        pingYouDetailList.value[currentEditIndex.value].CityIds = cityIds
        pingYouDetailList.value[currentEditIndex.value].DistrictIds = districtIds
      }
      break
    case 'jdsend':
      if (currentEditIndex.value >= jdSendDetailList.value.length) {
        jdSendDetailList.value.push(createDetail(4))
      } else {
        jdSendDetailList.value[currentEditIndex.value].AreaIds = savedAreaIds
        jdSendDetailList.value[currentEditIndex.value].AreaNames = areaNames
        jdSendDetailList.value[currentEditIndex.value].CityIds = cityIds
        jdSendDetailList.value[currentEditIndex.value].DistrictIds = districtIds
      }
      break
    case 'jdproduct':
      if (currentEditIndex.value >= jdProductDetailList.value.length) {
        jdProductDetailList.value.push(createDetail(5))
      } else {
        jdProductDetailList.value[currentEditIndex.value].AreaIds = savedAreaIds
        jdProductDetailList.value[currentEditIndex.value].AreaNames = areaNames
        jdProductDetailList.value[currentEditIndex.value].CityIds = cityIds
        jdProductDetailList.value[currentEditIndex.value].DistrictIds = districtIds
      }
      break
  }
}

// 提交
const handleSubmit = async () => {
  if (!formRef.value) return
  
  try {
    await formRef.value.validate()
    
    // 合并所有运费详情
    form.DetailList = [
      ...expressDetailList.value,
      ...emsDetailList.value,
      ...pingYouDetailList.value,
      ...jdSendDetailList.value,
      ...jdProductDetailList.value
    ]
    
    loading.value = true
    // 根据是否为 PCL 模式选择不同的保存 API
    const res: any = isPCL.value
      ? await API.DeliverTemplateSaveForPCLAPI(form)
      : await API.DeliverTemplateSaveAPI(form)
    if (res.Code === 1) {
      ElMessage.success('保存成功')
      router.go(-1)
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error: any) {
    if (error !== false) {
      ElMessage.error(error.message || '保存失败')
    }
  } finally {
    loading.value = false
  }
}

// 取消
const handleCancel = () => {
  router.go(-1)
}

onMounted(() => {
  getProvinceList()
})
</script>

<style scoped>
.app-container {
  padding: 20px;
}

.freight-setting {
  margin-top: 24px;
  padding: 16px;
  background-color: #f5f7fa;
  border-radius: 4px;
}
</style>
