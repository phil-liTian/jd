<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>退款期限配置</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form :model="formData" ref="formData" label-width="150px">
            <el-form-item label="限期退款：">
              <el-row :gutter="24">
                <el-col :span="2">
                  <el-switch v-model="formData.IsOpen"></el-switch>
                </el-col>
              </el-row>
              <p class="s-detail">
                默认关闭状态时，商户可对365天内的订单发起退款，开启后则只能在买单完成后，下方配置的天数内发起退款
              </p>
            </el-form-item>
            <el-form-item label="退款期限：" v-if="formData.IsOpen">
              <el-input v-model.number="formData.Day" style="width: 110px;" placeholder="请输入天数"></el-input> 天
            </el-form-item>
            <el-divider></el-divider>
            <el-form-item>
              <el-button type="primary" @click="handleSave">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>

    <el-dialog title="提示" :visible.sync="dialogCodeSetting" width="40%">
      <div style="font-size: 14px;margin-bottom: 20px;line-height:1.5;">
        您已开启激励政策，如需关闭退款期限设置，请先关闭商户激励政策，或只是在此调整退款期限（不建议退款期限设置过长，将导致店员长时间无法提现激励金）
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button type="primary" @click="handleTip">知道了</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import { getRefundConfig, editRefundConfig } from '@/api/pay'
import common from '@/utils/common'
export default {
  data() {
    var validateName = (rule, value, callback) => {
      const boolean = new RegExp('^[0-9][0-9]*$').test(value)
      if (!boolean) {
        callback(new Error('请输入自然数'))
      } else {
        callback()
      }
    }
    return {
      mallID: 0,
      formData: {
        IsOpen: false,
        Day: 0,
      },
      dialogCodeSetting: false,
    }
  },
  created() {
    let { MallID, mallID } = this.$route.query
    this.mallID = MallID || mallID
  },
  mounted() {
    let { mallID, MallID } = this.$route.query
    let M = mallID || MallID
    this.MallID = M - 0
    this.GetRefundConfig()
  },
  methods: {
    handleTip() {
      this.dialogCodeSetting = false
      this.formData.IsOpen = true
    },
    async GetRefundConfig() {
      let res = await getRefundConfig({ MallID: this.MallID })
      if (res.m == 1) {
        let data = res.d
        this.formData.IsOpen = data.IsOpen
        this.formData.Day = data.Day
      }
    },
    checkModel() {
      let flag = true,
        msg = ''
      if (this.formData.IsOpen && !(common.isNum(this.formData.Day) && this.formData.Day > 0)) {
        msg += `请输入正确限制天数`
        flag = false
      }
      if (!flag) {
        msg = msg.substring(0, msg.length - 1)
        this.$message.error(msg)
      }
      return flag
    },
    handleSave() {
      // 前置判断
      if (this.checkModel()) {
        this.$refs['formData'].validate(valid => {
          if (valid) {
            this.save()
          } else {
            this.$message({
              type: 'error',
              message: '保存失败，请检查数据填写是否正确！',
              offset: 80,
            })
          }
        })
      }
    },
    async save() {
      this.formData.MallID = this.MallID
      // if (!this.formData.IsOpen) {
      //   this.formData.Day = 365
      // }
      let res = await editRefundConfig(this.formData)
      if (res.m == 1) {
        this.$message.success('保存成功')
        this.$router.push({ name: 'payOrderList', query: { mallID: this.$route.query.mallID } })
      } else {
        let tips = res.e || ''
        if (res.m == -1) {
          this.dialogCodeSetting = true
          return
        }
        this.$message.error(tips)
      }
    },
  },
}
</script>

<style lang="scss" scoped></style>
