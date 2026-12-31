import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/a/hui/Activity/OrderListView',
    method: 'post',
    response: ({ body }) => {
      const {
        pageIndex = 1,
        pageSize = 20,
        mallID = 1,
        startTime = '2024-01-01',
        endTime = '2024-12-31',
        orderNo = '',
        mobile = '',
        promotionPayChanel = '',
        promotionOrderStatus = '',
        promotionSignStatus = '',
        promotionID = '',
        promotionName = '',
        promotionCouponStatus = '',
        promotionRefundStatus = '',
        organizer = '',
        organizerName = ''
      } = body;

      // 模拟订单数据
      const orderList = [];
      const totalCount = 156; // 模拟总记录数

      for (let i = 0; i < pageSize; i++) {
        const index = (pageIndex - 1) * pageSize + i + 1;
        if (index > totalCount) break;

        orderList.push({
          id: index,
          orderNo: `ORD${Date.now()}${index}`,
          promotionName: `春季活动${index}`,
          userName: `用户${index}`,
          mobile: `138001380${(index % 100).toString().padStart(2, '0')}`,
          payTypeName: index % 3 === 0 ? '积分支付' : index % 3 === 1 ? '混合支付' : '现金支付',
          amount: (Math.random() * 100 + 10).toFixed(2),
          bonus: index % 2 === 0 ? Math.floor(Math.random() * 1000) : 0,
          orderStatusName: index % 4 === 0 ? '已取消' : index % 4 === 1 ? '已支付' : index % 4 === 2 ? '待支付' : '已完成',
          payStatusName: index % 3 === 0 ? '支付成功' : index % 3 === 1 ? '支付失败' : '待支付',
          signStatusName: index % 2 === 0 ? '已报名' : '未报名',
          couponStatusName: index % 3 === 0 ? '已发券' : index % 3 === 1 ? '发券失败' : '待发券',
          refundStatusName: index % 4 === 0 ? '已退款' : index % 4 === 1 ? '退款中' : index % 4 === 2 ? '退款失败' : '无退款',
          orderTime: new Date(Date.now() - Math.random() * 86400000 * 30).toLocaleString('zh-CN'),
          organizerName: index % 2 === 0 ? '商场主办方' : '商户主办方',
          mallID: mallID,
          canReplenishCoupon: index % 3 === 0,
          canCancelOrder: index % 4 === 0
        });
      }

      // 生成分页HTML
      const totalPages = Math.ceil(totalCount / pageSize);
      let pagerHtml = '';

      if (totalPages > 1) {
        pagerHtml += '<div class="pagination">';
        pagerHtml += '<ul class="pagination">';

        // 首页
        if (pageIndex > 1) {
          pagerHtml += `<li><a href="javascript:void(0)" onclick="getList(1)">首页</a></li>`;
        }

        // 上一页
        if (pageIndex > 1) {
          pagerHtml += `<li><a href="javascript:void(0)" onclick="getList(${pageIndex - 1})">上一页</a></li>`;
        }

        // 页码
        const startPage = Math.max(1, pageIndex - 2);
        const endPage = Math.min(totalPages, pageIndex + 2);

        for (let i = startPage; i <= endPage; i++) {
          if (i === pageIndex) {
            pagerHtml += `<li class="active"><span>${i}</span></li>`;
          } else {
            pagerHtml += `<li><a href="javascript:void(0)" onclick="getList(${i})">${i}</a></li>`;
          }
        }

        // 下一页
        if (pageIndex < totalPages) {
          pagerHtml += `<li><a href="javascript:void(0)" onclick="getList(${pageIndex + 1})">下一页</a></li>`;
        }

        // 尾页
        if (pageIndex < totalPages) {
          pagerHtml += `<li><a href="javascript:void(0)" onclick="getList(${totalPages})">尾页</a></li>`;
        }

        pagerHtml += '</ul>';
        pagerHtml += '</div>';
      }

      return {
        code: 0,
        message: 'success',
        success: true,
        data: orderList,
        totalCount: totalCount,
        page: pageIndex,
        pageSize: pageSize
      };
    }
  }
] as MockMethod[];