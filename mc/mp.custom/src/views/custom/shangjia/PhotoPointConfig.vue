<template>
    <customLayout>
        <customTable ref="customTab" v-model="searchData" :SearchFun="searchList">
            <template #SearchContent>
                <el-form ref="form" label-width="170px" size="large">
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="商户">
                                <selectShop v-model="searchData"></selectShop>
                            </el-form-item>
                        </el-col>
                    </el-row>
                </el-form>
            </template>

            <template #ActionBtn>
                <el-button plain size="small" @click="edit()" type="primary">新增</el-button>
                <el-button plain v-if="checkPermission('SJ_GloubConfig')" size="small" @click="edit(null, true)" type="primary">全局配置</el-button>
            </template>
            <template #TableContent>
                <el-table-column prop="id" width="80" label="ID"></el-table-column>
                <el-table-column prop="shopId" label="商户ID"></el-table-column>
                <el-table-column prop="shopName" label="商户名称"></el-table-column>
                <el-table-column prop="shopName" label="是否上传小票【需要上传】">
                    <template slot-scope="{ row }">
                        <span> {{ row.smallTicket ? "必传" : "非必传" }}</span>
                        <span v-if="row.smallTicketLimt != null"> 【{{ row.smallTicketLimt }}】</span>
                    </template>
                </el-table-column>
                <el-table-column prop="shopName" label="是否上传凭证【需要上传】">
                    <template slot-scope="{ row }">
                        <span> {{ row.voucher ? "必传" : "非必传" }}</span>
                        <span v-if="row.voucherLimt != null"> 【{{ row.voucherLimt }}】</span>
                    </template></el-table-column>
                <el-table-column prop="shopName" width="260" label="是否上传发票/其他凭证【需要上传】">
                    <template slot-scope="{ row }">
                        <span> {{ row.other ? "必传" : "非必传" }}</span>
                        <span v-if="row.otherLimt != null"> 【{{ row.otherLimt }}】</span>
                    </template></el-table-column>
                <el-table-column prop="id" width="280" label="最后修改人/修改时间">
                    <template slot-scope="{ row }">
                        <span> 【{{ row.updator }}】{{ row.updateTime }} </span>
                    </template>
                </el-table-column>
                <el-table-column prop="applyTimeStr" label="操作">
                    <template slot-scope="{ row }">
                        <el-button @click="edit(row)" type="text" size="small">编辑</el-button>
                        <el-button @click="del(row.id)" type="text" size="small">删除</el-button>
                    </template>
                </el-table-column>
            </template>
        </customTable>
        <el-dialog width="30%" title="拍照积分规则" :visible.sync="showEdit">
            <el-form label-position="right" label-width="130px" :model="formData">
                <el-form-item v-if="!golbal" label="选择商户">
                    <selectShop @change="selectShop_formData" v-model="formData.shop"></selectShop>
                </el-form-item>
                <el-form-item label="小票" prop="ibrId">
                    <el-switch v-model="formData.smallTicket">
                    </el-switch>
                    <div class="limt">
                        需要上传
                        <el-select :disabled="!formData.smallTicket" v-model="formData.smallTicketLimt" placeholder="请选择">
                            <el-option  :label="1" :value="1"></el-option>
                            <el-option  :label="2" :value="2"></el-option>
                            <el-option  :label="3" :value="3"></el-option>
                            <el-option  :label="4" :value="4"></el-option>
                            <el-option  :label="5" :value="5"></el-option>
                        </el-select>
                        张
                    </div>
                </el-form-item>
                <el-form-item label="凭证" prop="ibrId">
                    <el-switch v-model="formData.voucher">
                    </el-switch>
                    <div class="limt">
                        需要上传                            
                        <el-select :disabled="!formData.voucher" v-model="formData.voucherLimt" placeholder="请选择">
                            <el-option  :label="1" :value="1"></el-option>
                            <el-option  :label="2" :value="2"></el-option>
                            <el-option  :label="3" :value="3"></el-option>
                            <el-option  :label="4" :value="4"></el-option>
                            <el-option  :label="5" :value="5"></el-option>
                        </el-select>
                            
                            张
                    </div>
                </el-form-item>
                <el-form-item label="发票其他凭证" prop="ibrId">
                    <el-switch v-model="formData.other">
                    </el-switch>
                    <div class="limt">
                        需要上传                            
                        <el-select :disabled="!formData.other" v-model="formData.otherLimt" placeholder="请选择">
                            <el-option  :label="1" :value="1"></el-option>
                            <el-option  :label="2" :value="2"></el-option>
                            <el-option  :label="3" :value="3"></el-option>
                            <el-option  :label="4" :value="4"></el-option>
                            <el-option  :label="5" :value="5"></el-option>
                        </el-select>
                        张
                    </div>
                </el-form-item>
            </el-form>
            <el-descriptions title="操作记录" :column="1">
                <el-descriptions-item content-class-name="operator-content" v-for="(item, index) in formData.logs"
                    :key="index" :label="`${item.operatorName}/${item.operatorTime}`">{{ item.remarks
                    }}</el-descriptions-item>
            </el-descriptions>
            <div slot="footer" class="dialog-footer">
                <el-button @click="showEdit = false">取 消</el-button>
                <el-button type="primary" @click="save">确 定</el-button>
            </div>
        </el-dialog>
    </customLayout>
