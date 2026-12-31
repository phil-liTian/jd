<template>
  <div class="app-container">
    <!-- title -->
    <div class="pg-tit-bar">
      <h1>{{ this.$route.meta.title }}</h1>
      <div class="act"></div>
    </div>
    <div class="pg-box">
      <el-form ref="form" label-width="140px">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="渠道名称">
              <el-input v-model="searchData.Name" placeholder="渠道名称"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="渠道号">
              <el-input
                oninput="value=value.replace(/[^\d]/g,'')"
                v-model="searchData.ChannelNo"
                :controls="false"
                placeholder="渠道号"
              ></el-input>
            </el-form-item>
          </el-col>
        </el-row>

        <el-form-item>
          <el-button type="primary" @click="searchFuc" icon="el-icon-search"
            >搜索</el-button
          >
          <el-button type="primary" @click="clear" icon="el-icon-clear">重置</el-button>
        </el-form-item>
      </el-form>
      <div class="pg-operation-box">
            <el-button
          type="primary"
          @click="doAdd"
          class="mg-b-10"
          icon="el-icon-plus"
        >新增渠道</el-button>
      </div>
      <div>
        <!-- <el-button type="primary" class="table-top-btn mg-b-10" @click="exportFuc">导出记录</el-button> -->
        <el-table
          v-loading="table.listLoading"
          :data="table.pageData"
          ref="multipleTable"
          border
          style="width: 99%"
        >
          <el-table-column prop="ChannelNo" label="渠道号" min-width="10%"></el-table-column>
          <el-table-column prop="Name" label="渠道名称" min-width="20%"></el-table-column>
          <el-table-column prop="IsNeedOrder" label="是否需要订单数据" min-width="10%">
          <template slot-scope="scope">{{
              scope.row.IsNeedOrder===true?"是":"否"
            }}</template></el-table-column>
            <el-table-column prop="OperateEnum" label="操作类型" min-width="10%">
         </el-table-column>
            <el-table-column prop="IsAsync" label="是否同步增加机会" min-width="10%">
          <template slot-scope="scope">{{
              scope.row.IsAsync===1?"是":"否"
            }}</template></el-table-column>
            <el-table-column prop="IsChannel" label="是否内部渠道" min-width="10%">
          <template slot-scope="scope">{{
              scope.row.IsChannel===1?"是":"否"
            }}</template></el-table-column>
          <el-table-column prop="Rank" label="权重" min-width="10%"></el-table-column>
          <el-table-column prop="Creator" label="创建人" min-width="15%"></el-table-column>
          <el-table-column prop="operation" label="操作" min-width="15%">
            <template slot-scope="scope">
              <el-button type="text" size="small" @click="editHandle(scope.row)"
                >编辑</el-button
              >
              <el-button type="text" size="small" @click="delChannel(scope.row)"
                >删除</el-button
              >
            </template>
          </el-table-column>
          <el-table-column
            prop="CreateTime"
            label="时间"
            min-width="20%"
          ></el-table-column>
        </el-table>

        <pagination
          v-show="table.total > 0"
          :total="table.total"
          :page.sync="table.pageIndex"
          :limit.sync="table.pageSize"
          @pagination="paginationFunc"
        />
      </div>
      <el-dialog
        title="渠道编辑"
        :visible.sync="dialogVisible"
        width="600px"
        :before-close="handleCloseForm"
        :close-on-click-modal="false"
      >
        <el-form :model="formData" ref="Form" label-width="150px" :rules="formRules">
          <el-form-item prop="ChannelNo" label="渠道号：">
            <el-input
              v-model="formData.ChannelNo"
              class="wd-300"
              size="small"
              placeholder="请输入"
              type="number"
            ></el-input>
          </el-form-item>
           <el-form-item prop="Name" label="名称：">
            <el-input
              v-model.trim="formData.Name"
              size="small"
              maxlength="20"
              placeholder="请输入"
              class="wd-300"
            ></el-input>
          </el-form-item>
           <el-form-item prop="OperateEnum" label="操作类型：">
            <el-input
              v-model="formData.OperateEnum"
              class="wd-300"
              size="small"
              placeholder="请输入"
              type="number"
            ></el-input>
          </el-form-item>
          <el-form-item prop="IsNeedOrder" label="是否需要订单数据：">
              <el-radio-group v-model="formData.IsNeedOrder">
                <el-radio :label="true">是</el-radio>
                <el-radio :label="false">否</el-radio>
              </el-radio-group>
          </el-form-item>
          <el-form-item prop="IsAsync" label="是否同步增加机会：">
              <el-radio-group v-model="formData.IsAsync">
                <el-radio :label="1">是</el-radio>
                <el-radio :label="0">否</el-radio>
              </el-radio-group>
          </el-form-item>
          <el-form-item prop="IsChannel" label="是否内部渠道：">
          <el-radio-group v-model="formData.IsChannel">
                <el-radio :label="1">是</el-radio>
                <el-radio :label="0">否</el-radio>
              </el-radio-group>
          </el-form-item>
          <el-form-item prop="IsShowLine" label="筛选项是否展示：">
          <el-radio-group v-model="formData.IsShowLine">
                <el-radio :label="0">是</el-radio>
                <el-radio :label="1">否</el-radio>
              </el-radio-group>
          </el-form-item>
          <el-form-item prop="Rank" label="权重：">
            <el-input
              v-model="formData.Rank"
              class="wd-300"
              size="small"
              placeholder="请输入"
              type="number"
            ></el-input>
          </el-form-item>
        </el-form>
        <span slot="footer" class="dialog-footer">
          <el-button @click="dialogVisible = false" size="small">取 消</el-button>
          <el-button type="primary" @click="confirmAddChannel" size="small"
            >确 定</el-button
          >
        </span>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import {
  getChanceChannelList,
  addChanceChannel,
  deleteChannel,
} from "@/api/lottery/chancechannel";

