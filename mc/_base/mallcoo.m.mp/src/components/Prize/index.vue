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
        </el-tabs>
        <div slot="footer" class="dialog-footer">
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
export default {
  components: { prizelist, vprizelistofmall },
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
    }
  },
  methods: {
    handleTabClick(tab, event) {
      this.tabIndex = parseInt(tab.index)
    },
    getselectrow(e) {
      this.currentRow = e
    },
    async rowSelected() {
      if (this.currentRow) {
        let prizeType = this.currentRow.PrizeType
        let data = {
          Name: this.currentRow.Name,
          Code: this.currentRow.Code,
          // PrizeID: this.currentRow.ID,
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