</template>
<script>
import customLayout from "@/components/customLayout"
import customTable from "@/components/customTableV2";
import selectShop from "@/components/selectShop/indexV2.vue";

import { mapGetters } from "vuex";
import { savePhotoPointConfig, delPhotoPointConfig, photoPointConfigList } from "@/api/shangjia-api";

export default {
    components: {
        customTable,
        customLayout,
        selectShop
    },
    data() {
        return {
            selectshop: {},
            formData: {
                configName: null,
                ibrId: null
            },
            searchData: {
            },
            showEdit: false,
            golbal: false
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {
    },
    methods: {
        searchList: photoPointConfigList,
        async edit(row, golbal) {
            if (row) {
                this.formData = row
                this.formData.shop = {
                    id: row.shopId,
                    name: row.shopName
                }
            } else {
                this.formData = {
                };
            }
            this.golbal = golbal;
            if (golbal) {
                photoPointConfigList({ id: 0, pageIndex: 1, pageSize: 10 }).then(res => {
                    // debugger
                    if (res.d.data.data.length > 0) {
                        this.formData = res.d.data.data[0]
                    } else {
                        this.formData = {}
                    }
                    this.showEdit = true;
                })
            } else {
                this.showEdit = true;
            }
        },
        del(id) {
            this.$confirm("是否删除配置?", "提示", {
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
            }).then(() => {
                delPhotoPointConfig({ id: id }).then(res => {
                    if (res.d.data) {
                        this.$refs.customTab.getList();
                        this.$message({
                            type: "success",
                            message: "删除成功!"
                        });
                    } else {
                        this.$message.error(res.e);
                    }
                })
            }).catch(() => {
                this.$message({
                    type: "info",
                    message: "已取消删除"
                });
            });
        },
        async save() {
            var res = await savePhotoPointConfig(this.formData)
            if (res.m == 1) {
                if (res.d.bizCode == 1) {
                    this.$message.success("保存成功");
                    this.$refs.customTab.getList()
                    this.formData.shop = {}
                } else {
                    this.$message.error(res.d.msg)
                }
            } else {
                this.$message.error(res.e)
            }
            this.showEdit = false
        },
        selectShop_formData(id, val) {
            this.formData.shopId = id
            this.formData.shopName = val.name
        }
    }
};
</script>
<style lang="scss">
.operator-content {
    color: red;
}

.limt {
    width: 260px;
    display: inline-block;
    position: relative;
    left: 20px;
    .el-select{
        width: 100px;
    }
}
</style>
