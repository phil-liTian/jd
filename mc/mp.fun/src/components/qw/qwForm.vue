<!--
 * @Descripttion: 
 * @Author: yangbinbin
 * @Date: 2023-03-30 15:44:07
 * @LastEditors: yangbinbin
 * @LastEditTime: 2023-07-14 14:52:27
-->
<template>
  <div @click="_click">
    <el-form :model="formData1" label-width="250px" :disabled="!disabled">
      <el-form-item label="参与门槛限制">
        <el-switch v-model="formData1.IsOpenJoinThreshold" :disabled="details.Status != 0"></el-switch>
        <span style="margin-left: 10px">抽奖机会的发放、赠送、购买仅限于符合参与门槛的用户。若要设置门槛限制，请在相关发送渠道中说明。</span>
      </el-form-item>
      <el-form-item label="" prop="ThresholdType">
        <div>
          <el-radio :disabled="!formData1.IsOpenJoinThreshold || details.Status != 0" v-model="formData1.ThresholdType" @input="changeRadio" :label="1"
            >添加过指定企微客户联系人方可参加</el-radio
          >
          <el-button
            :disabled="formData1.ThresholdType != 1 || !formData1.IsOpenJoinThreshold"
            size="mini"
            type="primary"
            @click="show('type1', 'ThresholdFirstID')"
            >配置企微客户联系人</el-button
          >
          <el-tooltip
            class="item"
            effect="dark"
            content="此处配置的企微客户联系人用于C端校验，用户只需添加过圈定的客户联系人中的任意一个即可参加"
            placement="top-start"
          >
            <i class="el-icon-info"></i>
          </el-tooltip>
          <el-button
            style="margin-left: 10px;"
            :disabled="formData1.ThresholdType != 1 || !formData1.IsOpenJoinThreshold"
            size="mini"
            type="primary"
            @click="show('type4', 'ThresholdSecondID')"
            >选择联系人企微二维码</el-button
          >
          <el-tooltip class="item" effect="dark" content="小程序环境下，当用户尚未添加企微客户联系人时，展示于游戏活动页面引导用户添加" placement="top-start">
            <i class="el-icon-info"></i>
          </el-tooltip>
          <span style="margin-left: 10px;color:red;">联系人二维码关联的企微客户联系人需与此处配置的企微客户联系人保持一致</span>
        </div>
        <div v-if="false">
          <el-radio :disabled="!formData1.IsOpenJoinThreshold || details.Status != 0" v-model="formData1.ThresholdType" @input="changeRadio" :label="2"
            >添加过指定企微群方可参加</el-radio
          >
          <el-button
            :disabled="formData1.ThresholdType != 2 || !formData1.IsOpenJoinThreshold"
            size="mini"
            type="primary"
            @click="show('type3', 'ThresholdFirstID')"
            >配置企微群</el-button
          >
          <el-tooltip class="item" effect="dark" content="此处配置的企微群用于C端校验，用户只需添加过圈定的企微群中的任意一个即可参加" placement="top-start">
            <i class="el-icon-info"></i>
          </el-tooltip>
          <el-button
            style="margin-left: 10px;"
            :disabled="formData1.ThresholdType != 2 || !formData1.IsOpenJoinThreshold"
            size="mini"
            type="primary"
            @click="show('type5', 'ThresholdSecondID')"
            >选择企微群二维码</el-button
          >
          <el-tooltip class="item" effect="dark" content="小程序环境下，当用户尚未添加企微群时，展示于游戏活动页面引导用户入群" placement="top-start">
            <i class="el-icon-info"></i>
          </el-tooltip>
          <span style="margin-left: 10px;color:red;">企微群二维码关联的企微群需与此处配置的企微群保持一致，且企微群二维码不得设置群满员自动开新群</span>
        </div>
        <div>
          <el-radio :disabled="!formData1.IsOpenJoinThreshold || details.Status != 0" v-model="formData1.ThresholdType" @input="changeRadio" :label="3"
            >指定企微客户方可参加</el-radio
          >
          <el-button
            :disabled="formData1.ThresholdType != 3 || !formData1.IsOpenJoinThreshold"
            size="mini"
            type="primary"
            @click="show('type2', 'ThresholdFirstID')"
            >配置企微客户</el-button
          >
        </div>
      </el-form-item>
      <el-form-item label="机会加赠" v-if="!this.formData1.IsNotShowChanceAdd">
        <span style="margin-left: 10px;color:red;">仅微信小程序环境下生效</span>
      </el-form-item>

      <el-form-item label="" prop="IsOpenAddWeComContacts" v-if="!this.formData1.IsNotShowChanceAdd">
        <el-switch v-model="formData1.IsOpenAddWeComContacts" :disabled="details.Status != 0"></el-switch>
        <span class="mg-l-10"> 添加指定企微客户联系人额外获得 </span>
        <el-input-number
          :disabled="!this.formData1.IsOpenAddWeComContacts || details.Status != 0"
          v-Int
          :min="1"
          :max="999"
          v-model="formData1.WeComContactsSendChance"
          :controls="false"
        ></el-input-number>
        <span class="mg-l-10">
          次机会
        </span>
        <el-button :disabled="!formData1.IsOpenAddWeComContacts" size="mini" type="primary" @click="show('type1', 'WeComContactsConfig')"
          >配置企微客户联系人</el-button
        >
        <el-tooltip
          class="item"
          effect="dark"
          content="此处配置的企微客户联系人用于C端校验，用户仅可通过本活动添加圈定的客户联系人中的任意一个才可获得机会，且不可重复获得"
          placement="top-start"
        >
          <i class="el-icon-info"></i>
        </el-tooltip>
        <el-button
          style="margin-left: 10px;"
          :disabled="!formData1.IsOpenAddWeComContacts"
          size="mini"
          type="primary"
          @click="show('type4', 'WeComContactsQrCode')"
          >选择联系人企微二维码</el-button
        >
        <el-tooltip
          class="item"
          effect="dark"
          content="小程序环境下，当用户尚未添加企微客户联系人时，展示于游戏活动页面引导用户添加获取机会"
          placement="top-start"
        >
          <i class="el-icon-info"></i>
        </el-tooltip>
        <span style="margin-left: 10px;color:red;">联系人二维码关联的企微客户联系人需与此处配置的企微客户联系人保持一致</span>
      </el-form-item>

      <el-form-item label="" prop="IsOpenAddWeComCrowd" v-if="false">
        <el-switch v-model="formData1.IsOpenAddWeComCrowd" :disabled="details.Status != 0"></el-switch>
        <span class="mg-l-10"> 添加指定企微群额外获得 </span>
        <el-input-number
          :disabled="!this.formData1.IsOpenAddWeComCrowd || details.Status != 0"
          v-Int
          :min="1"
          :max="999"
          v-model="formData1.WeComCrowdSendChance"
          :controls="false"
        ></el-input-number>
        <span class="mg-l-10">
          次机会
        </span>
        <el-button :disabled="!formData1.IsOpenAddWeComCrowd" size="mini" type="primary" @click="show('type3', 'WeComCrowdConfig')">配置企微群</el-button>
        <el-tooltip
          class="item"
          effect="dark"
          content="此处配置的企微群用于C端校验，用户仅可通过本活动添加圈定的企微群中的任意一个才可获得机会，且不可重复获得"
          placement="top-start"
        >
          <i class="el-icon-info"></i>
        </el-tooltip>
        <el-button style="margin-left: 10px;" :disabled="!formData1.IsOpenAddWeComCrowd" size="mini" type="primary" @click="show('type5', 'WeComCrowdQrCode')"
          >选择企微群二维码</el-button
        >
        <el-tooltip class="item" effect="dark" content="小程序环境下，当用户尚未添加企微群时，展示于游戏活动页面引导用户添加获取机会" placement="top-start">
          <i class="el-icon-info"></i>
        </el-tooltip>
        <span style="margin-left: 10px;color:red;">企微群二维码关联的企微群需与此处配置的企微群保持一致，且企微群二维码不得设置群满员自动开新群</span>
      </el-form-item>
    </el-form>
    <!-- 客户联系人列表 -->
    <wecom :type="popType" :selectId="id" v-if="popShow" @close="close" @getData="setTypeData" :status="details.Status" />
    <!-- 客户列表 -->
    <!-- <wecom :type="'type2'" :selectId="id" v-if="show" @close="close" @getData="setType1Data" /> -->
    <!-- 客户群 -->
    <!-- <wecom :type="'type3'" :selectId="id" v-if="show" @close="close" @getData="setType1Data" /> -->
    <!-- 联系人企微二维码 -->
    <!-- <wecom :type="'type4'" :selectId="selectCode1" v-if="qunShow" @close="closeQun" @getData="setCode1Data" /> -->
    <!-- 企微群二维码 -->
    <!-- <wecom :type="'type5'" :selectId="selectCode2" v-if="qunShow" @close="closeQun" @getData="setCode2Data" /> -->
  </div>
