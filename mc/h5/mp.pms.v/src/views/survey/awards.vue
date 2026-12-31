<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-search-box">
        <el-form ref="settingFormRef" :model="settingForm" :rules="settingFormRules" label-width="170px" size="large">
          <el-alert
            title="问卷答题并发较多时，问卷网侧或会有推送延迟情况，可反馈用户稍后再进入问卷重新获取奖励"
            type="error" show-icon
            style="margin: 0 0 20px 20px;">
            <template #icon>
              <Bell />
            </template>
          </el-alert>
          <el-form-item label="积分" prop="hasBonus">
            <el-switch v-model="settingForm.hasBonus" @change="bonusChange" :disabled="!settingForm.isCanSettings" size="large" />
          </el-form-item>
          <el-form-item label="赠送积分" prop="bonus" v-if="settingForm.hasBonus" style="width: 20%">
            <el-input v-model="settingForm.bonus" size="default" clearable :disabled="!settingForm.isCanSettings" />
          </el-form-item>
          <el-form-item label="抽奖机会" prop="hasLottery">
            <el-switch
              v-model="settingForm.hasLottery"
              @change="lotteryChange"
              :disabled="settingForm.version != 1 || !settingForm.isCanSettings"
              size="large"
            />
          </el-form-item>
          <template v-if="settingForm.hasLottery && settingForm.version != 1">
            <el-form-item label="名称" prop="lotteryName" style="width: 40%">
              <el-input v-model="settingForm.lotteryName" disabled size="default" clearable />
            </el-form-item>
            <el-form-item label="链接" prop="lotteryUrl" style="width: 40%">
              <el-input v-model="settingForm.lotteryUrl" disabled size="default" clearable />
            </el-form-item>
            <el-form-item label="机会" prop="sendChance" style="width: 40%">
              <el-input v-model="settingForm.sendChance" disabled size="default" clearable />
            </el-form-item>
          </template>
          <el-form-item class="el-form-item-table" prop="gameList" style="width: 100%" v-if="settingForm.hasLottery && settingForm.version == 1">
            <div class="game-box">
              <el-table :data="settingForm.gameList" style="width: 100%">
                <el-table-column prop="gameTypeName" label="类型" width="120"></el-table-column>
                <el-table-column prop="gameId" label="游戏活动ID" width="120"></el-table-column>
                <el-table-column prop="gameName" label="游戏活动名称" width="200"></el-table-column>
                <el-table-column label="游戏有效期" width="340">
                  <template v-slot="scope"> {{ scope.row.startTime }} 至 {{ scope.row.endTime }} </template>
                </el-table-column>
                <el-table-column label="每人游戏机会(次)" width="180">
                  <template v-slot="scope">
                    <el-input-number
                      v-model="scope.row.times"
                      :disabled="!settingForm.isCanSettings"
                      controls-position="right"
                      :min="1"
                      :size="'small'"
                    ></el-input-number>
                  </template>
                </el-table-column>
                <el-table-column width="120" prop="operation" label="操作">
                  <template v-slot="scope">
                    <el-button type="text" size="small" :disabled="!settingForm.isCanSettings" @click="deleteGameHandle()">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
              <el-button
                plain
                size="small"
                class="game-bt"
                type="primary"
                :disabled="!settingForm.isCanSettings"
                v-if="!settingForm.gameList.length"
                @click="dialogGameInfoVisible = true"
                >添加游戏机会奖励</el-button
              >
            </div>
          </el-form-item>
          <el-form-item label="券" prop="hasVoucher">
            <el-switch v-model="settingForm.hasVoucher" @change="couponChange" :disabled="!settingForm.isCanSettings" size="large" />
          </el-form-item>
          <el-form-item class="el-form-item-table" prop="couponList" style="width: 100%" v-if="settingForm.hasVoucher">
            <div class="game-box">
              <el-table :data="settingForm.couponList" style="width: 100%">
                <el-table-column prop="RuleNo" label="券编号" width="200"></el-table-column>
                <el-table-column prop="Name" label="券名称" width="130"></el-table-column>
                <el-table-column prop="YXQ" label="有效期" width="180"></el-table-column>
                <el-table-column prop="StoreOverCount" label="可投放库存" width="110"></el-table-column>
                <el-table-column prop="PutOverCount" label="可用" width="80"></el-table-column>
                <el-table-column label="投放库存" width="180">
                  <template v-slot="scope">
                    <el-input-number
                      v-model="scope.row.PutCount"
                      controls-position="right"
                      :min="scope.row.MinCount"
                      :max="scope.row.MaxCount"
                      :size="'small'"
                      :disabled="!settingForm.isCanSettings"
                    ></el-input-number>
                  </template>
                </el-table-column>
                <el-table-column prop="CountPerPerson" label="每人领取数量" width="120"></el-table-column>
                <!-- <el-table-column prop="MallOrShopName" label="发放商" width="80"></el-table-column> -->
                <!-- <el-table-column prop="IsPwdForVerify" label="支持口令验证" width="120">
                  <template v-slot="scope">
                    <span v-if="scope.row.IsPwdForVerify">是</span>
                    <span v-else>否</span>
                  </template>
                </el-table-column> -->
                <el-table-column width="80" prop="operation" label="操作">
                  <template v-slot="scope">
                    <el-button type="text" :disabled="!settingForm.isCanSettings" size="small" @click="deleteCouponHandle()">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
              <el-button
                plain
                size="small"
                class="coupon-bt"
                type="primary"
                :disabled="!settingForm.isCanSettings"
                v-if="!settingForm.couponList.length"
                @click="dialogCouponInfoVisible = true"
                >添加券</el-button
              >
            </div>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" :disabled="!settingForm.isCanSettings" @click="submitForm(settingFormRef)">保存</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
    <!-- 游戏组件 -->
    <el-dialog title="选择游戏机会" v-model="dialogGameInfoVisible" width="90%">
      <iframe
        v-if="dialogGameInfoVisible"
        :src="gameiframeSrc"
        id="gameIframe"
        ref="gameIframe"
        @load="gameLoadHandle"
        style="width: 100%; min-height: 500px; border: 0 none; overflow-y: scroll"
      ></iframe>

      <div slot="footer" class="dialog-footer">
        <el-button @click="cancelGameHandle">取 消</el-button>
        <el-button type="primary" @click="confirmGameHandle">确 定</el-button>
      </div>
    </el-dialog>
    <!-- 券组件 -->
    <el-dialog title="选择券" v-model="dialogCouponInfoVisible" width="90%">
      <iframe
        v-if="dialogCouponInfoVisible"
        :src="couponiframeSrc"
        id="couponIframe"
        ref="couponIframe"
        style="width: 100%; min-height: 900px; border: 0 none; overflow-y: scroll"
      ></iframe>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive, inject } from 'vue'
