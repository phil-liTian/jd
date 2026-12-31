<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="qryCommentInfoPage">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="发布时间">
                  <custom-date-time
                      ref="custombeginEnd"
                      v-model="searchData"
                      beginKey="createTimeStart"
                      endKey="createTimeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="姓名">
                  <el-input v-model="searchData.name" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input v-model="searchData.mobile" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="上架状态">
                  <el-select v-model="searchData.status" clearable style="width:100%">
                    <el-option
                        v-for="item in statusAll"
                        :key="item.value"
                        :label="item.label"
                        :value="item.value"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn></template>

        <template #TableContent>
          <el-table-column prop="createTime" label="发布时间" width="150px" :formatter='dateFormat'></el-table-column>
          <el-table-column prop="nameAndNick" label="姓名（昵称）" width="110px" show-overflow-tooltip></el-table-column>
          <el-table-column prop="mobile" width="110px" label="手机号"></el-table-column>
          <el-table-column prop="articleName" label="文章名称" show-overflow-tooltip></el-table-column>
          <el-table-column prop="content" width="90px" label="主评论内容" show-overflow-tooltip></el-table-column>
          <el-table-column prop="sort" label="排序号"></el-table-column>
          <el-table-column prop="remarks" label="回复评论">
            <template slot-scope="{ row }">
              <span
                  style="color: #44a0df;text-decoration: underline"
                  v-if="row.qryFlag === true"
                  @click="qryViceComment(row.id)">点击查看</span>
            </template>
          </el-table-column>
          <el-table-column prop="status" label="上架状态" show-overflow-tooltip>
            <template slot-scope="{ row }">
              <span> {{getStatus(row.status)}} </span>
            </template>
          </el-table-column>
          <el-table-column prop="updator" width="90px" label="处理人账号" show-overflow-tooltip></el-table-column>
          <el-table-column prop="operation" label="操作" width="250px">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" v-if="row.status === 2" @click="upComment(row)">【上架】
              </el-button>
              <el-button type="text" size="small" v-if="row.status === 1" @click="lowComment(row)">【下架】
              </el-button>
              <el-button type="text" size="small" v-if="row.status === 2" @click="delInfo(row)">【删除】
              </el-button>
              <el-button type="text" size="small" v-if="row.status === 2" @click="opDialog(row)">【设置排序号】
              </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>

      <el-dialog
          title="设置排序号"
          :visible.sync="dialogFormVisible"
          width="30%"
          :before-close="handleCloseReject"
      >
        <el-form label-width="90px" :model="updateForm" ref="updateForm" label-position="right">
          <el-form-item label="设置排序号" :rules="[{ required: true, message: '排序号不能为空'}]" prop="sort">
            <el-input
                v-model="updateForm.sort"
                placeholder="请输入排序号"
                style="width: 80%"
            ></el-input>
          </el-form-item>
        </el-form>

        <div slot="footer" class="dialog-footer">
          <el-button @click="dialogFormVisible = false">取 消</el-button>
          <el-button type="primary" @click="updateComment">确 定</el-button>
        </div>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import {
  qryCommentInfoPage,
  upOrLowComment,
  delComment,
  updateComment
} from "@/api/heyue-api";

import {mapGetters} from "vuex";
import moment from "moment";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      dialogFormVisible: false,
      searchData: {
        qryType: 1,
        name: '',
        createTimeStart: '',
        createTimeEnd: '',
        mobile: '',
        status: 2
      },
      updateForm: {
        id: null,
        upOrLowType: null,
        sort: null
      },
      statusAll: [
        {
          value: 1,
          label: '上架',
        },
        {
          value: 2,
          label: '下架',
        },
        {
          value: 3,
          label: '删除（用户）',
        },
        {
          value: 4,
          label: '删除（管理员）',
        }
      ],
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    dateFormat(row, column) {
      if (row[column.property] !== null) {
        return moment(row[column.property]).format('YYYY-MM-DD HH:mm:ss')
      } else {
        return null
      }
    },
    delInfo(row) {
      this.$confirm("此操作将会删除此评论, 是否确认?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        this.updateForm.id = row.id
        delComment(this.updateForm).then(res => {
          if (res.m === 1) {
            if (res.d.bizCode === 1) {
              this.$message.success("删除成功");
              this.$refs.customTab.getList();
            } else {
              this.$message.error(res.d.msg);
            }
          } else {
            this.$message.error(res.m);
          }
        })
      }).catch(() => {
      });
    },
    upComment(row) {
      this.$confirm("此操作将会上架此评论, 是否确认?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        this.updateForm.id = row.id;
        this.updateForm.upOrLowType = 1;
        upOrLowComment(this.updateForm).then(res => {
          if (res.m === 1) {
            if (res.d.bizCode === 1) {
              this.$message.success("上架成功");
              this.$refs.customTab.getList();
            } else {
              this.$message.error(res.d.msg);
            }
          } else {
            this.$message.error(res.m);
          }
        })
      }).catch(() => {
      });
    },
    lowComment(row) {
      this.$confirm("此操作将会下架此评论, 是否确认?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        this.updateForm.id = row.id;
        this.updateForm.upOrLowType = 2;
        upOrLowComment(this.updateForm).then(res => {
          if (res.m === 1) {
            if (res.d.bizCode === 1) {
              this.$message.success("下架成功");
              this.$refs.customTab.getList();
            } else {
              this.$message.error(res.d.msg);
            }
          } else {
            this.$message.error(res.m);
          }
        })
      }).catch(() => {
      });
    },
    updateComment(row) {
      this.$confirm("确认修改此序号?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        updateComment(this.updateForm).then(res => {
          if (res.m === 1) {
            if (res.d.bizCode === 1) {
              this.dialogFormVisible = false;
              this.$message.success("修改成功");
              this.$refs.customTab.getList();
            } else {
              this.$message.error(res.d.msg);
            }
          } else {
            this.$message.error(res.m);
          }
        })
      }).catch(() => {
      });
    },
    opDialog(row){
      this.updateForm.id = row.id;
      this.updateForm.sort = row.sort;
      this.dialogFormVisible = true;
    },
    getStatus(id){
      var temp= this.statusAll.filter(x=>x.value===id);
      if(temp.length === 1){
        return temp[0].label
      }
    },
    handleCloseReject(done) {
      this.$confirm('确认关闭？')
          .then(_ => {
            done();
          }).catch(_ => {
      });
    },
    qryViceComment(id){
      this.$router.push(`ViceComment?mallID=${this.mallId}&commentId=${id}`);
    },
    qryCommentInfoPage: qryCommentInfoPage
  }
};
</script>
<style scoped>
</style>
