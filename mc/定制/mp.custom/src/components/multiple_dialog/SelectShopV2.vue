<template>

    <el-dialog :v-bind:value="value" :visible.sync="dialogVisible" width="80%" :title="title">
        <multiple_select ref="Content2" v-model="value" :source="source" :kv="kv" :group="group" @Close="btnClose"
            @OK="btnOk">
        </multiple_select>
    </el-dialog>
</template>

<script>
import multiple_select from "./multiple_select"
import { GetShops } from "@/api/shjl-api";
export default {
    name: "select-shop",
    components: {
        multiple_select
    },
    created() {
        GetShops({}).then(response => {
            for (let item of response.data.data) {

                let type = response.data.data2.find(x => x.id == item.typeID)
                if (type) {
                    item.typeName = type.name
                }
            }
            this.source = response.data.data

        });
    },

    data() {
        return {
            source: [],
            group: true,
            dialogVisible: false,
            kv: {
                key: "id",
                value: "name",
                gkey: "typeID",
                gvalue: "typeName"
            }
        };
    },
    props: {
        value: {
            type: Array,
            required: true
        },
        title: {
            type: String,
            default: () => { return "请选择"; }
        }
    },
    methods: {
        open() {
            this.dialogVisible = true
            setTimeout(() => {
                this.$refs.Content2.open()
            }, 60);
        },
        selectDataChange(v1) {
            this.$refs.Content2.selectDataChange(v1)
        },
        btnClose() {
            this.dialogVisible = false;
            this.$emit("Close");
        },
        btnOk(val) {
            this.$emit("OK", val);
            this.btnClose();
        }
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


.header {
    margin-top: 30px;
}

.el-dialog__header {
    width: 100%;
}
</style>