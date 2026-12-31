<template>
  <el-card  >
    <h3>运费模板管理</h3>
    <el-divider />
    <el-form ref="formRef" :model="searchForm" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="运费模板名称" prop="Name">
            <el-input v-model="searchForm.Name" placeholder="请输入运费模板名称" clearable style="width: 400px" />
          </el-form-item>
        </el-col>
        <el-col :span="16">
          <el-form-item label="宝贝地址" prop="ProvinceID">
            <el-select v-model="searchForm.ProvinceID" placeholder="请选择省" clearable filterable
              @change="handleProvinceChange" style="width: 130px">
              <el-option v-for="province in provinceList" :key="province.ID" :label="province.Name"
                :value="province.ID" />
            </el-select>
            <el-select v-if="searchForm.ProvinceID" v-model="searchForm.CityID" placeholder="请选择市" clearable filterable
              @change="handleCityChange" style="width: 130px; margin-left: 8px">
              <el-option v-for="city in cityList" :key="city.ID" :label="city.Name" :value="city.ID" />
            </el-select>
            <el-select v-if="searchForm.CityID" v-model="searchForm.DistrictID" placeholder="请选择区" clearable filterable
              style="width: 130px; margin-left: 8px">
              <el-option v-for="district in districtList" :key="district.ID" :label="district.Name"
                :value="district.ID" />
            </el-select>
          </el-form-item>
        </el-col>
        
        <el-col :span="8">
          <el-form-item label="是否包邮" prop="BaoYou">
            <el-select v-model="searchForm.BaoYou" placeholder="请选择" clearable style="width: 400px">
              <el-option label="请选择" :value="0" />
              <el-option label="自定义运费" :value="1" />
              <el-option label="卖家承担运费" :value="2" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="运费模板状态" prop="Status">
            <el-select v-model="searchForm.Status" placeholder="请选择" clearable style="width: 400px">
              <el-option label="请选择" :value="-99" />
              <el-option label="正常" :value="1" />
              <el-option label="冻结" :value="0" />
              <el-option label="删除" :value="-1" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="关键字" prop="KeyWords">
            <el-input v-model="searchForm.KeyWords" placeholder="请输入模板名称、宝贝地址" clearable style="width: 400px" />
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain icon="RefreshLeft" type="primary" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider></el-divider>
      <el-form-item label-width="0">
        <template v-if="store.getters.groupId === 0 && !isPCL">
          <el-button type="primary" :icon="Setting" @click="handlePickUpPreTimeConfig">提货时间配置</el-button>
          <el-button type="primary" :icon="Setting" @click="handlePickUpConfig">自提点配置</el-button>
        </template>
        <template v-if="canEdit">
          <el-button type="primary" :icon="Plus" @click="handleAdd">新增</el-button>
        </template>
        <el-button type="primary" :icon="Refresh" @click="handleRefresh">刷新</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table v-loading="loading" :data="tableData" border stripe style="width: 100%">
          <el-table-column type="expand" label="详情" width="60">
            <template #default="{ row }">
              <div style="padding: 20px;">
                <div style="margin-bottom: 10px;">
                  <strong>宝贝地址：</strong>{{ row.Province }} {{ row.City }} {{ row.District }}
                </div>
                <div style="margin-bottom: 10px;">
                  <strong>计价方式：</strong>{{ getDeliverTemplateTypeText(row.DeliverTemplateType) }}
                </div>
                <div style="margin-bottom: 15px;">
                  <strong>发货时间：</strong>{{ getSendTimeText(row.SendTime) }}
                </div>

                <!-- 卖家包邮 -->
                <template v-if="row.ShoulderFreightType === 2">
                  <el-table :data="[{ transport: row.TransportFormTypeList }]" border style="width: 100%">
                    <el-table-column label="运送方式" align="center" width="120">
                      <template #default>卖家包邮</template>
                    </el-table-column>
                    <el-table-column label="快递" align="center">
                      <template #default="{ transport }">
                        {{ transport.includes(1) ? '支持' : '不支持' }}
                      </template>
                    </el-table-column>
                    <el-table-column label="EMS" align="center">
                      <template #default="{ transport }">
                        {{ transport.includes(2) ? '支持' : '不支持' }}
                      </template>
                    </el-table-column>
                    <el-table-column label="平邮" align="center">
                      <template #default="{ transport }">
                        {{ transport.includes(3) ? '支持' : '不支持' }}
                      </template>
                    </el-table-column>
                    <el-table-column label="京东速配" align="center">
                      <template #default="{ transport }">
                        {{ transport.includes(4) ? '支持' : '不支持' }}
                      </template>
                    </el-table-column>
                    <el-table-column label="京东自营" align="center">
                      <template #default="{ transport }">
                        {{ transport.includes(5) ? '支持' : '不支持' }}
                      </template>
                    </el-table-column>
                  </el-table>
                </template>

                <!-- 自定义运费 -->
                <template v-else>
                  <el-table :data="getTransportDetails(row)" border style="width: 100%">
                    <el-table-column label="运送方式" prop="transportName" align="center" width="100" />
                    <el-table-column label="运送到" prop="areaName" align="center" />
                    <el-table-column :label="row.DeliverTemplateType === 1 ? '首重(kg)' : '首件(个)'" prop="firstNumber" align="center" width="100" />
                    <el-table-column label="运费(元)" prop="firstAmount" align="center" width="100" />
                    <el-table-column :label="row.DeliverTemplateType === 1 ? '续重(kg)' : '续件(个)'" prop="nextNumber" align="center" width="100" />
                    <el-table-column label="运费(元)" prop="nextAmount" align="center" width="100" />
                    <el-table-column label="满XX元包邮(元)" prop="satisfyPinkage" align="center" width="150">
                      <template #default="{ row: detail }">
                        {{ detail.satisfyPinkage || '--' }}
                      </template>
                    </el-table-column>
                  </el-table>
                </template>
              </div>
            </template>
          </el-table-column>
          <el-table-column prop="Name" label="运费模板名称" min-width="200">
            <template #default="{ row }">
              {{ row.Name }}
              <el-tag v-if="row.Status !== 1" type="danger" style="margin-left: 8px">{{ getStatusText(row.Status)
                }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="CreateTime" label="创建时间" width="180" />
          <el-table-column label="操作" width="110" fixed="right">
            <template #default="{ row }">
              <el-space wrap style="padding: 10px">
                <el-button v-if="canEdit" icon="Edit" plain type="primary" size="small"
                  @click="handleEdit(row)">编辑</el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
        <el-pagination
          v-model:current-page="searchForm.PageIndex"
          v-model:page-size="searchForm.PageSize"
          :page-sizes="[10, 20, 50, 100]"
          layout="total, sizes, prev, pager, next, jumper"
          :total="total"
          style="margin-top: 16px; justify-content: flex-end"
          @size-change="handleSearch"
          @current-change="getDeliverTemplateList"
        />
      </el-form-item>
    </el-form>
  </el-card>

  <!-- 自提点配置弹窗 -->
  <PickUpConfigDia v-model:show="pickUpDialogVisible" :shopId="shopId" :provinceList="provinceList" />

  <!-- 提货时段配置弹窗 -->
  <PickUpPreTimeDia v-model:show="pickUpTimeDialogVisible" :shopId="shopId" />
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted, onActivated } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Search, Refresh, RefreshLeft, Plus, Setting } from '@element-plus/icons-vue'
import * as API from '../api'
import type { SearchForm, DeliverTemplateItem, Province, City, District } from '../etypes'
import store from '@/store'
import checkPermission from '@/utils/permission'
import { RegionGetProvincesAPI } from '@/api/general'
import PickUpConfigDia from '../components/PickUpConfigDia.vue'
import PickUpPreTimeDia from '../components/PickUpPreTimeDia.vue'
const router = useRouter()
const route = useRoute()
const formRef = ref()
const isPCL = ref(route.query.ispcl === '1')
const shopId = ref(route.query.ispcl === '1' ? 7777777 : store.getters.shopId)
// 权限检查
const canEdit = computed(() => {
  if (store.getters.groupId > 0) {
    return checkPermission('GroupFreight')
  } else if (isPCL.value) {
    return checkPermission('PCL_DeliverTemplateEdit')
  } else {
    return checkPermission('DeliverTemplateEdit')
  }
})