import { Edit, Refresh } from '@element-plus/icons-vue'
import { setSurveyPrize, getSurveyPrizeInfo } from '@/api/survey'
import { ElMessage } from 'element-plus'
import type { ElForm } from 'element-plus'
import { useRoute } from 'vue-router'
import store from '@/store'
type FormInstance = InstanceType<typeof ElForm>
type FormRules = InstanceType<typeof ElForm>
const router = useRoute()
const reload: any = inject('reload')
const settingFormRef = ref<FormInstance>()
let dialogGameInfoVisible = ref(false)
let dialogCouponInfoVisible = ref(false)
let gameiframeSrc = ref('')
let couponiframeSrc = ref('')
let originalCoupon = reactive({
  ID: 0,
  putCount: 0,
})

let settingForm = reactive({
  hasBonus: false,
  hasLottery: false,
  hasVoucher: false,
  bonus: '',
  gameList: [],
  couponList: [],
  version: 1,
  lotteryUrl: '',
  lotteryName: '',
  sendChance: '',
  isCanSettings: true,
})

let gameSelected = reactive({
  gameTypeCode: '',
  gameTypeName: '',
  gameId: 0,
  gameName: '',
  startTime: '',
  endTime: '',
  times: 1,
  gameUrl: '',
})
let couponSelected = reactive({
  ID: 0,
  RuleNo: 0,
  Name: '',
  YXQ: '',
  Type: -1,
  StoreOverCount: 0,
  PutCount: 1,
  PutOverCount: 0,
  CountPerPerson: 1,
  MallOrShopName: '',
  IsPwdForVerify: false,
  PutCouponID: 0,
  MinCount: 1,
  MaxCount: 100,
})

const settingFormRules = reactive<FormRules>({
  bonus: [{ required: false, message: '请输入赠送积分', trigger: 'blur' }],
  gameList: [{ required: false, message: '请选择抽奖机会', trigger: 'blur' }],
  couponList: [{ required: false, message: '请添加券', trigger: 'blur' }],
})

