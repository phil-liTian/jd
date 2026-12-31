<template>
  <div class="app-container">
    <!-- title -->
    <el-dialog title="示例" :visible.sync="demoVisible" style="width:80%;margin:0 auto">
      <div class="demo">
        <span>1.点触屏幕发射口红，不能触碰已发射口红，规定时间内发射完所有口红则过关，反之挑战失败。</span>
        <span>2.每局游戏分三关，随着关卡提升，游戏难度也逐渐提升。</span>
        <span>3.因网络中断、电量不足等原因中途退出游戏后，无法再回到游戏继续游戏，投入积分恕不予返还。</span>
        <span>4.由于用户自身电子设备不支持或其他问题无法参与口红机的情况，恕不特殊处理。</span>
        <span>5.如若用户通过非常规手段套取积分，一经发现，将立即封停游戏账号并追回违规获取积分，请公平游戏，健康娱乐。</span>
        <span>6.游戏奖励积分1年内有效，积分将于3个工作日内到账。（每月获取积分设上限）</span>
        <span>7.虚拟及实物奖品奖励每日限得1个。即如果某天获得了优酷会员月卡，那么当天不能再选择任意虚拟奖品进行挑战。</span>
        <span>8.虚拟及实物奖品每款每月限得1个。即如果某天获得了优酷会员月卡，那么当月不能再选择优酷会员月卡进行挑战。</span>
        <span>9.奖品数量有限，先通关先得。游戏开始前，请确认礼品数量。如果礼品剩余数量过少，可能出现挑战成功后无法获得礼品的情况，此类问题恕不特殊处理。</span>
      </div>
    </el-dialog>
    <!-- 容器 -->
    <div class="pg-box">
      <el-row v-loading="this.loading">
        <el-col :span="16">
          <el-form :model="formData" status-icon :rules="rules" ref="formData" size="large" label-width="200px">
            <div class="box-title">
              <div class="t">基础配置</div>
            </div>
             <el-form-item label="活动列表页链接">
              <el-input
                ref="Url"
                v-model="formData.Url"
                class="wd-500"
                type="text"
                placeholder="请输入"
                tabindex="2"
                auto-complete="on"
                maxlength="100"
                show-word-limit
                disabled="disabled"
              />
              <el-button
                type="primary"
                class="mg-l-10"
                @click="copy(formData.Url, $event)"
                size="small"
                >复制</el-button
              >
            </el-form-item>
            <!-- <el-form-item label="客服入口:" class="wd-400" required>
              <el-form-item class="mg-b-auto">
                <el-col :span="9">
                  <el-radio v-model="formData.ServiceType" :label="1">客服电话</el-radio>
                </el-col>
                <el-col :span="11">
                  <el-form-item class="mg-b-auto" prop="Phone">
                    <el-input v-model="formData.Phone" class="wd-150"></el-input>
                  </el-form-item>
                </el-col>
              </el-form-item>
              <el-form-item class="mg-b-auto">
                <el-radio v-model="formData.ServiceType" :label="2">意见反馈渠道</el-radio>
              </el-form-item>
            </el-form-item> -->
            <el-form-item label="规则说明:" prop="RuleDesc">
              <Editor v-model="formData.RuleDesc" class="ht-350 wd-800 fl" refN1="c" />
              <span class="fl mg-l-10 example" @click="findDemo()">
                <i class="el-icon-info mg-r-3"></i>查看示例
              </span>
            </el-form-item>

            <div class="box-t1">
              <div class="t">首页分享配置</div>
            </div>
            <el-form-item label="显示图片:">
              <el-upload
                action="#"
                :show-file-list="false"
                class="avatar-uploader"
                :http-request="handleAvatarSuccess"
              >
                <img
                  v-if="formData.WeixinRelay.Photo"
                  :src="form.img"
                  class="avatar"
                  alt
                  width="100%"
                />
                <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                <div slot="tip" class="el-upload__tip">注意：请上传300PX*300PX,大小在4M以内的图片。仅支持PNG/JPG/JPEG格式，RGB模式</div>
              </el-upload>
              <span v-if="formData.WeixinRelay.Photo" @click="handleRemove">
                <i class="el-icon-delete"></i>
              </span>
            </el-form-item>

            <el-form-item label="转发标题" prop="Title" class="wd-800">
              <el-input v-model="formData.WeixinRelay.Title"></el-input>
            </el-form-item>
            <el-form-item label="转发内容" prop="Content" class="wd-800">
              <el-input type="textarea" rows="5" v-model="formData.WeixinRelay.Content"></el-input>
            </el-form-item>

            <el-form-item label-width="140px">
              <el-button type="primary" @click="submitForm('formData')">保存</el-button>
            </el-form-item>
            <Prize ref="prizeRef" @rowSelected="rowSelected($event)"></Prize>
          </el-form>
        </el-col>
      </el-row>
    </div>
  </div>
