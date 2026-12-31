<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-operation-box">
        <el-form ref="formDataRef" :model="formData" :rules="formDataRules" label-width="170px" size="large">
          <h3>基础配置：</h3>

          <el-form-item label="投放任务名称：" prop="name">
            <el-input class="wd-515" maxlength="15" show-word-limit v-model.trim="formData.name" clearable placeholder="参数不对外展示，仅用于内部区分" />
          </el-form-item>

          <el-form-item class="el-form-item--custom" label="投放对象类型：" prop="investmentIdentityType">
            <el-select class="wd-320" placeholder="请选择" v-model="formData.investmentIdentityType">
              <el-option v-for="(item, index) in optionsInvestmentIdentityType" :key="item.id" :label="item.name" :value="item.id" />
            </el-select>
          </el-form-item>

          <el-form-item v-if="formData.investmentIdentityType === 1" class="el-form-item--custom" label="投放对象：" prop="openUserIds">
            <el-select class="wd-515" clearable multiple filterable placeholder="请选择" v-model="formData.openUserIds">
              <el-option v-for="item in optionsUser" :key="item.qywxUserId" :label="item.name" :value="item.qywxUserId" />
            </el-select>
            <div class="el-form-item--help">注：如投放对象存在多个，则每个投放对象都会进行投放</div>
          </el-form-item>

          <el-form-item v-if="formData.investmentIdentityType === 2" class="el-form-item--custom" label="投放对象：" prop="chatIds">
            <el-select class="wd-515" clearable multiple filterable placeholder="请选择" v-model="formData.chatIds">
              <el-option v-for="(item, index) in optionsGroup" :key="item.id" :label="item.name" :value="item.id" />
            </el-select>
            <div class="el-form-item--help">注：如投放对象存在多个，则每个投放对象都会进行投放</div>
          </el-form-item>

          <el-form-item label="权益类型：" prop="equityType">
            <div>
              <el-select class="wd-320" :disabled="id > 0" placeholder="请选择" v-model="formData.equityType" @change="handleChangeEquityType">
                <el-option v-for="(item, index) in optionsEquityType" :key="item.id" :label="item.name" :value="item.id" />
              </el-select>
              <div v-if="formData.equityType === 1">
                <el-form-item label-width="0px" prop="coupon">
                  <el-table :data="couponData" style="width: 1400px; margin-top: 20px; max-width: 100%" v-if="couponData.length">
                    <el-table-column label="券种类" prop="typeName" width="150"></el-table-column>
                    <el-table-column label="券编号" prop="ruleNo" width="200"></el-table-column>
                    <el-table-column label="券名称" prop="name" width="150"></el-table-column>
                    <el-table-column label="优惠内容" prop="desc" width="150"></el-table-column>
                    <el-table-column label="有效期" prop="validity" width="150"></el-table-column>
                    <el-table-column label="可用库存" prop="storeOverCount" width="150"></el-table-column>
                    <el-table-column label="投放数" min-width="180">
                      <template v-slot="scope">
                        <el-input v-model.trim="scope.row.investmentNum" clearable style="width: 150px" placeholder="请输入投放数" v-input.intp />
                      </template>
                    </el-table-column>
                    <el-table-column label="操作" fixed="right" width="150">
                      <template v-slot="scope">
                        <el-button v-if="!isDisabled" link type="primary" @click="handleDeleteEquity(1, scope.$index)">删除</el-button>
                      </template>
                    </el-table-column>
                  </el-table>
                </el-form-item>
              </div>
              <div v-if="formData.equityType === 2">
                <div style="padding: 30px; border: 1px solid #ddd; width: 700px; margin-top: 20px">
                  <el-form-item label="投放积分：" prop="bonus">
                    <div><el-input v-model="formData.bonus" clearable placeholder="请输入投放积分额度" class="wd-320" />&nbsp;积分</div>
                  </el-form-item>
                </div>
              </div>
              <div v-if="formData.equityType === 3">
                <el-form-item label-width="0px" prop="lottery">
                  <el-table :data="lotteryData" style="width: 1100px; margin-top: 20px" v-if="lotteryData.length">
                    <el-table-column label="游戏类型" prop="lotteryTypeName" width="150"></el-table-column>
                    <el-table-column label="游戏ID" prop="lotteryId" width="100"></el-table-column>
                    <el-table-column label="游戏名称" prop="lotteryName" width="150"></el-table-column>
                    <el-table-column label="游戏开始时间" prop="lotteryStartTime" width="150"></el-table-column>
                    <el-table-column label="游戏结束时间" prop="lotteryEndTime" width="150"></el-table-column>
                    <el-table-column label="投放数" min-width="180">
                      <template v-slot="scope">
                        <el-input v-model.trim="scope.row.investmentNum" clearable style="width: 150px" placeholder="请输入投放数" v-input.intp />
                      </template>
                    </el-table-column>
                    <el-table-column label="操作" fixed="right" width="150">
                      <template v-slot="scope">
                        <el-button v-if="!isDisabled" link type="primary" @click="handleDeleteEquity(3, scope.$index)">删除</el-button>
                      </template>
                    </el-table-column>
                  </el-table>
                </el-form-item>
              </div>
            </div>
          </el-form-item>
          <el-form-item v-if="(formData.equityType === 1 && !couponData.length) || (formData.equityType === 3 && !lotteryData.length)" label="">
            <el-button v-if="formData.equityType === 1 && !couponData.length" size="default" :icon="Plus" type="primary" @click="handleAddEquity(1)"
              >添加券</el-button
            >
            <el-button v-if="formData.equityType === 3 && !lotteryData.length" size="default" :icon="Plus" type="primary" @click="handleAddEquity(3)"
              >添加游戏</el-button
            >
          </el-form-item>

          <el-form-item label="权益投放时间：" prop="investmentStartTime">
            <div class="wd-515">
              <el-date-picker
                style="width: 100%"
                v-model="addTimeValue"
                format="YYYY-MM-DD HH:mm:ss"
                value-format="YYYY-MM-DD HH:mm:ss"
                type="datetimerange"
                range-separator="-"
                start-placeholder="开始时间"
                end-placeholder="结束时间"
              />
            </div>
          </el-form-item>

          <template v-if="formData.equityType">
            <h3>高级配置：</h3>
            <el-form-item class="el-form-item--custom" label="领取数量限制：" prop="">
              <el-switch v-model="formData.receiveNumRestriction" :inactive-value="0" :active-value="1"></el-switch>
              <template v-if="formData.receiveNumRestriction === 1">
                <div>
                  <el-form-item label="" label-width="0px" prop="maxReceiveNum">
                    <el-checkbox v-model="formData.isMaxReceiveNum" :true-label="1" :false-label="0"
                      ><span>每人最多领取&nbsp;</span
                      ><el-input placeholder="数量" style="width: 100px" v-model.trim="formData.maxReceiveNum" v-input.int />&nbsp;{{ unitName }}</el-checkbox
                    >
                  </el-form-item>
                </div>
                <div style="margin-top: 10px">
                  <el-form-item label="" label-width="0px" prop="maxReceiveNumOfDay">
                    <el-checkbox v-model="formData.isMaxReceiveNumOfDay" :true-label="1" :false-label="0"
                      ><span>每人每天最多领取&nbsp;</span
                      ><el-input placeholder="数量" style="width: 100px" v-model.trim="formData.maxReceiveNumOfDay" v-input.int />&nbsp;{{
                        unitName
                      }}</el-checkbox
                    >
                  </el-form-item>
                </div>
              </template>
            </el-form-item>
            <el-form-item class="el-form-item--custom" label="领取范围限制：" prop="">
              <el-switch v-model="formData.receiveScopeRestriction" :inactive-value="0" :active-value="1"></el-switch>
              <template v-if="formData.receiveScopeRestriction === 1">
                <div>
                  <el-form-item label="" label-width="0px" prop="receiveOfCustomerTagIds">
                    <div>
                      <el-checkbox v-model="formData.isReceiveOfCustomerTagIds" :true-label="1" :false-label="0"
                        ><span style="display: inline-block; min-width: 200px">仅所选客户标签用户可领取&nbsp;</span>
                      </el-checkbox>
                      <el-cascader
                        v-model="customerTagsValue"
                        class="wd-515"
                        :options="optionsCustomerTags"
                        :props="props"
                        filterable
                        clearable
                        :show-all-levels="false"
                        placeholder="请选择客户标签"
                      />
                    </div>
                  </el-form-item>
                </div>
                <div style="margin-top: 10px">
                  <el-form-item label="" label-width="0px" prop="receiveOfCorpUserIds">
                    <div>
                      <el-checkbox v-model="formData.isReceiveOfCorpUserIds" :true-label="1" :false-label="0"
                        ><span style="display: inline-block; min-width: 200px">仅对应客户联系人客户可领取&nbsp;</span>
                      </el-checkbox>
                      <el-select class="wd-515" v-model="formData.receiveOfCorpUserIds" clearable multiple filterable placeholder="请选择客户联系人">
                        <el-option v-for="item in optionsUser" :key="item.qywxUserId" :label="item.name" :value="item.qywxUserId" />
                      </el-select>
                    </div>
                  </el-form-item>
                </div>
                <div style="margin-top: 10px">
                  <el-form-item label="" label-width="0px" prop="receiveOfCorpChatIds">
                    <div>
                      <el-checkbox v-model="formData.isReceiveOfCorpChatIds" :true-label="1" :false-label="0"
                        ><span style="display: inline-block; min-width: 200px">仅对应客户群内客户可领取&nbsp;</span>
                      </el-checkbox>
                      <el-select class="wd-515" v-model="formData.receiveOfCorpChatIds" clearable multiple filterable placeholder="请选择客户群">
                        <el-option v-for="item in optionsGroup" :key="item.id" :label="item.name" :value="item.id" />
                      </el-select>
                    </div>
                  </el-form-item>
                </div>
                <div style="margin-top: 10px">
                  <el-form-item label="" label-width="0px" prop="memberCardTypeID">
                    <div>
                      <el-checkbox v-model="formData.isMemberCardTypeID" :true-label="1" :false-label="0"
                        ><span style="display: inline-block; min-width: 200px">仅对应会员卡级可领取&nbsp;</span>
                      </el-checkbox>
                      <el-select class="wd-515" v-model="formData.memberCardTypeID" clearable multiple filterable placeholder="请选择会员等级">
                        <el-option v-for="item in optionsCardType" :key="item.id" :label="item.name" :value="item.id" />
                      </el-select>
                    </div>
                  </el-form-item>
                </div>
                <div style="margin-top: 10px">
                  <el-checkbox v-model="formData.isMcMemberPlus" :true-label="1" :false-label="0"
                    ><span style="display: inline-block; min-width: 200px">仅付费会员可领取&nbsp;</span></el-checkbox
                  >
                </div>
              </template>
            </el-form-item>
          </template>

          <el-form-item>
            <el-button size="default" type="primary" :disabled="isSubmit" @click="submitForm(formDataRef)">完成</el-button>
            <el-button size="default" type="default" @click="goBack">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>

  <game-iframe ref="gameIframeRef" @confirm="handleSelectGame"></game-iframe>
  <coupon-iframe ref="couponIframeRef" @confirm="handleSelectCoupon"></coupon-iframe>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import type { FormInstance, FormRules } from 'element-plus'
