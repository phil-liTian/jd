import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/Tuan/CategoryListView',
    method: 'post',
    response: ({ query, body }) => {
      const { keyword, pageIndex = 1, pageSize = 10, jsFunc } = body;

      // 模拟分类数据（字段与C#视图保持一致）
      const mockCategoryList = [
        {
          ID: 1,
          Name: '美食餐饮',
          TuanCount: 25,
          Weight: 100,
          Status: 1,
          InList: true,
          MallId: 10008
        },
        {
          ID: 2,
          Name: '休闲娱乐',
          TuanCount: 18,
          Weight: 90,
          Status: 1,
          InList: true,
          MallId: 10008
        },
        {
          ID: 3,
          Name: '美容美发',
          TuanCount: 12,
          Weight: 80,
          Status: 0,
          InList: false,
          MallId: 10008
        },
        {
          ID: 4,
          Name: '运动健身',
          TuanCount: 8,
          Weight: 70,
          Status: 1,
          InList: true,
          MallId: 10008
        },
        {
          ID: 5,
          Name: '酒店住宿',
          TuanCount: 15,
          Weight: 60,
          Status: 1,
          InList: true,
          MallId: 10008
        }
      ];

      // 根据关键字过滤（使用C#字段名）
      let filteredList = mockCategoryList;
      if (keyword) {
        filteredList = mockCategoryList.filter(item =>
          item.Name.toLowerCase().includes(keyword.toLowerCase())
        );
      }


      // 分页处理
      const totalCount = filteredList.length;
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = filteredList.slice(startIndex, endIndex);

      // 生成分页HTML
      const totalPages = Math.ceil(totalCount / pageSize);
      let pagerHtml = '';
      
      if (totalPages > 1) {
        pagerHtml = '<div id="dataTables_paginate" class="dataTables_paginate paging_bootstrap"><ul class="pagination">';
        
        // 首页
        if (pageIndex > 1) {
          pagerHtml += `<li><a href="javascript:void(0);" onclick="${jsFunc ? jsFunc.replace('{0}', '1') : 'List.goToPage(1)'}">首页</a></li>`;
          pagerHtml += `<li><a href="javascript:void(0);" onclick="${jsFunc ? jsFunc.replace('{0}', (pageIndex - 1).toString()) : `List.goToPage(${pageIndex - 1})`}">«</a></li>`;
        } else {
          pagerHtml += '<li class="disabled"><a href="javascript:void(0);">首页</a></li>';
          pagerHtml += '<li class="disabled"><a href="javascript:void(0);">«</a></li>';
        }

        // 页码
        let startPage = Math.max(1, pageIndex - 2);
        let endPage = Math.min(totalPages, pageIndex + 2);
        
        for (let i = startPage; i <= endPage; i++) {
          if (i === pageIndex) {
            pagerHtml += `<li class="active"><a href="javascript:void(0);">${i}</a></li>`;
          } else {
            pagerHtml += `<li><a href="javascript:void(0);" onclick="${jsFunc ? jsFunc.replace('{0}', i.toString()) : `List.goToPage(${i})`}">${i}</a></li>`;
          }
        }

        // 下一页和末页
        if (pageIndex < totalPages) {
          pagerHtml += `<li><a href="javascript:void(0);" onclick="${jsFunc ? jsFunc.replace('{0}', (pageIndex + 1).toString()) : `List.goToPage(${pageIndex + 1})`}">»</a></li>`;
          pagerHtml += `<li><a href="javascript:void(0);" onclick="${jsFunc ? jsFunc.replace('{0}', totalPages.toString()) : `List.goToPage(${totalPages})`}">末页</a></li>`;
        } else {
          pagerHtml += '<li class="disabled"><a href="javascript:void(0);">»</a></li>';
          pagerHtml += '<li class="disabled"><a href="javascript:void(0);">末页</a></li>';
        }
        
        pagerHtml += '</ul></div>';
      }

      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          data: pageData,
          totalCount: totalCount,
          page: pageIndex,
          pageSize: pageSize,
          pager: pagerHtml
        }
      };
    }
  }
] as MockMethod[];