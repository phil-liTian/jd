<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <!-- 表单信息 -->
        <el-form ref="form" label-width="30px" size="large" :model="form" :rules="rules">
          <!-- 选择页面 -->
          <div class="panel">
            <div class="panel-title">1. 请定位您想让顾客打开的页面</div>
            <div class="panel-body">
              <system ref="editSys" :mallID="mallId"></system>
            </div>
          </div>
          <!-- 选择环境 -->
          <div class="panel">
            <div class="panel-title">2. 您希望该页面在哪些环境打开，及他打开的载体是什么？</div>
            <div class="panel-body">
              <div class="select-env">
                <el-form-item label="" prop="env" class="select-env-check">
                  <el-checkbox-group v-model="form.env" @change="handleEnvChange">
                    <el-checkbox :label="1">微信</el-checkbox>
                    <el-checkbox :label="2">支付宝</el-checkbox>
                    <el-checkbox :label="3">云闪付</el-checkbox>
                    <el-checkbox :label="4" disabled>其他环境</el-checkbox>
                  </el-checkbox-group>
                </el-form-item>
                <div class="select-env-control">
                  <div class="control-item">
                    <el-form-item label="" prop="wxOpenType">
                      <el-radio-group v-model="form.wxOpenType">
                        <el-radio :label="1">微信内打开H5页面</el-radio>
                        <el-radio :label="2" :disabled="wxMiniArr.length === 0">
                          微信小程序页面
                          <div v-if="wxMiniArr.length === 0" class="tip-text">尚未配置或关联小程序，请联系项目服务人员完成配置</div>
                        </el-radio>
                      </el-radio-group>
                    </el-form-item>
                    <el-form-item v-if="wxMiniArr.length > 0 && form.wxOpenType === 2" label="" prop="wxOpenMini">
                      <el-select v-model="form.wxOpenMini" placeholder="请选择打开该页面的小程序">
                        <el-option v-for="(item, index) in wxMiniArr" :key="index" :value="item.miniAppId" :label="`${item.name}(${item.appId})`"></el-option>
                      </el-select>
                    </el-form-item>
                  </div>
                  <div class="control-item">
                    <el-form-item label="" prop="aliOpenType">
                      <el-radio-group v-model="form.aliOpenType">
                        <el-radio :label="1">支付宝内打开H5页面</el-radio>
                        <el-radio :label="2" :disabled="aliMiniArr.length === 0">
                          支付宝小程序页面
                          <div v-if="aliMiniArr.length === 0" class="tip-text">尚未配置或关联小程序，请联系项目服务人员完成配置</div>
                        </el-radio>
                      </el-radio-group>
                    </el-form-item>
                    <el-form-item v-if="aliMiniArr.length > 0 && form.aliOpenType === 2" label="" prop="aliOpenMini">
                      <el-select v-model="form.aliOpenMini" placeholder="请选择打开该页面的小程序">
                        <el-option v-for="(item, index) in aliMiniArr" :key="index" :value="item.miniAppId" :label="`${item.name}(${item.appId})`"></el-option>
                      </el-select>
                    </el-form-item>
                  </div>
                  <div class="control-item">
                    <el-form-item label="" prop="unionpayOpenType">
                      <el-radio-group v-model="form.unionpayOpenType">
                        <el-radio :label="1">云闪付内打开H5页面</el-radio>
                        <el-radio :label="2" disabled>
                          云闪付小程序页面
                          <div class="tip-text">
                            申请流程见
                            <el-link type="primary" :underline="false" :href="unionpayScanApplyUrl" target="_blank" style="margin-top: -4px">《云闪付小程序扫码配置申请流程说明》</el-link>
                          </div>
                        </el-radio>
                      </el-radio-group>
                    </el-form-item>
                  </div>
                  <div class="control-item">
                    <el-form-item label="" prop="otherOpenType">
                      <el-radio-group v-model="form.otherOpenType">
                        <el-radio :label="1">其他环境打开H5页面</el-radio>
                        <el-radio :label="2">不支持其他环境打开</el-radio>
                      </el-radio-group>
                    </el-form-item>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </el-form>
        <!-- 操作按钮 -->
        <div class="footer-btn">
          <el-button type="primary" :loading="loading" @click="handleSubmit">确认并生成</el-button>
          <el-tooltip content="重置不影响已生成的内容" placement="right">
            <el-button @click="handleReset">重置配置</el-button>
          </el-tooltip>
        </div>
      </div>
    </div>

    <!-- 生成结果 -->
    <generate-result ref="generateResult" :mallId="mallId" :funcId="funcId" :wxAppId="wxAppId" :newCommonCode="newCommonCode" :isSupportWxMini="isSupportWxMini"></generate-result>
  </div>
</template>

<script>
import System from "@/components/System"
import generateResult from './components/generateResult.vue'
import { generatePageUrl, getMiniListByMall } from '@/api/tools'
import { updateRes } from '@/api/system'
import config from '@/utils/config'

