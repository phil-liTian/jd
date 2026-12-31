<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>

            <customTable ref="customTab" v-model="searchData" :ResetFun="resetFun" :SearchFun="getShopList" v-loading="loading">
                <template #SearchContent>
                    <el-form ref="form" label-width="150px" size="large">
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="商户：">
                                    <el-input placeholder="商户名称/商户ID" v-model="searchData.shopName" clearable></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="分类：">
                                    <el-select v-model="searchData.categoryID" clearable placeholder="请选择"
                                        style="width: 100%">
                                        <el-option v-for="item in subCommercialTypes" :key="item.ID" :label="item.Name"
                                            :value="item.ID">
                                        </el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="状态：">
                                    <el-select v-model="searchData.status" clearable placeholder="请选择" style="width: 100%">
                                        <el-option :label="'正常'" :value="1"></el-option>
                                        <el-option :label="'冻结'" :value="2"></el-option>
                                        <el-option :label="'异常'" :value="0"></el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                        </el-row>
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="数据同步状态：">
                                    <el-select v-model="searchData.syncStatus" clearable placeholder="请选择"
                                        style="width: 100%">
                                        <el-option v-for="item in syncTypes" :key="item.value" :label="item.label"
                                            :value="item.value">
                                        </el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="展示状态：">
                                    <el-select v-model="searchData.hiddenStatus" clearable placeholder="请选择" style="width: 100%">
                                        <el-option :label="'下架'" :value="1"></el-option>
                                        <el-option :label="'上架'" :value="0"></el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                        </el-row>
                    </el-form>
                </template>

                <template #ActionBtn>
                    <el-button plain size="small" v-if="checkPermission('HengLongMpShopThemeEdit')" @click="addShop()"
                        type="primary">新增商户</el-button>
                    <!-- <el-button plain size="small" v-if="checkPermission('HengLongMpShopThemeConfig')"
                        @click="addCommercialType()" type="primary">管理业态分类</el-button> -->
                    <el-button plain size="small" v-if="checkPermission('HengLongMpShopThemeConfig')"
                        @click="addShopThemeTag(1)" type="primary">管理主题名称</el-button>
                    <el-button plain size="small" v-if="checkPermission('HengLongMpShopThemeConfig')" @click="addLegend()"
                        type="primary">管理图例</el-button>
                    <el-button plain size="small" v-if="checkPermission('HengLongMpShopThemeConfig')"
                        @click="addShopThemeTag(2)" type="primary">管理分类标签</el-button>
                        <el-button plain size="small" @click="goToMallMap()" type="primary">去落位</el-button>

                        <el-button plain size="small" @click="updateCategoryName()" type="primary">同步业态分类名称</el-button>
                        <el-button plain size="small" v-if="checkPermission('HengLongMpShopThemeEdit')" @click="syncShopData()" type="primary">增量同步商户</el-button>
                </template>

                <template #TableContent>
                    <el-table-column prop="shopInfoNo" width="130" label="商户编号"></el-table-column>
                    <el-table-column prop="shopID" width="100" label="商户ID"></el-table-column>
                    <el-table-column prop="shopCode" width="150" label="商户自定义编号"></el-table-column>
                    <el-table-column prop="shopName" width="150" label="商户名称"></el-table-column>
                    <!-- <el-table-column prop="secondaryName" width="150" label="商户别名"></el-table-column> -->
                    <!-- <el-table-column prop="cardOffer" width="150" label="卡优惠"></el-table-column> -->
                    <el-table-column prop="commercialTypeName" width="110" label="分类1"></el-table-column>
                    <el-table-column prop="subCommercialTypeName" width="110" label="分类2"></el-table-column>
                    <el-table-column prop="shopThemeName" width="120" label="主题名称"></el-table-column>

                    <el-table-column prop="hiddenStatus" width="100" label="展示状态">
                        <template slot-scope="{ row }">
                            <el-button type="success" v-if="row.hiddenStatus == null || row.hiddenStatus == 0"
                                @click="changeHiddenStatus(row.id, 1)">上架</el-button>
                            <el-button type="danger" v-if="row.hiddenStatus == 1" @click="changeHiddenStatus(row.id, 0)">下架</el-button>
                        </template>
                    </el-table-column>

                    <el-table-column prop="syncStatus" width="110" label="MP同步状态">
                        <template slot-scope="{ row }">
                            <el-tag v-if="row.syncStatus == 1 || row.syncStatus == 2 || row.syncStatus == 3"
                                :type="syncStatusCssInit(row.syncStatus)">{{
                                    syncStatusStrInit(row.syncStatus)
                                }}</el-tag>
                        </template>
                    </el-table-column>
                    <el-table-column prop="crmSyncStatus" width="110" label="CRM同步状态">
                        <template slot-scope="{ row }">
                            <el-tag v-if="row.crmSyncStatus == 1 || row.crmSyncStatus == 2 || row.crmSyncStatus == 0"
                                :type="crmSyncStatusCssInit(row.crmSyncStatus)">{{
                                    crmSyncStatusStrInit(row.crmSyncStatus)
                                }}</el-tag>
                        </template>
                    </el-table-column>

                    <el-table-column prop="status" width="100" label="状态">
                        <template slot-scope="{ row }">
                            <el-button type="success" v-if="row.status == 1" @click="changeStatus(row.id, 2)">正常</el-button>
                            <el-button type="info" v-if="row.status == 0">异常</el-button>
                            <el-button type="danger" v-if="row.status == null || row.status == 2"
                                @click="changeStatus(row.id, 1)">冻结</el-button>
                        </template>
                    </el-table-column>
                    <el-table-column prop="createTime" width="150" label="创建时间/创建人">
                        <template slot-scope="{ row }">
                            <span>{{ row.createTime }}<br />{{ row.creator }}</span>
                        </template>
                    </el-table-column>
                    <el-table-column prop="updateTime" width="150" label="修改时间/修改人">
                        <template slot-scope="{ row }">
                            <span>{{ row.updateTime }}<br />{{ row.updator }}</span>
                        </template>
                    </el-table-column>
                    <el-table-column prop="operation" width="130" label="操作">
                        <template slot-scope="{ row }">
                            <el-button type="text" size="small" v-if="row.status == 1" @click="showShop(row.id)">查看
                            </el-button>
                            <el-button type="text" size="small" @click="addShop(row.id)">编辑 </el-button>
                            <el-button type="text" size="small" v-if="row.status == null || row.status != 1"
                                @click=" changeStatus(row.id, -1)">删除
                            </el-button>
                        </template>
                    </el-table-column>
                </template>
            </customTable>
        </div>

        <!-- 弹框视图 -->
        <el-dialog :visible.sync="isShowShopThemeTagDialog" v-if="isShowShopThemeTagDialog"
            :title="shopThemeTagDialogType == 1 ? '管理主题名称' : '管理分类标签'">
            <el-form ref="formTheme" label-width="140px" size="mini" width="400px">
                <el-button type="primary" size="small" plain icon="el-icon-plus" @click="addConfig"
                    :style="{ 'margin-bottom': '16px' }">新增</el-button>
                <el-table :data="shopThemeTagList" class="list-table" stripe>
                    <el-table-column prop="id" label="分类ID" width="100"></el-table-column>
                    <el-table-column prop="name" label="名称">
                        <template slot-scope="{ row }">
                            <el-input v-if="row.edit" v-model="row.name" placeholder="名称" autocomplete="off"
                                style="width: 90%"></el-input>
                            <span v-else>{{ row.name }}</span>
                        </template>
                    </el-table-column>
                    <el-table-column prop="rank" label="权重" width="120">
                        <template slot-scope="{ row }">
                            <el-input v-if="row.edit" type="number" min="0" v-model="row.rank" autocomplete="off"
                                style="width: 90%"></el-input>
                            <span v-else>{{ row.rank }}</span>
                        </template>
                    </el-table-column>
                    <el-table-column prop="status" label="状态" width="100">
                        <template slot-scope="{ row }">
                            <el-button type="success" v-if="row.status == 1"
                                @click="changeThemeStatus(shopThemeTagDialogType, row.id, 2)">正常</el-button>
                            <el-button type="danger" v-if="row.status == null || row.status != 1"
                                @click="changeThemeStatus(shopThemeTagDialogType, row.id, 1)">冻结</el-button>
                        </template>
                    </el-table-column>

                    <el-table-column label="最后操作人/修改时间">
                        <template slot-scope="{ row }">
                            <span>{{ row.updator == null ? row.creator : row.updator }}</span><br />
                            <span>
                                {{ row.updateTime == null ? row.createTime : row.updateTime }}
                            </span>
                        </template>
                    </el-table-column>

                    <el-table-column prop="" label="操作" width="100" fixed="right">
                        <template slot-scope="{ row, $index }">

                            <el-button v-if="row.edit" type="text" size="default"
                                @click="saveConfig(row, $index)">保存</el-button>
                            <el-button v-if="row.edit" type="text" size="default"
                                @click="changeThemeStatus(shopThemeTagDialogType, row.id, -1)">删除</el-button>
                            <el-button v-else type="text" size="default"
                                @click="editShopThemeTag(row.id, $index)">修改</el-button>
                        </template>
                    </el-table-column>
                </el-table>
            </el-form>

            <div slot="footer" class="dialog-footer">
                <el-button type="primary" @click="addConfig()">新增</el-button>
                <el-button @click="isShowShopThemeTagDialog = false">关闭</el-button>
            </div>
        </el-dialog>

    </div>