import { getUserCardTypeListApi } from '@/api/wecom/service'
import { getCorpTagListApi, getConcatDownListApi, getCorpGroupDownListApi } from '@/api/wecom/community'
import { getEquityInvestmentDetailApi, addEquityInvestmentApi } from '@/api/wecom/equity'
import GameIframe from '@/components/GameIframe/index.vue'
import CouponIframe from '@/components/CouponIframe/index.vue'

const props: any = {
  expandTrigger: 'hover',
  multiple: true,
}

const route = useRoute()
const use_Router = useRouter()
const mallID = ref(route.query.mallID || 0)
const id = ref(route.query.id || 0)
const formDataRef = ref<FormInstance>()
const isSubmit = ref(false)
const gameIframeRef = ref<InstanceType<typeof GameIframe> | null>(null)
const couponIframeRef = ref<InstanceType<typeof CouponIframe> | null>(null)
const isDisabled = ref(id.value > 0 ? true : false)

// 客户联系人
const optionsUser: any = reactive([])
// 企微群
const optionsGroup: any = reactive([])
// 客户自动添加标签1
const optionsCustomerTags: any = reactive([])
// 卡等级
const optionsCardType: any = reactive([])
// 权益对象类型
const optionsInvestmentIdentityType = reactive([
  {
    id: 1,
    name: '客户联系人',
  },
  {
    id: 2,
    name: '群',
  },
])

