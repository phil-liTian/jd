<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>

            <customTable ref="customTab" v-model="searchData" :ResetFun="resetFun" :SearchFun="getLegendList">
                <template #SearchContent>
                    <el-form ref="form" label-width="150px" size="large">
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="图例：">
                                    <el-input placeholder="图例说明" v-model="searchData.name" clearable></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="状态：">
                                    <el-select v-model="searchData.status" clearable placeholder="请选择" style="width: 100%">
                                        <el-option :label="'正常'" :value="1"></el-option>
                                        <el-option :label="'冻结'" :value="2"></el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                        </el-row>
                    </el-form>
                </template>

                <template #ActionBtn>
                    <el-button plain size="small" v-if="checkPermission('HengLongMpShopThemeEdit')" @click="addLegend()" type="primary">新增图例</el-button>
                </template>

                <template #TableContent>
                    <el-table-column prop="id" label="ID"></el-table-column>
                    <el-table-column prop="image" label="图例">
                        <template slot-scope="{ row }">
                            <el-image style="margin-bottom: 0px" width="60" height="60"
                                :src="formatImgUrl(row.image, 80, 80)"> </el-image>
                        </template>
                    </el-table-column>
                    <el-table-column prop="name" label="图例说明"></el-table-column>

                    <el-table-column prop="rank" label="权重">
                        <template slot-scope="{ row }">
                            <el-link type="primary" icon="el-icon-edit-outline" @click="dialogEditRankVisible = true;
                            editRankModel = row;
                            ">{{ row.rank }}</el-link>
                        </template>
                    </el-table-column>

                    <el-table-column prop="status" label="状态">
                        <template slot-scope="{ row }">
                            <el-button type="success" v-if="row.status == 1" @click="changeStatus(row.id, 2)">正常</el-button>
                            <el-button type="danger" v-if="row.status == null || row.status != 1"
                                @click="changeStatus(row.id, 1)">冻结</el-button>
                        </template>
                    </el-table-column>
                    <el-table-column prop="createTime" width="180" label="创建时间/创建人" sortable="custom">
                        <template slot-scope="{ row }">
                            <span>{{ row.createTime }}<br />{{ row.creator }}</span>
                        </template>
                    </el-table-column>
                    <el-table-column prop="updateTime" width="180" label="修改时间/修改人" sortable="custom">
                        <template slot-scope="{ row }">
                            <span>{{ row.updateTime }}<br />{{ row.updator }}</span>
                        </template>
                    </el-table-column>
                    <el-table-column prop="operation" width="180" label="操作">
                        <template slot-scope="{ row }">
                            <el-button type="text" size="small" @click="addLegend(row)">编辑 </el-button>
                            <el-button type="text" size="small" v-if="row.status != 1" @click=" changeStatus(row.id, -1)">删除
                            </el-button>
                        </template>
                    </el-table-column>
                </template>
            </customTable>
        </div>

        <!-- 弹框视图 -->

        <!-- 编辑弹框 -->
        <el-dialog height="800px" v-if="dialogEditLegendVisible" :visible.sync="dialogEditLegendVisible" title="新增/管理图例">
            <el-form ref="editLegendModel" :model="editLegendModel" v-loading="confirmLoading" label-position="right" label-width="180px">

                <el-form-item label="图例说明：" prop="name" :rules="[{ required: true, message: '请输入图例说明', trigger: 'blur' }]">
                    <el-input v-model="editLegendModel.name" autocomplete="off" placeholder="请输入图例说明" style="width: 50%">
                    </el-input>
                </el-form-item>
                <el-form-item label="图标：" prop="image" :rules="[{ required: true, message: '请上传图标', trigger: 'blur' }]">
                    <customUpload :Iconfontsize="80" :check="false" checkTip="请上传高度为80px的图片" :ShowSty="{
                        width: 160,
                        height: 160
                    }" fKey="image" v-model="editLegendModel"></customUpload>
                </el-form-item>

                <el-form-item label="权重：" prop="rank" style="width: 85%">
                    <el-input-number v-model="editLegendModel.rank" controls-position="right" :step="1" :step-strictly="true"
                        :controls="false" :min="1"></el-input-number>
                </el-form-item>

                <el-form-item>
                    <el-button type="primary" @click=" updateLegend()">保存</el-button>
                    <el-button @click=" dialogEditLegendVisible = false">取消</el-button>
                </el-form-item>
            </el-form>
        </el-dialog>

        <!-- 修改权重弹框 -->
        <el-dialog :visible.sync="dialogEditRankVisible" title="修改权重" style="width: 85%">
            <el-form :model="editRankModel" v-loading="confirmLoading" label-position="right" label-width="180px"
                ref="editRankModel">
                <el-form-item label="权重：" prop="rank" style="width: 85%">
                    <el-input-number v-model="editRankModel.rank" controls-position="right" :step="1" :step-strictly="true"
                        :controls="false" :min="1"></el-input-number>
                </el-form-item>

                <el-form-item>
                    <el-button type="primary" @click=" updateRank()">保存</el-button>
                    <el-button @click=" dialogEditRankVisible = false">取消</el-button>
                </el-form-item>
            </el-form>
        </el-dialog>

    </div>
