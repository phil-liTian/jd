<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>金币乐园优惠券配置</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form :model="formData" style="padding-left:10px" ref="formData" label-width="120px">
            <p class="sub-title">优惠配置</p>
            <el-form-item label="使用数量限制：" label-width="130px">
              <el-radio-group v-model="limit.type">
                <el-radio :label="0">不限制</el-radio>
                <el-radio :label="1">每单可用券数量限制<el-input type="number" :min="0" class="limitinput" v-model="limit.EveryNum"></el-input>张</el-radio>
                <el-radio :label="2">每天可用券数量限制<el-input type="number" :min="0" class="limitinput" v-model="limit.EveryDayNum"></el-input>张</el-radio>
              </el-radio-group>
            </el-form-item>
            <p class="sub-title">结算配置</p>
            <el-form-item label="项目补差：" label-width="130px">
              <div class="s-detail" s>
                将按每个券模板“开启券补差”功能进行补差，每张券项目补差金额即为券“补贴金额”字段补差。请关注本项目资金池余额，余额不足将造成商户补差部分收入无法到账
              </div>
            </el-form-item>
            <p class="sub-title">适用券模板限制</p>
            <el-form-item label="">
              <div v-for="(item, index) in couponList" :key="index">
                <el-input class="couponinput" placeholder="请输入券模板编号" v-model="item.CouponNo"></el-input>
                <el-input class="couponinput" v-model="item.ShopIDs" placeholder="请输入商户ID，以英文逗号分割"></el-input>
                <el-button @click="handleDeleteItem(index)" v-if="index > 0" size="mini" type="danger" plain>- 删除</el-button>
              </div>
              <div><el-button size="mini" type="primary" plain @click="handleAddItem()">+添加</el-button></div>
            </el-form-item>
            <div class="box-t1"></div>
            <el-form-item>
              <el-button type="primary" @click="handleSave('formData')">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { editGoldGardenCouponRightsSet, getGoldGardenCouponRightsSet } from '@/api/pay'
export default {
  data() {
    return {
      MallID: 0,
      limit: {
        type: 0,
        EveryNum: 0,
        EveryDayNum: 0,
      },
      couponList: [{ CouponNo: null }],
      formData: {
        GoldGardenCouponLimitSet: null,
      },
    }
  },
  created() {},
  mounted() {
    let { mallID, MallID } = this.$route.query
    let M = mallID || MallID
    this.MallID = M - 0
    this.getGoldGardenCouponRightsSet()
  },
  methods: {
    handleDeleteItem(index) {
      this.couponList.splice(index, 1)
    },
    handleAddItem() {
      let item = {
        CouponID: 0,
        ShopIDs: null,
      }
      this.couponList.push(item)
    },
    async getGoldGardenCouponRightsSet() {
      let res = await getGoldGardenCouponRightsSet({ MallID: this.MallID })
      if (res.m == 1 && res.d != null) {
        let data = res.d
        this.couponList = data.CouponRules
        this.limit.type = data.GoldGardenCouponLimitSet.LimitType
        if (this.limit.type == 1) {
          this.limit.EveryNum = data.GoldGardenCouponLimitSet.CouponUseNumber
        }
        if (this.limit.type == 2) {
          this.limit.EveryDayNum = data.GoldGardenCouponLimitSet.CouponUseNumber
        }
      }
    },
    checkInputs() {
      if (this.limit.type == 1 && this.limit.EveryNum <= 0) {
        this.$message.error('每单可用券数量限制必须大于0')
        return false
      }
      if (this.limit.type == 2 && this.limit.EveryDayNum <= 0) {
        this.$message.error('每天可用券数量限制必须大于0')
        return false
      }
      if (this.couponList.find(n => n.CouponNo == null || n.CouponNo == '') != null) {
        this.$message.error('券模板编号不可为空')
        return false
      }
      if (this.couponList.find(n => this.checkShopID(n.ShopIDs)) != null) {
        this.$message.error('商户ID格式不正确')
        return false
      }
      return true
    },
    checkShopID(ShopIDs) {
      if (ShopIDs != null) {
        var ids = ShopIDs.split(',')
        for (var i = 0; i < ids.length; i++) {
          if (!/^[0-9]*$/.test(ids[i])) {
            return true
          }
        }
      }
      return false
    },

    handleSave(formName) {
      if (this.checkInputs()) {
        this.save()
      }
    },
    async save() {
      this.formData.MallID = this.MallID
      this.formData.CouponRules = this.couponList
      console.log(this.formData)
      
      this.formData.GoldGardenCouponLimitSet = {
        LimitType: this.limit.type,
        CouponUseNumber: this.limit.type == 1 ? this.limit.EveryNum : this.limit.EveryDayNum,
      }
      let res = await editGoldGardenCouponRightsSet(this.formData)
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
<style>
.limitinput {
  width: 120px;
  margin-left: 10px;
  margin-right: 5px;
}
.couponinput {
  width: 250px;
  margin-right: 15px;
  margin-bottom: 10px;
}

.desc {
  width: 400px;
  line-height: 22px;
  font-size: 12px;
  color: #777;
}
.sub-title {
  font-weight: 600;
  color: #606266;
  font-size: 14px;
}
.el-form-item--small.el-form-item {
  margin-top: 8px;
}
.el-form-item__label {
  font-weight: 400;
}
</style>
