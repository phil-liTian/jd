<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="MC商户ID">
                  <el-input placeholder="请输入" v-model="searchData.ShopId" clearable> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="店铺代码">
                  <el-input placeholder="请输入" v-model="searchData.ShopCode" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
           <div>
            <el-button plain size="small" @click="add" type="primary">新增</el-button>
          <el-upload
            class="upload-demo"
            ref="uploadFile"
            accept=".xls,.xlsx"
            action=""
            :multiple="false"
            :on-change="handleChange"
            :auto-upload="false"
            :limit="1"
            :show-file-list="false"
          >
            <el-button slot="trigger" size="small" type="primary" plain>导入</el-button>
          </el-upload>
           </div>
       
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="ShopId" label="MC商户ID"></el-table-column>
             <el-table-column prop="ShopCode_MC" label="MC自定义编号"></el-table-column>
            <el-table-column prop="ShopCode" label="店铺代码"></el-table-column>
            <el-table-column label="操作" width="100" fixed="right">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="edit(row)">编辑</el-button>
                <el-button type="text" size="small" @click="del(row.Id)">删除</el-button>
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
    </div>
    <el-dialog
      :title="dialogTitle"
      :visible.sync="isShowEditDialog"
      width="60%"
      v-if="isShowEditDialog"
    >
      <el-form :model="dialogFormData" label-width="180px" ref="dialogFormData">
        <el-form-item label="MC商户ID：" prop="ShopId" class="wd-700" v-if="dialogFormData.Id">
          {{ dialogFormData.ShopId }}
        </el-form-item>
        <el-form-item
          label="MC商户ID："
          prop="ShopId"
          class="wd-700"
          :rules="[{ required: true, message: '请填写商户ID', trigger: 'blur' }]"
          v-else
        >
          <el-input v-model="dialogFormData.ShopId"></el-input>
        </el-form-item>
         <el-form-item
          label="MC自定义编号："
          prop="ShopCode_MC"
          class="wd-700"
          :rules="[{ required: true, message: '请填写自定义编号', trigger: 'blur' }]"
        >
          <el-input v-model="dialogFormData.ShopCode_MC"></el-input>
        </el-form-item>
        <el-form-item
          label="店铺代码："
          prop="ShopCode"
          class="wd-700"
          :rules="[{ required: true, message: '请填写店铺代码', trigger: 'blur' }]"
        >
          <el-input v-model="dialogFormData.ShopCode"></el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowEditDialog = false">取 消</el-button>
        <el-button type="primary" @click="save">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import customUpload from "@/components/customUpload";
import { formatImgUrl } from "@/utils";
import { updateShopInfoExt, deleteShopInfoExt, getShopInfoExtPage,uploadShopInfoExt  } from "@/api/jlcf-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination, customUpload },
  data() {
    return {
      searchData: {
        Name: "",
        Status: "",
        pageIndex: 1,
        pageSize: 10
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      isShowEditDialog: false,
      isShowEditRankDialog: false,
      dialogFormData: {
        Name: "",
        Thumbnail: "",
        TagNo: "",
        Id: "",
        ShopCode_MC:""
      },
      dialogTitle: ""
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getList();
  },
  methods: {
    handleChange(file) {
      if (file) {
        const formData = new FormData();
        formData.append('file', file.raw); // 添加文件
        formData.append('mallId', this.mallId); // 添加 mallId
        uploadShopInfoExt(formData).then(response => {
          if (response.m == 1 && response.d) {
            if (response.d.bizCode == 1) {
              this.getList();
            } else {
              this.$message.error(response.d.msg || "网络异常，请稍后重试");
            }
          } else {
            this.$message.error(response.e || "网络异常，请稍后重试");
          }
        });
        this.$refs.uploadFile.clearFiles();
      }
    },
    reset() {
      this.searchData.pageIndex = 1;
      this.searchData.pageSize = 10;
    },
    async getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      getShopInfoExtPage(this.searchData).then(response => {
        if (response.m == 1) {
          this.tableData = response.d.data.data;
          this.table.total = response.d.data.totalCount;
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      debugger;
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getList();
    },
    del(id) {
      this.$confirm("此操作将会删除该商户信息, 是否确认删除?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          deleteShopInfoExt({ Ids: [id] }).then(response => {
            if (response.m == 1 && response.d.bizCode == 1) {
              this.$message({
                type: "success",
                message: "删除成功!"
              });
              this.getList(1);
            } else {
              this.$message({
                type: "fail",
                message: response.e || response.d.msg
              });
            }
          });
        })
        .catch(() => {});
    },
    add() {
      this.dialogFormData = {
        ShopId: "",
        ShopCode: "",
        ShopCode_MC:"",
        Id: ""
      };
      this.isShowEditDialog = true;
      this.dialogTitle = "新增商户信息";
    },
    save() {
      this.$refs.dialogFormData.validate(async valid => {
        if (valid) {
          var formData = {
            Id: this.dialogFormData.Id,
            ShopId: this.dialogFormData.ShopId,
            ShopCode: this.dialogFormData.ShopCode,
            ShopCode_MC: this.dialogFormData.ShopCode_MC,
          };
          updateShopInfoExt(formData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message.success("保存成功");
                this.getList();
                this.isShowEditDialog = false;
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        }
      });
    },
    edit(row) {
      this.dialogFormData = {
        ShopId: row.ShopId,
        ShopCode: row.ShopCode,
         ShopCode_MC:row.ShopCode_MC,
        Id: row.Id
      };
      this.isShowEditDialog = true;
      this.dialogTitle = "编辑商户信息";
    }
  }
};
</script>
<style scoped>
.top20 {
  margin-top: 20px;
}
.max {
  width: 100%;
}
.tiaozhengtip {
  margin-top: 10px;
  margin-left: 10px;
}
.upload-demo {
  display: inline-block;
  margin-left: 10px;
}
</style>
