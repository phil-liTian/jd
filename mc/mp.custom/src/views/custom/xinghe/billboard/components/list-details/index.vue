<template>
  <el-dialog
    :visible.sync="dialogVisible"
    width="80%"
    :title="`【${row?.Name}】榜单内容`"
    :close-on-click-modal="false"
    :close-on-press-escape="false"
    :show-close="hasShowclose"
    @close="close"
  >
    <div class="mg-con-box">
      <div class="mg-search-box">
        <el-form ref="form" label-width="170px" size="large" :model="searchData">
          <el-row>
            <el-col :span="8">
              <el-form-item :label="`${this.businessName}名称或Id`">
                <el-input
                  v-model="searchData.RefName"
                  clearable
                  :placeholder="`${this.businessName}名称或Id`"
                ></el-input>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="small" icon="el-icon-search" round @click="getList(1)">查询</el-button>
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box">
        <div>
          <el-button slot="trigger" size="small" type="primary" plain @click="addRow()"
            >新增</el-button
          >
        </div>
      </div>

      <div class="mg-result-box">
        <el-table :data="tableData" style="width: 100%" v-loading="table.listLoading">
          <el-table-column
            prop="RefId"
            :label="`${this.businessName}Id`"
            width="100"
            align="center"
          >
          </el-table-column>
          <el-table-column prop="RefName" :label="`${this.businessName}名称`" width="300">
          </el-table-column>
          <el-table-column prop="UpperLabel" label="上标签"> </el-table-column>
          <el-table-column prop="LowerLabel" label="下标签" align="center"></el-table-column>
          <el-table-column prop="Rank" label="权重" width="80"></el-table-column>
          <el-table-column label="操作" width="350" fixed="right">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="updateRow(row)">编辑</el-button>
              <el-button type="text" size="small" @click="updateRowStatus(row, -1)"
                >删除
              </el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <pagination
          v-show="table.total > 0"
          :total="table.total"
          :page.sync="table.pageIndex"
          :limit.sync="table.pageSize"
          @pagination="paginationFunc"
        />
      </div>
    </div>
    <select-shop
      @OK="doSelectShop"
      :visible="showSelectShop"
      @Close="showSelectShop = false"
    ></select-shop>
    <select-gift
      :visible="showSelectGift"
      @SelectRow="doSelectGift"
      @Close="showSelectGift = false"
    ></select-gift>
    <select-shopping
      :visible="showSelectShoppping"
      @SelectRow="doSelectShoppping"
      @Close="showSelectShoppping = false"
    ></select-shopping>
    <el-dialog
      :title="dialogFormData.title"
      :visible.sync="editDialogVisible"
      v-if="editDialogVisible"
      width="800px"
      append-to-body
    >
      <el-form :model="dialogFormData" label-width="120px" ref="dialogFormData">
        <el-form-item :label="`${this.businessName}Id`">
          {{ dialogFormData.RefId }}
        </el-form-item>
        <el-form-item :label="`${this.businessName}名称`" prop="Type">
          {{ dialogFormData.RefName }}
        </el-form-item>
        <el-form-item label="上标签" prop="UpperLabel">
          <el-input v-model="dialogFormData.UpperLabel" clearable></el-input>
        </el-form-item>
        <el-form-item label="下标签" prop="LowerLabel">
          <el-input v-model="dialogFormData.LowerLabel" clearable></el-input>
        </el-form-item>
        <el-form-item label="权重"  prop="Rank">
           <el-input-number v-model="dialogFormData.Rank" :min="0"  placeholder="权重越大，越靠前" clearable></el-input-number>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="editDialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="doUpdateRow">确 定</el-button>
      </div>
    </el-dialog>
  </el-dialog>
</template>
      
