<script lang="ts" setup>
import { useRoute, useRouter } from 'vue-router'
import { ElMessageBox } from 'element-plus'
import { auth } from '@/api/meituan/app'

const route = useRoute()
const router = useRouter()
const mallId = route.query.mallID
const auth_code = route.query.auth_code
const meituan_callback = route.query.meituan_callback || ''

async function doAuth() {
  let errorMsg = ''
  if (!auth_code) {
    errorMsg = '缺少auth_code参数'
  }
  if (!mallId) {
    errorMsg = '缺少mallID参数'
  }
  if (errorMsg) {
    ElMessageBox.alert(errorMsg, '', {
      confirmButtonText: '确定',
      callback: () => {
        router.push({
          name: 'weixinMpApp',
          query: { mallID: mallId },
        })
      },
    })
    return
  }

  let result: any = await auth(mallId, auth_code, meituan_callback)
  const msg = result.bizCode == 1 ? '授权成功' : '授权失败：' + result.msg
  ElMessageBox.alert(msg, '', {
    confirmButtonText: '确定',
    callback: () => {
      router.push({
        name: 'weixinMpApp',
        query: { mallID: mallId },
      })
    },
  })
}

doAuth()
</script>