export default {
  components: {
    System,
    generateResult,
  },
  data() {
    return {
      // 云闪付小程序扫码配置申请流程说明
      unionpayScanApplyUrl: config.unionpayScanApplyUrl,
      // 项目ID
      mallId: this.$route.query.mallID ? parseInt(this.$route.query.mallID) : undefined,
      // 微信小程序数据源
      wxMiniArr: [],
      // 支付宝小程序数据源
      aliMiniArr: [],
      // 表单对象
      form: {
        env: [1, 2, 3, 4],
        wxOpenType: 1,
        wxOpenMini: '',
        aliOpenType: 1,
        aliOpenMini: '',
        unionpayOpenType: 1,
        otherOpenType: 1,
      },
      // 表单校验规则
      rules: {
        env: [{ required: true, message: `请选择打开环境`, trigger: 'change' }],
        wxOpenMini: [{ required: true, message: `请选择打开该页面的小程序`, trigger: 'change' }],
        aliOpenMini: [{ required: true, message: `请选择打开该页面的小程序`, trigger: 'change' }],
        otherOpenType: [{ validator: (rule, value, callback) => {
          if (this.form.env.toString() == [4].toString() && value === 2) {
            return callback(Error("请至少选择一个可打开当前页面的环境"))
          }
          return callback()
        }, trigger: "change" }]
      },
      // 提交按钮loading
      loading: false,
      // 生成的通用码code
      newCommonCode: '',
      // 当前选择系统对应的funcId
      funcId: 0,
      // 当前选择的微信小程序appId
      wxAppId: ''
    };
  },
  computed: {
    // 是否支持微信小程序打开
    isSupportWxMini() {
      return this.form.env.includes(1) && this.form.wxOpenType === 2
    }
  },
  created() {
    this.getMiniList()
  },
  mounted() {},
  methods: {
    /**
     * 打开环境切换触发其他环境校验规则
     */
    handleEnvChange () {
      this.$refs.form.validateField(['otherOpenType'])
    },

    /**
     * 获取项目下可用的小程序集合(微信和支付宝)
     */
    async getMiniList () {
      const para = {}
      para.mallId = this.mallId
      para.liteAppType = 0
      const res = await getMiniListByMall(para)
      if (res.m === 1) {
        this.wxMiniArr = res.d?.filter(item => {
          return item.liteAppType === 1
        }) || []
        if (this.wxMiniArr.length === 1) {
          this.$set(this.form, 'wxOpenMini', this.wxMiniArr[0].miniAppId)
        }
        this.aliMiniArr = res.d?.filter(item => {
          return item.liteAppType === 2
        }) || []
        if (this.aliMiniArr.length === 1) {
          this.$set(this.form, 'aliOpenMini', this.aliMiniArr[0].miniAppId)
        }
      }
    },

    /**
     * 确认并生成
     */
    handleSubmit () {
      this.$refs.form.validate((valid) => {
        this.$refs.editSys.getRefForm().validate(async (svalid) => {
          if (!valid || !svalid) {
            return false
          }
          this.loading = true
          const sysData = this.$refs.editSys.getData()
          sysData.MallID = this.mallId
          const sysRes = await updateRes({ updateList: [sysData] })
          if (sysRes.m === 1) {
            const para = {}
            para.mallId = this.mallId
            para.funcId = sysRes.d[0]
            para.EnvSettingList = [
              {
                environment: 1,
                useMini: this.form.wxOpenType === 2,
                checked: this.form.env.includes(1),
                miniId: this.form.wxOpenType === 2 ? this.form.wxOpenMini : undefined
              },
              {
                environment: 2,
                useMini: this.form.aliOpenType === 2,
                checked: this.form.env.includes(2),
                miniId: this.form.aliOpenType === 2 ? this.form.aliOpenMini : undefined
              },
              {
                environment: 3,
                useMini: this.form.unionpayOpenType === 2,
                checked: this.form.env.includes(3),
              }
            ]
            para.otherCanUse = this.form.otherOpenType === 1
            const res = await generatePageUrl(para)
            if (res.m === 1) {
              if (res.d) {
                let newCommonCode = res.d.newCommonCode
                if (newCommonCode.startsWith('//')) {
                  newCommonCode = `${location.protocol}${newCommonCode}`
                }
                if (!/^https?:\/\//.test(newCommonCode)) {
                  newCommonCode = `${location.protocol}//${newCommonCode}`
                }
                this.newCommonCode = newCommonCode
                this.funcId = para.funcId
                if (this.isSupportWxMini) { // 选择了微信小程序才会设置这个值
                  this.wxAppId = this.wxMiniArr.find(item => {
                    return item.miniAppId === para.EnvSettingList[0].miniId
                  }).appId
                }
                // 打开生成结果弹窗
                this.$refs.generateResult.handleOpen()
              }
            } else {
              this.$message.error(`${res.e}`);
            }
          }
          this.loading = false
        })
      })
    },

    /**
     * 重置配置
     */
    handleReset () {
      this.$refs.form.resetFields()
      this.$refs.editSys.$refs.sysform.resetFields()
    },
  }
};
</script>

<style lang="scss" scoped>
.panel {
  padding: 0 40px;
  margin-bottom: 20px;
  .panel-title {
    padding: 10px 0;
    font-size: 16px;
    color: #303133;
    border-bottom: 1px solid #ddd;
    margin-bottom: 20px;
  }
}
.select-env {
  display: flex;
  align-items: flex-start;
  .select-env-check {
    margin-right: 20px;
    .el-checkbox-group {
      .el-checkbox {
        display: flex;
        align-items: center;
        margin: 11px 0 43px;
        &:last-child {
          margin-bottom: 0;
        }
      }
    }
  }
  .select-env-control {
    .control-item {
      display: flex;
      .el-form-item {
        ::v-deep .el-form-item__content {
          margin-left: 0 !important;
          .el-radio {
            .el-radio__label {
              display: inline-block;
              width: 150px;
              position: relative;
              .tip-text {
                position: absolute;
                left: 10px;
                top: 18px;
              }
            }
          }
        }
      }
    }
  }
}
.footer-btn {
  padding-left: 68px;
}

.tip-text {
  color: #737373;
  line-height: normal;
}
</style>
