<!--应用配置-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-search-box">
        <el-tabs v-model="activeName" v-loading="isUploading">
          <el-tab-pane label="基础属性" :name="1">
            <div class="mg-result-box">
              <div class="mg-tit-bar portlet-title">
                <h1>全局配置</h1>
              </div>
              <div class="formcontent" v-loading="isUploading">
                <el-form ref="formDataRef" :model="dataForm" label-width="200px" size="large" v-if="!isUploading">
                  <el-form-item label="使用推荐位：">
                    <el-button type="primary" @click="gotoRecommend" size="small">推荐位配置</el-button>
                  </el-form-item>
                  <el-form-item label="使用货币：" prop="IsUseBonusCoin">
                    <el-radio v-model="dataForm.IsUseBonusCoin" :label="true">积分</el-radio>
                  </el-form-item>
                  <el-form-item label="分类类型：" prop="IsGiftTypeHavePhoto">
                    <el-radio-group v-model="dataForm.IsGiftTypeHavePhoto">
                      <el-radio :label="true">有图</el-radio>
                      <el-radio :label="false">无图</el-radio>
                    </el-radio-group>
                  </el-form-item>
                  <el-form-item
                    label="用户单次可兑最大值："
                    prop="SigleExchangeMaxCount"
                    :rules="[{ required: true, message: '请填写用户单次可兑最大值', trigger: 'blur' }]"
                  >
                    <el-input-number v-model="dataForm.SigleExchangeMaxCount" :min="1" :max="99" :precision="0"></el-input-number>
                  </el-form-item>
                  <el-form-item label="防刷验证：" prop="IsCaptcha">
                    <el-switch v-model="dataForm.IsCaptcha"> </el-switch>
                    <span class="help-inline">开启后用户防刷险证通过后方参与下单 </span>
                  </el-form-item>
                  <el-form-item label="过期退还库存：" prop="IsExpiredReturnStock" :style="dataForm.IsExpiredReturnStock ? 'margin-bottom: 0px' : ''">
                    <template #label>
                      <span style="display: flex; align-items: center"
                        >过期退还库存
                        <el-tooltip content="仅第三方礼品可用" placement="right"
                          ><el-icon><QuestionFilled /></el-icon
                        ></el-tooltip>
                        ：</span
                      >
                    </template>
                    <el-switch v-model="dataForm.IsExpiredReturnStock"></el-switch>
                  </el-form-item>
                  <el-form-item label="" prop="IsReturnStockAndFee" v-if="dataForm.IsExpiredReturnStock">
                    <el-checkbox v-model="dataForm.IsReturnStockAndFee">退库存且退还积分</el-checkbox>
                  </el-form-item>
                  <el-form-item label="库存提醒：" prop="IsOpenStockReminder">
                    <el-switch v-model="dataForm.IsOpenStockReminder" @change="switchChange($event, 'StockReminder')"></el-switch>
                  </el-form-item>
                  <el-form-item
                    label=""
                    prop="StockReminder.Count"
                    v-if="dataForm.IsOpenStockReminder"
                    :rules="[{ required: true, message: '请填写库存数量', trigger: 'blur' }]"
                  >
                    库存数量低于:&nbsp; &nbsp;
                    <el-input-number v-model="dataForm.StockReminder.Count" style="margin: 0px 5px" :min="0" :precision="0"></el-input-number>&nbsp;
                    &nbsp;时提醒
                  </el-form-item>
                  <el-form-item
                    label=""
                    prop="StockReminder.MobileList"
                    v-if="dataForm.IsOpenStockReminder"
                    :rules="[{ required: true, message: '请填写提醒联系人', trigger: 'blur' }]"
                    class="el-form-item-custom__error"
                  >
                    提醒联系人: &nbsp; &nbsp;<el-input v-model="dataForm.StockReminder.MobileList" style="width: 180px"></el-input>
                  </el-form-item>
                  <el-form-item
                    label=""
                    prop="StockReminder.StartHour"
                    v-if="dataForm.IsOpenStockReminder"
                    :rules="[{ validator: validateStockReminder, trigger: 'change' }]"
                    class="el-form-item-custom__error"
                  >
                    提醒时段
                    <el-tooltip content="开启后在提醒时段内每整点提醒一次当前礼品库存低于*的礼品数量" placement="right"
                      ><el-icon style="color: #606266"><QuestionFilled /></el-icon></el-tooltip
                    >: 每日&nbsp; &nbsp;
                    <el-input-number v-model="dataForm.StockReminder.StartHour" :min="0" :max="24" :precision="0"></el-input-number>
                    &nbsp; &nbsp;时至&nbsp; &nbsp;
                    <el-input-number v-model="dataForm.StockReminder.EndHour" :min="0" :max="24" :precision="0"></el-input-number>
                    &nbsp; &nbsp; 时
                  </el-form-item>
                  <el-form-item label="到货通知：" prop="IsArrivalNotice">
                    <template #label>
                      <span style="display: flex; align-items: center"
                        >到货通知
                        <el-tooltip
                          content="若支持到货通知，则C端已售罄的礼品（库存为0）详情页显示【到货通知】按钮；用户点击【到货通知】后，当项目补充了礼品库存，系统将会推送消息通知用户可以兑换。"
                          placement="right"
                          ><el-icon><QuestionFilled /></el-icon
                        ></el-tooltip>
                        ：</span
                      >
                    </template>
                    <el-switch v-model="dataForm.IsArrivalNotice"></el-switch>
                  </el-form-item>
                  <el-form-item label="展示活动倒计时：" prop="IsShowCountdown" style="margin-bottom: 0px">
                    <el-switch v-model="dataForm.IsShowCountdown"></el-switch>
                    <span class="help-inline" style="color: red">该功能仅支持小程序（限2.5.63及以上版本） </span>
                  </el-form-item>
                  <el-form-item label="" prop="IsShowCountdownByList" v-if="dataForm.IsShowCountdown">
                    <el-checkbox v-model="dataForm.IsShowCountdownByList">列表页不展示倒计时</el-checkbox>
                  </el-form-item>
                  <!-- <el-form-item label="AI帮写：" prop="IsShowAIHelpWrite" v-if="checkPermission('AIHelpWrite')">
                    <el-switch v-model="dataForm.IsShowAIHelpWrite"></el-switch> <span class="help-inline">开启后礼品创建时礼品名称支持AI帮写</span>
                  </el-form-item> -->
                  <el-form-item label="图片定制尺寸管理：" prop="IsShowAIHelpWrite" style="margin-bottom: 0px" v-if="checkPermission('CustomPageSize')">
                    <span class="help-inline" style="color: red">
                      以下图片尺寸配置，主要针对C端定制样式场景，标准样式请勿调整此配置，否则可能导致图片显示异常;
                    </span>
                  </el-form-item>
                  <el-form-item label="" prop="PhotoSize" style="margin-bottom: 0px" v-if="checkPermission('CustomPageSize')">
                    <div>礼品头图尺寸：</div>
                    <div>
                      <el-input-number
                        v-model="dataForm.PhotoSize.Width"
                        style="margin: 0px 5px; width: 180px"
                        size="small"
                        controls-position="right"
                        :min="0"
                      ></el-input-number>
                      X
                      <el-input-number
                        v-model="dataForm.PhotoSize.Height"
                        style="margin: 0px 5px; width: 180px"
                        size="small"
                        controls-position="right"
                        :min="0"
                      ></el-input-number>
                      px
                    </div>
                  </el-form-item>
                  <el-form-item label="" prop="ThumbnailSize" style="margin-bottom: 0px" v-if="checkPermission('CustomPageSize')">
                    <div>列表图尺寸：</div>
                    <div>
                      <el-input-number
                        v-model="dataForm.ThumbnailSize.Width"
                        style="margin: 0px 5px; width: 180px"
                        size="small"
                        controls-position="right"
                        :min="0"
                      ></el-input-number>
                      X
                      <el-input-number
                        v-model="dataForm.ThumbnailSize.Height"
                        style="margin: 0px 5px; width: 180px"
                        size="small"
                        controls-position="right"
                        :min="0"
                      >
                      </el-input-number>
                      px
                    </div>
                  </el-form-item>
                  <el-form-item label="" prop="ThumbnailSize" v-if="checkPermission('CustomPageSize')">
                    <el-link type="primary" @click="resetPhopSize">重置为默认尺寸</el-link>
                  </el-form-item>
                  <el-form-item label="兑换须知：" prop="ExchangeNotes">
                    <mcAiEditor v-model="dataForm.ExchangeNotes" :init="{ images_upload_url: config.uploadUrl }"></mcAiEditor>
                  </el-form-item>
                  <h2 class="sub-title">分享信息(积分换礼首页)</h2>
                  <hr />
                  <el-form-item label="图片：" prop="ShareContent.Photo">
                    <custom-upload
                      :height="400"
                      :width="500"
                      :showStyWidth="250"
                      :showStyHeight="200"
                      fieldKey="Photo"
                      v-model="dataForm.ShareContent"
                      tipwidth="375px"
                      takeCare="图片尺寸：500*400；图片格式支持：PNG、JPG、JPEG；最大支持4M"
                    ></custom-upload>
                  </el-form-item>
                  <el-form-item label="转发标题：" prop="ShareContent.Title">
                    <el-input v-model="dataForm.ShareContent.Title" style="width: 700px"></el-input>
                  </el-form-item>
                  <el-form-item label="转发内容：" prop="ShareContent.Content">
                    <el-input v-model="dataForm.ShareContent.Content" style="width: 700px"></el-input>
                  </el-form-item>
                  <el-form-item style="margin-top: 20px">
                    <el-button type="primary" @click="saveGift(formDataRef, 1)">保存</el-button>
                  </el-form-item>
                </el-form>
              </div>
            </div>
          </el-tab-pane>
          <el-tab-pane label="高级属性" :name="2">
            <div class="mg-result-box">
              <div class="mg-tit-bar portlet-title">
                <h1>高级属性配置</h1>
              </div>
              <div class="formcontent">
                <el-form ref="formDataRef2" :model="dataForm" label-width="200px" size="large" v-if="!isUploading">
                  <el-form-item label="是否支持混合支付：" prop="PayType">
                    <el-switch v-model="dataForm.PayType" :active-value="1" :inactive-value="0"></el-switch>
                  </el-form-item>
                  <el-form-item label="是否支持快递：" prop="IsSupportExpress">
                    <el-switch v-model="dataForm.IsSupportExpress"> </el-switch>
                  </el-form-item>
                  <el-form-item style="margin-top: 20px">
                    <el-button type="primary" @click="saveGift(formDataRef2, 2)">保存</el-button>
                  </el-form-item>
                </el-form>
              </div>
            </div>
          </el-tab-pane>
        </el-tabs>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { defineComponent, onMounted, reactive, ref } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessageBox, ElMessage } from 'element-plus'
