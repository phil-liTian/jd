<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box" v-if="!loading">
          <el-form ref="formRef" :model="formData" label-width="220px" :rules="rules">
            <el-form-item label="每自然年会员积扣次数限制：" class="wd-800">
              <div v-for="(item, index) in formData.yearlyDeductionLimits" :key="index" class="limit-item">
                <span class="card-title">{{item.cardTitle}}：</span>
                <el-input v-model="item.limit" placeholder="请输入次数" class="limit-input">
                  <template #append>次</template>
                </el-input>
              </div>
            </el-form-item>

            <el-form-item label="每自然月单店积扣金额规则：" class="wd-800">
              <el-button type="primary" @click="addRule" class="add-rule-btn">添加规则</el-button>

              <div class="rule-list">
                <div v-for="(rule, index) in formData.shopRules" :key="index" class="rule-item">
                  <el-input v-model="rule.maxAmount" placeholder="请输入金额" class="amount-input">
                    <template #append>元</template>
                  </el-input>
                  <el-link @click="openShopSelect(index)" type="primary" class="shop-select">
                    已选择{{rule.shops.length}}家商户，点击修改
                  </el-link>
                  <el-button type="text" class="delete-btn" @click="removeRule(index)">删除</el-button>
                </div>
              </div>
            </el-form-item>

            <el-form-item class="form-actions">
              <el-button size="medium" type="primary" @click="submitForm">确认</el-button>
              <el-button @click="router.go(-1)" size="medium" class="wd-80">取消</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>

    <SelectShopComponent @OK="SelectShopOk" v-model="selectShopData"></SelectShopComponent>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useStore } from 'vuex'
import { ElMessage, ElMessageBox } from 'element-plus'
import { GetDeductionConfig, UpdateDeductionConfig } from "@/api/point-api"
import SelectShopComponent from "@/components/selectShop/index.vue"

// 定义组件名称
defineOptions({
  name: 'GlobalConfig'
})

// 路由和store
const route = useRoute()
const router = useRouter()
const store = useStore()

// 响应式数据
const loading = ref(false)
const currentRuleIndex = ref(-1)
const formRef = ref(null)

const selectShopData = ref({
  dialogVisible: false,
  SelectShop: []
})

const formData = reactive({
  yearlyDeductionLimits: [],
  shopMonthlyLimits: [],
  payingMember: false,
  vipLimit: null,
  shopRules: [],
  mallId: ''
})

const rules = reactive({
  'shopRules.*.maxAmount': [
    { required: true, message: '请输入金额限制', trigger: 'blur' }
  ]
})

// 计算属性
const mallId = computed(() => store.getters.mallId)

// 方法
const addRule = () => {
  if (!Array.isArray(formData.shopRules)) {
    formData.shopRules = []
  }
  formData.shopRules.push({
    maxAmount: '',
    shops: []
  })
}

const removeRule = (index) => {
  formData.shopRules.splice(index, 1)
}

const openShopSelect = (index) => {
  currentRuleIndex.value = index
  selectShopData.value = {
    dialogVisible: true,
    SelectShop: createSelectShopId(formData.shopRules[index].shops)
  }
}

const createSelectShopId = (shops) => {
  let temp = []
  for (let x of shops) {
    temp.push({ ID: x.id })
  }
  return temp
}

const SelectShopOk = () => {
  if (selectShopData.value.SelectShop.length === 0) {
    ElMessage.warning("未选择商户")
    return
  }
  
  if (currentRuleIndex.value > -1) {
    // 检查其他规则中是否已存在相同的商户
    const duplicateShops = []
    const selectedShopIds = selectShopData.value.SelectShop.filter(x => x.checked).map(x => x.id)
    
    formData.shopRules.forEach((rule, index) => {
      if (index !== currentRuleIndex.value) {
        rule.shops.forEach(shop => {
          if (selectedShopIds.includes(shop.id)) {
            duplicateShops.push({
              name: shop.name,
              ruleIndex: index,
              amount: rule.maxAmount
            })
          }
        })
      }
    })

    if (duplicateShops.length > 0) {
      const shopDetails = duplicateShops.map(shop => 
        `商户"【${shop.name}】"已在规则【${shop.ruleIndex + 1}】中设置了【${shop.amount}】元限额`
      ).join('\n')
      
      ElMessageBox.confirm(
        `检测到以下商户已在其他规则中存在：\n${shopDetails}\n\n这些重复的商户将被移除，是否继续？`,
        '提示',
        {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning'
        }
      ).then(() => {
        // 移除重复的商户
        const uniqueShops = selectShopData.value.SelectShop.filter(x =>
          x.checked && !duplicateShops.some(d => d.name === x.name)
        )
        
        formData.shopRules[currentRuleIndex.value].shops = []
        uniqueShops.forEach(x => {
          formData.shopRules[currentRuleIndex.value].shops.push({ id: x.id, name: x.name })
        })
        
        if (uniqueShops.length === 0) {
          ElMessage.warning("所选商户都已在其他规则中存在，请重新选择")
        } else if (uniqueShops.length < selectShopData.value.SelectShop.filter(x => x.checked).length) {
          ElMessage.success("已移除重复商户并保存其他选择")
        }
      }).catch(() => {
        // 用户取消操作
      })
    } else {
      // 没有重复商户，直接保存
      formData.shopRules[currentRuleIndex.value].shops = []
      selectShopData.value.SelectShop.forEach(x => {
        if (x.checked) {
          formData.shopRules[currentRuleIndex.value].shops.push({ id: x.id, name: x.name })
        }
      })
    }
  }
}