// 权益类型
const optionsEquityType: any = reactive([
  {
    id: 1,
    name: '券',
  },
  {
    id: 2,
    name: '积分',
  },
  {
    id: 3,
    name: '游戏机会',
  },
])

const customerTagsValue = computed({
  get() {
    let value: any = []
    if (formData.receiveOfCustomerTagIds) {
      formData.receiveOfCustomerTagIds.forEach((item: any) => {
        optionsCustomerTags.forEach((item2: any) => {
          if (item2.children.some((item3: any) => item3.value === item)) {
            value.push([item2.value, item])
          }
        })
      })
    }
    return value
  },
  set(value: any) {
    if (value?.length) {
      formData.receiveOfCustomerTagIds = value.map((item: any) => item[1])
    } else {
      formData.receiveOfCustomerTagIds = []
    }
  },
})

const formData: any = reactive({
  mallId: mallID.value,
  investmentIdentityType: '',
  openUserIds: [],
  chatIds: [],
  equityType: '',
  coupon: {}, // 券
  bonus: '', // 积分
  lottery: {}, // 游戏投放机会
  investmentStartTime: '',
  investmentEndTime: '',
  receiveNumRestriction: 0,
  maxReceiveNum: '',
  maxReceiveNumOfDay: '',
  isMaxReceiveNum: 0,
  isMaxReceiveNumOfDay: 0,
  receiveScopeRestriction: 0,
  receiveOfCustomerTagIds: [],
  receiveOfCorpUserIds: [],
  receiveOfCorpChatIds: [],
  memberCardTypeID: [],
  isReceiveOfCustomerTagIds: 0,
  isReceiveOfCorpUserIds: 0,
  isReceiveOfCorpChatIds: 0,
  isMemberCardTypeID: 0,
  isMcMemberPlus: 0,
})

