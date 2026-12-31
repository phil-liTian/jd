<template>
  <div class="page-main">
    <pageHead name="券投放配置" :link="-1"></pageHead>
    <div class="detail-main">
      <el-form :model="formData" label-width="260px" :rules="rules" ref="formData">
        <el-form-item label="用户领券有效期" prop="time">
          <el-date-picker style="width: 380px" v-model="formData.time" type="datetimerange" range-separator="至"
            value-format="yyyy-MM-dd HH:mm:ss" :default-time="['00:00:00', '23:59:59']" start-placeholder="开始日期"
            end-placeholder="结束日期" @change="changeTime">
          </el-date-picker>
          <p class="tips">仅限用户在以上有效期内可领取</p>
        </el-form-item>
        <el-form-item label="会员权限限制" prop="rightLimit">
          <el-switch v-model="formData.rightLimit" @change="changeLimit"></el-switch>
          <div class="form_item_inner">
            <el-checkbox-group v-model="formData.mcLimits" :disabled="!formData.rightLimit">
              <el-checkbox :label="item.id" v-for="(item, index) in cardList" :key="index"
                @change="changeCheckHandle($event, index)">
                {{ item.name }}
              </el-checkbox>
            </el-checkbox-group>
          </div>
        </el-form-item>
        <el-dialog title="领券中心 领取权益限制" :visible.sync="equityLimitVisible" width="800px" :append-to-body="true"
          :close-on-click-modal="false" :before-close="handleCloseEquityLimit">
          <div class="wn_load" v-if="wnloading"><i class="el-icon-loading"></i></div>
          <iframe :src="equityLimitUrl" class="limit_frame" id="limit_frame" v-show="!wnloading"></iframe>
          <span slot="footer" class="dialog-footer">
            <el-button @click="handleCloseEquityLimit">取 消</el-button>
            <el-button type="primary" @click="confirmEquityLimit">确 定</el-button>
          </span>
        </el-dialog>
        <el-form-item label="领取权益说明" prop="equityDesc" v-if="formData.equityLimit">
          <el-input type="textarea" :rows="4" placeholder="请输入领取权益说明，限200字以内" maxlength="200" style="width: 500px;"
            show-word-limit v-model="formData.equityDesc">
          </el-input>
        </el-form-item>
        <el-form-item label="防刷验证" prop="openHighVerify" v-if="formData.glOpenHighVerify">
          <el-switch v-model="formData.openHighVerify" class="mb-2" />
          <span style="color: #C0C4CC;">&ensp;开启后用户领券时需要防刷验证，验证通过后方可领取。建议仅针对高价值的券开启，以免影响用户体验</span>
        </el-form-item>
        <el-form-item label="关联分组" prop="tagList">
          <div style="height: 11px"></div>
          <!-- <p class="tips">（最多可关联3种标签）</p> -->
          <div class="tags form_item_inner">
            <el-tag v-for="(item, index) in tagList" :key="index" :type="item.selected ? '' : 'info'"
              @click="tagHandle(index)">{{ item.name }}</el-tag>
          </div>
        </el-form-item>
        <!-- <el-form-item label="领取方式" prop="receiveType">
          <div>
            <el-radio-group v-model="receiveType">
              <el-radio :label="1">单选</el-radio>
              <el-radio :label="2">全选</el-radio>
              <el-radio :label="3">不限制</el-radio>
            </el-radio-group>
          </div>
          <p class="tips" style="margin: 5px 0" v-if="!$route.query.id">单选：多张券用户可任选1种；全选：多张券用户一次性全部领取；不限：所有券用户可随意领取</p>
        </el-form-item> -->
        <el-form-item label="选择券" prop="data">
          <div style="padding-right: 20px">
            <template>
              <div class="inner_body">
                <el-button type="primary" size="small" plain icon="el-icon-plus" @click="addTable()"
                  v-if="!$route.query.id && formData.data.length <= 10">选择</el-button>
                <p class="tips" style="margin: 5px 0" v-if="!$route.query.id">（支持批量添加多张相同类型的券）</p>
                <el-table :data="formData.data" class="list-table" stripe>
                  <el-table-column prop="MallOrShopName" label="发放方" width="80"></el-table-column>
                  <el-table-column prop="sendName" label="发放方名称" min-width="160"></el-table-column>
                  <el-table-column prop="cvrTypeName" label="券类型" width="80"></el-table-column>
                  <el-table-column prop="cvrNo" label="券编号" width="200"></el-table-column>
                  <el-table-column prop="cvrName" label="券名称" width="160"></el-table-column>
                  <el-table-column prop="StoreCount" label="总库存" width="80"></el-table-column>
                  <el-table-column prop="StoreOverCount" label="总可用" width="80"></el-table-column>
                  <el-table-column prop="putInStock" label="投放量" width="100">
                    <template slot-scope="{ $index }">
                      <el-form-item :prop="'data.' + $index + '.putInStock'" label-width="0px" :rules="{
                        message: '请输入正确的数字',
                        pattern: /^(0|[1-9]\d*)(\.\d+)?$/,
                        required: true,
                        validator: (rule, value, callback) => {
                          numberRule(rule, value, callback, true)
                        },
                      }">
                        <el-input v-model="formData.data[$index].putInStock" size="small" clearable
                          maxlength="7"></el-input>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column prop="edMaxGet" label="每日上限" width="100">
                    <template slot-scope="{ $index }">
                      <el-form-item :prop="'data.' + $index + '.edMaxGet'" label-width="0px" :rules="{
                        message: '请输入正确的数字',
                        pattern: /^(0|[1-9]\d*)(\.\d+)?$/,
                        validator: (rule, value, callback) => {
                          numberRule(rule, value, callback)
                        },
                      }">
                        <el-input v-model="formData.data[$index].edMaxGet" size="small" clearable
                          maxlength="7"></el-input>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column prop="todayCanGet" label="今日可领" width="80">
                    <template slot-scope="{ $index }">
                      <span>{{ formData.data[$index].todayCanGet }}</span>
                    </template>
                  </el-table-column>
                  <el-table-column prop="epMaxGet" label="每人领取上限" width="120">
                    <template slot-scope="{ $index }">
                      <el-form-item :prop="'data.' + $index + '.epMaxGet'" label-width="0px" :rules="{
                        message: '请输入正确的数字',
                        pattern: /^(0|[1-9]\d*)(\.\d+)?$/,
                        validator: (rule, value, callback) => {
                          numberRule(rule, value, callback)
                        },
                      }">
                        <el-input v-model="formData.data[$index].epMaxGet" size="small" clearable
                          maxlength="7"></el-input>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column prop="epEDMaxGet" label="每人每日领取上限" width="140">
                    <template slot-scope="{ $index }">
                      <el-form-item :prop="'data.' + $index + '.epEDMaxGet'" label-width="0px" :rules="{
                        message: '请输入正确的数字',
                        pattern: /^(0|[1-9]\d*)(\.\d+)?$/,
                        validator: (rule, value, callback) => {
                          numberRule(rule, value, callback)
                        },
                      }">
                        <el-input v-model="formData.data[$index].epEDMaxGet" size="small" clearable
                          maxlength="7"></el-input>
                      </el-form-item>
                    </template>
                  </el-table-column>

                  <el-table-column prop="putInOverStock" label="剩余量" width="80">
                    <template slot-scope="{ $index }">
                      <span>{{ formData.data[$index].putInOverStock }}</span>
                    </template>
                  </el-table-column>
                  <el-table-column prop="" label="操作" width="80" fixed="right" v-if="!$route.query.id">
                    <template slot-scope="{ $index }">
                      <el-button type="text" size="default" @click="removeHandle($index)">删除</el-button>
                    </template>
                  </el-table-column>
                </el-table>
              </div>
            </template>
          </div>
          <div class="el-form-item__error" v-show="showerrortips">{{ showerrortips }}</div>
        </el-form-item>

        <div style="height: 50px"></div>
        <el-form-item>
          <el-button type="primary" size="large" @click="submitHandle()" :loading="loading"
            v-if="checkPermission('RuleEdit')">保
            存</el-button>
          <el-button type="primary" size="large" plain @click="resetForm" v-if="checkPermission('RuleEdit')">重
            置</el-button>
        </el-form-item>
      </el-form>
    </div>
    <coupon :obj="objConfig" @getSelectCoupon="getSelectCoupon" @close="dialoghandleClose" v-if="dialogVisible"
      :show="dialogVisible"></coupon>
  </div>
