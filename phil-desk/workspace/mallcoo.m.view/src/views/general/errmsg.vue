<template>
    <div class="errcontent c330">
        <img src="https://i1.mallcoo.cn/sp_mall/7av7431e-9b6f-4425-8b02-cd2036781dee.png" class="pic" />
        <div class="word">{{ d2.msg }}</div>
        <div class="btn" @click="link()">返回</div>
    </div>
</template>

<script setup lang="ts">
import { reactive } from 'vue'
import { useRoute } from "vue-router";
import { goRoutePage } from '@/utils/route.js'
let route = useRoute();
let d2 = reactive({
    msg: decodeURIComponent(route.query.msg)
})
const link = function () {
    goRoutePage({ url: decodeURIComponent(route.query.callbackUrl) })
}
</script>

<style scoped lang="scss">
.errcontent {
    text-align: center;
    padding: 125px 0;

    .pic {
        width: 118px;
    }

    .btn {
        background: #f9f9f9;
        color: #333;
        font-size: 16px;
        border: 1px solid #ccc;
        line-height: 40px;
        width: 115px;
        border-radius: 20px;
        margin: 50px auto 0;
    }
}

.c330 .word {
    margin: 30px 0;
    text-align: center;
    font-size: 18px;
}
</style>
