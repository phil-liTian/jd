<template>
  <div>
    <pop-modal title="修改物流信息" :isShow="isShow" @modalclick="handleModalClick">
      <div class="address-content">
        <el-form :model="addressData" hide-required-asterisk :rules="rules" ref="addressForm" label-position="top" label-width="80px">
          <el-form-item label="用户姓名" prop="Receiver">
            <el-input v-model="addressData.Receiver" clearable></el-input>
          </el-form-item>
          <el-form-item label="联系方式" prop="ReceiverPhone">
            <el-input v-model="addressData.ReceiverPhone" clearable></el-input>
          </el-form-item>
          <el-form-item label="所在地区">
            <el-row :gutter="20">
              <el-col :span="12">
                <el-form-item prop="ProvinceID">
                  <el-select
                    v-model="addressData.ProvinceID"
                    filterable
                    clearable
                    placeholder="请选择省"
                    style="width:100%;"
                    :popper-append-to-body="false"
                    popper-class="select"
                    @change="handleChange($event, 'proviceOptions', 'cityOptions')"
                  >
                    <el-option v-for="item in proviceOptions" :key="item.value" :label="item.label" :value="item.value"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item prop="CityID">
                  <el-select
                    v-model="addressData.CityID"
                    filterable
                    clearable
                    placeholder="请选择市"
                    style="width:100%;"
                    :popper-append-to-body="false"
                    popper-class="select"
                    @change="handleChange($event, 'cityOptions', 'districtOptions')"
                  >
                    <el-option v-for="item in cityOptions" :key="item.value" :label="item.label" :value="item.value"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="20" style="margin-top: 10px;">
              <el-col :span="12">
                <el-form-item prop="DistrictID">
                  <el-select
                    v-model="addressData.DistrictID"
                    filterable
                    clearable
                    placeholder="请选择县区"
                    style="width:100%;"
                    :popper-append-to-body="false"
                    popper-class="select"
                    @change="handleChange($event, 'districtOptions', 'townOptions')"
                  >
                    <el-option v-for="item in districtOptions" :key="item.value" :label="item.label" :value="item.value"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item>
                  <el-select
                    v-model="addressData.TownID"
                    filterable
                    clearable
                    placeholder="请选择乡镇街道"
                    style="width:100%;"
                    :popper-append-to-body="false"
                    popper-class="select"
                    @change="handleChange($event, 'townOptions', '')"
                  >
                    <el-option v-for="item in townOptions" :key="item.value" :label="item.label" :value="item.value"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form-item>
          <el-form-item label="详细地址" prop="ReceiveAddress">
            <el-input type="textarea" :autosize="{ minRows: 2, maxRows: 4 }" placeholder="请输入详细地址" v-model="addressData.ReceiveAddress"> </el-input>
          </el-form-item>
        </el-form>
      </div>
    </pop-modal>
  </div>
</template>

