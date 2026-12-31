<template>
  <el-dialog
    v-model="dialogVisible"
    title="选择配送区域"
    width="800px"
    :close-on-click-modal="false"
    @close="handleClose"
  >
    <div class="area-select-container">
      <el-row>
        <el-col :span="12">
          <el-form label-width="80px">
            <el-form-item label="选择省份">
              <el-select v-model="selectedProvinceId" placeholder="请选择省份" @change="handleProvinceChange" style="width: 100%">
                <el-option v-for="province in provinceList" :key="province.ID" :label="province.Name" :value="province.ID" />
              </el-select>
            </el-form-item>
          </el-form>
        </el-col>
      </el-row>
      
      <div v-if="selectedProvinceId" class="city-list">
        <div class="city-item" style="margin-bottom: 12px;">
          <el-checkbox 
            v-model="selectAllCities" 
            @change="handleSelectAll"
          >
            全选城市
          </el-checkbox>
        </div>
        <div v-for="city in cityList" :key="city.ID" class="city-block">
          <el-checkbox 
            v-model="selectedCityIds" 
            :label="city.ID"
            @change="handleCityChange"
          >
            {{ city.Name }}
          </el-checkbox>
          
          <!-- 区县选择（只有选中城市时才显示） -->
          <div v-if="selectedCityIds.includes(city.ID)" class="district-list">
            <div class="district-item">
              <el-checkbox 
                :model-value="isCityAllSelected(city.ID)"
                @change="(val: boolean) => handleSelectAllDistricts(city.ID, val)"
              >
                全选区县
              </el-checkbox>
            </div>
            <!-- 区县数量提示 -->
            <div v-if="getDistrictsByCity(city.ID).length === 0" style="color: #999; font-size: 12px; padding: 8px 0;">
              正在加载区县数据...
            </div>
            <el-checkbox-group 
              :model-value="selectedDistrictIds.get(city.ID) || []" 
              @update:model-value="(val: number[]) => selectedDistrictIds.set(city.ID, val)"
            >
              <div v-for="district in getDistrictsByCity(city.ID)" :key="district.ID" class="district-item">
                <el-checkbox :label="district.ID">
                  {{ district.Name }}
                </el-checkbox>
              </div>
            </el-checkbox-group>
          </div>
        </div>
      </div>
    </div>
    
    <template #footer>
      <div class="dialog-footer">
        <el-button @click="handleClose">取消</el-button>
        <el-button type="primary" @click="handleConfirm">确定</el-button>
      </div>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, computed, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { RegionGetProvincesAPI } from '@/api/general'
import type { Province, City, District } from '../etypes'

interface Props {
  modelValue: boolean
  initialAreaIds?: {shen: number, shi: number[], xian?: number[]}
}

interface Emits {
  (e: 'update:modelValue', value: boolean): void
  (e: 'confirm', areaIds: number[], areaNames: string): void
}

const props = withDefaults(defineProps<Props>(), {
  initialAreaIds: () => ({shen: 0, shi: []})
})

const emit = defineEmits<Emits>()

const dialogVisible = computed({
  get: () => props.modelValue,
  set: (value: boolean) => emit('update:modelValue', value)
})

const provinceList = ref<Province[]>([])
const cityList = ref<City[]>([])
const cityDistrictsMap = ref<Map<number, District[]>>(new Map()) // key为城市ID，value为该城市下的区县列表
const selectedProvinceId = ref<number>()
const selectedCityIds = ref<number[]>([])
const selectedDistrictIds = ref<Map<number, number[]>>(new Map()) // key为城市ID，value为该城市下选中的区县ID数组
const selectAllCities = ref(false)

