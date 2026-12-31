import common from '../../utils/common'
import { applyHJEmployeeResult } from '../apis/employeeCertification'
import { getPageUrl } from './extraUtils'
import { goBack } from './extraUtils.js'

const urls = getPageUrl([
  {
    pre: 'custom',
    next: 'employeeCertification',
    name: 'certification',
  },
])
export async function gotoPage (e) {
  const { url, routeType: type } = e.currentTarget.dataset
  if (!url) { 
    return
  }
  const options = common.queryStringToObj(url.split('?')[1]) || {}
  let pathOptions = common.queryStringToObj(decodeURIComponent(options?.path)?.split('?')[1]) || {}
  console.log('%c ===>', 'font-size:20px;color:#5c5c;', options)
  if (options.isEmp === '1' || pathOptions.isEmp === '1') { 
    if (!common.isLogin()) {
      common.goAuthPage(url)
      return
    } else {
      try {
        const res = await applyHJEmployeeResult()
        if (res.data.status !== 1) { 
          common.goRoutePage(urls.certificationUrl, type)
          return
        }
      } catch (e) { 
        console.log(e)
      }
    }
  }
  const pages = getCurrentPages()
  const currentPage = pages[pages.length - 1]
  if (currentPage.pageUrl !== url) {
    common.goRoutePage(url, type || 'navigateTo', false, true)
    if (url.includes('navigateToMiniProgram') || options.isEmp === '1' || pathOptions.isEmp === '1') { 
      setTimeout(function () {
        goBack()
      }, 5000)
    }
  }
}