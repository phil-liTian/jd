<!--应用配置-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-search-box">
        <el-form ref="formDataRef" :model="dataForm" label-width="200px" size="large" v-if="!isUploading">
          <el-form-item label="标题：" prop="Title" style="width: 700px" :rules="[{ required: true, message: '请填写标题', trigger: 'blur' }]">
            <el-input v-model="dataForm.Title"></el-input>
          </el-form-item>
          <el-form-item label="发放方名称：" prop="Provider" style="width: 700px" :rules="[{ required: true, message: '请填写发放方名称', trigger: 'blur' }]">
            <el-input v-model="dataForm.Provider"></el-input>
          </el-form-item>
          <el-form-item label="兑换码数量：" prop="Count" style="width: 700px" :rules="[{ required: true, message: '兑换码数量必须为大于0的整数', trigger: 'blur' }]">
            <el-input-number v-model="dataForm.Count" :min="0" />
          </el-form-item>
          <el-form-item label="兑换内容：" prop="RedeemType" style="width: 700px" :rules="[{ required: true, message: '请选择兑换内容', trigger: 'change' }]">
            <el-select v-model="dataForm.RedeemType" style="width: 240px" @change="redeemTypeChange">
              <el-option label="券" :value="1" />
              <el-option label="跳转链接" :value="4" />
            </el-select>
          </el-form-item>
          <el-form-item label="" v-if="dataForm.RedeemType == 1">
            <el-button type="primary" @click="showSelectCoupon" size="small">选择券</el-button>
          </el-form-item>
          <el-form-item label="" v-if="dataForm.RedeemType == 1" style="width: 90%">
            <el-table :data="tableData" style="width: 90%" stripe>
              <el-table-column label="种类" width="120" prop="VoucherTypeName"> </el-table-column>
              <el-table-column label="券编号" prop="VoucherNo" width="200"> </el-table-column>
              <el-table-column label="券名称" prop="VorcherName"> </el-table-column>
              <el-table-column label="库存" prop="StoreCount" width="120"> </el-table-column>
              <el-table-column label="可用" prop="AvailableCount" width="120"> </el-table-column>
              <el-table-column label="投放量" prop="PutInCount" width="120"> </el-table-column>
              <el-table-column label="剩余量" prop="RemainCount" width="120"> </el-table-column>
              <el-table-column label="发放方" prop="Provider" width="120"> </el-table-column>
              <el-table-column label="支持口令验证" prop="ID" width="120">
                <template v-slot="scope">
                  {{ scope.row.IsVerification ? '是' : '否' }}
                </template>
              </el-table-column>
              <el-table-column label="操作" prop="ID" fixed="right">
                <el-button link type="primary" size="small" @click="deleteCoupon()"
                  ><el-icon><Delete /></el-icon>&nbsp;&nbsp;删除</el-button
                >
              </el-table-column>
            </el-table>
          </el-form-item>
          <el-form-item label="游客可兑换：" v-if="dataForm.RedeemType == 4" prop="RedeemLink.IsSuitVisitor">
            <div style="width: 100%">
              <el-switch v-model="dataForm.RedeemLink.IsSuitVisitor"> </el-switch>
            </div>
            <span class="help-inline">开启后非注册用户（游客）也可参与兑换 </span>
          </el-form-item>
          <el-form-item label="兑换跳转地址：" v-if="dataForm.RedeemType == 4">
            <System v-if="mallId" ref="editSys" :isPianYi="isPianYi" :sysOption="sysOption" :isSelect="isSelect" :sysFuncId="sysFuncId" :sysRes="sysRes" :mallID="mallId" @typeHandle="typeHandle" tip="请选择消息跳转地址"></System>
          </el-form-item>
          <el-form-item style="margin-top: 20px">
            <el-button type="primary" @click="saveGift(formDataRef)">保存</el-button>
          </el-form-item>
        </el-form>
      </div>
      <el-dialog class="iframe-container" title="选择券" v-model="showSelectCouponVisible" width="99%" v-if="showSelectCouponVisible">
        <select-coupon :obj="objConfig" @getSelectCoupon="doSelectCoupon"> </select-coupon>
      </el-dialog>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { onMounted, reactive, ref } from 'vue'