import { getConfig, updateConfig } from '@/api/gift'
import customUpload from '@/components/customUpload/index.vue'
import config from '@/utils/config'
import { mcAiEditor } from 'mc_editor_v3'

const components = {
  customUpload,
}
const formDataRef = ref<FormInstance>()
const formDataRef2 = ref<FormInstance>()
const route = useRoute()
let mallId: any = route.query.mallId
const activeName = ref(1)
const isUploading = ref(true)
let dataForm = ref({
  ID: 0,
  MallID: mallId,
  IsUseBonusCoin: true,
  IsGiftTypeHavePhoto: false,
  SigleExchangeMaxCount: 0,
  IsCaptcha: false,
  IsExpiredReturnStock: true,
  IsReturnStockAndFee: false,
  IsOpenStockReminder: true,
  StockReminder: {
    Count: 0,
    MobileList: '',
    StartHour: undefined,
    EndHour: undefined,
  },
  IsArrivalNotice: false,
  IsShowCountdown: true,
  IsShowCountdownByList: false,
  IsShowAIHelpWrite: false,
  PhotoSize: {
    Width: 750,
    Height: 320,
  },
  ThumbnailSize: {
    Width: 375,
    Height: 375,
  },
  ShareContent: {
    Title: '',
    Content: '',
    Photo: '',
  },
  ExchangeNotes: '',
  PayType: false,
  IsSupportExpress: false,
})
//验证

