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
            type="error" 
            show-icon
            style="margin: 0 0 20px 20px;">
            <template slot="icon">
              <i class="el-icon-bell" style="color: #f56c6c;"></i>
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
                  <template slot-scope="scope"> {{ scope.row.startTime }} 至 {{ scope.row.endTime }} </template>
                </el-table-column>
                <el-table-column label="每人游戏机会(次)" width="180">
                  <template slot-scope="scope">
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
                  <template slot-scope="">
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
                  <template slot-scope="scope">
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
                  <template slot-scope="scope">
                    <span v-if="scope.row.IsPwdForVerify">是</span>
                    <span v-else>否</span>
                  </template>
                </el-table-column> -->
                <el-table-column width="80" prop="operation" label="操作">
                  <template slot-scope="">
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
            <el-button 
              type="primary" 
              :disabled="!settingForm.isCanSettings" 
              @click="submitForm()"
              :loading="loading">
              保存
            </el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
    <!-- 游戏组件 -->
    <el-dialog title="选择游戏机会" :visible.sync="dialogGameInfoVisible" width="90%">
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
    <el-dialog title="选择券" :visible.sync="dialogCouponInfoVisible" width="90%">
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

<script>
import { setSurveyPrize, getSurveyPrizeInfo } from '@/api/survey'
import { Message } from 'element-ui'
import config from '@/utils/config'