import store from '@/store'
import { useRoute } from 'vue-router'
import { ElMessageBox } from 'element-plus'
import { getRedeemCodeInfo, updateRedeemCode } from '@/api/redeem'
import { getSysfunctionUrlByObj } from '@/api/sysfunction'
import customUpload from '@/components/customUpload/index.vue'
import selectCoupon from '@/components/selectCoupon/index.vue'
import config from '@/utils/config'
import System from 'mp.sys.vue3'

const components = {
  customUpload,
}
const route = useRoute()
const use_Router = useRouter()
let mallId: number = store.getters.mallId
const activeName = ref(1)
const isUploading = ref(true)
const showSelectCouponVisible = ref(false)
const objConfig = ref({
  url: config.coupon_mp_baseUrl + '/CVRuleTemp/SelCVRule/ListWhole?mallid=' + mallId + '&platformsToShow="1,3"&orgurl=',
})
const formDataRef = ref<FormInstance>()
const isSelect = ref(false) // 展示样式  true: 下拉框模式 false: 单选模式

const isPianYi = ref(true)

const sysFuncId = ref('') // 初始值，用于初始化sys组件

const sysOption: any = reactive([
  { value: 0, text: '无', show: true },
  { value: 1, text: '系统功能', show: true },
  { value: 2, text: '自定义链接', show: true },
  { value: 3, text: '小程序跳转', show: true },
])

let sysRes: any = ref({ CmsType: 0 })
const editSys: any = ref<InstanceType<typeof System> | null>(null)
let dataForm = ref({
  ID: 0,
  MallID: mallId,
  Title: '',
  Provider: '',
  Count: undefined,
  RedeemType: 1,
  Desc: '',
  RedeemLink: {
    JumpUrl: '',
    JumpUrlTitle: '',
    JumpUrlRes: '',
    IsSuitVisitor: true,
  },
  RedeemVoucher: null,
})
let tableData: any = ref([])

const showSelectCoupon = () => {
  if (!/^[0-9]+.?[0-9]*$/.test(dataForm.value.Count)) {
    ElMessage.error('输入兑换码数量不合法!')
    return false
  }

  if (dataForm.value.Count == '' || parseInt(dataForm.value.Count) <= 0) {
    ElMessage.error('请先输入兑换码数量!')
    return false
  }

  if (dataForm.value.RedeemVoucher) {
    ElMessage.error('您已选择一张券,请先删除后再添加!')
    return false
  }
  showSelectCouponVisible.value = true
}
const doSelectCoupon = (data: any) => {
  if (!data) {
    return false
  }
  let selectedCoupon = data.returnItem
  if (!selectedCoupon) {
    return false
  }

  if (dataForm.value.Count > selectedCoupon.StoreOverCount) {
    ElMessage.error('您选择的券，可用库存不足，请选择可用库存大于等于【' + dataForm.value.Count + '】的券!')
    return false
  }
  let VoucherCouponObj = {}
  // 券种类
  VoucherCouponObj.VoucherTypeName = selectedCoupon.TypeName
  VoucherCouponObj.VoucherType = selectedCoupon.Type
  // 券编号
  VoucherCouponObj.VoucherNo = selectedCoupon.RuleNo
  // 券名称
  VoucherCouponObj.VorcherName = selectedCoupon.Name
  // 库存
  VoucherCouponObj.StoreCount = selectedCoupon.StoreCount
  //可用
  VoucherCouponObj.AvailableCount = selectedCoupon.StoreOverCount
  //投放量
  VoucherCouponObj.PutInCount = dataForm.value.Count
  //剩余量
  VoucherCouponObj.RemainCount = selectedCoupon.StoreOverCount - dataForm.value.Count
  // 发放方
  VoucherCouponObj.Provider = selectedCoupon.MallOrShopName
  //是否核销验证
  VoucherCouponObj.IsVerification = selectedCoupon.IsPwdForVerify

  VoucherCouponObj.VoucherRuleID = selectedCoupon.ID
  showSelectCouponVisible.value = false
  dataForm.value.RedeemVoucher = VoucherCouponObj
  tableData.value = [{ ...dataForm.value.RedeemVoucher }]
}
const typeHandle = (CmsType: any) => {
  // TODO
}

const deleteCoupon = () => {
  dataForm.value.RedeemVoucher = null
  tableData.value = []
}

