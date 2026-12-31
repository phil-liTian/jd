<template>
  <div>
    <el-form ref="form" label-width="140px" :model="form" :rules="rules" :disabled="disabled">
      <el-form-item label="会员卡logo" prop="cardLogo">
        <mc-cropper :options="mcCropperOptions(form.cardLogo, [120, 120])" :disabled="disabled" :key="form.cardLogo" @submit="handleUploadCallback($event, 1)"></mc-cropper>
        <div class="tip-text mg-t-6">
          建议不小于120像素*120像素，支持JPG/JPEG/PNG格式
        </div>
      </el-form-item>
      <el-form-item label="卡名称" prop="cardName">
        <el-input v-model.trim="form.cardName" placeholder="" clearable maxlength="10" class="wd-300"></el-input>
        <div class="tip-text mg-t-6">
          1.展示在卡面上
        </div>
        <div class="tip-text">
          2.支持最长10个中文字
        </div>
        <div class="tip-text">
          3.支持中文字、英文字符、标点
        </div>
      </el-form-item>
      <el-form-item label="会员码展示类型" prop="memberCodeShowWays">
        <el-radio-group v-model="form.memberCodeShowWays">
          <el-radio :label="1">二维码</el-radio>
          <el-radio :label="2">条形码</el-radio>
          <el-radio :label="0">不显示</el-radio>
        </el-radio-group>
        <div class="tip-text">
          即使选择“不显示”只是不以二维码或条形码形式呈现，会员卡号依然会显示
        </div>
      </el-form-item>
      <el-form-item prop="cardBackgroundConfigList" style="margin-bottom: 6px">
        <template #label>
          <span style="color: #F56C6C">*</span>
          会员卡背景图
        </template>
        <span class="tip-text">
          支持为每个会员卡等级配置会员卡背景图，建议不小于1000像素*600像素，支持JPG/JPEG/PNG格式，且图片小于1M。
        </span>
      </el-form-item>
      <el-form-item
        v-for="(item, index) in form.cardBackgroundConfigList"
        :key="item.key"
        label=""
        :prop="'cardBackgroundConfigList.' + index"
        :rules="[cardBackgroundConfigListIndexValueCustomValidator]"
        style="margin-bottom: 14px"
        :id="'cardBackgroundConfigList.' + index"
      >
        <div style="display: flex;align-items: flex-end;line-height: 18px;">
          <!-- 卡等级名称 -->
          <span v-if="item.level === 0" class="wd-200 card-level-text">开卡前展示的默认背景图</span>
          <template v-else>
            <span v-if="mallId" class="wd-200 card-level-text">{{ item.title }}</span>
            <el-input v-else v-model.trim="item.title" placeholder="请填写会员卡等级名称" clearable maxlength="5" class="wd-200 card-level-input"></el-input>
          </template>
          <!-- 卡等级背景图 -->
          <mc-cropper class="mg-l-10" :options="mcCropperOptions(item.backgroundImage, [1000, 600])" :disabled="disabled" :key="item.backgroundImage" @submit="handleUploadCallback($event, item)"></mc-cropper>
          <!-- 卡等级 -->
          <template v-if="item.level !== 0">
            <el-tag v-if="mallId" class="mg-l-20">等级{{ item.level }}</el-tag>
            <el-select v-else v-model="item.level" placeholder="请选择卡等级" clearable class="wd-200 mg-l-20">
              <el-option
                v-for="(jtem, jndex) in 20"
                :key="jndex"
                :label="`等级${jtem}`"
                :value="jtem">
              </el-option>
            </el-select>
          </template>
          <!-- 卡默认等级 -->
          <template v-if="item.level !== 0">
            <el-tag v-if="mallId && item.default" type="info" class="mg-l-20">默认等级</el-tag>
            <el-radio v-if="groupId" v-model="item.default" :label="true" class="mg-l-20" @change="handleCardDefaultLevelChange(item)">
              默认等级
              <span v-if="(index === form.cardBackgroundConfigList.length - 1) && !cardBackgroundConfigDefaultLevelValidate" style="position: absolute;left: 0px;top: 20px;color: #F56C6C">请设置默认等级</span>
            </el-radio>
          </template>
          <el-button v-if="groupId && item.level !== 0" @click.prevent="handleRemoveBgForm(item)">删除</el-button>
        </div>
      </el-form-item>
      <el-form-item label="" prop="cardBackgroundConfigAdd">
        <el-button v-if="groupId" type="primary" @click="handleAddBgForm">添加</el-button>
      </el-form-item>
      <el-form-item label="使用须知" prop="instructions">
        <el-input v-model.trim="form.instructions" type="textarea" :rows="3" maxlength="500" show-word-limit placeholder="请输入使用须知" clearable class="wd-500"></el-input>
        <div class="tip-text mg-t-6">
          展示在会员卡详情内，最长500个中文字符，建议填写使用须知、会员权益及服务相关描述。
        </div>
      </el-form-item>
      <el-form-item label="服务电话" prop="serviceTelepPhone">
        <template v-if="mallId">
          <span>{{ form.serviceTelepPhone }}</span>
          <div v-if="!disabled" class="tip-text mg-t-6">
            将使用项目
            <el-link type="primary" :underline="false" :href="`${projectHost}/Mall/BasicSetting?mallID=${mallId}&groupID=4`" target="_blank" style="margin-top: -4px">客服电话</el-link>
          </div>
        </template>
        <el-input v-else v-model.trim="form.serviceTelepPhone" placeholder="" clearable maxlength="32" class="wd-300"></el-input>
      </el-form-item>
    </el-form>
  </div>