export default {
  name: 'SurveyAwards',
  data() {
    return {
      loading: false,
      dialogGameInfoVisible: false,
      dialogCouponInfoVisible: false,
      gameiframeSrc: '',
      couponiframeSrc: '',
      originalCoupon: {
        ID: 0,
        putCount: 0,
      },
      settingForm: {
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
      },
      gameSelected: {
        gameTypeCode: '',
        gameTypeName: '',
        gameId: 0,
        gameName: '',
        startTime: '',
        endTime: '',
        times: 1,
        gameUrl: '',
      },
      couponSelected: {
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
      },
      settingFormRules: {
        bonus: [{ required: false, message: '请输入赠送积分', trigger: 'blur' }],
        gameList: [{ required: false, message: '请选择抽奖机会', trigger: 'change' }],
        couponList: [{ required: false, message: '请添加券', trigger: 'change' }],
      }
    }
  },

  methods: {
    gameLoadHandle(e) {
      let hType = 0
      e.target.contentWindow.postMessage(
        {
          type: 'mp-gamemessage',
          fromSource: { hType },
        },
        '*'
      )
    },

    listenerComponent() {
      window.addEventListener('message', (e) => {
        let { type, fromSource, searchData } = e.data
        if (type == 'mp-gamemessage') {
          this.gameSelected.gameTypeCode = searchData.LotteryType
          this.gameSelected.gameTypeName = fromSource.LotteryTypeName
          this.gameSelected.gameId = fromSource.LotteryID
          this.gameSelected.gameName = fromSource.LotteryName
          this.gameSelected.startTime = fromSource.StarTime
          this.gameSelected.endTime = fromSource.EndTime
          this.gameSelected.times = 1
          this.gameSelected.gameUrl = fromSource.Url
        }
        if (e.data.returnItem) {
          this.couponSelected.ID = e.data.returnItem.ID
          this.couponSelected.RuleNo = e.data.returnItem.RuleNo
          this.couponSelected.Name = e.data.returnItem.Name
          this.couponSelected.Type = e.data.returnItem.Type
          this.couponSelected.YXQ = e.data.returnItem.YXQ
          this.couponSelected.StoreOverCount = e.data.returnItem.StoreOverCount
          this.couponSelected.PutOverCount = e.data.returnItem.StoreOverCount
          this.couponSelected.MallOrShopName = e.data.returnItem.MallOrShopName
          this.couponSelected.IsPwdForVerify = e.data.returnItem.IsPwdForVerify
          this.couponSelected.MaxCount = e.data.returnItem.StoreOverCount
          this.settingForm.couponList.push(this.couponSelected)
          this.dialogCouponInfoVisible = false
        }
      })
    },

    deleteGameHandle() {
      this.gameSelected.gameTypeCode = ''
      this.gameSelected.gameTypeName = ''
      this.gameSelected.gameId = 0
      this.gameSelected.gameName = ''
      this.gameSelected.startTime = ''
      this.gameSelected.endTime = ''
      this.gameSelected.times = 1
      this.gameSelected.gameUrl = ''
      this.settingForm.gameList = []
    },

    deleteCouponHandle() {
      this.couponSelected.ID = 0
      this.couponSelected.RuleNo = 0
      this.couponSelected.Name = ''
      this.couponSelected.YXQ = ''
      this.couponSelected.Type = -1
      this.couponSelected.StoreOverCount = 0
      this.couponSelected.MallOrShopName = ''
      this.couponSelected.IsPwdForVerify = false
      this.couponSelected.PutCount = 1
      this.couponSelected.CountPerPerson = 1
      this.couponSelected.MinCount = 1
      this.settingForm.couponList = []
    },

    cancelGameHandle() {
      this.dialogGameInfoVisible = false
      this.gameSelected.gameTypeCode = ''
      this.gameSelected.gameTypeName = ''
      this.gameSelected.gameId = 0
      this.gameSelected.gameName = ''
      this.gameSelected.startTime = ''
      this.gameSelected.endTime = ''
      this.gameSelected.times = 1
      this.gameSelected.gameUrl = ''
    },

    confirmGameHandle() {
      this.dialogGameInfoVisible = false
      this.settingForm.gameList.push(this.gameSelected)
    },

    bonusChange(e) {
      this.settingFormRules.bonus[0].required = e
    },

    lotteryChange(e) {
      if (this.settingForm.version === 1) {
        this.settingFormRules.gameList[0].required = e
      }
    },

    couponChange(e) {
      this.settingFormRules.couponList[0].required = e
    },

    submitForm() {
      if (!this.$refs.settingFormRef) {
        console.error('settingFormRef is not available')
        return
      }
      this.$refs.settingFormRef.validate((valid, fields) => {
        if (valid) {
          this.loading = true
          this.setSurvey()
        } else {
          console.log('error submit!', fields)
          this.$message.error('表单验证失败，请检查输入内容')
          this.loading = false
        }
      })
    },

    async getSurveyInfo() {
      let req = {
        mallID: this.$store.getters.mallId,
        surveyID: this.$route.query.id,
      }
      const res = await getSurveyPrizeInfo(req)
      if (res.d.bizCode === 1 && res.d.data) {
        this.settingForm.version = res.d.data.version
        this.settingForm.hasLottery = res.d.data.isSetLotteryChancePrize
        if (this.settingForm.version !== 1) {
          this.settingForm.lotteryName = res.d.data.lotteryName
          this.settingForm.lotteryUrl = res.d.data.lotteryUrl
          this.settingForm.sendChance = res.d.data.sendChance
        } else {
          this.gameSelected.gameTypeCode = res.d.data.gameTypeCode
          this.gameSelected.gameTypeName = res.d.data.gameTypeName
          this.gameSelected.gameId = res.d.data.lotteryID
          this.gameSelected.gameName = res.d.data.lotteryName
          this.gameSelected.startTime = res.d.data.startTime
          this.gameSelected.endTime = res.d.data.endTime
          this.gameSelected.times = res.d.data.sendChance
          this.gameSelected.gameUrl = res.d.data.lotteryUrl
          if (this.gameSelected.gameId) {
            this.settingForm.gameList.push(this.gameSelected)
          }
          this.settingFormRules.gameList[0].required = this.settingForm.hasLottery
        }
        this.couponSelected.ID = res.d.data.couponRuleID
        this.couponSelected.RuleNo = res.d.data.couponRuleNo
        this.couponSelected.Name = res.d.data.couponName
        this.couponSelected.Type = res.d.data.couponType
        this.couponSelected.YXQ = res.d.data.yxq
        this.couponSelected.StoreOverCount = res.d.data.storeOverCount
        this.couponSelected.MallOrShopName = res.d.data.mallOrShopName
        this.couponSelected.IsPwdForVerify = res.d.data.isPwdForVerify
        this.couponSelected.PutCouponID = res.d.data.putCouponID
        this.couponSelected.PutOverCount = res.d.data.putOverCount
        this.couponSelected.MaxCount = res.d.data.putCount + res.d.data.storeOverCount
        this.couponSelected.PutCount = res.d.data.putCount
        if (this.couponSelected.PutCouponID) {
          this.originalCoupon.ID = res.d.data.couponRuleID
          this.originalCoupon.putCount = res.d.data.putCount
        }
        if (this.couponSelected.ID) {
          this.settingForm.couponList.push(this.couponSelected)
        }
        this.settingForm.hasVoucher = res.d.data.isSetCouponPrize
        this.settingForm.hasBonus = res.d.data.isSetBonusPrize
        this.settingForm.bonus = res.d.data.bonus
        this.settingForm.isCanSettings = res.d.data.isCanSettings
        this.settingFormRules.bonus[0].required = this.settingForm.hasBonus
        this.settingFormRules.couponList[0].required = this.settingForm.hasVoucher
      }
    },

    async setSurvey() {
      try {
        let req = {
          mallID: this.$store.getters.mallId,
          surveyID: this.$route.query.id,
          isSetBonusPrize: this.settingForm.hasBonus,
          bonus: this.settingForm.bonus,
          isSetLotteryChancePrize: this.settingForm.hasLottery,
          isSetCouponPrize: this.settingForm.hasVoucher,
          lotteryID: this.gameSelected.gameId,
          lotteryName: this.gameSelected.gameName,
          lotteryType: this.gameSelected.gameTypeCode,
          lotteryUrl: this.gameSelected.gameUrl,
          lotteryChance: this.gameSelected.times,
          couponRuleID: this.couponSelected.ID,
          couponRuleName: this.couponSelected.Name,
          couponRuleNo: this.couponSelected.RuleNo,
          couponType: this.couponSelected.Type,
          putCount: this.originalCoupon.ID === this.couponSelected.ID ? this.couponSelected.PutCount - this.originalCoupon.putCount : this.couponSelected.PutCount,
          putCouponID: this.couponSelected.PutCouponID,
          isOnlyChangeStoreCount: this.originalCoupon.ID === this.couponSelected.ID && this.couponSelected.PutCount !== this.originalCoupon.putCount,
        }
        const res = await setSurveyPrize(req)
        if (res.d.bizCode === 1) {
          this.$message({
            message: '保存成功',
            type: 'success',
          })
          // 重新加载数据
          this.getSurveyInfo()
        } else {
          this.$message.error(res.d.msg || '保存失败')
        }
      } catch (error) {
        console.error('保存失败:', error)
        this.$message.error('保存失败，请稍后重试')
      } finally {
        this.loading = false
      }
    }
  },

  mounted() {
    // 初始进入后加载数据
    this.gameiframeSrc = `${config.iframeGameSrc}?mallID=${this.$store.getters.mallId}&channelNo=${process.env.VUE_APP_AIM_GAME_CHANNEL_NO}`
    this.couponiframeSrc = `${config.iframeCouponSrc}?mallid=${this.$store.getters.mallId}&platformsToShow="1,3"&orgurl=${document.location.origin}`
    this.listenerComponent()
    this.getSurveyInfo()
  }
}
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
