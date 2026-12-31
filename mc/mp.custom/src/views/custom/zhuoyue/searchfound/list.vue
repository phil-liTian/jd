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
                  <el-form-item label="词条显示内容">
                    <el-input
                      placeholder="输入词条显示内容"
                      v-model="searchData.Content"
                      clearable
                    >
                    </el-input>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="词条备注">
                    <el-input
                      placeholder="输入词条备注"
                      v-model="searchData.Remarks"
                      clearable
                    >
                    </el-input>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="状态">
                    <el-select v-model="searchData.Status" clearable style="width:100%" placeholder="全部">
                      <el-option :label="'上架'" :value="1"></el-option>
                      <el-option :label="'下架'" :value="0"></el-option>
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
          </div>
  
          <div class="mg-operation-box">
            <el-button plain size="small" @click="add" type="primary">新增词条</el-button>
            <el-button plain size="small" @click="batchUpdateStatus(0)" type="primary">批量下架</el-button>
            <el-button plain size="small" @click="batchUpdateStatus(1)" type="primary">批量上架</el-button>
            <el-button plain size="small" @click="batchUpdateStatus(-1)" type="primary">批量删除</el-button>
          </div>
  
          <div class="mg-result-box">
            <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe  @selection-change="handleSelectionChange">
                <el-table-column type="selection"  width="50">
                </el-table-column>
              <el-table-column prop="id" label="序号"></el-table-column>
              <el-table-column prop="Content" label="词条显示内容"></el-table-column>
              <el-table-column prop="Remarks" label="词条备注"></el-table-column>
              <el-table-column prop="Rank" label="权重"></el-table-column>
              <el-table-column prop="Status" width="90" label="显示状态">
            <template slot-scope="{ row }">
                {{
                statusStrInit(row.Status)
              }}
            </template>
          </el-table-column>
              <el-table-column prop="UpdateTime" label="操作人/操作时间">
                <template slot-scope="{ row }">
                  {{row.updator}}/{{row.updateTime}}
                </template>
              </el-table-column>
              <el-table-column label="操作" width="250" fixed="right">
                <template slot-scope="{ row }">
                  <el-button type="text" size="small" @click="edit(row.id)">修改</el-button>
                  <el-button type="text" size="small" @click="updateStatus(row.id,1)" v-if="row.Status==0">上架</el-button>
                  <el-button type="text" size="small" @click="updateStatus(row.id,0)" v-if="row.Status==1">下架</el-button>
                  <el-button type="text" size="small" @click="updateStatus(row.id,-1)">删除</el-button>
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
            label="词条显示内容："
            prop="Content"
            class="wd-700"
            :rules="[{ required: true, message: '请填写词条显示内容', trigger: 'blur' }]"
          >
            <el-input v-model="dialogFormData.Content" placeholder="请输入显示内容，建议不超过15个字" :maxlength="30"></el-input>
          </el-form-item>
          <el-form-item
            label="权重："
            prop="Rank"
            class="wd-700"
            :rules="[{ required: true, message: '请填写权重', trigger: 'blur' },{ pattern: /^\d*$/, message: '只能输入整数', trigger: 'blur' }]"
          >
            <el-input v-model="dialogFormData.Rank" placeholder="请输入权重，默认999" type="number"></el-input>
          </el-form-item>
          <el-form-item label="打开内容：" prop="systemId">
            <custom-system
              ref="editSys"
              :sysId="dialogFormData.SystemId"
              v-model="dialogFormData.SystemId"
            ></custom-system>
          </el-form-item>
          <el-form-item
            label="词条备注："
            prop="Remarks"
            class="wd-700"
          >
            <el-input v-model="dialogFormData.Remarks"  type="textarea" placeholder="请输入备注"
            :rows="3" :maxlength="50" ></el-input>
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
  import customSystem from "@/components/custom-system";
  import { formatImgUrl } from "@/utils";
  import { getSearchFoundList, updateSearchFound ,getSearchFound,updateSearchFoundStatus} from "@/api/zhuoyue-api"
  import { GetShops } from "@/api/shjl-api";
  import { mapGetters } from "vuex";
  export default {
    components: { Pagination, customUpload, customSystem },
    data() {
      return {
        searchData: {
          Content: "",
          Remarks: "",
          Status: "",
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
          Id: ""
        },
        dialogTitle: "",
        Ids: []
      };
    },
    computed: {
      ...mapGetters(["mallId"])
    },
    mounted() {
      this.getList();
      this.getShopData();
    },
    methods: {
        handleSelectionChange(val) {
      if (val) {
        this.Ids = val.map(item => item.id);
      } else {
        this.Ids = [];
      }
    },
    statusStrInit(status) {
      if (status == 1) return "上架";
      else if (status == 0) return "下架";
      else return "未知";
    },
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
        getSearchFoundList(this.searchData).then(response => {
          if (response.m == 1) {
            this.tableData = response.d.data.data;
            this.table.total = response.d.data.totalCount;
          }
          this.table.listLoading = false;
        });
      },
      paginationFunc(e) {
        this.table.pageIndex = e.page;
        this.table.pageSize = e.limit;
        this.table.listLoading = true;
        this.searchData.pageIndex = this.table.pageIndex;
        this.searchData.pageSize = this.table.pageSize;
        this.getList();
      },
      updateStatus(id,status) {
        var message=""
        if(status==0){
            message="下架"
        }else if(status==1){
 message="上架"
        }else if(status==-1){
 message="删除"
        }
        if(!message){
            this.$message({
                  type: "fail",
                  message:"操作异常"
                });
                return
        }
        this.$confirm("此操作将会"+message+"该搜索词条, 是否确认"+message+"?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
          .then(() => {
            updateSearchFoundStatus({ id: id, status: status}).then(response => {
              if (response.m == 1 && response.d.bizCode == 1) {
                this.$message({
                  type: "success",
                  message: "操作成功!"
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
      batchUpdateStatus(status) {
        var message=""
        if(status==0){
            message="下架"
        }else if(status==1){
 message="上架"
        }else if(status==-1){
 message="删除"
        }
        if(!message){
            this.$message({
                  type: "fail",
                  message:"操作异常"
                });
                return
        }
      //批量删除
      if (!this.Ids || this.Ids.length <= 0) {
        this.$message.error("请选择需要"+message+"的词条");
      } else {
        this.$confirm("此操作将会"+message+"所有选择词条,是否确认"+message+"?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
          .then(() => {
            updateSearchFoundStatus({ ids: this.Ids, status: status, }).then(response => {
              if (response.m == 1 && response.d.bizCode == 1) {
                this.$message({
                  type: "success",
                  message: "操作成功!"
                });
                this.getList();
              } else {
                this.$message({
                  type: "fail",
                  message: response.e || response.d.msg
                });
              }
            });
          })
          .catch(() => {});
      }
    },
      add() {
        this.dialogFormData = {
          Id: "",
          Content: "",
          Rank: 999,
          Remarks: "",
          SystemId: "",
          SystemDesc: "",
          Url: ""
        };
        this.isShowEditDialog = true;
        this.dialogTitle = "新增搜索词条";
      },
      save() {
        this.$refs.dialogFormData.validate(async valid => {
          if (valid) {
            var sysData = await this.$refs.editSys.getSysfunctionData();
            this.dialogFormData.Url = sysData.Url;
            this.dialogFormData.SystemId = sysData.SysId;
            this.dialogFormData.SystemDesc = sysData.ResDesc;

            updateSearchFound({...this.dialogFormData,Id:this.dialogFormData.id}).then(res => {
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
        getSearchFound({ Id: id }).then(res => {
          if (res.m == 1 && res.d.bizCode == 1) {
            this.dialogFormData = {
              ...res.d.data,
            };
            this.isShowEditDialog = true;
            this.dialogTitle = "编辑搜索词条";
          } else {
            this.$message({
              type: "fail",
              message: res.e || res.d.msg
            });
          }
        });
      },
      getShopData() {
        GetShops({}).then(response => {
          this.shopData = response.data.data;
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
  