const redeemTypeChange = (val: any) => {
  if (val == 1) {
    dataForm.value.RedeemLink = { JumpUrl: '', JumpUrlTitle: '', JumpUrlRes: '', IsSuitVisitor: true }
  } else if (val == 4) {
    dataForm.value.RedeemVoucher = null
    tableData.value = []
    dataForm.value.RedeemLink = {
      JumpUrl: '',
      JumpUrlTitle: '',
      JumpUrlRes: '',
      IsSuitVisitor: true,
    }
  } else {
    ElMessage.error('参数异常')
  }
}

const editSysValidate = async () => {
  const formEL: any = editSys.value
  return new Promise((resolve) => {
    formEL.getRefForm().validate((valid: any, fields: any) => {
      if (valid) {
        let data = formEL.getData()
        return resolve(data)
      } else {
        return resolve('')
      }
    })
  })
}

const getTabelData = async () => {
  if (dataForm.value.RedeemType == 1 && dataForm.value.RedeemVoucher) {
    return [{ ...dataForm.value.RedeemVoucher }]
  } else {
    return []
  }
}
// 获取sys组件设置的值
const getSysValue = async () => {
  const d: any = await editSysValidate()
  if (d) {
    if (d.CmsType != 0) {
      const res: any = await getSysfunctionUrlByObj({ resObj: d })
      if (res.m == 1) {
        Object.assign(dataForm.value.RedeemLink, {
          JumpUrl: res.d.Url,
          JumpUrlTitle: d.ResDesc,
          JumpUrlRes: JSON.stringify(d),
        })
      } else {
        ElMessage.error(`获取跳转链接失败：${res.e || '网络异常，请稍后重试'}`)
        return false
      }
    } else {
      Object.assign(dataForm.value.RedeemLink, {
        JumpUrl: '',
        JumpUrlTitle: d.ResDesc,
        JumpUrlRes: JSON.stringify(d),
      })
    }
  } else {
    ElMessage.error(`获取跳转链接失败：参数异常`)
    return false
  }
  return true
}
let saveGift = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate(async (valid: any, fields: any) => {
    if (valid) {
      if (dataForm.value.RedeemType == 4) {
        if(!await getSysValue()){
           return 
        }
      } else {
        dataForm.value.RedeemLink = { JumpUrl: '', JumpUrlTitle: '', JumpUrlRes: '', IsSuitVisitor: true }
      }
      isUploading.value = true
      let res: any = await updateRedeemCode({ ...dataForm.value })
      if (res.m == 1) {
        use_Router.back()
      } else {
        ElMessage.error(res.e || '网络异常，请稍后重试')
        isUploading.value = false
      }
    } else {
      console.log('error submit!', fields)
    }
  })
}
onMounted(async () => {
  let id = route.query.id || 0
  if (id) {
    let res: any = await getRedeemCodeInfo({ MallID: mallId, ID: id })
    if (res.m == 1) {
      dataForm.value = res.d
      if (dataForm.value.RedeemType == 4 && dataForm.value.RedeemLink) {
        let jumpUrlRes = JSON.parse(dataForm.value.RedeemLink.JumpUrlRes)
        if (jumpUrlRes) {
          for (var key in jumpUrlRes) {
            var value = jumpUrlRes[key]
            if (value) {
              if (key == 'OptionLevel1') {
                // 确保属性是对象自身的，而不是继承自原型链
                jumpUrlRes[key] = parseInt(value)
              } else if (key == 'OptionLevel2') {
                // 确保属性是对象自身的，而不是继承自原型链
                jumpUrlRes[key] = parseInt(value)
              } else if (key == 'CmsType') {
                // 确保属性是对象自身的，而不是继承自原型链
                jumpUrlRes[key] = parseInt(value)
              }
            }
          }
        }
        sysRes.value = jumpUrlRes
      }
      if (dataForm.value.RedeemType == 1 && dataForm.value.RedeemVoucher) {
        tableData.value = [{ ...dataForm.value.RedeemVoucher }]
      }
    } else {
      ElMessage.error(res.e || '网络异常，请稍后重试')
    }
  }
  isUploading.value = false
})
</script>
<style scoped>
.help-inline {
  font-size: 13px;
  color: #737373;
  display: inline-block;
  padding-left: 5px;
  background-color: #ffffff;
}
/deep/ .iframe-container {
  margin: 0px !important;
  height: 100% !important;
}
/deep/ .iframe-container .el-dialog__body {
  max-height: unset !important;
  padding: 0px 20px !important;
}
</style>