<script>
import common from '@/utils/common_ad'
import { updateReceiveAddress, getChildren } from '@/api/yos'
import PopModal from './pop-modal.vue'
export default {
  components: {
    PopModal,
  },
  props: {
    isShow: {
      type: Boolean,
      default: false,
    },
    logisticsData: {
      type: Object,
      default: () => {},
    },
  },
  watch: {
    logisticsData: {
      immediate: true,
      deep: true,
      handler(val) {
        if (Object.keys(val).length) {
          this.addressData = _.cloneDeep(val)
          this.getRegionData()
        }
      },
    },
  },
  data() {
    return {
      addressData: {
        MallID: '',
        COrderID: '',
        Receiver: '',
        ReceiverPhone: '',
        Province: '',
        ProvinceID: '',
        City: '',
        CityID: '',
        District: '',
        DistrictID: '',
        Town: '',
        TownID: '',
        ReceiveAddress: '',
      },
      proviceOptions: [],
      cityOptions: [],
      districtOptions: [],
      townOptions: [],
      rules: {
        Receiver: [{ required: true, message: '请输入用户姓名', trigger: 'blur' }],
        ReceiverPhone: [{ required: true, message: '请输入联系方式', trigger: 'blur' }],
        ProvinceID: [{ required: true, message: '请选择省', trigger: 'change' }],
        CityID: [{ required: true, message: '请选择市', trigger: 'change' }],
        DistrictID: [{ required: true, message: '请选择县区', trigger: 'change' }],
        ReceiveAddress: [{ required: true, message: '请输入详细地址', trigger: 'blur' }],
      },
    }
  },
  created() {},
  methods: {
    handleModalClick(e) {
      if (e.type === 'cancel') {
        this.$refs.addressForm.resetFields()
        this.$emit('update:isShow', false)
      } else if (e.type === 'confirm') {
        this.$refs.addressForm.validate(valid => {
          if (valid) {
            this.updateReceiveAddress()
          } else {
            return false
          }
        })
      } else if (e.type === 'close') {
        this.$refs.addressForm.resetFields()
        this.$emit('update:isShow', false)
      }
    },
    handleChange(parentID, currentName = '', subName = '') {
      let labelName = ''
      if (this[currentName].length && parentID) {
        labelName = this[currentName].find(item => item.value === parentID).label
      }
      if (currentName === 'proviceOptions') {
        this.addressData.Province = labelName
        let obj = {
          City: '',
          CityID: '',
          District: '',
          DistrictID: '',
          Town: '',
          TownID: '',
        }
        this.addressData = {
          ...this.addressData,
          ...obj,
        }
        this.cityOptions = []
        this.districtOptions = []
        this.townOptions = []
      } else if (currentName === 'cityOptions') {
        this.addressData.City = labelName
        let obj = {
          District: '',
          DistrictID: '',
          Town: '',
          TownID: '',
        }
        this.addressData = {
          ...this.addressData,
          ...obj,
        }
        this.districtOptions = []
        this.townOptions = []
      } else if (currentName === 'districtOptions') {
        this.addressData.District = labelName
        let obj = {
          Town: '',
          TownID: '',
        }
        this.addressData = {
          ...this.addressData,
          ...obj,
        }
        this.townOptions = []
      } else if (currentName === 'townOptions') {
        this.addressData.Town = labelName
      }

      if (parentID) {
        if (subName) {
          this.getChildren({ parentID, name: subName })
        }
      }
    },
    async updateReceiveAddress() {
      let loading = this.$toast.loading({
        message: '提交中...',
        forbidClick: true,
      })
      try {
        const res = await updateReceiveAddress({
          ...this.addressData,
        })
        if (res.Code === 1) {
          this.$message({
            message: '物流信息修改成功。',
            type: 'success',
          })
          this.$emit('update:isShow', false)
          this.$emit('confirm')
        } else if (res.Code === 5000) {
          this.$message.error('抱歉，该笔订单已发货，不再支持修改订单信息。')
        } else if (res.Code === 5001) {
          this.$message.error('抱歉，该笔订单已取消，无需修改。')
        } else {
          this.$message.error(res.Message)
        }
      } catch (e) {
        this.$message.error(e)
      }
      loading.clear()
    },
    async getChildren({ parentID = 0, name = 'proviceOptions' } = {}) {
      const res = await getChildren({
        parentID: parentID,
      })
      if (res.m === 1) {
        if (!common.isNullOrEmpty(res.d)) {
          const result = res.d.r.map(item => {
            return {
              value: item.ID,
              label: item.Name,
            }
          })
          this[name] = result
        }
      }
    },
    getRegionData() {
      this.getChildren()
      if (this.addressData.ProvinceID || this.addressData.CityID) {
        this.getChildren({ parentID: this.addressData.ProvinceID, name: 'cityOptions' })
      } else {
        this.cityOptions = []
      }
      if (this.addressData.CityID || this.addressData.DistrictID) {
        this.getChildren({ parentID: this.addressData.CityID, name: 'districtOptions' })
      } else {
        this.districtOptions = []
      }
      if (this.addressData.DistrictID || this.addressData.Town) {
        this.getChildren({ parentID: this.addressData.DistrictID, name: 'townOptions' })
      } else {
        this.townOptions = []
      }
    },
  },
}
</script>

<style lang="scss" scoped>
::v-deep .el-select-dropdown {
  position: absolute !important;
  top: 30px !important;
  left: 0px !important;
}
.address-content {
  height: 80vh;
}
</style>
