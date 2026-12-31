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
          <el-tab-pane label="券">
            <coupon v-if="isMultipleCoupon == false" :obj="objConfig" @getSelectCoupon="getSelectCoupon"></coupon>
            <couponmultiple v-if="isMultipleCoupon == true" :obj="objConfigs" @getSelectMulitCoupon="getSelectMulitCoupon"></couponmultiple>
          </el-tab-pane>
          <el-tab-pane label="积分">
            <el-form>
              <el-form-item label="积分" prop="Bonus">
                <el-input-number :min="0" :max="999999" v-model="formData.Bonus" :controls="false" class="wd-400"></el-input-number>
              </el-form-item>
            </el-form>
          </el-tab-pane>
          <el-tab-pane label="实物商品">
            <prizelist v-if="tabIndex === 2" :isMultipleChoice="isMultipleChoice" ref="prizelistRef" @getselectrows="getselectrows"></prizelist>
          </el-tab-pane>
          <el-tab-pane label="虚拟商品" v-if="isShowVPrize == true">
            <vprizelistofmall v-if="tabIndex===3  && dialogVisible" :isMultipleChoice="isMultipleChoice" @getselectrows="getselectrows"></vprizelistofmall>
          </el-tab-pane>
        </el-tabs>
        <div slot="footer" class="dialog-footer" v-if="this.tabIndex!=0">
          <el-button @click="dialogVisible = false">取 消</el-button>
          <el-button type="primary" :disabled="rowSelectedDisabled" @click="rowSelecteds">确 定</el-button>
        </div>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import prizelist from './components/prizelist'
