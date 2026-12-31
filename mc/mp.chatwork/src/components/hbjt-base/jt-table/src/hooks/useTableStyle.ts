/*
 * @Author: phil
 * @Date: 2025-05-29 11:38:06
 */
export const useTableStyle = async (innerPropsRef) => {
  let pageHeight = 800,
    jtNavTitleHeight = 0,
    jtFormHeight = 50,
    paginationHeight = 0,
    elDividerHeight = 0,
    jtTableToolbarHeight = 0

  setTimeout(() => {
    const jtPage = document.querySelector('.jt-page')
    const jtNavTitle = document.querySelector('.jt-nav-title')
    const jtForm = document.querySelector('.jt-form')
    const jtTableToolbar = document.querySelector('.jt-table-toolbar')
    const jtPagination = document.querySelector('.el-pagination')
    const elDivider = document.querySelector('.el-divider')

    if (jtPage) {
      pageHeight = getTotalHeight(jtPage)
    }

    if (jtNavTitle) {
      jtNavTitleHeight = getTotalHeight(jtNavTitle)
    }

    if (jtForm) {
      jtFormHeight = getTotalHeight(jtForm)
    }

    if (jtTableToolbar) {
      jtTableToolbarHeight = getTotalHeight(jtTableToolbar)
    }

    if (jtPagination) {
      paginationHeight = getTotalHeight(jtPagination)
    }

    if (elDivider) {
      elDividerHeight = getTotalHeight(elDivider)
    }

    // 如果需要，可以在这里设置innerPropsRef的maxHeight
    innerPropsRef.value.maxHeight = pageHeight - jtNavTitleHeight - jtFormHeight - jtTableToolbarHeight - paginationHeight - elDividerHeight - 80
  }, 1000)
}

function getTotalHeight(el) {
  const jtPageRect = el.getBoundingClientRect()
  const computedStyle = window.getComputedStyle(el)

  const paddingTop = parseFloat(computedStyle.paddingTop)
  const paddingBottom = parseFloat(computedStyle.paddingBottom)
  const marginTop = parseFloat(computedStyle.marginTop)
  const marginBottom = parseFloat(computedStyle.marginBottom)

  const totalHeight = jtPageRect.height + paddingTop + paddingBottom + marginTop + marginBottom
  return totalHeight
}