const getConfig = () => {
  loading.value = true
  GetDeductionConfig({ mallId: mallId.value })
    .then(response => {
      if (response.m === 1) {
        if (response.d.bizCode === 1) {
          const data = response.d.data
          if (data) {
            // 将 shopMonthlyLimits 按照 maxMonthlyAmount 分组转换成 shopRules
            if (Array.isArray(data.shopMonthlyLimits)) {
              const shopGroups = new Map()
              
              // 按金额分组店铺
              data.shopMonthlyLimits.forEach(shop => {
                const amount = shop.maxMonthlyAmount ? shop.maxMonthlyAmount.toString() : '0'
                if (!shopGroups.has(amount)) {
                  shopGroups.set(amount, [])
                }
                shopGroups.get(amount).push({
                  id: shop.shopId,
                  name: shop.shopName
                })
              })

              // 转换成 shopRules 格式
              data.shopRules = Array.from(shopGroups).map(([amount, shops]) => ({
                maxAmount: amount,
                shops: shops
              }))
            } else {
              data.shopRules = []
            }
            
            Object.assign(formData, data)
          }
        } else {
          ElMessage.error(response.d.msg)
        }
      } else {
        ElMessage.error(response.e)
      }
      loading.value = false
    })
    .catch(() => {
      loading.value = false
    })
}

const submitForm = () => {
  formRef.value.validate(valid => {
    if (valid) {
      // 验证每个卡等级的年度限制
      for (const cardLimit of formData.yearlyDeductionLimits) {
        if (cardLimit.limit < 0) {
          ElMessage.error(`${cardLimit.cardTitle}次数限制不能小于0`)
          return
        }
        if(cardLimit.cardLevel == -1 && cardLimit.cardID == -1){
          formData.vipLimit = cardLimit.limit
        }
      }

      // 验证商户规则
      if (Array.isArray(formData.shopRules)) {
        for (const rule of formData.shopRules) {
          if (!rule.maxAmount || rule.maxAmount < 0) {
            ElMessage.error('金额限制不能为空或小于0')
            return
          }
          if (!Array.isArray(rule.shops) || rule.shops.length === 0) {
            ElMessage.error('请选择商户')
            return
          }
        }
      }

      // 将 shopRules 转换为 shopMonthlyLimits
      const shopMonthlyLimits = []
      if (Array.isArray(formData.shopRules)) {
        formData.shopRules.forEach(rule => {
          rule.shops.forEach(shop => {
            shopMonthlyLimits.push({
              shopId: shop.id,
              shopName: shop.name,
              maxMonthlyAmount: parseFloat(rule.maxAmount)
            })
          })
        })
      }
      
      // 创建新的提交数据对象，包含转换后的 shopMonthlyLimits
      const submitData = {
        ...formData,
        shopMonthlyLimits
      }
      delete submitData.shopRules // 删除 shopRules，因为后端不需要这个字段

      UpdateDeductionConfig(submitData).then(res => {
        if (res.m === 1) {
          if (res.d.bizCode === 1) {
            ElMessage({
              message: '保存成功',
              type: 'success',
              onClose: () => {
                router.go(-1)
              }
            })
          } else {
            ElMessage.error(res.d.msg)
          }
        } else {
          ElMessage.error(res.e)
        }
      })
    }
  })
}

// 生命周期
onMounted(() => {
  formData.mallId = mallId.value
  getConfig()
})
</script>

<style scoped>
.mg-box {
  background: #fff;
  border-radius: 4px;
  padding: 20px;
}

.mg-tit-bar {
  border-bottom: 1px solid #dcdfe6;
  margin-bottom: 20px;
  padding-bottom: 10px;
}

.mg-tit-bar h1 {
  font-size: 18px;
  color: #303133;
  margin: 0;
  padding: 0;
}

.wd-800 {
  width: 800px;
}

.wd-80 {
  width: 80px;
}

.limit-item {
  margin-bottom: 15px;
  display: flex;
  align-items: center;
}

.card-title {
  display: inline-block;
  width: 120px;
  text-align: right;
  padding-right: 12px;
}

.limit-input {
  width: 150px;
}

.rule-list {
  margin-bottom: 15px;
}

.rule-item {
  margin-bottom: 15px;
  display: flex;
  align-items: center;
}

.amount-input {
  width: 150px;
}

.shop-select {
  margin: 0 15px;
}

.delete-btn {
  color: #F56C6C;
}

.add-rule-btn {
  margin-left: 20px;
  margin-bottom: 20px;
}

.form-actions {
  margin-top: 30px;
  padding-top: 20px;
  border-top: 1px solid #EBEEF5;
}
:deep(.el-form-item__content){display:block;}
</style>