</template>

<script>
import { getOne, addRule, updateRule } from '@/api/index'
import coupon from './components/coupon'
import config from '@/utils/config'
function debounce(func, wait) {
  let timeout
  return function (...args) {
    clearTimeout(timeout)
    timeout = setTimeout(() => func.apply(this, args), wait)
  }
}
export default {
  name: 'rule',
  components: {
    coupon,
  },
  data() {
    return {
      formData: {
        time: '',
        endTime: '',
        startTime: '',
        rightLimit: false,
        openHighVerify: false,
        glOpenHighVerify: false,
        mcLimits: [],
        tagList: [],
        data: [],
        equityLimit: false,
        equityLimitId: '',
        equityDesc: '',
        receiveType: 1,
      },
      equityLimitVisible: false,
      equityLimitUrl: '',
      rules: {
        time: [
          { required: true, message: '请选择用户领券有效期', trigger: 'blur' },
          {
            validator: (rule, value, callback) => {
              if (!value || !value.length) {
                callback(new Error('请选择用户领券有效期'))
              } else if (!value[0] || !value[1]) {
                callback(new Error('请选择用户领券有效期'))
              }
              callback()
            },
          },
        ],
        equityLimitId: [
          {
            validator: (rule, value, callback) => {
              if (this.formData.equityLimit && !this.formData.equityLimitId) {
                callback(new Error('请选择权益配置！'))
              }
              callback()
            }
          }
        ],
        equityDesc: [
          {
            validator: (rule, value, callback) => {
              if (this.formData.equityLimit && !this.formData.equityDesc) {
                callback(new Error('请输入权益说明！'))
              }
              callback()
            }
          }
        ]
      },
      loading: false,
      readonly: false,
      cardList: [],
      tagList: [],
      objConfig: {
        url: config.couponMp + '/CVRuleTemp/SelCVRule/ListMultipleWhole?mallid=' + this.$store.getters.mallId + '&platformsToShow="1,3"&orgurl=',
      },
      dialogVisible: false,
      cvrData: {},
      showerrortips: '',
      wn: null,
      wnloading: false,
      newLimitId: '',
      newLimitTip: '',
      BusinessID: ''
    }
  },
  created() {
    this.getOptions()
    if (this.$route.query.id) {
      this.BusinessID = this.$route.query.id
    }
  },
  methods: {
    openeQuityLimitVisible() {
      this.wnloading = true
      let equityLimitUrl = `${config.local}a/commpage/pay?mallID=${this.$route.query.mallID}&SceneID=201&BusiType=8&v_timestamp=`
      if (this.BusinessID) {
        equityLimitUrl += `&BusinessID=${this.BusinessID}`
      }
      if (this.newLimitId) {
        equityLimitUrl += `&ID=${this.newLimitId}`
      }
      this.equityLimitUrl = equityLimitUrl
      this.equityLimitVisible = true
      this.$nextTick(() => {
        this.wn = document.getElementById('limit_frame').contentWindow
        window.addEventListener('message', e => {
          this.wnloading = false
          const { type, fromSource } = e.data
          if (type === 'mp-paymessage') {
            this.handleFormsource(fromSource)
          }
        })
      })
    },
    handleFormsource(data) {
      if (data) {
        const { resResult, form } = data
        if (resResult.m === 1) {
          this.formData.equityLimitId = resResult.d.ID
          this.newLimitId = resResult.d.ID
          this.newLimitTip = '已配置，保存后生效'
          this.handleCloseEquityLimit()
          this.$nextTick(() => this.$refs['formData']?.validateField('equityLimitId'))
        }
      }
    },
    handleCloseEquityLimit() {
      window.removeEventListener('message', null)
      this.equityLimitVisible = false
    },
    confirmEquityLimit: debounce(function () {
      if (this.wnloading) return
      this.wn.postMessage({ type: 'mp-wantmessage' }, '*')
    }, 300),
    numberRule(rule, value, callback, required) {
      if (!required && !value) {
        callback()
        return false
      }
      let pattern = /^(0|[1-9]\d*)(\.\d+)?$/
      if (!pattern.test(value)) {
        this.showerrortips = '请输入正确的数字'
        callback(new Error('请输入正确的数字'))
      } else {
        this.showerrortips = ''
        callback()
      }
    },
    changeTime(val) {
      if (val && val.length) {
        this.formData.startTime = val[0]
        this.formData.endTime = val[1]
      } else {
        this.formData.startTime = ''
        this.formData.endTime = ''
      }
    },
    submitHandle() {
      this.$refs.formData.validate(val => {
        if (!this.formData.data.length) {
          this.showerrortips = '请至少选择一个券'
          return false
        }
        if (!this.checkLimitCoupon()) {
          return
        }
        if (val) {
          this.showerrortips = ''
          if (!this.$route.query.id) {
            this.addRuleHandle()
          } else {
            this.updateRuleHandle()
          }
        }
      })
    },
    updateRuleHandle() {
      this.loading = true
      let _couponSelect = this.formData.data[0]
      let cards = this.formData.mcLimits
      let _mcLimits = this.cardList.filter(f => cards.find(_f => _f == f.id) && f.type == 1)
      let _vipLimits = this.cardList.filter(f => cards.find(_f => _f == f.id) && f.type == 2)
      let _data = {
        id: this.$route.query.id,
        deliveryType: 2,
        endTime: this.formData.endTime,
        mallId: this.$route.query.mallID,
        mcLimits: _mcLimits,
        rightLimit: this.formData.rightLimit,
        openHighVerify: this.formData.openHighVerify,
        startTime: this.formData.startTime,
        tagList: this.tagList.filter(f => f.selected).map(m => m.id),
        vipLimits: _vipLimits,
        equityLimit: this.formData.equityLimit,
        equityLimitId: this.formData.equityLimitId,
        equityDesc: this.formData.equityDesc,
      }
      if (Number(_couponSelect.edMaxGet) !== Number(this.cvrData.edMaxGet)) {
        _data.edMaxUpdateModel = {
          type: Number(_couponSelect.edMaxGet) - Number(this.cvrData.edMaxGet) > 0 ? 1 : 2,
          value: Math.abs(Number(_couponSelect.edMaxGet) - Number(this.cvrData.edMaxGet)),
        }
      }
      if (Number(_couponSelect.epMaxGet) !== Number(this.cvrData.epMaxGet)) {
        _data.epMaxUpdateModel = {
          type: Number(_couponSelect.epMaxGet) - Number(this.cvrData.epMaxGet) > 0 ? 1 : 2,
          value: Math.abs(Number(_couponSelect.epMaxGet) - Number(this.cvrData.epMaxGet)),
        }
      }
      if (Number(_couponSelect.epEDMaxGet) !== Number(this.cvrData.epEDMaxGet)) {
        _data.epedMaxUpdateModel = {
          type: Number(_couponSelect.epEDMaxGet) - Number(this.cvrData.epEDMaxGet) > 0 ? 1 : 2,
          value: Math.abs(Number(_couponSelect.epEDMaxGet) - Number(this.cvrData.epEDMaxGet)),
        }
      }
      if (Number(_couponSelect.putInStock) !== Number(this.cvrData.putInStock)) {
        _data.stockUpdateModel = {
          type: Number(_couponSelect.putInStock) - Number(this.cvrData.putInStock) > 0 ? 1 : 2,
          value: Math.abs(Number(_couponSelect.putInStock) - Number(this.cvrData.putInStock)),
        }
      }
      updateRule(_data)
        .then(res => {
          this.loading = false
          if (res.bizCode == 1) {
            this.$message({
              type: 'success',
              message: '保存成功！',
            })
            setTimeout(() => {
              this.$router.push(`/a/cougethub/list?mallID=${this.$route.query.mallID}`)
            })
          } else {
            this.$message.error(res.msg)
          }
        })
        .catch(err => {
          this.loading = false
        })
    },
    addRuleHandle() {
      this.loading = true
      let _couponSelectDTOList = this.formData.data.map(m => {
        return {
          cvrId: m.cvrId,
          cvrName: m.cvrName,
          cvrNo: m.cvrNo,
          cvrType: m.cvrType,
          cvrTypeName: m.cvrTypeName,
          edMaxGet: Number(m.edMaxGet),
          epEDMaxGet: Number(m.epEDMaxGet),
          epMaxGet: Number(m.epMaxGet),
          putInStock: Number(m.putInStock),
        }
      })
      let cards = this.formData.mcLimits
      let _mcLimits = this.cardList.filter(f => cards.find(_f => _f == f.id) && f.type == 1)
      let _vipLimits = this.cardList.filter(f => cards.find(_f => _f == f.id) && f.type == 2)
      let _data = {
        couponSelectDTOList: _couponSelectDTOList,
        deliveryType: 2,
        endTime: this.formData.endTime,
        mallId: this.$route.query.mallID,
        mcLimits: _mcLimits,
        rightLimit: this.formData.rightLimit,
        openHighVerify: this.formData.openHighVerify,
        glOpenHighVerify: this.formData.glOpenHighVerify,
        startTime: this.formData.startTime,
        tagList: this.tagList.filter(f => f.selected).map(m => m.id),
        vipLimits: _vipLimits,
        equityLimit: this.formData.equityLimit,
        equityLimitId: this.formData.equityLimitId,
        equityDesc: this.formData.equityDesc,
      }
      addRule(_data)
        .then(res => {
          this.loading = false
          if (res.bizCode == 1) {
            this.$message({
              type: 'success',
              message: '保存成功！',
            })
            setTimeout(() => {
              this.$router.push(`/a/cougethub/list?mallID=${this.$route.query.mallID}`)
            })
          } else {
            this.$message.error(res.msg)
          }
        })
        .catch(err => {
          this.loading = false
        })
    },
    resetForm() {
      if (!this.$route.query.id) {
        Object.assign(this.formData, this.$options.data.call(this).formData)
        this.tagList.forEach(f => {
          f.selected = false
        })
        this.formData.data = []
      } else {
        this.getOptions()
      }
    },
    getOptions() {
      getOne({
        id: this.$route.query.id || '',
        mallId: Number(this.$route.query.mallID),
      })
        .then(res => {
          // console.log(res)
          if (res.bizCode == 1 && res.data) {
            this.cardList = res.data.vcsAll
            this.tagList = res.data.tagsAll
            this.initData(res.data)
          } else {
            this.$message.error(res.msg)
          }
        })
        .catch(err => { })
    },
    initData(data) {
      this.formData.glOpenHighVerify = data.glOpenHighVerify
      if (!this.$route.query.id) return
      this.formData.rightLimit = data.rightLimit
      this.formData.openHighVerify = data.openHighVerify
      this.formData.mcLimits = data.vcsAll.filter(f => f.selected).map(m => m.id)
      this.formData.time = [data.startTime, data.endTime]
      this.formData.startTime = data.startTime
      this.formData.endTime = data.endTime
      this.formData.tagList = data.tagsAll.filter(f => f.selected)
      this.formData.equityLimit = data.equityLimit
      this.formData.equityLimitId = data.equityLimitId || ''
      this.formData.equityDesc = data.equityDesc || ''
      let cvrData = {
        MallOrShopName: { 1: '商户', 2: '项目' }[data.deliveryType],
        sendName: data.deliveryName,
        StoreCount: data.stock,
        StoreOverCount: data.overStock,
        cvrName: data.cvrName,
        cvrNo: data.cvrNo,
        cvrType: data.cvrType,
        cvrTypeName: data.cvrTypeName,
        edMaxGet: data.edMaxGet,
        epEDMaxGet: data.epEDMaxGet,
        epMaxGet: data.epMaxGet,
        putInStock: data.putInStock,
        putInOverStock: data.putInOverStock,
        todayCanGet: data.todayCanGet,
      }
      this.cvrData = { ...cvrData }
      this.formData.data = [cvrData]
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
        // if (this.formData.tagList.length > 3) {
        //   let o = this.formData.tagList.shift()
        //   let _i = this.tagList.findIndex(_f => _f.id == o.id)
        //   this.tagList[_i].selected = false
        // }
      } else {
        let _i = this.formData.tagList.findIndex(f => f.id == this.tagList[i].id)
        this.formData.tagList.splice(_i, 1)
      }
    },
    addTable() {
      this.dialogVisible = true
    },
    getSelectCoupon(val) {
      if (val.returnItem?.length < 1) {
        return false
      }
      this.formData.data = val.returnItem.map(item => {
        return {
          MallOrShopName: item.MallOrShopName,
          sendName: item.JoinMallList && item.JoinMallList.length ? item.JoinMallList[0].Name : '',
          StoreCount: item.StoreCount,
          StoreOverCount: item.StoreOverCount,
          cvrId: item.ID,
          cvrName: item.Name,
          cvrNo: item.RuleNo,
          cvrType: item.Type,
          cvrTypeName: item.TypeName,
          edMaxGet: '',
          epEDMaxGet: '',
          epMaxGet: '',
          putInStock: '',
          putInOverStock: '',
          todayCanGet: '',
        }
      })

      if (this.showerrortips === '请至少选择一个券') {
        this.showerrortips = ''
      }
      this.checkLimitCoupon()
    },
    checkLimitCoupon() {
      if (this.formData.equityLimit) {
        if (this.formData.data.length > 1) {
          this.showerrortips = '开启领取权益限制后，仅支持添加1张券'
          return false
        } else {
          this.showerrortips = ''
          return true
        }
      }
      return true
    },
    dialoghandleClose() {
      this.dialogVisible = false
    },
    removeHandle(i) {
      this.formData.data.splice(i, 1)
      this.checkLimitCoupon()
    },
    changeCheckHandle(val, i) {
      this.cardList[i].selected = val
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

.limit_frame {
  width: 760px;
  height: 500px;
  border: none;
}

.wn_load {
  text-align: center;
  font-size: 28px;
  color: #409EFF;
  padding: 120px 0;
}

.limit_tip {
  line-height: 18px;
  color: #F56C6C;
}
</style>