let validateStockReminder = (rule: any, value: any, callback: any) => {
  if (dataForm.value.IsOpenStockReminder) {
    if (!dataForm.value.StockReminder) {
      callback(new Error('请完善库存提醒'))
    }
    let startHour = dataForm.value.StockReminder.StartHour
    let endHour = dataForm.value.StockReminder.EndHour
    if (startHour == undefined || endHour == undefined) {
      callback(new Error('请完善库存提醒'))
    } else if (endHour <= startHour) {
      callback(new Error('结束时段须大于开始时段'))
    } else {
      callback()
    }
  } else {
    callback()
  }
}
let getGiftConfig = async () => {
  let res: any = await getConfig({ MallID: mallId })
  isUploading.value = false
  if (res.m == 1) {
    var data = res.d
    data.IsShowCountdownByList = !data.IsShowCountdownByList
    if (!data.ShareContent) {
      data.ShareContent = {
        Title: '',
        Content: '',
        Photo: '',
      }
    }
    dataForm.value = data
  }
}

//开关变更事件
let switchChange = async (val: any, field: string) => {
  if (field == 'StockReminder') {
    var stockReminder = dataForm.value.StockReminder
    if (!stockReminder) {
      stockReminder = {
        Count: 0,
        MobileList: '',
        StartHour: undefined,
        EndHour: undefined,
      }
      dataForm.value.StockReminder = stockReminder
    }
  }
}