<script>
import Pagination from "@/components/Pagination";
import selectShop from "@/components/selectShop/indexV3.vue";
import selectGift from "@/components/SelectGift";
import selectShopping from "@/components/selectShopping";
import {
  getBillboardDetailsPageList,
  updateBillboardDetails,
  updateBillboardDetailsStatus
} from "@/api/xinghe-api";
export default {
  props: {
    /*榜单Id*/
    row: {
      type: Object
    },
    visible: {
      type: Boolean,
      default: false
    }
  },
  watch: {
    visible(newValue, oldValue){
        this.dialogVisible=newValue
    },
    row(newValue, oldValue) {
      if (newValue) {
        this.searchData.ListId = newValue.Id;
        this.businessName = this.typeEnum[newValue.Type];
        this.getList();
      }
    }
  },
  name: "list-details",
  components: { Pagination, selectShop, selectGift, selectShopping },
  data() {
    return {
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      searchData: {
        PageIndex: 1,
        PageSize: 10,
        ListId: 0,
        RefName: ""
      },
      statusEnum: {
        "-1": "删除",
        0: "禁用",
        1: "启用"
      },
      typeEnum: {
        1: "商品",
        2: "商户",
        3: "礼品"
      },
      businessName: "",
      hasShowclose: true,
      showSelectShop: false,
      selectShop: {
        dialogVisible: false,
        SelectShop: []
      },
      showSelectGift: false,
      editDialogVisible: false,
      showSelectGiftVisible: false,
      dialogFormData: {
        RefId: 0,
        RefName: "",
        UpperLabel: "",
        LowerLabel: "",
        Rank:"",
      },
      showSelectShoppping: false,
      dialogVisible:false
    };
  },
  methods: {
    updateRowStatus(row, status) {
      var message = "";
      if (status == -1) {
        message = "此操作将会永久删除榜单内容，是否确认？";
      } else {
        this.$message.error("参数异常");
        return;
      }
      this.$confirm(message, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateBillboardDetailsStatus({ id: row.Id, status }).then(res => {
            if (res.d.bizCode) {
              this.getList();
              this.$message({
                type: "success",
                message: "操作成功!"
              });
            } else {
              this.$message({
                type: "error",
                message: res.d.msg
              });
            }
          });
        })
        .catch(() => {
          this.$message({
            type: "info",
            message: "已取消操作"
          });
        });
    },
    updateRow(row) {
      this.dialogFormData = _.cloneDeep({
        ...row,
        title: `编辑${this.businessName}`
      });
      this.editDialogVisible = true;
    },
    addRow() {
      if (this.row.Type == 1) {
        this.showSelectShoppping = true;
      }
      if (this.row.Type == 2) {
        this.showSelectShop = true;
      } else if (this.row.Type == 3) {
        this.showSelectGift = true;
      }
    },
    doSelectShoppping(row) {
      if (row) {
        this.dialogFormData = _.cloneDeep({
          ListId: this.row.Id,
          RefId: row.ID,
          RefName: row.Name,
          UpperLabel: "",
          LowerLabel: "",
          title: "新增商品",
          Rank:""
        });
        this.showSelectShoppping = false;
        //setInterval
        this.editDialogVisible = true;
      } else {
        this.$message.error("请选择商品！");
      }
    },
    doSelectShop(row) {
      if (row) {
        this.dialogFormData = _.cloneDeep({
          ListId: this.row.Id,
          RefId: row.id,
          RefName: row.name,
          UpperLabel: "",
          LowerLabel: "",
          title: "新增商户",
          Rank:""
        });
        this.showSelectShop = false;
        this.editDialogVisible = true;
      } else {
        this.$message.error("请选择商户！");
      }
    },
    doSelectGift(row) {
      if (row) {
        this.dialogFormData = _.cloneDeep({
          ListId: this.row.Id,
          RefId: row.ID,
          RefName: row.Name,
          UpperLabel: "",
          LowerLabel: "",
          title: "新增礼品",
          Rank:""
        });
        this.showSelectGift = false;
        //setInterval
        this.editDialogVisible = true;
      } else {
        this.$message.error("请选择礼品！");
      }
    },
    doUpdateRow() {
      this.$refs["dialogFormData"].validate(valid => {
        if (valid) {
          updateBillboardDetails({ ...this.dialogFormData })
            .then(response => {
              if (response.m == 1) {
                if (response.d.bizCode == 1) {
                  this.editDialogVisible = false;
                  this.$message.success("操作成功");
                  this.getList();
                } else {
                  this.$message.error(response.d.msg || "网络异常，请稍后重试");
                }
              } else {
                this.$message.error(response.e || "网络异常，请稍后重试");
              }
            })
            .catch(err => {
              this.$message.error(err.e || "网络异常，请稍后重试");
            });
        }
      });
    },
    selectShopOk() {},
    getList(pageIndex) {
      if (pageIndex) {
        this.searchData.PageIndex = pageIndex;
        this.table.pageIndex = pageIndex;
      }
      getBillboardDetailsPageList({ ...this.searchData }).then(response => {
        if (response.m == 1 && response.d.bizCode == 1) {
          this.table.total = response.d.data.totalCount;
          this.table.listLoading = false;
          this.tableData = response.d.data.data;
        } else {
          this.table.total = 0;
          this.table.listLoading = false;
          this.tableData = [];
        }
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.PageIndex = this.table.pageIndex;
      this.searchData.PageSize = this.table.pageSize;
      this.getList();
    },
    close() {
      this.$emit("Close");
    }
  },
};
</script>
<style scoped>
.el-dialog__header {
  width: 100%;
}
</style>
      