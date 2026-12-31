<template>
  <div class="app-container">
    <div class="pg-box" style="padding:0px">
      <el-dialog
        :title="'选择奖品'"
        :visible.sync="dialogVisible"
        :before-close="handClose"
        width="90%"
      >
        <el-tabs type="border-card" @tab-click="handleTabClick">
          <el-tab-pane label="实物商品">
            <prizelist @getselectrow="getselectrow"></prizelist>
          </el-tab-pane>
          <el-tab-pane label="虚拟商品">
            <vprizelistofmall @getselectrow="getselectrow"></vprizelistofmall>
          </el-tab-pane>
          <el-tab-pane label="券">
            <coupon :obj="objConfig" @getSelectCoupon="getSelectCoupon"></coupon>
          </el-tab-pane>
          <el-tab-pane label="积分">
            <el-form>
              <el-form-item label="积分" prop="Bonus">
                <el-input-number :min="0" :max="999999" v-model="formData.Bonus" :controls="false" class="wd-400"></el-input-number>
              </el-form-item>
            </el-form>
          </el-tab-pane>
        </el-tabs>
        <div slot="footer" class="dialog-footer" v-if="this.tabIndex!=2">
          <el-button @click="dialogVisible = false">取 消</el-button>
          <el-button type="primary" @click="rowSelected">确 定</el-button>
        </div>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import prizelist from './components/prizelist'
import vprizelistofmall from './components/vprizelistofmall'
import coupon from './components/coupon.vue'
import config from '@/utils/config'
export default {
  components: { coupon, prizelist, vprizelistofmall },
  data() {
    return {
      searchData: {},
      formData: {}, //表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      dialogVisible: false,
      currentRow: {},
      tabIndex: 0,
      objConfig: {
        url: config.couponMp + '/CVRuleTemp/SelCVRule/ListWhole?mallid=' + this.$route.query.mallID + '&platformsToShow="1,3"&orgurl=',
      },
    }
  },
  created() {},
  methods: {
    handleTabClick(tab, event) {
      debugger
      this.tabIndex = parseInt(tab.index)
    },
    getselectrow(e) {
      debugger

      this.currentRow = e
    },
    getSelectCoupon(e) {
      if (e.returnItem) {
        let data = {
          Name: e.returnItem.Name,
          Code: e.returnItem.RuleNo,
          RefID: e.returnItem.ID,
          CVRID: e.returnItem.ID,
          CVRNo: e.returnItem.RuleNo,
          CVRName: e.returnItem.Name,
          CVTypeID: e.returnItem.Type,
          CVTypeName: e.returnItem.TypeName,
          PrizeType: this.tabIndex + 1,
          StockCount: e.returnItem.StoreOverCount,
          Desc: e.returnItem.YXQ,
        }
        debugger
        this.$emit('rowSelected', data)
        this.dialogVisible = false
      } else {
      }
    },
    async rowSelected() {
      debugger
      if (this.tabIndex + 1 == 4) {
        if(!this.formData.Bonus || this.formData.Bonus == 0){
          this.$message({ message: "积分请输入大于0的数字", type: 'warning' })
          return
        }
        let data = {
            Name: this.formData.Bonus+"积分",
            Bonus:this.formData.Bonus,
            PrizeType: this.tabIndex + 1,
          }
          this.$emit('rowSelected', data)
          this.dialogVisible = false

      } else {
        if (this.currentRow) {
          let prizeType = this.currentRow.PrizeType
          let data = {
            Name: this.currentRow.Name,
            Code: this.currentRow.Code,
            Price: this.currentRow.Price,
            RefID: this.currentRow.ID,
            PrizeType: this.tabIndex + 1,
            StockCount: this.currentRow.StockCount,
            Photo: this.currentRow.Photos ? this.currentRow.Photos[0] : '',
            Desc: this.currentRow.Desc ? this.currentRow.Desc : '',
          }
          this.$emit('rowSelected', data)
          this.dialogVisible = false
        } else {
          this.$emit('rowSelected', null)
        }
      }
    },
    handleCurrentChange(val) {
      this.currentRow = val
    },
    showDialog() {
      this.dialogVisible = true
    },
    handClose() {
      this.dialogVisible = false
    },
  },
}
</script>
<style scoped>
</style>