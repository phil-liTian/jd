<template>
    <customLayout>
        <customTable ref="customTab" v-model="searchData" :SearchFun="searchList">
            <template #SearchContent>
                <el-form ref="form" label-width="170px" size="large">
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="业态名称">
                                <el-input placeholder="请输入业态名称" v-model="searchData.name" clearable>
                                </el-input>
                            </el-form-item>
                        </el-col>
                    </el-row>
                </el-form>
            </template>

            <!-- <template #ActionBtn>
                <el-button plain size="small" @click="edit()" type="primary">新增</el-button>
            </template> -->

            <template #TableContent>
                <el-table-column prop="id" width="80" label="ID"></el-table-column>
                <el-table-column prop="categoryName" label="业态名称"></el-table-column>
                <el-table-column prop="categoryId" label="业态id"></el-table-column>
                <el-table-column prop="categoryParentId" label="业态父级id">
                </el-table-column>
                <el-table-column prop="approvalStatus" label="业态状态">
                </el-table-column>

                <el-table-column prop="id" width="280" label="最后修改人/修改时间">
                    <template slot-scope="{ row }">
                        <span> {{ row.updator ? `【${row.updator}】` : `` }}{{ row.updateTime }} </span>
                    </template>
                </el-table-column>

                <el-table-column prop="applyTimeStr" label="操作">
                    <template slot-scope="{ row }">
                        <el-button @click="edit(row)" type="text" size="small">编辑</el-button>
                        <el-button @click="del(row)" type="text" size="small">删除</el-button>

                        <el-button @click="MallCategory(row)" type="text" size="small">查看商场业态id</el-button>
                    </template>
                </el-table-column>
            </template>
        </customTable>
        <el-dialog width="30%" title="编辑业态" :visible.sync="showEdit">
            <el-form label-position="right" label-width="130px" :model="formData">
                <el-form-item label="父业态id" prop="categoryParentId">
                    <el-input placeholder="请输入渠道ID" v-model="formData.categoryParentId" clearable>
                    </el-input>
                </el-form-item>
                <el-form-item label="业态id" prop="categoryId">
                    <el-input placeholder="请输入渠道名称" v-model="formData.categoryId" clearable>
                    </el-input>
                </el-form-item>
                <el-form-item label="业态名称" prop="categoryName">
                    <el-input placeholder="请输入渠道名称" v-model="formData.categoryName" clearable>
                    </el-input>
                </el-form-item>

            </el-form>
            <div slot="footer" class="dialog-footer">
                <el-button @click="showEdit = false">取 消</el-button>
                <el-button type="primary" @click="save">确 定</el-button>
            </div>
        </el-dialog>

        <el-dialog width="50%" title="商场业态ID" :visible.sync="showMallCategory">
            <div class="mallCategory" v-for="mallidItem, key in mallCategory" :key="key">
                <span class="mall">{{ getMallNames(key) }}</span>
                父级业态id:<span class="Category">{{ mallidItem.parentId }}</span>
                业态id:<span class="Category">{{ mallidItem.id }}</span>
            </div>

            <div slot="footer" class="dialog-footer">
                <el-button @click="showMallCategory = false">关 闭</el-button>
            </div>
        </el-dialog>
    </customLayout>
</template>

<script>
import customLayout from "@/components/customLayout"
import customTable from "@/components/customTableV2";
import { getmallList } from "@/api/common";

import { mapGetters } from "vuex";
import { ctegoryMappingList, changeCtegoryMapping, delJMCategoryMap } from "@/api/jm-api";

export default {
    components: {
        customTable,
        customLayout,
        // selectShop
    },
    data() {
        return {
            formData: {
                categoryParentId: null,
                categoryId: null,
                categoryName: null,
                id: 0
            },
            searchData: {
                name: null
            },
            showEdit: false,
            showMallCategory: false,
            mallList: [],
            mallCategory: {}
        };
    },
    computed: {
        ...mapGetters(["mallId"]),

    },
    mounted() {
        getmallList().then(res => {
            this.mallList = res.d.data
        })
    },
    methods: {
        searchList: ctegoryMappingList,
        async edit(row) {
            if (row) {
                this.formData = row
            }
            this.showEdit = true
        },

        async save() {
            changeCtegoryMapping(this.formData).then(res => {
                if (res.m == 1 && res.d.data) {
                    this.$message.success("保存成功")
                    this.$refs.customTab.getList();
                    this.showEdit = false
                } else {
                    this.$message.error(res.e || res.d.msg)
                }
            })
        },
        getMallNames(mallid) {
            var mall = this.mallList.find(x => x.mallId == mallid)
            if (mall) {
                return `${mall.mallName}【${mall.mallId}】`
            }
            return "";
        },
        MallCategory(row) {
            this.mallCategory = row.mallCooCategoryHashMap
            this.showMallCategory = true
        },
        del(row) {
            this.$confirm("确定删除业态映射?", "提示", {
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
            })
                .then(() => {
                    delJMCategoryMap({ id: row.id }).then(res => {
                        if (res.m === 1 && res.d.data) {
                            this.$message.success("删除成功")
                            this.$refs.customTab.getList();
                        }else{
                            this.$message.error("删除成功")
                        }
                    })
                })
                .catch(() => { });
        }
    }
};
</script>
<style scoped>
.mallCategory {
    margin-bottom: 8px;
}

.Category {
    color: red;
}

.mall {
    width: 30px;
}
</style>
