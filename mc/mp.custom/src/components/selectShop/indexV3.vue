<template>
    <el-dialog :visible.sync="visible" width="80%" title="选择商户" append-to-body @close="close" :close-on-click-modal="false"
        :close-on-press-escape="false">
        <div class="content">
            <div class="header">
                <el-select clearable v-model="Searchkey" @change="Searchkeychange" class="Searchkey" filterable
                    placeholder="搜索选择商户">
                    <el-option v-for="(item, index) in data" :key="index" :label="item.name" :value="item"></el-option>
                </el-select>
            </div>
            <div class="shopContent" :if="item.id" v-for="(item, index) in data2" :key="index">
                  {{item.name}}
                <br />

                <el-tooltip class="item" v-for="subitem in data.filter(x => {
                    return x.typeID == item.id;
                })" :key="subitem.id" effect="dark" :content="subitem.name" placement="top-start">
                    <el-checkbox-button @change="subitemChecked(subitem)" v-model="subitem.checked"
                        class="el-checkbox-button">{{
                            subitem.name }}
                    </el-checkbox-button>
                </el-tooltip>
            </div>
        </div>
        <span slot="footer" class="dialog-title">
            <el-button @click="btnCancel">取 消</el-button>
            <el-button type="primary" @click="btnOk">确 定</el-button>
        </span>
    </el-dialog>
</template>
  
<script>
import { GetShops } from "@/api/shjl-api";
export default {
    name: "select-shop",
    data() {
        return {
            Searchkey: "",
            checkedAll: false,
            data2: [],
            data: []
        };
    },
    props: ["visible"],
    computed: {
        dialogVisible() {
            return this.value.dialogVisible;
        }
    },
    methods: {
        close() {
            this.$emit("Close");
        },
        subitemChecked(v1) {
            this.data
                    .filter(x => x.id != v1.id)
                    .forEach(x => {
                        x.checked = false;
                    });
        },
        btnCancel() {
            this.$emit("Close");
        },
        btnOk() {
            var selectShop = this.data.find(x => x.checked);
            this.$emit("OK",selectShop);
        },
        initdata() {
            GetShops({}).then(response => {
                this.data2 = response.data.data2;
                response.data.data.forEach(item => {
                    item.checked = false;
                });
                this.data = response.data.data;
            });
        },
        Searchkeychange(v1) {
            v1.checked = true;
            this.Searchkey = v1.name
        }
    },
    mounted: function () {
        this.initdata();
    }
};
</script>
<style scoped>
.content {
    height: 600px;
    overflow-y: scroll;
}

.el-checkbox-button {
    margin: 20px 20px 20px 0;
}

.el-checkbox-button /deep/ .el-checkbox-button__inner {
    overflow: hidden;
    white-space: nowrap;
    text-overflow: ellipsis;
    width: 100px;
    display: inline-block;
    border: 1px solid #dcdfe6;
}

.Searchkey {
    margin-left: 30%;
    width: 300px;
}

.shopContent {
    margin: 2.5%;
}

.checkedAll {
    margin-left: 2%;
}

.header {
    margin-top: 30px;
}

.el-dialog__header {
    width: 100%;
}
</style>>
  