</template>

<script>
import { mcCropper } from 'mc_cropper_v2'
import { uploadImage2Wx } from '@/api/member'
import config from '@/utils/config'
export default {
  components: {
    mcCropper
  },
  data() {
    return {
      // 项目地址
      projectHost: config.mpBase,
      // 项目ID
      mallId: this.$route.query.mallID ? parseInt(this.$route.query.mallID) : undefined,
      // 集团ID
      groupId: this.$route.query.mgroupID ? parseInt(this.$route.query.mgroupID) : undefined,
      // 表单对象
      form: {
        cardBackgroundConfigList: [],
        serviceTelepPhone: '',
      },
      // 表单校验规则
      rules: {
        cardLogo: [{ required: true, message: '请上传会员卡logo', trigger: 'change' }],
        cardName: [{ required: true, message: '请输入卡名称', trigger: 'blur' }],
        memberCodeShowWays: [{ required: true, message: '请选择会员码展示类型', trigger: 'change' }],
        cardBackgroundConfigList: [
          {
            validator: (rule, value, callback) => {
              if (value?.length > 1) {
                const isExistDefaultLevel = value.some(item => {
                  return item.default
                })
                if (isExistDefaultLevel) {
                  callback()
                } else {
                  callback(new Error(' '))
                }
              } else {
                callback()
              }
            },
            trigger: 'change',
          },
        ],
        cardBackgroundConfigAdd: [
          {
            validator: (rule, value, callback) => {
              if (this.form.cardBackgroundConfigList?.length > 1) {
                callback()
              } else {
                callback(new Error('请至少添加一个卡等级配置'))
              }
            },
            trigger: 'change',
          },
        ],
        instructions: [{ required: true, message: '请输入使用须知', trigger: 'blur' }],
        serviceTelepPhone: [
          {
            validator: (rule, value, callback) => {
              if (value) {
                callback()
                // 这里暂时先放开校验，保持和项目层的校验一致
                // if (/^[0-9]+$/.test(value)) {
                //   callback()
                // } else {
                //   callback(new Error('服务电话格式有误'))
                // }
              } else {
                callback()
              }
            },
            trigger: 'blur',
          },
        ],
      },
      // 会员卡背景图自定义校验规则
      cardBackgroundConfigListIndexValueCustomValidator: {
        validator: (rule, value, callback) => {
          if (value.level !== 0 && !value.title) {
            callback(new Error('请填写会员卡等级名称'))
            this.$nextTick(() => {
              const errorDom = document.getElementById(rule.field).getElementsByClassName('el-form-item__error')[0]
              if (errorDom) {
                errorDom.style.left = '0'
              }
            })
          } else if (!value.backgroundImage) {
            callback(new Error('请上传会员卡背景图'))
            this.$nextTick(() => {
              const errorDom = document.getElementById(rule.field).getElementsByClassName('el-form-item__error')[0]
              if (errorDom) {
                errorDom.style.left = '210px'
              }
            })
          } else if (value.level !== 0) {
            if (!value.level) {
              callback(new Error('请设置会员卡等级'))
            } else {
              this.form.cardBackgroundConfigList.forEach(item => {
                if (item.key !== value.key && item.level === value.level) {
                  callback(new Error('会员卡等级不可重复'))
                }
              })
            }
            this.$nextTick(() => {
              const errorDom = document.getElementById(rule.field).getElementsByClassName('el-form-item__error')[0]
              if (errorDom) {
                errorDom.style.left = '330px'
              }
            })
          }
          callback()
        },
        trigger: ['change', 'blur'],
      },
    };
  },
  computed: {
    // 是否禁用
    disabled () {
      return this.mallId && this.form.configUsageMode === 2
    },
    // 会员卡默认等级校验是否通过
    cardBackgroundConfigDefaultLevelValidate () {
      return this.form.cardBackgroundConfigList?.some(item => {
        return item.default
      })
    }
  },
  created() {},
  mounted() {},
  methods: {
    /**
     * 裁剪组件的基础配置option
     */
    mcCropperOptions (path, skuArr) {
      return {
        maxSize: '10',
        imgTypesLimit: ['jpg', 'jpeg', 'png'],
        initImgUrl: path ? `${config.imgPath}/sp_mall/${path.replace('sp_mall', '').replace(/\//g, '')}` : '',
        autoCropWidth: skuArr[0],
        autoCropHeight: skuArr[1],
        fixedNumber: skuArr,
        centerBox: true
      }
    },

    /**
     * 裁剪组件上传回调
     */
    async handleUploadCallback (mcRes, target) {
      if (mcRes) {
        const para = {}
        para.imageUrl = mcRes.fullPath
        const wxRes = await uploadImage2Wx(para)
        if (wxRes.bizCode === 1) {
          if (target === 1) {
            this.form.cardLogo = `sp_mall/${mcRes.filePath}`
            this.form.wxCardLogo = wxRes.data
          } else {
            target.backgroundImage = `sp_mall/${mcRes.filePath}`
            target.wxBackgroundImage = wxRes.data
          }
        } else {
          this.$message.error(wxRes.msg);
        }
      } else {
        if (target === 1) {
          this.form.cardLogo = ''
          this.form.wxCardLogo = ''
        } else {
          target.backgroundImage = ''
          target.wxBackgroundImage = ''
        }
      }
    },

    /**
     * 监听会员卡默认等级切换
     */
    handleCardDefaultLevelChange (item) {
      this.form.cardBackgroundConfigList = this.form.cardBackgroundConfigList.map(jtem => {
        if (jtem.key !== item.key) {
          jtem.default  = false
        }
        return jtem
      })
    },

    /**
     * 会员卡背景图 - 新增按钮
     */
    handleAddBgForm () {
      this.form.cardBackgroundConfigList.push({
        key: Date.now(),
        title: '',
        backgroundImage: '',
        level: undefined,
        default: false
      })
    },

    /**
     * 会员卡背景图 - 删除按钮
     */
    handleRemoveBgForm (item) {
      const index = this.form.cardBackgroundConfigList.indexOf(item)
      if (index !== -1) {
        this.form.cardBackgroundConfigList.splice(index, 1)
      }
    }
  }
};
</script>

<style lang="scss" scoped>
.card-level-text {
  text-align: right;
  padding-right: 30px;
}
.card-level-input {
  ::v-deep .el-input__inner {
    text-align: right;
  }
}

.tip-text {
  color: #737373;
  line-height: normal;
}
</style>