// 获取省份列表
const getProvinceList = async () => {
  try {
    const res: any = await RegionGetProvincesAPI({ depth: 1, parentID: '-1' })
    if (res.Code === 1) {
      provinceList.value = res.Data?.Shens || []
    } else {
      ElMessage.error(res.Message || '获取省份列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取省份列表失败')
  }
}

// 根据城市ID获取区县列表
const getDistrictList = async (cityId: number) => {
  try {
    const res: any = await RegionGetProvincesAPI({ depth: 3, parentID: cityId })
    console.log('获取区县数据, cityId:', cityId, '返回数据:', res)
    if (res.Code === 1) {
      const districts = res.Data?.Qus || res.Data?.Shens || []
      console.log('解析后的区县列表:', districts)
      // 将区县列表按城市ID存储
      cityDistrictsMap.value.set(cityId, districts)
      return districts
    } else {
      ElMessage.error(res.Message || '获取区县列表失败')
      return []
    }
  } catch (error: any) {
    console.error('获取区县列表失败:', error)
    ElMessage.error(error?.message || '获取区县列表失败')
    return []
  }
}

// 省份改变
const handleProvinceChange = async (provinceId: number) => {
  selectedCityIds.value = []
  selectedDistrictIds.value.clear()
  cityDistrictsMap.value.clear()
  selectAllCities.value = false
  
  if (provinceId) {
    try {
      const res: any = await RegionGetProvincesAPI({ depth: 2, parentID: provinceId })
      if (res.Code === 1) {
        cityList.value = res.Data?.Shens || []
        console.log('获取城市列表:', cityList.value)
      } else {
        ElMessage.error(res.Message || '获取城市列表失败')
      }
    } catch (error: any) {
      ElMessage.error(error?.message || '获取城市列表失败')
    }
  }
}

// 全选/取消全选城市
const handleSelectAll = async (checked: boolean) => {
  if (checked) {
    selectedCityIds.value = cityList.value.map(city => city.ID)
    // 为所有城市加载区县数据
    for (const city of cityList.value) {
      selectedDistrictIds.value.set(city.ID, [])
      await getDistrictList(city.ID)
    }
  } else {
    selectedCityIds.value = []
    selectedDistrictIds.value.clear()
  }
}

// 城市选择改变
const handleCityChange = async () => {
  selectAllCities.value = selectedCityIds.value.length === cityList.value.length
  
  console.log('城市选择改变，选中的城市:', selectedCityIds.value)
  
  // 为选中的城市加载区县数据
  for (const cityId of selectedCityIds.value) {
    if (!cityDistrictsMap.value.has(cityId)) {
      console.log('为城市加载区县数据, cityId:', cityId)
      selectedDistrictIds.value.set(cityId, [])
      await getDistrictList(cityId)
    } else {
      console.log('城市已加载区县数据, cityId:', cityId, '区县列表:', cityDistrictsMap.value.get(cityId))
      if (!selectedDistrictIds.value.has(cityId)) {
        selectedDistrictIds.value.set(cityId, [])
      }
    }
  }
  
  // 清理未选中城市的区县数据
  for (const [cityId] of selectedDistrictIds.value) {
    if (!selectedCityIds.value.includes(cityId)) {
      selectedDistrictIds.value.delete(cityId)
    }
  }
}

// 获取某个城市的所有区县
const getDistrictsByCity = (cityId: number): District[] => {
  const districts = cityDistrictsMap.value.get(cityId) || []
  console.log('获取区县, cityId:', cityId, '区县列表:', districts)
  return districts
}

// 全选/取消全选某个城市的区县
const handleSelectAllDistricts = (cityId: number, checked: boolean) => {
  const districts = getDistrictsByCity(cityId)
  console.log('全选区县, cityId:', cityId, 'checked:', checked, '区县列表:', districts)
  if (checked) {
    selectedDistrictIds.value.set(cityId, districts.map(d => d.ID))
  } else {
    selectedDistrictIds.value.set(cityId, [])
  }
}

// 判断某个城市是否全选
const isCityAllSelected = (cityId: number): boolean => {
  const districts = getDistrictsByCity(cityId)
  const selected = selectedDistrictIds.value.get(cityId) || []
  console.log('判断城市是否全选, cityId:', cityId, '区县总数:', districts.length, '已选数量:', selected.length)
  return districts.length > 0 && selected.length === districts.length
}

// 某个城市的区县选择改变
const handleDistrictChange = (cityId: number) => {
  // 不需要做额外处理，因为使用的是 v-model
}

// 确认选择
const handleConfirm = () => {
  if (!selectedProvinceId.value) {
    ElMessage.warning('请选择省份')
    return
  }
  
  if (selectedCityIds.value.length === 0) {
    ElMessage.warning('请选择城市')
    return
  }
  
  console.log('确认选择 - 选中的城市:', selectedCityIds.value)
  console.log('确认选择 - 选中的区县:', selectedDistrictIds.value)
  
  // 收集所有选中的区域ID（包括城市和区县）
  const allAreaIds: number[] = []
  const areaNames: string[] = []
  
  selectedCityIds.value.forEach(cityId => {
    const selectedDistricts = selectedDistrictIds.value.get(cityId) || []
    const districts = getDistrictsByCity(cityId)
    
    if (selectedDistricts.length > 0 && selectedDistricts.length < districts.length) {
      // 如果该城市下选择了部分区县，则使用区县ID
      allAreaIds.push(...selectedDistricts)
      const city = cityList.value.find(c => c.ID === cityId)
      if (city) {
        selectedDistricts.forEach(districtId => {
          const district = districts.find(d => d.ID === districtId)
          if (district) {
            areaNames.push(`${city.Name}-${district.Name}`)
          }
        })
      }
    } else if (selectedDistricts.length > 0 && selectedDistricts.length === districts.length) {
      // 如果该城市下全选了区县，则使用城市ID（代表整个城市）
      allAreaIds.push(cityId)
      const city = cityList.value.find(c => c.ID === cityId)
      if (city) {
        areaNames.push(city.Name)
      }
    } else {
      // 如果该城市下没有选中任何区县，则使用城市ID
      allAreaIds.push(cityId)
      const city = cityList.value.find(c => c.ID === cityId)
      if (city) {
        areaNames.push(city.Name)
      }
    }
  })
  
  console.log('确认选择 - 最终区域ID:', allAreaIds)
  console.log('确认选择 - 最终区域名称:', areaNames)
  
  emit('confirm', allAreaIds, areaNames.join(','))
  handleClose()
}

// 关闭弹框
const handleClose = () => {
  dialogVisible.value = false
  selectedProvinceId.value = undefined
  selectedCityIds.value = []
  selectedDistrictIds.value.clear()
  cityDistrictsMap.value.clear()
  selectAllCities.value = false
  cityList.value = []
}

// 初始化省份和城市选择
const initializeFromInitialAreaIds = async () => {
  if (!props.initialAreaIds || props.initialAreaIds.shen === 0) {
    return
  }

  // initialAreaIds结构：{shen: 省份ID, shi: [城市ID1, 城市ID2, ...], xian: [区县ID1, 区县ID2, ...]}
  const provinceId = props.initialAreaIds.shen
  const cityIds = props.initialAreaIds.shi
  const districtIds = props.initialAreaIds.xian || []

  console.log('初始化区域选择, 省份ID:', provinceId, '城市ID:', cityIds, '区县ID:', districtIds)

  // 先加载所有省份
  await getProvinceList()

  // 选中省份
  if (provinceId) {
    selectedProvinceId.value = provinceId

    // 根据省份ID获取该省份下的所有城市
    try {
      const res: any = await RegionGetProvincesAPI({ depth: 2, parentID: provinceId })
      if (res.Code === 1) {
        cityList.value = res.Data?.Shens || []

        // 如果有城市ID，则选中这些城市
        if (cityIds && cityIds.length > 0) {
          selectedCityIds.value = cityIds
          
          console.log('开始为选中的城市加载区县数据')
          
          // 为每个选中的城市初始化区县选择
          for (const cityId of cityIds) {
            console.log('为城市加载区县, cityId:', cityId)
            selectedDistrictIds.value.set(cityId, [])
            await getDistrictList(cityId)
            console.log('城市区县加载完成, cityId:', cityId, '区县列表:', cityDistrictsMap.value.get(cityId))
          }
          
          // 如果有区县ID，则根据区县ID判断属于哪个城市，并选中
          if (districtIds.length > 0) {
            console.log('开始选中区县, 区县ID:', districtIds)
            districtIds.forEach(districtId => {
              // 遍历所有城市的区县，找到匹配的区县
              for (const [cityId, districts] of cityDistrictsMap.value) {
                const district = districts.find(d => d.ID === districtId)
                if (district) {
                  const selectedDistricts = selectedDistrictIds.value.get(cityId) || []
                  if (!selectedDistricts.includes(districtId)) {
                    selectedDistricts.push(districtId)
                    selectedDistrictIds.value.set(cityId, selectedDistricts)
                    console.log('选中区县, 区县ID:', districtId, '所属城市:', cityId)
                  }
                  break
                }
              }
            })
          }
        }

        // 更新全选状态
        selectAllCities.value = selectedCityIds.value.length === cityList.value.length
      }
    } catch (error: any) {
      console.error('初始化区域选择失败:', error)
      ElMessage.error(error?.message || '获取城市列表失败')
    }
  }
}

// 监听弹框打开
watch(() => props.modelValue, (newVal) => {
  if (newVal) {
    if (props.initialAreaIds && props.initialAreaIds.shen !== 0) {
      // 如果有初始选择的区域，根据初始值设置省份和城市
      initializeFromInitialAreaIds()
    } else {
      // 没有初始值，直接获取省份列表
      getProvinceList()
    }
  }
})
</script>

<style scoped>
.area-select-container {
  max-height: 600px;
  overflow-y: auto;
}

.city-list {
  margin-top: 16px;
  padding: 16px;
  background-color: #f5f7fa;
  border-radius: 4px;
}

.city-block {
  margin-bottom: 16px;
  padding: 12px;
  background-color: #ffffff;
  border-radius: 4px;
  border: 1px solid #e4e7ed;
}

.city-block .el-checkbox {
  font-weight: 600;
  margin-bottom: 8px;
}

.district-list {
  margin-left: 24px;
  padding-left: 12px;
  border-left: 2px solid #e4e7ed;
  margin-top: 8px;
}

.district-item {
  margin-bottom: 6px;
}

.district-item:first-child {
  margin-top: 8px;
  font-weight: 500;
}
</style>