import vprizelistofmall from './components/vprizelistofmall'
import coupon from './components/coupon.vue'
import couponmultiple from './components/couponmultiple.vue'
import config from '@/utils/config'
export default {
  components: { coupon,couponmultiple, prizelist, vprizelistofmall },
  props:{
    isMultipleChoice:{
      type: Boolean,
      default: true,
    },
    // 是券多选
    isMultipleCoupon:{
      type: Boolean,
      default: true,
    },
    isShowVPrize: {
      type: Boolean,
      default: process.env.VUE_APP_ISSHOW_VPRIZE=='1',
    }, //
    
  },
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
      currentRows:[],
      tabIndex: 0,
      objConfig: {
        url: config.couponMp + '/CVRuleTemp/SelCVRule/ListWhole?mallid=' + this.$route.query.mallID + '&platformsToShow="1,3"&orgurl=',
      },
      objConfigs: {
        url: config.couponMp + '/CVRuleTemp/SelCVRule/ListMultipleWhole?mallid=' + this.$route.query.mallID + '&platformsToShow="1,3"&orgurl=',
      },
      rowSelectedDisabled:false,
    }
  },
  created() {},
  methods: {
    handleTabClick(tab, event) {
      this.tabIndex = parseInt(tab.index)
    },
    getselectrow(e) {

      this.currentRow = e
    },
    getselectrows(e) {
      this.currentRows = e
    },
    covertPrizeTypeSave(state) {
      switch (state) {
        case 1:
          return 3
        case 2:
          return 4
        case 3:
          return 1
        default:
          return 2
      }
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
          PrizeType: this.covertPrizeTypeSave(this.tabIndex + 1),
          StockCount: e.returnItem.StoreOverCount,
          Desc: e.returnItem.YXQ,
          ShelfStatus:1
        }
        var couponData = []
          couponData.push(data)
        this.$emit('rowSelecteds', couponData)
        this.dialogVisible = false
      } else {
      }
    },
    getSelectMulitCoupon(e) {
      debugger
      var couponData = []
      if (Array.isArray(e.returnItem)){
         for(var i = 0;i<e.returnItem.length;i++){
          var couponItem = e.returnItem[i]
          let data ={
            Name: couponItem.Name,
            Code: couponItem.RuleNo,
            RefID: couponItem.ID,
            CVRID:  couponItem.ID,
            CVRNo:  couponItem.RuleNo,
            CVRName:  couponItem.Name,
            CVTypeID:  couponItem.Type,
            CVTypeName:  couponItem.TypeName,
            PrizeType: this.covertPrizeTypeSave(this.tabIndex + 1),
            StockCount:  couponItem.StoreOverCount,
            Desc:  couponItem.YXQ,
            ShelfStatus:1
          }
          couponData.push(data);
         }
         this.$emit('rowSelecteds', couponData)
         this.dialogVisible = false
      }else{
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
          PrizeType: this.covertPrizeTypeSave(this.tabIndex + 1),
          StockCount: e.returnItem.StoreOverCount,
          Desc: e.returnItem.YXQ,
        }
        couponData.push(data);
        this.$emit('rowSelecteds', couponData)
        this.dialogVisible = false
      } else {
      }
      }
    },
    async rowSelected() {
      this.rowSelectedDisabled = true
      if (this.tabIndex + 1 == 2) {
        if(!this.formData.Bonus || this.formData.Bonus == 0){
          this.rowSelectedDisabled = false
          this.$message({ message: "积分请输入大于0的数字", type: 'warning' })
          return
        }
        let data = {
            Name: this.formData.Bonus+"积分",
            Bonus:this.formData.Bonus,
            PrizeType: this.covertPrizeTypeSave(this.tabIndex + 1),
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
            PrizeType: this.covertPrizeTypeSave(this.tabIndex + 1),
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
     async rowSelecteds(){
      this.rowSelectedDisabled = true
      debugger
      if (this.tabIndex + 1 == 2) {
        if(!this.formData.Bonus || this.formData.Bonus == 0){
          this.rowSelectedDisabled = false
          this.$message({ message: "积分请输入大于0的数字", type: 'warning' })
          return
        }
        let data = {
            Name: this.formData.Bonus+"积分",
            Bonus:this.formData.Bonus,
            PrizeType: this.covertPrizeTypeSave(this.tabIndex + 1),
            ShelfStatus:1
          }
          var bonusData = []
          bonusData.push(data)
          this.$emit('rowSelecteds', bonusData)
          this.dialogVisible = false

      } else {
        //console.log(this.currentRow)
         debugger
         if(Array.isArray(this.currentRows)){
        if(this.currentRows && this.currentRows.length > 0){
          let prizeType = this.currentRows[0].PrizeType
          let data = [];
          for(var i =0;i< this.currentRows.length;i++){
            var item = this.currentRows[i];
              data.push({
                    Name: item.Name,
                    Code: item.Code,
                    Price: item.Price,
                    RefID: item.ID,
                    PrizeType: this.covertPrizeTypeSave(this.tabIndex + 1),
                    StockCount: item.StockCount,
                    Photo: item.Photos ? item.Photos[0] : '',
                    Desc: item.Desc ? item.Desc : '',
                    ShelfStatus:1
            });
          }
           
           this.$emit('rowSelecteds', data)
           this.dialogVisible = false
        }else{
          this.$emit('rowSelecteds', null)
        }
         }else{
            
            if (this.currentRows) {
          let prizeType = this.currentRows.PrizeType
          let data = {
            Name: this.currentRows.Name,
            Code: this.currentRows.Code,
            Price: this.currentRows.Price,
            RefID: this.currentRows.ID,
            PrizeType: this.covertPrizeTypeSave(this.tabIndex + 1),
            StockCount: this.currentRows.StockCount,
            Photo: this.currentRows.Photos ? this.currentRows.Photos[0] : '',
            Desc: this.currentRows.Desc ? this.currentRows.Desc : '',
          }
          this.$emit('rowSelecteds', data)
          this.dialogVisible = false
        } else {
          this.$emit('rowSelecteds', null)
        }
            
         }
      }
     },
    handleCurrentChange(val) {
      this.currentRow = val
    },
    showDialog() {
      this.rowSelectedDisabled = false
      this.dialogVisible = true
      this.$refs.prizelistRef.searchFuc()
      this.$refs.prizelistRef.getTreeList()
    },
    handClose() {
      this.dialogVisible = false
    },
  },
}
</script>
<style scoped>
</style>