//跳转推荐位配置
let gotoRecommend = () => {
  window.open(`${config.contentUrl}/Recommend/Recommend/List?mallID=${mallId}&groupID=7`)
}

//图片变更
let sharePhoto = (val: any) => {
  var shareContent = dataForm.value.ShareContent
  if (!shareContent) {
    shareContent = {
      Title: '',
      Content: '',
      Photo: '',
    }
  }
  shareContent.Photo = val
  dataForm.value.ShareContent = shareContent
}

let saveGift = async (formEl: FormInstance | undefined, type: any) => {
  if (!formEl) return
  await formEl.validate(async (valid: any, fields: any) => {
    if (valid) {
      isUploading.value = true
      var postData = { ...dataForm.value, Type: type }
      postData.IsShowCountdownByList = !postData.IsShowCountdownByList
      let res: any = await updateConfig(postData)
      if (res.m == 1) {
        getGiftConfig()
      } else {
        ElMessage.error(res.e || '网络异常，请稍后重试')
        isUploading.value = false
      }
    } else {
      console.log('error submit!', fields)
    }
  })
}
//重置图片尺寸
let resetPhopSize = () => {
  dataForm.value.PhotoSize = {
    Width: 750,
    Height: 320,
  }
  dataForm.value.ThumbnailSize = {
    Width: 375,
    Height: 375,
  }
}
onMounted(() => {
  getGiftConfig()
})
</script>
<style scoped>
.el-tabs /deep/ .el-tabs__header {
  margin: 0px !important;
}
.el-tabs /deep/ .el-tabs__content {
  padding: 10px 0px !important;
}
.el-tabs /deep/ .mg-result-box {
  padding: 0px 0px !important;
}
.portlet-title {
  background: #eee !important;
  color: #666;
  border-bottom: none;
  margin-bottom: 10px;
}
.portlet-title h1 {
  font-size: 16px !important;
  color: #666 !important;
  font-weight: normal;
}
.help-inline {
  font-size: 13px;
  color: #737373;
  display: inline-block;
  padding-left: 5px;
  background-color: #ffffff;
}
hr {
  height: 1px;
  border: 0;
  background: #e9e9e9;
  margin: 0 0 16px 0;
  clear: both;
}
.sub-title {
  font-size: 21px;
  font-weight: normal;
  color: #333;
  margin: 0 0 10px 0;
}
.el-form-item-custom__error /deep/.el-form-item__error {
  color: #f56c6c;
  font-size: 12px;
  line-height: 14px;
  padding-top: 0px;
  padding-left: 5px;
  position: unset;
  top: 100%;
  left: 380px;
}
</style>
