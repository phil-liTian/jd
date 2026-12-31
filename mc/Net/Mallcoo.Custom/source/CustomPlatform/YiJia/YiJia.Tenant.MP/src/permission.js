import router from './router'
import NProgress from 'nprogress' // progress bar
import 'nprogress/nprogress.css' // progress bar style
import { getToken } from '@/utils/auth' // get token from cookie
import { hostname } from 'os';

NProgress.configure({ showSpinner: false }) // NProgress Configuration
router.beforeEach(async(to, from, next) => {
    //更改标题
    if (to.meta.title) {
        document.title = to.meta.title;
    }
    // start progress bar
    NProgress.start()
        // determine whether the user has logged in
    const hasToken = getToken()
    if (!hasToken) {
        // other pages that do not have permission to access are redirected to the login page.
        // next(``);
        let tempTo = location.href;
        // if (hostname().indexOf("mp-t.mallcoo.cn") > 0) {
        //   location.href = `http://passport.mp-t.mallcoo.cn/Login?callbackUrl=${encodeURIComponent(tempTo)}`
        // } else {
        //   location.href = `http://passport.mp.mallcoo.cn/Login?callbackUrl=${encodeURIComponent(tempTo)}`
        // }
        location.href = `http://passport.${process.env.VUE_APP_MP_Env}.mallcoo.cn/Login?callbackUrl=${encodeURIComponent(tempTo)}`

        NProgress.done()
    } else {
        next()
        NProgress.done()
    }
})

router.afterEach(() => {
    // finish progress bar
    NProgress.done()
})