<template>
  <div class="page-main">
    <pageHead name="券投放配置" :link="-1"></pageHead>
    <div class="detail-main">
      <el-form :model="formData" label-width="260px" :rules="rules" ref="formData" :disabled="ptypes === 'dis'">
        <el-form-item label="券渠道" prop="couponChannel">
          <el-radio-group v-model="formData.couponChannel">
            <el-radio :label="1">支付宝商家券</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="券类型" prop="type">
          <el-radio-group v-model="formData.type" :disabled="ptypes === 'online'">
            <el-radio :label="1">满减券</el-radio>
            <el-radio :label="2">折扣券</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="活动名称" prop="activityName">
          <el-input style="width: 380px" maxlength="15" show-word-limit v-model.trim="formData.activityName" clearable placeholder="请输入活动名称.">
          </el-input>
          <span style="margin-left: 8px">限15个字以内</span>
        </el-form-item>
        <el-form-item label="商户品牌名称" prop="shopName">
          <el-input style="width: 380px" v-model.trim="formData.shopName" clearable placeholder="请输入品牌名称如必胜客"> </el-input>
        </el-form-item>
        <el-form-item label="商家 logo" prop="shopLogo.resourceUrl">
          <el-upload action="1" :show-file-list="false" class="avatar-uploader" :http-request="handleWeixinRelayPhotoSuccess">
            <img v-if="formData.shopLogo.resourceUrl" :src="formData.shopLogo.resourceUrl" class="avatar" alt width="100%" />
            <i v-else class="el-icon-plus avatar-uploader-icon" style="width: 200px;height: 200px;line-height:200px"></i>
            <div slot="tip">
              <el-button type="primary" plain size="mini" @click="deleteIndexImg(1)">删除</el-button>
              <p class="tips">上传图片尺寸为600*600，支持格式jpg，png，jpeg，bmp格式，大小在2MB以内的图片，</p>
            </div>
          </el-upload>
        </el-form-item>
        <el-form-item label="用户领券有效期" prop="time">
          <el-date-picker
            style="width: 380px"
            v-model="formData.time"
            type="datetimerange"
            range-separator="至"
            value-format="yyyy-MM-dd HH:mm:ss"
            :default-time="['00:00:00', '23:59:59']"
            start-placeholder="开始日期"
            end-placeholder="结束日期"
            @input="changeTime($event, ['startTime', 'endTime'])"
            @change="changeTime($event, ['startTime', 'endTime'])"
          >
          </el-date-picker>
          <p class="tips">仅限用户在以上有效期内可领取</p>
        </el-form-item>
        <el-form-item label="券详细说明" prop="desc">
          <el-input style="width: 380px" rows="10" v-model="formData.desc" maxlength="1200" show-word-limit type="textarea" placeholder="请输入券详情说明" />
        </el-form-item>
        <el-form-item label="券详情封面图" prop="coverPhoto.resourceUrl">
          <el-upload action="2" :show-file-list="false" class="avatar-uploader" :http-request="handleWeixinRelayPhotoSuccess">
            <img v-if="formData.coverPhoto.resourceUrl" :src="formData.coverPhoto.resourceUrl" class="avatar" alt width="100%" />
            <i v-else class="el-icon-plus avatar-uploader-icon" style="width: 200px;height: 200px;line-height: 200px"></i>
            <div slot="tip">
              <el-button type="primary" plain size="mini" @click="deleteIndexImg(2)">删除</el-button>
              <p class="tips">上传图片尺寸为600*600，支持格式jpg，png，jpeg，bmp格式，大小在200KB以内的图片，</p>
            </div>
          </el-upload>
        </el-form-item>

        <el-form-item label="券详情图列表" prop="photoList">
          <el-upload
            ref="imgLoadMutipul"
            :file-list="formData.photoList"
            :limit="3"
            action="3"
            list-type="picture-card"
            accept="image/*"
            :on-exceed="handleexceed"
            :on-remove="handleRemove"
            :http-request="handleWeixinRelayPhotoSuccess"
          >
            <i class="el-icon-plus"></i>
            <div slot="file" slot-scope="{ file }">
              <img class="el-upload-list__item-thumbnail" style="width: 100%; height: 100%" :src="file.resourceUrl" alt="" />
              <span class="el-upload-list__item-actions">
                <span class="el-upload-list__item-delete" @click="handleRemove(file)">
                  <i class="el-icon-delete"></i>
                </span>
              </span>
            </div>
          </el-upload>
          <p class="tips">上传图片尺寸为600*600，支持格式jpg，png，jpeg，格式，大小在2MB以内的图片，最多上传 3 张</p>
        </el-form-item>
        <el-form-item label="券使用有效期" prop="useTmeType">
          <el-radio-group v-model="formData.useTmeType" :disabled="ptypes === 'online'">
            <el-radio :label="1">固定时段</el-radio>
            <el-radio :label="2">相对时段</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="" prop="validtime" v-if="formData.useTmeType === 1">
          <el-date-picker
            style="width: 380px"
            v-model="formData.validtime"
            type="datetimerange"
            range-separator="至"
            value-format="yyyy-MM-dd HH:mm:ss"
            :default-time="['00:00:00', '23:59:59']"
            start-placeholder="开始日期"
            end-placeholder="结束日期"
            @change="changeTime($event, ['validBeginTime', 'validEndTime'])"
            @input="changeTime($event, ['validBeginTime', 'validEndTime'])"
          >
          </el-date-picker>
          <p class="tips">仅限用户在以上有效期内可领取</p>
        </el-form-item>
        <el-form-item label="券生效后" v-if="formData.useTmeType === 2" prop="validDaysAfterReceive">
          <el-input style="width: 200px" type="number" v-model.trim="formData.validDaysAfterReceive" clearable placeholder=""> </el-input>
          天内可以使用
        </el-form-item>
        <el-form-item label="券领取后生效时间" prop="waitDaysAfterReceive" v-if="formData.useTmeType == 2">
          <el-radio-group v-model="formData.waitDaysAfterReceive">
            <el-radio :label="0">立即生效</el-radio>
            <el-radio :label="formData.waitDaysAfterReceive > 0 ? formData.waitDaysAfterReceive : 1">
              <el-input type="number" v-model.trim="formData.waitDaysAfterReceive" clearable placeholder=""> </el-input>天后生效
            </el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="券面值" v-if="formData.type === 1" prop="amount">
          <el-input
            style="width: 380px"
            :disabled="ptypes === 'online'"
            type="number"
            v-model.trim="formData.amount"
            clearable
            placeholder="每张代金券可以抵扣金额"
          >
          </el-input>
          元
        </el-form-item>
        <el-form-item label="券折扣率" v-if="formData.type === 2" prop="amount">
          <el-input
            style="width: 380px"
            :disabled="ptypes === 'online'"
            type="number"
            v-model.trim="formData.amount"
            clearable
            placeholder="每张代金券的折扣率，6.5 折输入 6.5"
          >
          </el-input>
          折
        </el-form-item>
        <el-form-item label="满" prop="floorAmount">
          <el-input
            style="width: 380px"
            :disabled="ptypes === 'online'"
            type="number"
            v-model.trim="formData.floorAmount"
            clearable
            placeholder="请输入券使用门槛"
          >
          </el-input
          >元可以用</el-form-item
        >
        <el-form-item label="最高可优惠" v-if="formData.type === 2" prop="ceilingAmount">
          <el-input
            style="width: 380px"
            :disabled="ptypes === 'online'"
            type="number"
            v-model.trim="formData.ceilingAmount"
            clearable
            placeholder="请输入单张券最高可优惠金额"
          >
          </el-input>
          元</el-form-item
        >
        <el-form-item label="券核销方" prop="useType">
          <el-radio-group v-model="formData.useType" :disabled="ptypes === 'online'">
            <el-radio :label="2">项目</el-radio>
            <el-radio :label="1"
              >商户<span class="el-form-item-blue" @click="handleChooseShops">已选择{{ formData.shopIds.length }}家商户,点击修改</span></el-radio
            >
          </el-radio-group>
        </el-form-item>
        <el-form-item label="券投放库存量" prop="quantity">
          <el-input
            :disabled="ptypes === 'online'"
            style="width:380px;margin-right: 8px;"
            v-model.trim="formData.quantity"
            clearable
            placeholder="请输入券投放库存量"
          >
          </el-input
          >张
        </el-form-item>
        <el-form-item label="券单人领取限制" prop="qtyLimitPerUser">
          <el-input
            style="width: 380px;margin-right: 8px;"
            :disabled="ptypes === 'online'"
            v-model.trim="formData.qtyLimitPerUser"
            clearable
            placeholder="请输入券单人领取限制"
          >
          </el-input
          >张
          <p class="tips">不填写或填写0，表示没有领取限制</p>
        </el-form-item>
        <el-form-item label="客服电话" prop="serviceMobile">
          <el-input style="width: 380px" v-model.trim="formData.serviceMobile" clearable placeholder="请输入客服电话，不填默认显示项目客服电话"></el-input>
        </el-form-item>

        <el-form-item label="会员权限限制" prop="rightLimit">
          <el-switch v-model="formData.rightLimit" @change="changeLimit"></el-switch>
          <div class="form_item_inner">
            <el-checkbox-group v-model="formData.mcLimits" :disabled="!formData.rightLimit">
              <el-checkbox :label="item.id" v-for="(item, index) in cardList" :key="item.id" @change="changeCheckHandle($event, index)">
                {{ item.name }}
              </el-checkbox>
            </el-checkbox-group>
          </div>
        </el-form-item>
        <el-form-item label="防刷验证" prop="openHighVerify">
          <el-switch v-model="formData.openHighVerify" class="mb-2" />
          <span style="color: #C0C4CC;">&ensp;开启后用户领券时需要防刷验证，验证通过后方可领取。建议仅针对高价值的券开启，以免影响用户体验</span>
        </el-form-item>

        <el-form-item label="关联标签" prop="tagList">
          <div style="height: 11px"></div>
          <p class="tips">（最多可关联3种标签）</p>
          <div class="tags form_item_inner">
            <el-tag v-for="(item, index) in tagList" :key="index" :type="item.selected ? '' : 'info'" @click="tagHandle(index)">{{ item.name }}</el-tag>
          </div>
        </el-form-item>
        <div style="height: 50px"></div>
        <el-form-item>
          <el-button type="primary" size="large" @click="submitHandle('online')" :loading="loading" v-if="checkPermission('RuleEdit')">保存并上线</el-button>
          <el-button type="primary" size="large" @click="submitHandle()" v-if="checkPermission('RuleEdit') && ptypes !== 'online'">暂存</el-button>
        </el-form-item>
      </el-form>
    </div>
    <mcShopSelect ref="shopSelect" :selected="formData.shopIds" @select="handleSelectShop"></mcShopSelect>
  </div>