const gameLoadHandle = (e) => {
  let hType = 0
  e.target.contentWindow.postMessage(
    {
      type: 'mp-gamemessage',
      fromSource: { hType },
    },
    '*'
  )
}

const listenerComponent = () => {
  window.addEventListener('message', (e: any) => {
    let { type, fromSource, searchData } = e.data
    if (type == 'mp-gamemessage') {
      gameSelected.gameTypeCode = searchData.LotteryType
      gameSelected.gameTypeName = fromSource.LotteryTypeName
      gameSelected.gameId = fromSource.LotteryID
      gameSelected.gameName = fromSource.LotteryName
      gameSelected.startTime = fromSource.StarTime
      gameSelected.endTime = fromSource.EndTime
      gameSelected.times = 1
      gameSelected.gameUrl = fromSource.Url
    }
    if (e.data.returnItem) {
      couponSelected.ID = e.data.returnItem.ID
      couponSelected.RuleNo = e.data.returnItem.RuleNo
      couponSelected.Name = e.data.returnItem.Name
      couponSelected.Type = e.data.returnItem.Type
      couponSelected.YXQ = e.data.returnItem.YXQ
      couponSelected.StoreOverCount = e.data.returnItem.StoreOverCount
      couponSelected.PutOverCount = e.data.returnItem.StoreOverCount
      couponSelected.MallOrShopName = e.data.returnItem.MallOrShopName
      couponSelected.IsPwdForVerify = e.data.returnItem.IsPwdForVerify
      couponSelected.MaxCount = e.data.returnItem.StoreOverCount
      settingForm.couponList.push(couponSelected)
      dialogCouponInfoVisible.value = false
    }
  })
}

const deleteGameHandle = () => {
  gameSelected.gameTypeCode = ''
  gameSelected.gameTypeName = ''
  gameSelected.gameId = 0
  gameSelected.gameName = ''
  gameSelected.startTime = ''
  gameSelected.endTime = ''
  gameSelected.times = 1
  gameSelected.gameUrl = ''
  settingForm.gameList = []
}

const deleteCouponHandle = () => {
  couponSelected.ID = 0
  couponSelected.RuleNo = 0
  couponSelected.Name = ''
  couponSelected.YXQ = ''
  couponSelected.Type = -1
  couponSelected.StoreOverCount = 0
  couponSelected.MallOrShopName = ''
  couponSelected.IsPwdForVerify = false
  couponSelected.PutCount = 1
  couponSelected.CountPerPerson = 1
  couponSelected.MinCount = 1
  settingForm.couponList = []
}

const cancelGameHandle = () => {
  dialogGameInfoVisible.value = false
  gameSelected.gameTypeCode = ''
  gameSelected.gameTypeName = ''
  gameSelected.gameId = 0
  gameSelected.gameName = ''
  gameSelected.startTime = ''
  gameSelected.endTime = ''
  gameSelected.times = 1
  gameSelected.gameUrl = ''
}

const confirmGameHandle = () => {
  dialogGameInfoVisible.value = false
  settingForm.gameList.push(gameSelected)
}

const bonusChange = (e) => {
  settingFormRules.bonus[0].required = e
}

const lotteryChange = (e) => {
  if (settingForm.version === 1) {
    settingFormRules.gameList[0].required = e
  }
}

const couponChange = (e) => {
  settingFormRules.couponList[0].required = e
}

const submitForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      setSurvey()
    } else {
      console.log('error submit!', fields)
    }
  })
}