</template>
    
    
<script>
import customTable from "@/components/customTableV2";
import customUpload from "@/components/customUpload";
import { formatImgUrl, uploadSuccess } from "@/utils";

import { mapGetters } from "vuex";
import { ChangeStatus, UpdateRank, GetShopThemeTagPage, SaveShopThemeTag } from "@/api/henglong-api";
import { getMallCategoryListV2 } from "@/api/common";


export default {
    components: {
        customTable,
        customUpload
    },
    data() {
        return {
            statusTypes: [
                {
                    value: 1,
                    label: "正常"
                },
                {
                    value: 2,
                    label: "冻结"
                }
            ],
            searchData: {
                type: 3,
                name: null,
                status: null
            },
            editRankModel: {
                id: 0,
                rank: 0
            },
            dialogEditRankVisible: false,
            confirmLoading: false,
            dialogEditLegendVisible: false,
            editLegendModel: {
                id: 0,
                name: "",
                image: "",
                rank: 0
            },
            subCommercialTypes: [],
            isShowShopThemeTagDialog: false,
            shopThemeTagList: [],
            shopThemeTagDialogType: 1,
            loading: false,

        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {

    },
    methods: {
        getLegendList: GetShopThemeTagPage,
        updateRank() {
            UpdateRank({ id: this.editRankModel.id, rank: this.editRankModel.rank }).then(res => {
                if (res.m == 1) {
                    if (res.d.bizCode == 1) {
                        this.$message({
                            message: "保存成功",
                            type: "success",
                            onClose: () => {
                                this.dialogEditRankVisible = false;
                                this.$refs.customTab.getList();
                            }
                        });
                    } else {
                        this.$message.error(res.d.msg);
                    }
                } else {
                    this.$message.error(res.m);
                }
            });
        },
        updateLegend() {
            this.$refs.editLegendModel.validate(valid => {
                debugger;
                if (valid) {
                    this.editLegendModel.mallId = this.mallId;
                    this.editLegendModel.type = 3;
                    var formData = { ...this.editLegendModel };

                    SaveShopThemeTag(formData).then(res => {
                        if (res.m == 1) {
                            if (res.d.bizCode == 1) {
                                this.$message({
                                    message: "保存成功",
                                    type: "success",
                                    onClose: () => {
                                        this.dialogEditLegendVisible = false;
                                        this.$refs.customTab.getList();
                                    }
                                });
                            } else {
                                this.$message.error(res.d.msg);
                            }
                        } else {
                            this.$message.error(res.m);
                        }
                    });
                } else {
                    return false;
                }
            });
        },
        addLegend(row) {
            this.dialogEditLegendVisible = true;
            if (row) {
                this.editLegendModel = row;
            } else {
                this.editLegendModel = {
                    id: 0,
                    type: 3,
                    name: "",
                    image: "",
                    rank: 0
                }
            }
        },
        formatImgUrl(path, width, height) {
            return formatImgUrl(path, width, height);
        },
        resetFun() {
            this.searchData = {
                type: 3,
                name: null,
                status: null
            };
        },
        changeStatus(rid, status) {
            var self = this;
            var message = "";
            if (status == 1) message = "启用";
            else if (status == 2) message = "冻结";
            else message = "删除";
            self
                .$confirm("此操作将会" + message + "该图例, 是否确认?", "提示", {
                    confirmButtonText: "确定",
                    cancelButtonText: "取消",
                    type: "warning"
                })
                .then(() => {
                    ChangeStatus({ id: rid, type: 3, status: status }).then(response => {
                        if (response.m == 1) {
                            if (response.d.bizCode == 1 && response.d.data) {
                                self.$message({
                                    message: message + "成功",
                                    type: "success",
                                    onClose: () => {
                                        this.$refs.customTab.getList();
                                    }
                                });
                            } else {
                                self.$message.error(response.d.msg);
                            }
                        } else {
                            self.$message.error(response.e);
                        }
                    });
                })
                .catch(() => { });
        }
    }
};
</script>
<style lang="scss" scoped></style>