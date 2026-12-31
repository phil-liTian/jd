<template>
  <div class="app-container">
    <div class="pg-box" style="padding: 0px">
      <el-dialog
        :title="'选择奖品'"
        :visible.sync="dialogVisible"
        :before-close="handClose"
        width="90%"
      >
        <el-tabs type="border-card" @tab-click="handleTabClick">
          <el-tab-pane label="券">
            <Coupon
              :obj="objConfig"
              @getSelectCoupon="getSelectCoupon"
              :tabIndex="tabIndex"
            ></Coupon>
          </el-tab-pane>
          <el-tab-pane label="积分">
            <el-form>
              <el-form-item label="积分" prop="Bonus">
                <el-input-number
                  :min="0"
                  :max="999999"
                  v-model="formData.Bonus"
                  :controls="false"
                  class="wd-400"
                ></el-input-number>
              </el-form-item>
            </el-form>
          </el-tab-pane>
          <el-tab-pane label="抽奖机会">
            <Game @getselectrow="getselectrow" :tabIndex="tabIndex"></Game>
          </el-tab-pane>
          <el-tab-pane label="团购机会">
            <Tuan @getselectrow="getselectrow" :tabIndex="tabIndex"></Tuan>
          </el-tab-pane>
        </el-tabs>
        <div slot="footer" class="dialog-footer" v-if="this.tabIndex != 0">
          <el-button @click="dialogVisible = false">取 消</el-button>
          <el-button type="primary" @click="rowSelected">确 定</el-button>
        </div>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import Coupon from "../../../components/Coupon/index.vue";
import Game from "../mission/game.vue";
import Gift from "../mission/gift.vue";
import Tuan from "../mission/tuan.vue";
import config from "@/utils/config";
export default {
  components: { Coupon, Game, Gift, Tuan },
  data() {
    return {
      searchData: {},
      formData: {}, //表单数据
      dialogVisible: false,
      currentRow: {},
      tabIndex: 0,

      objConfig: {
        url:
          config.couponMp +
          "/CVRuleTemp/SelCVRule/ListWhole?mallid=" +
          this.$route.query.mallID +
          '&platformsToShow="1,3"&orgurl='
      }
    };
  },
  created() {},
  methods: {
    handleTabClick(tab, event) {
      this.tabIndex = parseInt(tab.index);
    },
    getselectrow(e) {
      this.currentRow = e;
    },
    getSelectCoupon(e) {
      if (e.returnItem) {
        let data = {
          Name: "【券】" + e.returnItem.Name + " 【库存：" + e.returnItem.StoreOverCount + "】",
          Code: e.returnItem.RuleNo,
          RefID: e.returnItem.ID,
          CVRID: e.returnItem.ID,
          CVRNo: e.returnItem.RuleNo,
          CVRName: e.returnItem.Name,
          CVTypeID: e.returnItem.Type,
          CVTypeName: e.returnItem.TypeName,
          prizeType: this.tabIndex + 1,
          StockCount: e.returnItem.StoreOverCount,
          Desc: e.returnItem.YXQ
        };
        this.$emit("rowSelected", data);
        this.dialogVisible = false;
      } else {
      }
    },
    async rowSelected() {
      if (this.tabIndex + 1 == 2) {
        if (!this.formData.Bonus || this.formData.Bonus == 0) {
          this.$message({ message: "积分请输入大于0的数字", type: "warning" });
          return;
        }
        let data = {
          RefID: this.formData.Bonus,
          Name: "【积分】" + this.formData.Bonus + "积分",
          Bonus: this.formData.Bonus,
          prizeType: this.tabIndex + 1
        };
        this.$emit("rowSelected", data);
        this.dialogVisible = false;
      } else if (this.tabIndex + 1 == 3) {
        if (this.currentRow.LotteryName) {
          let data = {
            Name: "【抽奖机会】" + this.currentRow.LotteryName,
            RefID: this.currentRow.LotteryID + "_" + this.currentRow.LotteryType,
            LotteryID: this.currentRow.LotteryID,
            LotteryType: this.currentRow.LotteryType,
            prizeType: this.tabIndex + 1,
            LotteryName: this.currentRow.LotteryName
          };
          this.$emit("rowSelected", data);
          this.dialogVisible = false;
        } else {
          this.$message({ message: "请选择抽奖机会", type: "warning" });
        }
      } else if (this.tabIndex + 1 == 4) {
        if (this.currentRow.IBRName) {
          let data = {
            Name: "【满赠机会】" + this.currentRow.IBRName,
            RefID: this.currentRow.IBRID,
            FullGiftID: this.currentRow.IBRID,
            FullGiftName: this.currentRow.IBRName,
            prizeType: this.tabIndex + 1
          };
          this.$emit("rowSelected", data);
          this.dialogVisible = false;
        } else {
          this.$message({ message: "请选择满赠机会", type: "warning" });
        }
      } else if (this.tabIndex + 1 == 5) {
        if (this.currentRow.Name) {
          let data = {
            Name: "【团购机会】" + this.currentRow.Name,
            TuanID: this.currentRow.ID,
            RefID: this.currentRow.ID,
            TuanName: this.currentRow.Name,
            prizeType: this.tabIndex + 1
          };
          this.$emit("rowSelected", data);
          this.dialogVisible = false;
        } else {
          this.$message({ message: "请选择团购机会", type: "warning" });
        }
      }
    },
    handleCurrentChange(val) {
      this.currentRow = val;
    },
    showDialog() {
      this.dialogVisible = true;
    },
    handClose() {
      this.dialogVisible = false;
    }
  }
};
</script>
<style scoped></style>
