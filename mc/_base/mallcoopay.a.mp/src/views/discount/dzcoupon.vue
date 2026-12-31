<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>定制券抵扣配置</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form :model="formData" ref="formData" label-width="120px">
            <p class="sub-title">基本配置</p>
            <el-form-item label="基本配置：">
              <p class="s-detail">
                券使用条件将按每个券模板的配置限制，券模板中“适用业务”字段可控制该券模板是否可在买单产品中使用<br /><span style="color: #f00;">备注：</span
                >暂时仅支持代金券
              </p>
            </el-form-item>
            <p class="sub-title">优惠配置</p>
            <el-form-item label="券发放配置">
              <template>
                <div class="inner_head"></div>
                <div class="inner_body">
                  <el-table :data="table.data" class="list-table" stripe :key="formData.type">
                    <el-table-column prop="TypeName" label="券类型"></el-table-column>
                    <el-table-column prop="RuleNo" label="券模板编号"></el-table-column>
                    <el-table-column prop="Name" label="券名称"></el-table-column>
                    <!-- <el-table-column prop="StoreOverCount" label="可用库存"></el-table-column>
                    <el-table-column prop="PlatformName" label="发放方"></el-table-column>
                    <el-table-column prop="IsPwdForVerifyStr" label="支持口令验证"></el-table-column> -->
                    <el-table-column prop="YXQ" label="有效时间" width="164"></el-table-column>

                    <el-table-column label="操作">
                      <template slot-scope="scope">
                        <el-button type="text" @click="removeTable(scope.row)" :disabled="readonly">删除</el-button>
                      </template>
                    </el-table-column>
                  </el-table>
                  <el-button type="text" icon="el-icon-plus" @click="addTable()" :disabled="readonly">券添加</el-button>
                </div>
              </template>
            </el-form-item>
            <div style="margin: 20px 0 0 120px;">
              <el-form :inline="true" :model="proportionForm" ref="proportionForm">
                <el-button style="margin-top: 20px;" type="primary" icon="el-icon-plus" @click="handleAddItem">增加</el-button>
                <div style="margin-top: 20px;" v-for="(item, index) in proportionForm.proportionList" :key="index">
                  {{ index + 1 }}.满<el-form-item :prop="'proportionList.' + index + '.Amount'" :rules="rulesPrice"
                    >元
                    <el-input
                      type="number"
                      v-model.number="item.Amount"
                      style="width: 100px;"
                      @input="limitInput($event, 'proportionList', index, 'Amount')"
                    ></el-input>
                    元</el-form-item
                  >，<el-form-item :prop="'proportionList.' + index + '.CouponUseNumber'"
                    >可使用
                    <el-input
                      type="number"
                      v-model.number="item.CouponUseNumber"
                      style="width: 100px;"
                      @input="limitInputRatio($event, 'proportionList', index, 'CouponUseNumber')"
                    ></el-input>
                    张券</el-form-item
                  >
                  <el-button type="danger" plain @click="handleDeleteItem(index)" style="margin-left: 10px;">删除</el-button>
                </div>
              </el-form>
            </div>
            <p class="sub-title">结算配置</p>

            <el-form-item label="项目补差：">
              <p class="s-detail">
                将按每个券模板“开启券补差”功能进行补差，每张券项目补差金额即为券“补贴金额”字段补差。请关注本项目资金池余额，余额不足将造成商户补差部分收入无法到账
              </p>
            </el-form-item>
            <p class="sub-title">适用范围</p>
            <el-form-item label="适用买单商户：">
              <p class="s-detail">
                将按每个券模板的配置限制券的适用商户范围
              </p>
            </el-form-item>
            <el-divider></el-divider>
            <el-form-item>
              <el-button type="primary" @click="handleSave('formData')">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
    <coupon :obj="objConfig" @getSelectCoupon="getSelectCoupon" @close="dialoghandleClose" v-if="dialogVisible" :show="dialogVisible"></coupon>
  </div>
</template>

<script>
import { editDZJMWCouponRightsSet, getDZJMWCouponRightsSet } from '@/api/pay'
import coupon from '@/components/coupon'
import common from '@/utils/common'
import config from '@/utils/config'