</template>

<div></div>

<script>
import Editor from '@/components/Editor'
import { UpLoad } from '@/api/upload'
import Prize from '@/components/Prize'
import { formatImgUrl, uploadSuccess, parseFilePath } from '@/utils'
import { getLSConfig, editLSConfig } from '@/api/lottery/lipstick'
import handleClipboard from "@/utils/clipboard";
import config from '@/utils/config'

export default {
  components: { Prize, Editor },
  data() {
    let validContact = (rule, value, callback) => {
      if (this.formData.ServiceType == '1') {
        if (!value) {
          callback(new Error('请输入客服电话'))
        }
      }
      callback()
    }
    return {
      demoVisible: false,
      form: {
        name: '',
        region: '',
        img: '',
        txt: '',
      },

      formData: {
        MallID: this.$route.query.mallID,
        WeixinRelay: {
          Photo: '',
          Title: '',
          Content: '',
        },
        Url:"",
        ServiceType: 1,
      },

      loading: true,

      rules: {
        Phone: [{ validator: validContact, trigger: 'blur' }],
      },
    }
  },
  watch: {
    'formData.ServiceType': function(v1) {
      if (v1 == '2') {
        this.formData.Phone = ''
        this.$refs['formData'].clearValidate('Phone')
      }
    },
  },
  created() {
    this.getLSConfig()
  },
  mounted() {},
  methods: {
    async handleAvatarSuccess(obj) {
      try {
        let res = await uploadSuccess(obj, { width: 300, height: 300 })
        let prev = formatImgUrl(res.path, 200, 200)
        this.form.img = `${prev}`
        this.formData.WeixinRelay.Photo = `${res.path}`
      } catch (err) {
        this.$message({ message: err, type: 'warning' })
      }
      return false
    },
    copy(text, event) {
      handleClipboard(text, event);
    },
    findDemo() {
      this.demoVisible = true
    },
    async save() {
      let res = await editLSConfig(this.formData)

      if (res.m == 1) {
        this.$message.success('保存成功')
      } else {
        this.$message.error('保存失败')
      }
    },
    async getLSConfig() {
      let res = await getLSConfig({ MallID: this.$route.query.mallID })
      if (res.m == 1) {
        this.loading = false
        if (res.d != null) {
          this.formData =res.d
          let file = parseFilePath(res.d.WeixinRelay.Photo)
          this.form.img = `${file.prev}`
          this.formData.Url=config.lipstickUrl + this.$route.query.mallID +"/index/index";
        }
      }
    },
    async handleRemove() {
      this.form.img = ``
      this.formData.WeixinRelay.Photo = ``
      return false
    },
    submitForm(formName) {
      this.$refs[formName].validate(valid => {
        if (valid) {
          this.save()
        } else {
          return false
        }
      })
    },
  },
}
</script>
<style lang="scss">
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
  width: 178px;
  height: 178px;
  line-height: 178px;
  text-align: center;
}
.avatar {
  width: 178px;
  display: block;
}
.example {
  color: #409eff;
  cursor: pointer;
}

.demo span {
  word-break: normal;
  width: auto;
  display: block;
  white-space: pre-wrap;
  word-wrap: break-word;
  overflow: hidden;
  margin-top: 8px;
  line-height: 2;
}
</style>