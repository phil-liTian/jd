<template>
  <el-container>
    <el-main>
      <el-form label-width="auto">
        <el-form-item label="businessType" prop="businessType">
          <el-select v-model="formData.businessType" @change="handleChange" style="width: 320px">
            <el-option v-for="(item, index) in businessOptions" :key="index" :label="item.label" :value="item.value"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="businessActivityID" prop="businessActivityID">
          <el-input v-model.number="formData.businessActivityID" v-input.int clearable style="width: 320px" />
        </el-form-item>
        <el-form-item label="额外查询参数atype" prop="atype">
          <el-select v-model="formData.atype" style="width: 320px">
            <el-option v-for="(item, index) in atypeOptions" :key="index" :label="item.label" :value="item.value"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="mallID" prop="mallID">
          <el-input v-model="formData.mallID" clearable style="width: 320px" />
        </el-form-item>
        <el-form-item label="querys" prop="querys">
          <el-input type="textarea" v-model="formData.querys" clearable style="width: 500px" :rows="4" />
        </el-form-item>
        <el-form-item label="是否只读" prop="isReadonly">
          <el-switch v-model="formData.isReadonly"></el-switch>
        </el-form-item>
        <el-form-item label=" ">
          <el-button type="primary" @click="handleSearch">刷新插件</el-button>
        </el-form-item>
      </el-form>

      <h4 style="margin-bottom: 20px; margin-top: 30px">
        营销插件展示&nbsp;<el-popover :width="300" content="可通过切换表单中数据，刷新插件数据，模拟不同业务接入插件的场景">
          <template #reference>
            <el-icon style="vertical-align: text-top">
              <QuestionFilled :size="16" />
            </el-icon>
          </template>
        </el-popover>
      </h4>

      <imsiframe :key="keytime" :imsOptions="imsOptions" :isReadonly="formData.isReadonly" @table-change="handleTableChange"></imsiframe>
    </el-main>
  </el-container>
</template>

<script lang="ts" setup>
import { imsiframe } from 'ims_market'
import { storeToRefs } from 'pinia'
import useGlobalStore from '@/stores/global'

const globalStore = useGlobalStore()
const { baseInfo } = storeToRefs(globalStore)
const keytime = ref(new Date().getTime())

const formData = reactive({
  businessType: 'MP_MemberPrivilege',
  atype: 5,
  businessActivityID: 'abc123',
  mallID: 10008,
  isReadonly: false,
  buttonName: '营销计划',
  querys: 'targetType=3&prop=_member_plus_status,equals,生效中',
})

const businessOptions = reactive([
  { label: '会员权益 or 会员_会员卡_会员权益配置', value: 'MP_MemberPrivilege', atypes: [5] }, // 事件
  { label: '付费会员', value: 'MP_VipPrivilege', atypes: [5] }, // 周期、事件
  { label: '成长值', value: 'MP_MemberGrowthValue', atypes: [6] }, // 事件
])

const handleChange = (value) => {
  const target = businessOptions.find((item) => item.value == value)?.atypes
  atypeOptions.value = target.map((item, index) => {
    let label = ''
    if (item == 5) {
      label = '营销计划'
    } else if (item == 6) {
      label = '营销规则'
    }
    if (index === 0) {
      formData.buttonName = label
    }
    return {
      label,
      value: item,
    }
  })
  formData.atype = target[0]
}

const atypeOptions = ref([{ label: '营销计划', value: 5 }])

const imsOptions = ref({
  userInfos: {
    userID: baseInfo.value.user.id,
    userName: baseInfo.value.user.name,
  },
  mallID: 10008,
  businessActivityID: 'abc123',
  domain: config.ims_old,
  domain_new: config.local,
  // domain_new: 'https://f.mp-t.mallcoo.cn:8080',
  querys: formData.querys,
})

const handleSearch = () => {
  keytime.value = new Date().getTime()
  imsOptions.value = { ...imsOptions.value, ...formData }
}

const handleTableChange = () => {
  console.log('table-change')
}
</script>