const couponData = computed(() => {
  if (formData.coupon && Object.keys(formData.coupon).length) {
    return [formData.coupon]
  } else {
    return []
  }
})

const lotteryData = computed(() => {
  if (formData.lottery && Object.keys(formData.lottery).length) {
    return [formData.lottery]
  } else {
    return []
  }
})

const unitName = computed(() => {
  if (formData.equityType === 1) {
    return '张'
  } else if (formData.equityType === 2) {
    return '积分'
  } else if (formData.equityType === 3) {
    return '次'
  }
})

const validatorOpenUserIds = (rule: any, value: any, callback: any) => {
  if (formData.investmentIdentityType === 1 && !value?.length) {
    callback(new Error(rule.message))
  } else {
    callback()
  }
}

const validatorChatIds = (rule: any, value: any, callback: any) => {
  if (formData.investmentIdentityType === 2 && !value?.length) {
    callback(new Error(rule.message))
  } else {
    callback()
  }
}

const validatorCoupon = (rule: any, value: any, callback: any) => {
  if (formData.equityType == 1) {
    if (value && Object.keys(value).length) {
      if (value.investmentNum === '') {
        callback(new Error('请输入投放数'))
      } else {
        if (+value.investmentNum > value.storeOverCount) {
          callback(new Error('投放数不能大于可用库存'))
        } else {
          callback()
        }
      }
    } else {
      callback(new Error('请添加券'))
    }
  } else {
    callback()
  }
}

const validatorBonus = (rule: any, value: any, callback: any) => {
  if (formData.equityType == 2) {
    if (value === '') {
      callback(new Error('请填写积分'))
      return
    }
  }
  callback()
}