// 搜索表单
const searchForm = reactive<SearchForm>({
  Name: '',
  ProvinceID: undefined,
  CityID: undefined,
  DistrictID: undefined,
  SendTime: undefined,
  BaoYou: 0,
  Status: -99,
  KeyWords: '',
  MallID: store.getters.mallId,
  ShopID: isPCL.value ? 7777777 : store.getters.shopId,
  GroupID: store.getters.groupId,
  PageIndex: 1,
  PageSize: 20,
  TierType: isPCL.value ? 2 : 1//1self.商场自己 2，public公共商品层 3group 集团公共层
})

// 省市区列表
const provinceList = ref<Province[]>([])
const cityList = ref<City[]>([])
const districtList = ref<District[]>([])

// 表格数据
const loading = ref(false)
const tableData = ref<DeliverTemplateItem[]>([])
const total = ref(0)

// 自提点配置
const pickUpDialogVisible = ref(false)

// 提货时段配置
const pickUpTimeDialogVisible = ref(false)

// 获取省列表
const getProvinceList = async () => {
  try {
    const res: any = await RegionGetProvincesAPI({ depth: 1, parentID: '-1' })
    if (res.Code === 1) {
      provinceList.value = res.Data?.Shens || []
    }
  } catch (error) {
    console.error('获取省份列表失败', error)
  }
}

