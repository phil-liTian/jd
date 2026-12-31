import store from "@/store/index"
import router from "@/router"
import baseUtils from "./baseUtils"
import appNative from "./appNative"

export function goBack() {
  router.go(-1)
}

const goRoutePage = ({ url, routeType = "push", isH5 = false, query = {} }) => {
  if (!url) {
    return
  }

  if (!url.startsWith("http")) {
    url = `${process.env.VUE_APP_DOMAIN || ""}${url}`
  }

  goWeb({ url, routeType, query })
}

function gotoPage(e) {
  const { url, routetype } = e.currentTarget.dataset
  const routeType = routetype || "push"
  goRoutePage({ url, routeType })
}

function goWeb({ url, routeType = "push", query = {} }) {
  let webUrl = url
  const routeTypeEnumH5 = {
    push: "href",
    replace: "replace",
    replaceAll: "replace",
  }
  if (Object.keys(query).length) {
    webUrl = `${url}${url.indexOf("?") > -1 ? "&" : "?"}${baseUtils.objToQueryString(query, false)}`
  }
  if (routeType === "push") {
    if (store.getters.isInsideMcApp) {
      appNative.gotoWebPage(webUrl)
      return
    }
    location[routeTypeEnumH5[routeType]] = webUrl
  } else {
    location[routeTypeEnumH5[routeType]](webUrl)
  }
}

export default { goBack, gotoPage, goRoutePage }