const getSurveyInfo = async () => {
  let req = {
    mallID: store.getters.mallId,
    surveyID: router.query.id,
  }
  const res: any = await getSurveyPrizeInfo(req)
  if (res.d.bizCode === 1 && res.d.data) {
    settingForm.version = res.d.data.version
    settingForm.hasLottery = res.d.data.isSetLotteryChancePrize
    if (settingForm.version !== 1) {
      settingForm.lotteryName = res.d.data.lotteryName
      settingForm.lotteryUrl = res.d.data.lotteryUrl
      settingForm.sendChance = res.d.data.sendChance
    } else {
      gameSelected.gameTypeCode = res.d.data.gameTypeCode
      gameSelected.gameTypeName = res.d.data.gameTypeName
      gameSelected.gameId = res.d.data.lotteryID
      gameSelected.gameName = res.d.data.lotteryName
      gameSelected.startTime = res.d.data.startTime
      gameSelected.endTime = res.d.data.endTime
      gameSelected.times = res.d.data.sendChance
      gameSelected.gameUrl = res.d.data.lotteryUrl
      if (gameSelected.gameId) {
        settingForm.gameList.push(gameSelected)
      }
      settingFormRules.gameList[0].required = settingForm.hasLottery
    }
    couponSelected.ID = res.d.data.couponRuleID
    couponSelected.RuleNo = res.d.data.couponRuleNo
    couponSelected.Name = res.d.data.couponName
    couponSelected.Type = res.d.data.couponType
    couponSelected.YXQ = res.d.data.yxq
    couponSelected.StoreOverCount = res.d.data.storeOverCount
    couponSelected.MallOrShopName = res.d.data.mallOrShopName
    couponSelected.IsPwdForVerify = res.d.data.isPwdForVerify
    couponSelected.PutCouponID = res.d.data.putCouponID
    couponSelected.PutOverCount = res.d.data.putOverCount
    couponSelected.MaxCount = res.d.data.putCount + res.d.data.storeOverCount
    couponSelected.PutCount = res.d.data.putCount
    if (couponSelected.PutCouponID) {
      originalCoupon.ID = res.d.data.couponRuleID
      originalCoupon.putCount = res.d.data.putCount
    }
    if (couponSelected.ID) {
      settingForm.couponList.push(couponSelected)
    }
    settingForm.hasVoucher = res.d.data.isSetCouponPrize
    settingForm.hasBonus = res.d.data.isSetBonusPrize
    settingForm.bonus = res.d.data.bonus
    settingForm.isCanSettings = res.d.data.isCanSettings
    settingFormRules.bonus[0].required = settingForm.hasBonus
    settingFormRules.couponList[0].required = settingForm.hasVoucher
  }
}

const setSurvey = async () => {
  let req = {
    mallID: store.getters.mallId,
    surveyID: router.query.id,
    isSetBonusPrize: settingForm.hasBonus,
    bonus: settingForm.bonus,
    isSetLotteryChancePrize: settingForm.hasLottery,
    isSetCouponPrize: settingForm.hasVoucher,
    lotteryID: gameSelected.gameId,
    lotteryName: gameSelected.gameName,
    lotteryType: gameSelected.gameTypeCode,
    lotteryUrl: gameSelected.gameUrl,
    lotteryChance: gameSelected.times,
    couponRuleID: couponSelected.ID,
    couponRuleName: couponSelected.Name,
    couponRuleNo: couponSelected.RuleNo,
    couponType: couponSelected.Type,
    putCount: originalCoupon.ID === couponSelected.ID ? couponSelected.PutCount - originalCoupon.putCount : couponSelected.PutCount,
    putCouponID: couponSelected.PutCouponID,
    isOnlyChangeStoreCount: originalCoupon.ID === couponSelected.ID && couponSelected.PutCount !== originalCoupon.putCount,
  }
  const res: any = await setSurveyPrize(req)
  if (res.d.bizCode === 1) {
    ElMessage({
      message: '保存成功',
      type: 'success',
    })
    reload()
  } else {
    ElMessage.error(res.d.msg)
  }
}

onMounted(() => {
  // 初始进入后加载数据
  gameiframeSrc.value = `${process.env.VUE_APP_IFRAME_GAME_SRC}?mallID=${store.getters.mallId}&channelNo=${process.env.VUE_APP_AIM_GAME_CHANNEL_NO}`
  couponiframeSrc.value = `${process.env.VUE_APP_IFRAME_COUPON_SRC}?mallid=${store.getters.mallId}&platformsToShow="1,3"&orgurl=${document.location.origin}`
  listenerComponent()
  getSurveyInfo()
})
</script>
<style lang="scss" scoped>
.game-box {
  display: flex;
  flex-direction: column;
  width: 100%;
  overflow-x: auto;
  
  :deep(.el-table) {
    width: 100% !important;
    
    .el-table__header-wrapper {
      width: 100%;
      
      .el-table__header {
        width: 100% !important;
        table-layout: auto;
      }
    }
    
    .el-table__body-wrapper {
      width: 100%;
      
      .el-table__body {
        width: 100% !important;
      }
    }
  }
}
.game-bt {
  width: 12%;
  margin-top: 10px;
}
.coupon-bt {
  width: 5%;
  margin-top: 10px;
}
</style>