// 省份改变
const handleProvinceChange = async (provinceID: number, type?: string) => {
  if (type !== 'api') {
    searchForm.CityID = undefined
    searchForm.DistrictID = undefined
    cityList.value = []
    districtList.value = []
  }

  if (provinceID) {
    try {
      const res: any = await RegionGetProvincesAPI({ depth: 2, parentID: provinceID })
      if (res.Code === 1) {
        cityList.value = res.Data?.Shens || []
      }
    } catch (error) {
      console.error('获取城市列表失败', error)
    }
  }
}

// 城市改变
const handleCityChange = async (cityID: number, type?: string) => {
  if (type !== 'api') {
    searchForm.DistrictID = undefined
    districtList.value = []
  }

  if (cityID) {
    try {
      const res: any = await RegionGetProvincesAPI({ depth: 3, parentID: cityID })
      if (res.Code === 1) {
        districtList.value = res.Data?.Qus || []
      }
    } catch (error) {
      console.error('获取区县列表失败', error)
    }
  }
}

// 获取运费模板列表
const getDeliverTemplateList = async () => {
  loading.value = true
  try {
    let res: any
    if (isPCL.value) {
      res = await API.DeliverTemplateGetListPCLAPI(searchForm)
    } else {
      res = await API.DeliverTemplateGetListAPI(searchForm)
    }

    if (res.Code === 1) {
      tableData.value = res.Data?.DeliverTemplates || []
      total.value = res.Data?.Count || 0
    } else {
      ElMessage.error(res.Message || '获取运费模板列表失败')
    }
  } catch (error) {
    ElMessage.error('获取运费模板列表失败')
  } finally {
    loading.value = false
  }
}

// 搜索
const handleSearch = () => {
  searchForm.PageIndex = 1
  getDeliverTemplateList()
}

// 重置
const handleReset = () => {
  formRef.value?.resetFields()
  cityList.value = []
  districtList.value = []
  handleSearch()
}

// 刷新
const handleRefresh = () => {
  getDeliverTemplateList()
}

// 新增
const handleAdd = () => {
  // let addUrl = `./Add`
  // if (store.getters.groupId > 0) {
  //   addUrl = `./GroupAdd?mgroupId=${store.getters.groupId}`
  // } else if (store.getters.mallConfig?.IsPCL === 1) {
  //   addUrl = `./PCLAdd`
  // }
  router.push({
    name: 'DeliverTemplate-Update',
    query: {
      mgroupId: store.getters.groupId,
      ispcl: isPCL.value ? '1' : '',
      mallID: store.getters.mallId,
      shopID: store.getters.shopId,
    },
  })
}