</template>

<script>
import { activityCreateApi, activityModifyApi, activityUpdateState, uploadImageApi, getActivityApi } from '@/api/alicoupon'
import mcShopSelect from './components/selectShop.vue'
import config from '@/utils/config'
export default {
  name: 'rule',
  components: { mcShopSelect },
  data() {
    return {
      formData: {
        id: '',
        shopIds: [],
        couponChannel: 1,
        type: 1,
        activityName: '',
        shopName: '',
        shopLogo: {},
        startTime: '',
        endTime: '',
        desc: '',
        coverPhoto: {},
        photoList: [],
        useTmeType: 1,
        validBeginTime: '',
        validEndTime: '',
        validDaysAfterReceive: '',
        waitDaysAfterReceive: 1,
        amount: '',
        floorAmount: '',
        ceilingAmount: '',
        mcLimits: [],
        openHighVerify: false,
        quantity: '',
        qtyLimitPerUser: '',
        serviceMobile: '',
        rightLimit: false,
        tagList: [],
        time: [],
        validtime: [],
        deliveryType: 2,
        useType: 2,
        state: '', //状态 1草稿 暂存 2上线中 创建活动
      },

      rules: {
        'coverPhoto.resourceUrl': [
          { required: true, message: '请选择券详情封面图', trigger: 'change' },
          {
            validate: (rule, value, callback) => {
              if (!value || !value.length) {
                callback(new Error('请选择券详情封面图'))
              }
              callback()
            },
          },
        ],
        'shopLogo.resourceUrl': [
          { required: true, message: '请选择商家 logo', trigger: 'change' },
          {
            validate: (rule, value, callback) => {
              if (!value || !value.length) {
                callback(new Error('请选择商家 logo'))
              }
              callback()
            },
          },
        ],
        type: [{ required: true, message: '请选择券类型', trigger: 'change' }],
        activityName: [{ required: true, message: '请输入券活动名称', trigger: 'blur' }],
        time: [
          { required: true, message: '请选择用户领券有效期', trigger: 'blur' },
          {
            validator: (rule, value, callback) => {
              if (!value || !value.length) {
                callback(new Error('请选择用户领券有效期'))
              } else if (!value[0] || !value[1]) {
                callback(new Error('请选择用户领券有效期'))
              } else if (!!value[0] && !!value[1]) {
                const daycha = Date.parse(value[1]) - Date.parse(value[0])
                const days = Math.floor(daycha / 24 / 3600 / 1000)
                if (days > 180) {
                  callback(new Error('用户领券有效期不得大于180天'))
                } else {
                  callback()
                }
              }
              callback()
            },
          },
        ],
        shopName: [{ required: true, message: '请输入商户品牌名称', trigger: 'blur' }],
        desc: [{ required: true, message: '请输入券详情说明', trigger: 'blur' }],
        useTmeType: [{ required: true, message: '请选择券使用有效期', trigger: 'change' }],
        validtime: [
          { required: true, message: '请选择用户领券有效期', trigger: 'blur' },
          {
            validator: (rule, value, callback) => {
              if (this.formData.useTmeType == 1 && (!value || !value.length)) {
                callback(new Error('请选择券使用有效期'))
              } else if (!value[0] || !value[1]) {
                callback(new Error('请选择券使用有效期'))
              }
              callback()
            },
          },
        ],
        quantity: [{ required: true, message: '请输入券投放库存量', trigger: 'blur' }],
        amount: [
          { required: true, message: '请输入', trigger: 'blur' },
          {
            trigger: 'blur',
            validator: this.validatorAmount,
          },
        ],
        floorAmount: [
          { required: true, message: '请输入门槛值', trigger: 'blur' },
          { trigger: 'blur', validator: this.validateFloor2Number },
        ],
        ceilingAmount: [
          { required: true, message: '请输入领取上限', trigger: 'blur' },
          { trigger: 'blur', validator: this.validateFloor2Number },
        ],
        validDaysAfterReceive: [
          { required: true, message: '请输入时段', trigger: 'blur' },
          { trigger: 'blur', validator: this.validateIntNumber },
        ],
      },
      loading: false,
      readonly: false,
      cardList: [],
      tagList: [],
      objConfig: {
        url: config.couponMp + '/CVRuleTemp/SelCVRule/ListWhole?mallid=' + this.$store.getters.mallId + '&platformsToShow="1,3"&orgurl=',
      },
      cvrData: {},
      showerrortips: '',
      shopchooseDialog: {
        shopData: [],
        show: false,
      },
      shopIds: [],
      activeID: 0,
      ptypes: '', //页面类型查看dis时候所有不允许编辑,草稿 draft时候 所有都支持编辑，online上线的活动不允许编辑券类型以及类型相关的面值门槛值以及核销方
    }
  },
  created() {
    this.activeID = this.$route.query.id || 0
    this.ptypes = this.$route.query.type || ''
    this.getDetails()
  },
  methods: {
    handleVerifyType() {},
    handleSelectShop(e) {
      if (e.type === 'cho') {
        this.formData.shopIds = e.data
      } else {
        this.shopIds = e.data
      }
    },
    alidatorPhoto(rule, value, callback) {
      if (value) {
        callback()
      }
    },
    validateIntNumber(rule, value, callback) {
      const reg = /^[0-9]*$/g
      if (this.formData.useTmeType === 2) {
        if (value !== '' && !reg.test(value)) {
          callback(new Error('输入格式错误, 支持输入大于 0 的正整数'))
        } else {
          if (Number(value) > 0) {
            callback()
          } else {
            callback(new Error('输入大于0的正整数'))
          }
        }
      }
    },
    validatorAmount(rule, value, callback) {
      if (this.formData.type == 1) {
        const reg = /^(([1-9]{1}\d*)|[0]{1})?(\.?\d{0,2})$/g
        if (value == '') {
          callback(new Error('请输入券面值'))
        } else if (value !== '') {
          if (!reg.test(value)) {
            callback(new Error('输入格式错误, 请输入数字，支持保留两位小数'))
          } else if (value < 0.1) {
            callback(new Error('输入大于0.1的面值'))
          } else if (value > 3000) {
            callback(new Error('输入小于3000的面值'))
          } else {
            callback()
          }
        } else {
          callback
        }
      } else {
        const reg = /^(([1-9]{1}\d*)|[0]{1})?(\.?\d{0,2})$/g
        if (value !== '' && !reg.test(value)) {
          callback(new Error('输入格式错误, 请输入数字0 ~ 10，支持保留两位小数'))
        } else {
          if (Number(value) >= 0.1 && Number(value) <= 10) {
            callback()
          } else {
            callback(new Error('输入格式错误, 请输入数字0 ~ 10，支持保留两位位小数'))
          }
        }
      }
    },
    validateFloor2Number(rule, value, callback) {
      debugger
      const reg = /^(([1-9]{1}\d*)|[0]{1})?(\.?\d{0,2})$/g
      if (value !== '' && !reg.test(value)) {
        callback(new Error('输入格式错误, 请输入数字，支持保留两位小数'))
      } else {
        if (Number(value) >= 0.1 && Number(value) <= 50000) {
          callback()
        } else {
          callback(new Error('输入大于 0.1 小于50000的整数'))
        }
      }
    },
    handleChooseShops() {
      this.$refs.shopSelect.show()
    },
    changeTime(val, type) {
      if (val && val.length) {
        this.formData[type[0]] = val[0]
        this.formData[type[1]] = val[1]
      } else {
        this.formData[type[0]] = ''
        this.formData[type[1]] = ''
      }
      this.$forceUpdate()
    },
    submitHandle(type) {
      this.$refs.formData.validate(val => {
        if (val) {
          this.addRuleHandle(type)
        }
      })
    },
    addRuleHandle(type) {
      this.loading = true
      let cards = this.formData.mcLimits
      this.formData.mcLimits = this.cardList.filter(f => cards?.find(_f => _f == f.id) && f.type == 1)
      this.formData.vipLimits = this.cardList.filter(f => cards?.find(_f => _f == f.id) && f.type == 2)
      this.formData.tagList = this.tagList.filter(f => f.selected).map(m => m.id)
      this.formData.state = type === 'online' ? 2 : 1 // 状态 1草稿 暂存 2上线中 创建活动
      this.formData.shopIds = this.formData.useType == 2 ? this.shopIds : this.formData.shopIds
      this.formData.id = this.$route.query.id
      if (this.formData.shopIds.length < 1) {
        this.$message.error('请至少选择一个商户')
        return
      }
      if (this.activeID > 0) {
        activityModifyApi(this.formData)
          .then(res => {
            this.loading = false
            if (res.bizCode == 1) {
              if (type === 'online' && this.ptypes !== 'online') {
                this.handleOnline()
              } else {
                this.$message({
                  type: 'success',
                  message: '编辑成功！',
                })
                setTimeout(() => {
                  this.$router.push(`/a/cougethub/alicouponList?mallID=${this.$route.query.mallID}`)
                })
              }
            } else {
              this.$message.error(res.msg)
            }
          })
          .catch(err => {
            this.loading = false
          })
      } else {
        activityCreateApi(this.formData)
          .then(res => {
            this.loading = false
            if (res.bizCode == 1) {
              this.$message({
                type: 'success',
                message: '创建成功！',
              })
              setTimeout(() => {
                this.$router.push(`/a/cougethub/alicouponList?mallID=${this.$route.query.mallID}`)
              })
            } else {
              this.$message.error(res.msg)
            }
          })
          .catch(err => {
            this.loading = false
          })
      }
    },
    //上线活动
    handleOnline() {
      activityUpdateState({
        id: this.activeID,
        state: 3,
      })
        .then(res => {
          if (res.bizCode == 1) {
            this.$message({
              type: 'success',
              message: '上线成功！',
            })
            setTimeout(() => {
              this.$router.push(`/a/cougethub/alicouponList?mallID=${this.$route.query.mallID}`)
            }, 1000)
          } else {
            this.$message.error(res.msg)
          }
        })
        .catch(err => {
          console.log(err)
        })
    },
    //获取当前活动详情
    getDetails() {
      getActivityApi({
        id: this.$route.query.id || '',
      })
        .then(res => {
          // console.log(res)
          if (res.bizCode == 1 && res.data) {
            const data = res.data
            this.cardList = data.vcsAll
            this.tagList = data.tagsAll
            if (this.activeID == 0) {
              return
            }
            this.formData = Object.assign({}, this.formData, data)
            this.formData.time = [data.startTime, data.endTime]
            this.formData.validtime = [data.validBeginTime, data.validEndTime]
            const mcLimits = data.vcsAll.filter(f => f.selected).map(m => m.id)
            this.formData.mcLimits = mcLimits?.length > 0 ? mcLimits : []
            console.log(this.formData)
            this.formData.tagList = data.tagsAll.filter(f => f.selected)
            if (this.ptypes !== 'dis') {
              this.ptypes = [3, 7].includes(data.state) ? 'online' : [1, 4].includes(data.state) ? 'draft' : this.ptypes
            }
            console.log(this.ptypes)
          } else {
            this.$message.error(res.msg)
          }
        })
        .catch(res => {
          // this.$message.error(res?.msg)
        })
    },

    changeLimit(val) {
      if (!val) {
        this.formData.mcLimits = []
      }
    },
    tagHandle(i) {
      this.tagList[i].selected = !this.tagList[i].selected
      if (this.tagList[i].selected) {
        this.formData.tagList.push(this.tagList[i])
        if (this.formData.tagList.length > 3) {
          let o = this.formData.tagList.shift()
          let _i = this.tagList.findIndex(_f => _f.id == o.id)
          this.tagList[_i].selected = false
        }
      } else {
        let _i = this.formData.tagList.findIndex(f => f.id == this.tagList[i].id)
        this.formData.tagList.splice(_i, 1)
      }
    },

    changeCheckHandle(val, i) {
      this.cardList[i].selected = val
    },
    async handleWeixinRelayPhotoSuccess(obj) {
      this.$loading({
        lock: true,
        text: 'Loading',
        spinner: 'el-icon-loading',
      })
      const type = obj.action
      let req = new FormData()
      req.append('file', obj.file)
      req.append('fileKey', type)
      req.append('mallId', this.$route.query.mallID)
      uploadImageApi(req)
        .then(res => {
          this.$loading().close()
          if (res.bizCode == 1) {
            if (type == '1') {
              this.formData.shopLogo = res.data
            } else if (type == '2') {
              this.formData.coverPhoto = res.data
            } else {
              this.formData.photoList.push({
                uid: obj.file.uid,
                ...res.data,
                name: obj.file.name,
              })
            }
          } else {
            this.$refs.imgLoadMutipul.uploadFiles.splice(this.$refs.imgLoadMutipul.uploadFiles.indexOf(obj.file), 1)
            this.$loading().close()
            this.$message({ message: res.msg || '上传失败', type: 'warning' })
          }
        })
        .catch(err => {
          this.$refs.imgLoadMutipul.uploadFiles.splice(this.$refs.imgLoadMutipul.uploadFiles.indexOf(obj.file), 1)

          this.$loading().close()
          this.$message({ message: err.msg || '上传失败', type: 'warning' })
        })
    },
    deleteIndexImg(type) {
      if (type == '1') {
        this.formData.shopLogo = {}
      } else if (type == '2') {
        this.formData.coverPhoto = {}
      }
    },
    handleexceed() {
      this.$message({ message: `当前限制选择 3 个图片`, type: 'warning' })
    },
    handleRemove(file) {
      console.log(file)
      const i = this.formData.photoList.findIndex(item => item.uid === file.uid)
      this.$refs.imgLoadMutipul.uploadFiles.splice(this.$refs.imgLoadMutipul.uploadFiles.indexOf(file), 1)
      if (i > -1) {
        this.formData.photoList.splice(i, 1)
      }
    },
  },
}
</script>

<style lang="scss">
.form_item_inner {
  max-width: 800px;
  line-height: normal;
  .inner_head {
    line-height: 40px;
    padding: 0 20px;
    background: #f5f5f5;
    color: #999;
  }
  .inner_body {
    padding: 10px 0;
  }
}
.tips {
  color: #c0c4cc;
  font-size: 12px;
  line-height: 20px;
}
.tags {
  margin-top: 10px;
  span {
    margin-right: 10px;
    margin-bottom: 10px;
    cursor: pointer;
  }
}
.el-form-item-blue {
  color: #3d95e1;
  font-size: 14px;
  cursor: pointer;
}
.avatar-uploader {
  position: relative;
  display: block;
  .el-upload {
    border: 1px dashed #d9d9d9;
    border-radius: 6px;
    cursor: pointer;
    position: relative;
    overflow: hidden;
    :hover {
      border-color: #409eff;
    }
  }
}

.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  text-align: center;
}
.avatar {
  display: block;
  width: 200px;
  height: 200px;
}
input::-webkit-outer-spin-button,
input::-webkit-inner-spin-button {
  -webkit-appearance: none !important;
}

input[type='number'] {
  -moz-appearance: textfield; /* 此处写不写都可以 */
}
</style>
