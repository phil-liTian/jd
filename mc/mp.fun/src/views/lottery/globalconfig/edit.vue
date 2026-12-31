<template>
  <div class="app-container">
    <div class="pg-tit-bar">
      <h1>{{ this.$route.meta.title }}</h1>
      <div class="act"></div>
    </div>
    <div class="pg-box">
      <!-- title -->

      <div class="pg-con-box">
        <el-row>
          <el-form ref="Form" label-width="200px" size="large" :rules="formRules">
            <el-form-item label="“积分”替换文案：">
              <el-input
                ref="nickName"
                v-model="formData.Value"
                class="wd-300"
                type="text"
                placeholder="请输入"
                tabindex="2"
                auto-complete="on"
                maxlength="10"
                show-word-limit
              />
            </el-form-item>
            <el-form-item>
              <span>注意：设置后游戏内“积分”字样将统一替换为指定文案，请与商场“积分”概念对应文案保持一致。</span>
            </el-form-item>
            <el-form-item label="是否显示意见反馈入口">
              <el-switch v-model="formData.IsOpenFeedback"></el-switch>
            </el-form-item>
            <el-form-item style="margin-left:200px;" label="客服入口使用企微客户联系人" v-show="formData.IsOpenFeedback">
              <el-switch :disabled="!isCanOpen" v-model="formData.IsOpenWeComContacts"></el-switch>
              <el-button
                style="margin-right: 10px; margin-left: 10px;"
                :disabled="!formData.IsOpenWeComContacts || !isCanOpen"
                type="primary"
                size="mini"
                @click="popShow = true"
                >选择联系人企微二维码</el-button
              >
              <el-tooltip class="item" effect="dark" content="该功能仅限小程序环境下使用，开启后，H5环境下仍为原意见反馈对话框" placement="top-start">
                <i class="el-icon-info"></i>
              </el-tooltip>
            </el-form-item>

            <el-form-item label-width="200px">
              <el-button type="primary" size="large" @click="save">保存</el-button>
            </el-form-item>
          </el-form>
        </el-row>
      </div>
    </div>
    <wecom
      :type="'type4'"
      :selectId="formData.WeComContactsQrCodeID"
      :status="0"
      :qrCodeType="1"
      v-if="popShow"
      @close="popShow = false"
      @getData="setTypeData"
    />
  </div>
</template>
<script>
import { getGlobalConfig, editGlobalConfig } from '@/api/lottery/globalconfig'
import wecom from '@/components/qw/wecom'
export default {
  components: { wecom },
  data() {
    return {
      formData: {
        Key: 1,
        MallID: this.$route.query.mallID,
        Value: '',
        IsOpenFeedback: true,
        IsOpenWeComContacts: false,
        WeComContactsQrCodeID: 0,
      }, // 表单数据
      formRules: {
        // ExpNo: [{ required: true, message: "必填", trigger: "blur" }],
      },
      popShow: false,
      isCanOpen: false,
    }
  },
  created() {
    this.getConfig()
  },
  computed: {},
  methods: {
    async getConfig() {
      let requestData = { MallID: this.$route.query.mallID }
      let res = await getGlobalConfig(requestData)
      if (res.d) {
        let config = res.d[0].ConfigItemList.find(it => it.Key === 1)
        if (config) {
          this.formData.Value = config.Value
          this.formData.ID = config.ID
        }
        this.formData.IsOpenFeedback = res.d[0].IsOpenFeedback
        this.formData.IsOpenWeComContacts = res.d[0].IsOpenWeComContacts
        this.formData.WeComContactsQrCodeID = res.d[0].WeComContactsQrCodeID
        this.isCanOpen = res.d[0].IsCanOpenWeComContacts
      }
    },
    setTypeData(e) {
      this.formData.WeComContactsQrCodeID = e.businessConfigId
      this.popShow = false
    },
    save() {
      debugger
      if (
        this.formData.IsOpenFeedback &&
        this.formData.IsOpenWeComContacts &&
        (this.formData.WeComContactsQrCodeID == null || this.formData.WeComContactsQrCodeID == '')
      ) {
        this.$message.error('请配置联系人企微二维码')
        return
      }
      this.$confirm('确认保存?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(() => {
        this.editConfig()
      })
    },
    async editConfig() {
      try {
        const res = await editGlobalConfig(this.formData)
        if (res.m === 1) {
          this.$message({
            type: 'success',
            message: '修改成功!',
          })
        }
      } catch (e) {}
    },
  },
}
</script>
<style>
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}
.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}
.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}
.avatar {
  width: 120px;
  height: 120px;
  display: block;
}
</style>