// 编辑
const handleEdit = (row: DeliverTemplateItem) => {
  // let editUrl = `./Update?id=${row.ID}&shopID=${row.ShopID}`
  // if (store.getters.groupId > 0) {
  //   editUrl = `./UpdateForGroup?id=${row.ID}&mgroupId=${row.GroupID}`
  // } else if (store.getters.mallConfig?.IsPCL === 1) {
  //   editUrl = `./PCLUpdate?id=${row.ID}`
  // }
  router.push({
    name: 'DeliverTemplate-Update',
    query: {
      id: row.ID,
      mallID: row.MallID || store.getters.mallId,
      shopID: row.ShopID,
      mgroupId: row.GroupID,
      ispcl: isPCL.value ? '1' : '',
      isGroup: row.GroupID > 0,
    },
  })
}

// 获取计价方式文本
const getDeliverTemplateTypeText = (type: number): string => {
  switch (type) {
    case 0:
      return '按件'
    case 1:
      return '按重量(公斤)'
    default:
      return '按件'
  }
}

// 获取状态文本
const getStatusText = (status: number): string => {
  switch (status) {
    case 1:
      return '正常'
    case 0:
      return '冻结'
    case -1:
      return '删除'
    default:
      return ''
  }
}

// 获取发货时间文本
const getSendTimeText = (sendTime: number): string => {
  switch (sendTime) {
    case 3:
      return '4小时'
    case 4:
      return '8小时'
    case 5:
      return '1天'
    case 6:
      return '3天'
    case 7:
      return '12天'
    case 8:
      return '15天'
    default:
      return ''
  }
}

// 获取运送方式名称
const getTransportName = (type: number): string => {
  switch (type) {
    case 1:
      return '快递'
    case 2:
      return 'EMS'
    case 3:
      return '平邮'
    case 4:
      return '京东速配'
    case 5:
      return '京东自营'
    default:
      return ''
  }
}

// 获取运输详情数据
const getTransportDetails = (row: DeliverTemplateItem) => {
  const details: any[] = []

  if (!row.DetailList || row.DetailList.length === 0) {
    return details
  }

  const transportTypes = [1, 2, 3, 4, 5] // 快递、EMS、平邮、京东速配、京东自营

  transportTypes.forEach(type => {
    if (row.TransportFormTypeList?.includes(type)) {
      // 找出全国配置 (AreaIds 为空)
      const nationalDetail = row.DetailList.find(
        (d: DeliverTemplateDetail) =>
          d.TransportFormType === type &&
          (!d.AreaIds || d.AreaIds.length === 0)
      )

      // 找出其他地区配置 (AreaIds 不为空)
      const otherDetails = row.DetailList.filter(
        (d: DeliverTemplateDetail) =>
          d.TransportFormType === type &&
          d.AreaIds && d.AreaIds.length > 0
      )

      // 添加全国配置
      if (nationalDetail) {
        details.push({
          transportName: getTransportName(type),
          areaName: '全国',
          firstNumber: nationalDetail.FirstNumber,
          firstAmount: nationalDetail.FirstAmount,
          nextNumber: nationalDetail.NextNumber,
          nextAmount: nationalDetail.NextAmount,
          satisfyPinkage: nationalDetail.SatisfyPinkage
        })
      }

      // 添加其他地区配置
      otherDetails.forEach(detail => {
        details.push({
          transportName: '',
          areaName: detail.AreaNames,
          firstNumber: detail.FirstNumber,
          firstAmount: detail.FirstAmount,
          nextNumber: detail.NextNumber,
          nextAmount: detail.NextAmount,
          satisfyPinkage: detail.SatisfyPinkage
        })
      })
    }
  })

  return details
}

// 自提点配置
const handlePickUpConfig = () => {
  pickUpDialogVisible.value = true
}

// 提货时段配置
const handlePickUpPreTimeConfig = () => {
  pickUpTimeDialogVisible.value = true
}

onMounted(() => {
  getProvinceList()
  getDeliverTemplateList()
})

onActivated(() => {
  getDeliverTemplateList()
})
</script>

<style scoped lang="scss"></style>
