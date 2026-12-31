<template>
    <multiple_select ref="Content2" v-model="value" :source="source" :kv="kv" :group="group" @Close="btnClose" @OK="btnOk">
    </multiple_select>
</template>
  
<script>
import multiple_select from "./multiple_select"
import { GetShops } from "@/api/point-api";
export default {
    name: "select-shop",
    components: {
        multiple_select
    },
beforeCreate() {
        GetShops({}).then(response => {
            for (let item of response.d.data) {
                
                let type = response.d.data2.find(x => x.id == item.typeID)
                    if (type) {
                    item.typeName = type.name
                }
            }
            this.source = response.d.data
        });
    },
    data() {
        return {
            source: [],
            group: true,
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
        }
    },
    // watch: {
    //     source: function (v1, v2) {
    //         if (v1) {
    //             this.$refs.Content2.open()
    //         }
    //     },
    //     value() {
    //         this.$refs.Content2.open()
    //     }
    // },
    methods: {
        open() {
            this.$refs.Content2.open()
        },
        selectDataChange(v1) {
            this.$refs.Content2.selectDataChange(v1)
        },
        btnClose() {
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