</template>
<script>
import { mapGetters } from 'vuex'
import { getWecomConfig } from '@/api/lottery/command'
import wecom from './wecom'
export default {
  props: {
    selectId: String,
    type: String,
    details: Object,
    formData: {
      type: Object,
      default() {
        return {
          IsNotShowChanceAdd:false,
          IsOpenJoinThreshold: false,
          ThresholdType: 0,
          IsOpenAddWeComContacts: false,
          WeComContactsSendChance: 1,
          IsOpenAddWeComCrowd: 1,
          IsOpenAddWeComCrowd: false,
          WeComCrowdSendChance: 1,
          ThresholdFirstID: '',
          ThresholdSecondID: '',
          WeComContactsConfig: '', //机会加赠企微联系人配置
          WeComContactsQrCode: '', //机会加赠企微
          WeComCrowdConfig: '', //机会加赠企微群
          WeComCrowdQrCode: '', //机会加赠企微群码配置
        }
      },
    },
  },
  components: { wecom },
  data() {
    return {
      popShow: false,
      formData1: {
        IsNotShowChanceAdd:false,
        IsOpenJoinThreshold: false,
        ThresholdType: 0,
        IsOpenAddWeComContacts: false,
        WeComContactsSendChance: 1,
        IsOpenAddWeComCrowd: false,
        WeComCrowdSendChance: 1,
        ThresholdFirstID: '',
        ThresholdSecondID: '',
        WeComContactsConfig: 0, //机会加赠企微联系人配置
        WeComContactsQrCode: 0, //机会加赠企微
        WeComCrowdConfig: 0, //机会加赠企微群
        WeComCrowdQrCode: 0, //机会加赠企微群码配置
      },
      id: 0,
      popType: '',
      disabled: false,
    }
  },
  watch: {
    formData: {
      handler(newVal, oldVal) {
        if (newVal) {
          this.formData1 = newVal
        }
      },
      deep: true,
      immediate: true,
    },
  },
  mounted() {
    this.getConfig()
  },
  created() {
    this.id = this.selectId ? this.selectId : 0
  },
  methods: {
    _click() {
      if (this.details.Status != 0) {
        console.log(this.details.Status)
        // this.$message.error('活动已上架，企微配置不允许更改')
        return
      }
      if (!this.disabled) {
        this.$message.error('需搭配企微相关产品方可使用生效')
      }
    },
    async getConfig() {
      let data = {
        mallID: this.$route.query.mallID,
      }
      let { d } = await getWecomConfig(data)
      this.disabled = d
    },
    changeRadio(e) {
      this.formData1.ThresholdFirstID = ''
      this.formData1.ThresholdSecondID = ''
    },
    close() {
      this.popShow = !this.popShow
    },
    show(type, currentStatus) {
      this.popType = type
      this.popShow = true
      this.currentStatus = currentStatus
      console.log(this.formData1[currentStatus], currentStatus)
      this.id = this.formData1[this.currentStatus]
      console.log(this.id, this.formData1[this.currentStatus])
    },
    setTypeData(e) {
      if (this.details.Status != 0) {
        this.close()
        return
      }
      if (this.popType != 'type4' && this.popType != 'type5') {
        this.formData1[this.currentStatus] = e.id
      } else {
        this.formData1[this.currentStatus] = e.businessConfigId
      }
      this.close()
    },
    getData() {
      return this.formData1
    },
  },
}
</script>