const validatorLottery = (rule: any, value: any, callback: any) => {
  if (formData.equityType == 3) {
    if (value && Object.keys(value).length) {
      if (value.investmentNum === '') {
        callback(new Error('请输入投放数'))
      } else {
        callback()
      }
    } else {
      callback(new Error('请添加游戏'))
    }
  } else {
    callback()
  }
}

const validatorMaxReceiveNum = (rule: any, value: any, callback: any) => {
  if (formData.receiveNumRestriction === 1 && formData.isMaxReceiveNum === 1) {
    if (!value) {
      callback(new Error(rule.message))
      return
    }
  }
  callback()
}

const validatorMaxReceiveNumOfDay = (rule: any, value: any, callback: any) => {
  if (formData.receiveNumRestriction === 1 && formData.isMaxReceiveNumOfDay === 1) {
    if (!value) {
      callback(new Error(rule.message))
      return
    }
  }
  callback()
}

const validatorReceiveOfCustomerTagIds = (rule: any, value: any, callback: any) => {
  if (formData.receiveScopeRestriction === 1 && formData.isReceiveOfCustomerTagIds === 1) {
    if (!value?.length) {
      callback(new Error(rule.message))
      return
    }
  }
  callback()
}

const validatorReceiveOfCorpUserIds = (rule: any, value: any, callback: any) => {
  if (formData.receiveScopeRestriction === 1 && formData.isReceiveOfCorpUserIds === 1) {
    if (!value?.length) {
      callback(new Error(rule.message))
      return
    }
  }
  callback()
}

const validatorReceiveOfCorpChatIds = (rule: any, value: any, callback: any) => {
  if (formData.receiveScopeRestriction === 1 && formData.isReceiveOfCorpChatIds === 1) {
    if (!value?.length) {
      callback(new Error(rule.message))
      return
    }
  }
  callback()
}

const validatorMemberCardTypeID = (rule: any, value: any, callback: any) => {
  if (formData.receiveScopeRestriction === 1 && formData.isMemberCardTypeID === 1) {
    if (!value?.length) {
      callback(new Error(rule.message))
      return
    }
  }
  callback()
}


const formDataRules = reactive<FormRules>({
  name: [{ required: true, message: '请输入投放任务名称', trigger: 'blur' }],
  investmentIdentityType: [{ required: true, message: '请选择投放对象类型', trigger: 'change' }],
  openUserIds: [{ type: 'array', required: true, message: '请选择投放对象', trigger: 'change', validator: validatorOpenUserIds }],
  chatIds: [{ type: 'array', required: true, message: '请选择投放对象', trigger: 'change', validator: validatorChatIds }],
  equityType: [{ required: true, message: '请选择权益类型', trigger: 'change' }],
  coupon: [{ type: 'array', required: true, trigger: 'change', validator: validatorCoupon }],
  bonus: [{ required: true, trigger: 'blur', validator: validatorBonus }],
  lottery: [{ type: 'array', required: true, trigger: 'change', validator: validatorLottery }],
  investmentStartTime: [{ required: true, message: '请选择权益投放时间', trigger: 'change' }],
  maxReceiveNum: [{ required: true, message: '请输入数量', trigger: ['change', 'blur'], validator: validatorMaxReceiveNum }],
  maxReceiveNumOfDay: [{ required: true, message: '请输入数量', trigger: ['change', 'blur'], validator: validatorMaxReceiveNumOfDay }],
  receiveOfCustomerTagIds: [{ required: true, message: '请选择', trigger: 'change', validator: validatorReceiveOfCustomerTagIds }],
  receiveOfCorpUserIds: [{ required: true, message: '请选择', trigger: 'change', validator: validatorReceiveOfCorpUserIds }],
  receiveOfCorpChatIds: [{ required: true, message: '请选择', trigger: 'change', validator: validatorReceiveOfCorpChatIds }],
  memberCardTypeID: [{ required: true, message: '请选择', trigger: 'change', validator: validatorMemberCardTypeID }],
})

const addTimeValue: any = computed({
  get() {
    if (formData.investmentStartTime && formData.investmentEndTime) {
      return [formData.investmentStartTime, formData.investmentEndTime]
    } else {
      return []
    }
  },
  set(value: any) {
    if (value?.length) {
      formData.investmentStartTime = value[0]
      formData.investmentEndTime = value[1]
    } else {
      formData.investmentStartTime = ''
      formData.investmentEndTime = ''
    }
  },
})

