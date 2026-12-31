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
                            <el-col :span="6">
                                <el-form-item label="帖id">
                                    <el-input v-model="searchData.ArticleNo" clearable></el-input>
                                </el-form-item>

                            </el-col>
                            <el-col :span="6">
                                <el-form-item label="状态">
                                    <el-select v-model="searchData.Status" placeholder="状态" clearable>

                                        <el-option label="删除" value="0">
                                        </el-option>
                                        <el-option label="正常" value="1">
                                        </el-option>
                                        <el-option label="置顶" value="2">
                                        </el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                            <el-col :span="10">
                                <el-form-item label="创建时间">
                                    <custom-date-time ref="showTimeStr" v-model="searchData" beginKey="CreateTimeStart"
                                        endKey="CreateTimeEnd"></custom-date-time>
                                </el-form-item>
                            </el-col>
                        </el-row>
                        <el-form-item>
                            <el-button size="small" icon="el-icon-search" round @click="getList(1)">查询</el-button>
                        </el-form-item>
                    </el-form>
                </div>

                <div class="mg-operation-box">
                    <el-button plain size="small" @click="batchDel" type="primary">批量删除</el-button>
                </div>

                <div class="mg-result-box">
                    <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe
                        @selection-change="handleSelectionChange">
                        <el-table-column type="selection" :selectable="selectAble" width="55" >
                        </el-table-column>
                        <el-table-column prop="ID" label="id" align="center" width="100"></el-table-column>
                        <el-table-column prop="Content" label="评论内容" width="300"></el-table-column>
                        <el-table-column prop="ArticleNo" label="帖id" align="center" width="100"></el-table-column>
                        <el-table-column prop="UserId" label="评论人id" align="center" width="120"></el-table-column>
                        <el-table-column prop="NickName" label="评论人昵称" align="center" width="120"></el-table-column>
                        <el-table-column prop="BeCommentNickName" label="被评论昵称" align="center" width="120">
                            <template slot-scope="{ row }">
                                {{ row.BeCommentNickName||"--" }}
                            </template>
                        </el-table-column>
                        <el-table-column prop="Status" label="状态">
                            <template slot-scope="{ row }">
                                <el-link :type="statusTypeData[row.Status]">{{
                                statusData[row.Status] }}</el-link>
                            </template>
                        </el-table-column>
                        <el-table-column prop="LikeCount" label="点赞量" align="center" width="120"></el-table-column>
                        <el-table-column prop="CreateTime" label="创建时间" width="150">
                            <template slot-scope="{ row }">
                                {{ $moment(row.CreateTime).format("YYYY-MM-DD HH:mm:ss") }}
                            </template>
                        </el-table-column>
                        <el-table-column prop="UpdateTime" label="操作时间/操作人" width="300">
                            <template slot-scope="{ row }">
                                <span v-if="row.manualLog">
                                    {{ $moment(row.manualLog.operatorTime).format("YYYY-MM-DD HH:mm:ss") }}/{{
                                    row.manualLog.operatorName
                                    }}/{{row.manualLog.remarks}}
                                </span>
                                <span v-else> -- </span>
                            </template>
                        </el-table-column>
                        <el-table-column label="操作" width="120" fixed="right" align="center">
                            <template slot-scope="{ row }">
                                <el-button type="text" size="small" @click="del(row.ID)"
                                    v-if="row.Status == 1||row.Status == 2">删除
                                </el-button>
                            
                            </template>
                        </el-table-column>
                    </el-table>
                </div>
                <div class="mg-pagination-box">
                    <pagination v-show="table.total > 0" :total="table.total" :page.sync="table.pageIndex"
                        :limit.sync="table.pageSize" @pagination="paginationFunc" />
                </div>
            </div>
        </div>
    </div>
</template>
  
<script>
import Pagination from "@/components/Pagination";
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTimeV2";
import customSystem from "@/components/custom-system";
import { formatImgUrl } from "@/utils";
import { getCommentPage, delComment } from "@/api/community-api";
import { mapGetters } from "vuex";
export default {
    components: { Pagination, customUpload, customSystem ,customDateTime},
    data() {
        return {
            searchData: {
                ArticleNo: "",
                Status: "",
                CreateTimeStart: "",
                CreateTimeEnd: "",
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
                Id: ""
            },
            dialogTitle: "",
            shopData: [],
            typeData: {
                1: "玩家塘",
                2: "店铺塘",
                3: "店铺分塘"
            },
            statusData: {
                0: "•删除",
                1: "•正常",
                2: "•置顶"
            },
            statusTypeData: {
                0: "danger",
                1: "primary",
                2: "success"
            },
            tagData: []
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {
        this.getList();
        this.getSelectTag()
    },
    methods: {
        del(id) {
            this.$confirm("此操作将会删除该评论, 且无法恢复，是否确认删除?", "提示", {
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
            })
                .then(() => {
                    delComment({ id: id, status: 0 }).then(response => {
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
                .catch(() => { });
        },
        batchDel() {
            //批量删除
            if (!this.delIds || this.delIds.length <= 0) {
                this.$message.error("请选择需要删除的评论");
            } else {
                this.$confirm("此操作将会删除所有选择评论, 且无法恢复，是否确认删除?", "提示", {
                    confirmButtonText: "确定",
                    cancelButtonText: "取消",
                    type: "warning"
                })
                    .then(() => {
                        delComment({ ids: this.delIds, status: 0, id: 0 }).then(response => {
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
                    .catch(() => { });
            }
        },
        handleSelectionChange(val) {
            if (val) {
                this.delIds = val.map(item => item.ID);
            } else {
                this.delIds = [];
            }
        },
        selectAble(item) {
            if (item.Status == 1 || item.Status == 2) {
                return true
            } else {
                return false
            }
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
            getCommentPage(this.searchData).then(response => {
                if (response.m == 1) {
                    this.delIds = [];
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
        edit(id) {
            this.$router.push(`draftCircleEdit?mallid=${this.mallId}&id=${id}`);
        },
        getSelectTag() {
            getSelectTag({ MallID: this.mallId }).then(res => {
                if (res.m == 1) {
                    if (res.d.bizCode == 1) {
                        if (res.d.data) {
                            this.tagData = _.cloneDeep(res.d.data);
                        }
                    } else {
                        this.tagData = [];
                    }
                } else {
                    this.tagData = [];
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
  