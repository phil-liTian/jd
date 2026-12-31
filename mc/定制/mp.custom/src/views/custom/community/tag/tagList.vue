<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <!-- <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="标签名称">
                  <el-input placeholder="请输入" v-model="searchData.Name" clearable> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select v-model="searchData.Status" clearable>
                    <el-option :label="'启用'" :value="1"></el-option>
                    <el-option :label="'禁用'" :value="0"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
            </el-form-item>
          </el-form>
        </div> -->

        <div class="mg-operation-box">
          <el-button plain size="small" @click="addLabel" type="primary">新增</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="TagNo" label="标签id"></el-table-column>
            <el-table-column prop="Name" label="标签名称"></el-table-column>
            <el-table-column prop="Thumbnail" label="缩略图">
                  <template slot-scope="{ row }">
                  <img :src="formatImgUrl(row.Thumbnail, 0, 0)" style="width: 80px" />
                </template> </el-table-column>
            <el-table-column prop="CreateTime" label="创建时间">
               <template slot-scope="{ row }">
                {{$moment(row.CreateTime).format("YYYY-MM-DD HH:mm:ss")}}
              </template>
            </el-table-column>
            <el-table-column prop="UpdateTime" label="更新时间/操作人" width="250">
              <template slot-scope="{ row }">
                {{$moment(row.UpdateTime).format("YYYY-MM-DD HH:mm:ss")}}/{{row.Updator}}
              </template>
            </el-table-column>
            <el-table-column label="操作" width="100" fixed="right">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="edit(row.ID)">编辑</el-button>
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
        <el-form-item
          label="标签ID："
          prop="Id"
          class="wd-700"
          v-if="dialogFormData.Id && dialogFormData.Id > 0"
        >
          {{ dialogFormData.Id }}
        </el-form-item>
        <el-form-item
          label="标签名称："
          prop="Name"
          class="wd-700"
          :rules="[{ required: true, message: '请填写标签名称', trigger: 'blur' }]"
        >
          <el-input v-model="dialogFormData.Name"></el-input>
        </el-form-item>
         <el-form-item label="标签图片：" prop="AdvertPhoto">
            <custom-upload
              :height="348"
              :width="464"
              :check="false"
              :ShowSty="{
                width: 150,
                height: 140
              }"
              fKey="Thumbnail"
              v-model="dialogFormData"
            ></custom-upload>
            <span
              class="el-upload__tip"
              style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
              >建议上传尺寸为464PX*368PX的图片</span
            >
          </el-form-item>
    
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowEditDialog = false">取 消</el-button>
        <el-button type="primary" @click="saveLabel">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import customUpload from "@/components/customUpload";
import { formatImgUrl } from "@/utils";
import {
 getTagList,
 updateTag,
 getLabel
} from "@/api/community-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination , customUpload},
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
        TagNo:"",
        Id:""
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
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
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
      getTagList(this.searchData).then(response => {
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
    updateStatus(id, status) {
      if (status != 0 && status != 1) {
        this.$message({
          type: "success",
          message: "参数异常!"
        });
      }
      this.$confirm(`是否确认${status == 0 ? "禁用" : "启用"}该标签?`, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateLabelStatus({ id: id, status: status }).then(response => {
            if (response.m == 1 && response.d.bizCode == 1) {
              this.$message({
                type: "success",
                message: `${status == 0 ? "启用" : "禁用"}成功!`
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
    delLabel(id) {
      this.$confirm("此操作将会删除该标签, 是否确认删除?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateLabelStatus({ id: id, status: -1 }).then(response => {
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
    addLabel() {
      this.dialogFormData = {
        Name: "",
        Thumbnail: "",
        TagNo:"",
        Id:""
      };
      this.isShowEditDialog = true;
      this.dialogTitle = "新增标签";
    },
    saveLabel() {
      this.$refs.dialogFormData.validate(async valid => {
        if (valid) {
          var formData={
            Id:this.dialogFormData.ID,
            Name:this.dialogFormData.Name,
            Thumbnail:this.dialogFormData.Thumbnail
          }
            updateTag(formData).then(res => {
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
    modifyRank(id) {
      GetLabel({ id: id }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.dialogFormData = {
            Name: res.d.data.Name,
            Id: res.d.data.id,
            Rank: res.d.data.Rank,
            IsModifyRank: true
          };
          this.isShowEditDialog = true;
          this.dialogTitle = "修改权重";
        } else {
          this.$message({
            type: "fail",
            message: res.e || res.d.msg
          });
        }
      });
    },
    edit(id) {
      getLabel({ id: id }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.dialogFormData = _.cloneDeep(res.d.data)
          this.isShowEditDialog = true;
          this.dialogTitle = "编辑标签";
        } else {
          this.$message({
            type: "fail",
            message: res.e || res.d.msg
          });
        }
      });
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
</style>