</template>
    
    
<script>
import customTable from "@/components/customTableV2";
import customUpload from "@/components/customUpload";

import { mapGetters } from "vuex";
import { GetShopList, SyncShopData, ChangeStatus, GetShopThemeTagList, SaveShopThemeTagConfig, UpdateCategoryName } from "@/api/henglong-api";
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
            hiddenStatusTypes: [
                {
                    value: 0,
                    label: "上架"
                },
                {
                    value: 1,
                    label: "下架"
                }
            ],
            syncTypes: [
                {
                    value: 1,
                    label: "正常"
                },
                {
                    value: 2,
                    label: "MP创建失败"
                },
                {
                    value: 3,
                    label: "MP更新失败"
                },
                {
                    value: 4,
                    label: "CRM同步失败"
                }
            ],
            searchData: {
                shopName: null,
                status: null,
                hiddenStatus: null,
                categoryID: null,
                syncStatus: null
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
        this.getMallCategoryV2();
    },
    methods: {
        getShopList: GetShopList,
        syncShopData(){
            var self = this;
            self.loading = true;
            SyncShopData({})
                .then(response => {
                    self.loading = false;
                    if (response.m == 1) {
                        if (response.d.bizCode == 1 && response.d.data) {

                            self.$refs.customTab.getList();

                        } else {
                            self.$message.error(response.d.msg);
                        }
                    } else {
                        self.$message.error(response.e);
                    }
                })
                .catch(() => { 
                    self.loading = false;
                });
        },
        updateCategoryName() {
            var self = this;
            self.loading = true;
            UpdateCategoryName({})
                .then(response => {
                    self.loading = false;
                    if (response.m == 1) {
                        if (response.d.bizCode == 1 && response.d.data) {

                            self.$refs.customTab.getList();

                        } else {
                            self.$message.error(response.d.msg);
                        }
                    } else {
                        self.$message.error(response.e);
                    }
                })
                .catch(() => { 
                    self.loading = false;
                });
        },
        getMallCategoryV2() {
            var self = this;
            getMallCategoryListV2({ Level: 2 })
                .then(response => {
                    if (response.m == 1) {
                        if (response.d.bizCode == 1 && response.d.data) {
                            self.subCommercialTypes = response.d.data;
                        } else {
                            self.$message.error(response.d.msg);
                        }
                    } else {
                        self.$message.error(response.e);
                    }
                })
                .catch(() => { });
        },
        handleSortChange({ prop, order }) {
            if (order == null) {
                this.searchData.sortType = null;
            } else {
                if (prop == "rank") {
                    this.searchData.sortType = order == "ascending" ? 2 : 1;
                } else if (prop == "createTime") {
                    this.searchData.sortType = order == "ascending" ? 4 : 3;

                } else if (prop == "updateTime") {
                    this.searchData.sortType = order == "ascending" ? 6 : 5;
                }
            }
            this.$refs.customTab.getList();
        },
        saveConfig(row, index) {
            row.MallID = this.mallId;
            row.type = this.shopThemeTagDialogType;
            if (row.name == "") {
                this.$message.success("请输入名称");
                return;
            }
            SaveShopThemeTagConfig(row).then(res => {
                if (res.m == 1) {
                    if (res.d.bizCode == 1) {
                        this.$message.success("保存成功");
                        var list = this.shopThemeTagList.map(element => {
                            if (element.id == row.id) {
                                element.edit = false;
                                element.id = res.d.data.id;
                                element.name = res.d.data.name;
                                element.rank = res.d.data.rank;
                                element.status = res.d.data.status;
                                element.type = res.d.data.type;
                                element.updator = res.d.data.updator;
                                element.updateTime = res.d.data.updateTime;
                                element.creator = res.d.data.creator;
                                element.createTime = res.d.data.createTime;
                            }
                            return element;
                        });
                        this.shopThemeTagList = _.cloneDeep(list);
                       
                        this.$refs.customTab.getList();

                    } else {
                        this.$message.error(res.d.msg);
                    }
                } else {
                    this.$message.error(res.m);
                }
            });
        },
        addConfig() {
            var item = {
                id: 0,
                type: this.shopThemeTagDialogType,
                name: "",
                rank: 0,
                status: 2,
                edit: true
            };
            this.shopThemeTagList.unshift(item);
        },
        addShop(id) {
            if (id) {
                this.$router.push(`shopDetail?mallid=${this.mallId}&id=${id}`);
            } else {
                this.$router.push(`shopDetail?mallid=${this.mallId}`);
            }
        },
        showShop(id) {
            window.open(
                `${process.env.VUE_APP_LOCAL}a/custom/henglong/showDetail?mallid=${this.mallId}&id=${id}`
            );
            // this.$router.push(`showDetail?mallid=${this.mallId}&id=${id}`);
        },
        addCommercialType() {
            window.open(
                `${process.env.VUE_APP_LOCAL}a/custom/henglong/themeList?mallid=${this.mallId}`
            );
            // this.$router.push(`themeList?mallid=${this.mallId}`);
        },
        addLegend() {
            window.open(
                `${process.env.VUE_APP_LOCAL}a/custom/henglong/legendList?mallid=${this.mallId}`
            );
            // this.$router.push(`legendList?mallid=${this.mallId}`);
        },
        goToMallMap() {
            window.open(
                `${process.env.VUE_APP_CMS}MP/MallFP/FloorPlan/?mallID=${this.mallId}`
            );
        },
        addShopThemeTag(type) {
            this.shopThemeTagDialogType = type;
            this.isShowShopThemeTagDialog = true;
            this.getShopThemeTagList(type);
        },
        editShopThemeTag(rowID, index) {
            var shopThemeTagList = this.shopThemeTagList.map(element => {
                if (element.id == rowID) {
                    element.edit = true;
                }
                return element;
            });
            this.shopThemeTagList = _.cloneDeep(shopThemeTagList);
        },
        getShopThemeTagList(typeID) {
            var self = this;
            GetShopThemeTagList({ type: typeID }).then(response => {
                self.loading = false;
                if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
                    self.shopThemeTagList = response.d.data;
                }
            });
        },
        submitForm() {
            var self = this;
            self.$refs.dialogFormData.validate(valid => {
                if (valid) {
                    self.dialogFormData.MallID = self.mallId;
                    self.loading = true;

                    UpdateSelectProduct(self.dialogFormData).then(response => {
                        self.loading = false;
                        if (response.m == 1) {
                            if (response.d.bizCode == 1 && response.d.data) {
                                self.$message({
                                    message: "操作成功",
                                    type: "success",
                                    onClose: () => {
                                        self.isShowCommercialTypeDialog = false;
                                        self.$refs.customTab.getList();
                                        // window.location.reload();
                                    }
                                });
                            } else {
                                self.$message.error(response.d.msg);
                            }
                        } else {
                            self.$message.error(response.e);
                        }
                    });
                }
            });
        },
        formatImgUrl(path, width, height) {
            return formatImgUrl(path, width, height);
        },
        resetFun() {
            this.searchData = {
                shopName: null,
                status: null,
                hiddenStatus: null,
                categoryID: null,
                syncStatus: null
            };
        },
        syncStatusCssInit(status) {
            if (status == 1) return "success";
            if (status == 2) return "warning";
            else return "info";
        },
        syncStatusStrInit(status) {
            if (status == 1) return "正常";
            else if (status == 2) return "创建失败";
            else if (status == 3) return "更新失败";
            else return "";
        },
        crmSyncStatusCssInit(status) {
            if (status == 1) return "success";
            if (status == 2) return "warning";
            else return "info";
        },
        crmSyncStatusStrInit(status) {
            if (status == 1) return "正常";
            else if (status == 2) return "同步失败";
            else if (status == 0) return "未同步";
            else return "";
        },

        changeThemeStatus(typeID, rid, status) {
            var self = this;
            if (rid <= 0) {
                return;
            }
            var message = "";
            if (typeID == 1) {
                if (status == 1) message = "启用该主题";
                else if (status == 2) message = "冻结该主题";
                else message = "删除该主题";
            } else {
                if (status == 1) message = "启用该标签";
                else if (status == 2) message = "冻结该标签";
                else message = "删除该标签";
            }
            self
                .$confirm("此操作将会" + message + ", 是否确认?", "提示", {
                    confirmButtonText: "确定",
                    cancelButtonText: "取消",
                    type: "warning"
                })
                .then(() => {
                    ChangeStatus({ id: rid, type: typeID, status: status }).then(response => {
                        if (response.m == 1) {
                            if (response.d.bizCode == 1 && response.d.data) {
                                self.$message({
                                    message: message + "成功",
                                    type: "success",
                                    onClose: () => {
                                        self.getShopThemeTagList(typeID);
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
        },

        changeStatus(rid, status) {
            var self = this;
            var message = "";
            if (status == 1) message = "启用";
            else if (status == 2) message = "冻结";
            else message = "删除";

            self
                .$confirm("此操作将会" + message + "该商户, 是否确认?", "提示", {
                    confirmButtonText: "确定",
                    cancelButtonText: "取消",
                    type: "warning"
                })
                .then(() => {
                    ChangeStatus({ id: rid, status: status }).then(response => {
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
        },
        changeHiddenStatus(rid, status) {
            var self = this;
            var message = "";
            if (status == 1) message = "下架";
            else if (status == 0) message = "上架";
            else message = "上架";

            self
                .$confirm("此操作将会" + message + "该商户, 是否确认?", "提示", {
                    confirmButtonText: "确定",
                    cancelButtonText: "取消",
                    type: "warning"
                })
                .then(() => {
                    ChangeStatus({ id: rid, hiddenStatus: status }).then(response => {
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