export default {
  components: {
    coupon,
  },
  data() {
    return {
      rulesPrice: [
        { required: true, message: '请输入金额', trigger: 'blur' },
        { pattern: /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/, message: '请输入正确的格式,可保留两位小数', trigger: 'blur' },
      ],
      proportionForm: {
        proportionList: [],
      },
      readonly: false,
      table: {
        data: [],
        loading: false,
      },
      dialogVisible: false,
      objConfig: {
        url: `${config.coupon}/CVRuleTemp/SelCVRule/ListWhole?mallid={mallid}&platformsToShow=1&type=1&orgurl=`,
      },
      MallID: 0,
      formData: {
        type: 1,
      },
    }
  },
  created() {},
  mounted() {
    let { mallID, MallID } = this.$route.query
    let M = mallID || MallID
    this.MallID = M - 0
    this.objConfig.url = this.objConfig.url.replace('{mallid}', this.MallID)
    this.getCouponRightsSet()
  },
  methods: {
    limitInputRatio(value, pname, index, name) {
      this.proportionForm[pname][index][name] =
        ('' + value) // 第一步：转成字符串
          .replace(/[^\d^\.]+/g, '') // 第二步：把不是数字，不是小数点的过滤掉
          .replace(/^0+(\d)/, '$1') // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
          .replace(/^\./, '0.') // 第四步：如果输入的第一位为小数点，则替换成 0. 实现自动补全
          .match(/^\d*/g)[0] || '' // 第五步：最终匹配得到结果 以数字开头，只有一个小数点，而且小数点后面只能有0到2位小数
    },
    limitInput(value, pname, index, name) {
      this.proportionForm[pname][index][name] =
        ('' + value) // 第一步：转成字符串
          .replace(/[^\d^\.]+/g, '') // 第二步：把不是数字，不是小数点的过滤掉
          .replace(/^0+(\d)/, '$1') // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
          .replace(/^\./, '0.') // 第四步：如果输入的第一位为小数点，则替换成 0. 实现自动补全
          .match(/^\d*(\.?\d{0,2})/g)[0] || '' // 第五步：最终匹配得到结果 以数字开头，只有一个小数点，而且小数点后面只能有0到2位小数
    },
    handleDeleteItem(index) {
      this.proportionForm.proportionList.splice(index, 1)
    },
    handleAddItem() {
      let item = {
        CouponUseNumber: '',
        Amount: '',
        IndexValue: this.proportionForm.proportionList.length,
      }
      this.proportionForm.proportionList.push(item)
    },
    getSelectCoupon(val) {
      if (!val.returnItem) {
        return false
      }
      var tempArr = this.table.data.filter(x => x.RuleNo == val.returnItem.RuleNo)
      if (tempArr.length > 0) {
        this.$message.error('已添加该券模板，无需重复添加')
        return false
      }
      this.setTableData(val.returnItem)
    },
    setTableData(data) {
      console.log(data)
      data.IsPwdForVerifyStr = data.IsPwdForVerify ? '是' : '否'
      this.table.data.push({ ...data })
    },
    addTable() {
      this.dialogVisible = true
    },
    removeTable(e) {
      let removeID = e.ID,
        i = -1
      for (let index = 0; index < this.table.data.length; index++) {
        const element = this.table.data[index]
        if (element.ID == removeID) {
          i = index
          break
        }
      }
      if (i > -1) {
        this.table.data.splice(i, 1)
      }
    },
    dialoghandleClose() {
      this.dialogVisible = false
    },
    async getCouponRightsSet() {
      let res = await getDZJMWCouponRightsSet({ MallID: this.MallID })
      if (res.m == 1) {
        let data = res.d
        let tempList = data.CouponLimitSetList || []
        tempList.forEach(item => {
          item.Amount = common.signFigures(item.Amount / 100) - 0
        })
        this.proportionForm.proportionList = tempList
        this.table.data = data.CouponInfo || []
      }
    },
    checkInputs() {
      if (this.proportionForm.proportionList.length == 0 || this.table.data.length == 0) {
        this.$message.error('请正确输入优惠配置')
        return false
      }
      for (let index = 0; index < this.proportionForm.proportionList.length; index++) {
        const element = this.proportionForm.proportionList[index]
        if (
          !Number.isInteger(element.CouponUseNumber - 0) ||
          element.CouponUseNumber == 0 ||
          !Number.isInteger(element.Amount * 100 - 0) ||
          element.Amount * 100 == 0
        ) {
          this.$message.error('请正确输入优惠配置')
          return false
        }
      }
      return true
    },
    handleSave() {
      if (this.checkInputs()) {
        this.save()
      }
    },
    async save() {
      this.formData.MallID = this.MallID
      let ruleNos = [],
        CouponInfo = [],
        ruleIds = []
      for (let index = 0; index < this.table.data.length; index++) {
        const element = this.table.data[index]
        ruleNos.push(element.RuleNo)
        ruleIds.push(element.ID)
        CouponInfo.push({ ...element })
      }
      this.formData.RuleIds = ruleIds
      this.formData.RuleNos = ruleNos
      this.formData.CouponInfo = CouponInfo
      let CouponLimitSetList = []
      for (let index = 0; index < this.proportionForm.proportionList.length; index++) {
        const element = this.proportionForm.proportionList[index]
        CouponLimitSetList.push({
          Amount: common.signFigures(parseFloat(element.Amount * 100)),
          CouponUseNumber: element.CouponUseNumber,
        })
      }
      this.formData.CouponLimitSetList = CouponLimitSetList
      let res = await editDZJMWCouponRightsSet(this.formData)

      if (res.m == 1) {
        this.$message.success('保存成功')
        this.$router.push({ name: 'configIndex', query: { mallID: this.$route.query.mallID } })
      } else {
        this.$message.error(res.e)
      }
    },
  },
}
</script>

<style lang="scss" scoped></style>