// 获取标签下拉列表
const getCorpTagListData = async (type: number) => {
  const res: any = await getCorpTagListApi({
    mallId: mallID.value,
    type,
    corpTagType: [1, 2, 3],
  })
  if (res.bizCode === 1) {
    const tagList = res.data || []
    if (type === 1) {
      // 客户自动添加标签
      const result = tagList
        .filter((item: any) => item.tagList?.length)
        .map((item: any) => {
          return {
            value: item.weiXinGroupId,
            label: item.name,
            children: item.tagList.map((item: any) => {
              return {
                value: item.weiXinId,
                label: item.name,
              }
            }),
          }
        })

      Object.assign(optionsCustomerTags, result)
    }
  }
}

// 获取客户联系人下拉列表
const getConcatDownListData = async () => {
  const res: any = await getConcatDownListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data.map((item: any) => {
      return {
        id: item.id,
        qywxUserId: item.qywxUserId,
        name: item.name,
      }
    })
    Object.assign(optionsUser, result)
  }
}

// 获取客户群下拉列表
const getCorpGroupDownListData = async () => {
  const res: any = await getCorpGroupDownListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data.map((item: any) => {
      return {
        id: item.chatId || '',
        name: item.name,
      }
    })
    Object.assign(optionsGroup, result)
  }
}

// 获取卡等级下拉列表
const getUserCardTypeData = async () => {
  const res: any = await getUserCardTypeListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data.map((item: any) => {
      return {
        id: item.ID,
        name: item.Title,
      }
    })
    Object.assign(optionsCardType, result)
  }
}

const goBack = () => {
  use_Router.go(-1)
}

const submitForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate(async (valid, fields) => {
    if (valid) {
      submitFormData()
    } else {
      console.log('error submit!', fields)
    }
  })
}

const submitFormData = async () => {
  if (isSubmit.value) return
  isSubmit.value = true
  const res: any = await addEquityInvestmentApi({
    ...formData,
  })
  if (res?.bizCode === 1) {
    ElMessage({
      message: '提交成功',
      type: 'success',
    })

    // 返回列表
    use_Router.go(-1)
  }

  isSubmit.value = false
}

const getData = async () => {
  const res: any = await getEquityInvestmentDetailApi({ id: id.value })
  if (res.bizCode === 1 && res.data) {
    Object.assign(formData, res.data)
  }
}

const handleDeleteEquity = (type: number, index: number) => {
  if (type === 1) {
    formData.coupon = {}
  } else if (type === 3) {
    formData.lottery = {}
  }
}

const handleAddEquity = (type: number) => {
  if (type === 1) {
    couponIframeRef.value?.showData()
  } else if (type === 3) {
    gameIframeRef.value?.showData()
  }
}

const handleSelectGame = (e: any) => {
  const { lotteryId, lotteryName, lotteryType, lotteryTypeName, lotteryStartTime, lotteryEndTime, url } = e
  formData.lottery = {
    lotteryId,
    lotteryName,
    lotteryType,
    lotteryTypeName,
    lotteryStartTime,
    lotteryEndTime,
    url,
    investmentNum: '',
  }
}

const handleSelectCoupon = (e: any) => {
  const { id, type, typeName, ruleNo, name, storeOverCount, validity, desc } = e
  formData.coupon = {
    id,
    type,
    typeName,
    ruleNo,
    name,
    storeOverCount,
    validity,
    desc,
    investmentNum: '',
  }
}

const handleChangeEquityType = (value: any) => {
  if (value === 1) {
    formData.bonus = ''
    formData.lottery = {}
  } else if (value === 2) {
    formData.coupon = {}
    formData.lottery = {}
  } else if (value === 3) {
    formData.coupon = {}
    formData.bonus = ''
  }
}

onMounted(() => {
  if (id.value) {
    getData()
  }
  getCorpTagListData(1)
  getConcatDownListData()
  getCorpGroupDownListData()
  getUserCardTypeData()
})
</script>

<style lang="scss" scoped></style>