export default {
  components: { Pagination },
  data() {
    return {
      searchData: {  },
      formData: {}, //表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      formRules: {
        Name: [{ required: true, message: "请输入名称", trigger: "blur" }],
        ChannelNo: [{ required: true, message: "请输入渠道号", trigger: "blur" }],
      },
      dialogVisible: false,
    };
  },
  created() {
    if (this.$route.query.lotteryID) {
      this.searchData.LotteryID = this.$route.query.lotteryID;
    }
    this.getList();
  },
  mounted() {
  },
  methods: {
          delChannel(row) {
      this.$confirm("确认删除渠道?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          deleteChannel(row.ID,this.formData).then((res)=>{
              if(res.m===1){
                   this.$message({
            type: "success",
            message: "删除成功！",
          });
              }else{
                  this.$message({
            type: "fail",
            message: "删除失败,"+res.e,
          });
              }
          });
        })
        .catch((ex) => {
            console.log(ex);
          this.$message({
            type: "info",
            message: "已取消删除",
          });
        });
    },
        editHandle(row) {
      this.formData = {
        ID: row.ID,
        Name: row.Name,
        ChannelNo: row.ChannelNo,
        IsNeedOrder: row.IsNeedOrder,
        Rank: row.Rank,
        OperateEnum: row.OperateEnum,
        IsAsync: row.IsAsync,
        IsChannel: row.IsChannel,
        IsShowLine:row.IsShowLine,
      };
      this.dialogVisible = true;
    },
          doAdd() {
      this.formData = {};
      this.dialogVisible = true;
    },
      async confirmAddChannel() {
      this.$refs.Form.validate((val) => {
        if (val) {
        addChanceChannel(this.formData).then((res)=>{
              
      if (res.m === 1) {
           this.$message({
            type: "success",
            message: this.formData.ID>0?"修改成功":"添加成功",
          });
        this.dialogVisible = false;
        this.searchFuc();
        this.formData = {};
      }else {
          this.$message({
            type: "fail",
            message: this.formData.ID>0?"修改失败":"添加失败"+","+res.e,
          });
      }
        });
        }
      });
    },
        handleCloseForm() {
      this.dialogVisible = false;
    },
    searchFuc() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.getList();
    },
    clear() {
      this.searchData.Name = null;
      this.searchData.ChannelNo = null;
      this.searchData = Object.assign({}, this.searchData);
    },
    async getList() {
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      let res = await getChanceChannelList(this.searchData);
      if (res.d) {
        this.table.pageData = res.d.DataList;
        this.table.total = res.d.TotalCount;
      } else {
        this.table.pageData = [];
        this.table.total = 0;
      }

      this.table.listLoading = false;
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    },
  },
};
</script>
<style scoped></style>
